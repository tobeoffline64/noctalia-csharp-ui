namespace Noctalia.Core.Memory;

using System;
using System.Buffers;
using System.Collections.Concurrent;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;

/// <summary>
/// High-performance bucketed unmanaged buffer pool optimized for 64-byte aligned SIMD memory blocks.
/// Thread-safe and lock-free across UI render loops and background worker threads.
/// </summary>
public sealed unsafe class NativeBufferPool : IDisposable
{
    private const int MinBucketSize = 64;               // 64 Bytes
    private const int MaxBucketSize = 16 * 1024 * 1024; // 16 MB
    private const int BucketCount = 19;                 // 64B to 16MB (powers of 2)
    private const int MaxBuffersPerBucket = 32;         // Cache retention limit per bucket

    private readonly ConcurrentStack<UnmanagedMemoryManager<byte>>[] _buckets;
    private readonly int[] _bucketSizes;

    // Telemetry and diagnostic counters
    private long _allocatedBytes;
    private long _rentedBytes;
    private long _peakAllocatedBytes;
    private long _rentCount;
    private long _returnCount;
    private long _poolHits;
    private long _poolMisses;
    private int _disposed;

    /// <summary>
    /// Global shared pool instance.
    /// </summary>
    public static NativeBufferPool Shared { get; } = new();

    public NativeBufferPool()
    {
        _buckets = new ConcurrentStack<UnmanagedMemoryManager<byte>>[BucketCount];
        _bucketSizes = new int[BucketCount];

        int size = MinBucketSize;
        for (int i = 0; i < BucketCount; i++)
        {
            _buckets[i] = new ConcurrentStack<UnmanagedMemoryManager<byte>>();
            _bucketSizes[i] = size;
            size <<= 1;
        }
    }

    /// <summary>
    /// Total bytes currently allocated from the native unmanaged heap by this pool.
    /// </summary>
    public long AllocatedBytes => Volatile.Read(ref _allocatedBytes);

    /// <summary>
    /// Total bytes currently leased out and held by callers.
    /// </summary>
    public long RentedBytes => Volatile.Read(ref _rentedBytes);

    /// <summary>
    /// Peak watermark of bytes allocated from the native heap.
    /// </summary>
    public long PeakAllocatedBytes => Volatile.Read(ref _peakAllocatedBytes);

    /// <summary>
    /// Total number of rent requests handled.
    /// </summary>
    public long RentCount => Volatile.Read(ref _rentCount);

    /// <summary>
    /// Total number of returned buffers.
    /// </summary>
    public long ReturnCount => Volatile.Read(ref _returnCount);

    /// <summary>
    /// Number of rent requests fulfilled from cached pooled buffers (cache hits).
    /// </summary>
    public long PoolHits => Volatile.Read(ref _poolHits);

    /// <summary>
    /// Number of rent requests requiring new native memory allocations (cache misses).
    /// </summary>
    public long PoolMisses => Volatile.Read(ref _poolMisses);

    /// <summary>
    /// Rents a 64-byte aligned unmanaged buffer with at least the requested element capacity.
    /// </summary>
    /// <typeparam name="T">Unmanaged element type.</typeparam>
    /// <param name="minimumLength">Minimum element capacity.</param>
    /// <param name="clearMemory">Whether to clear the buffer to zero.</param>
    /// <returns>A disposable <see cref="NativeMemoryOwner{T}"/> wrapping the buffer.</returns>
    public NativeMemoryOwner<T> Rent<T>(int minimumLength, bool clearMemory = false) where T : unmanaged
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(minimumLength);

        long requiredBytes = (long)minimumLength * sizeof(T);
        if (requiredBytes > int.MaxValue)
            throw new ArgumentOutOfRangeException(nameof(minimumLength), "Requested length exceeds address space.");

        int reqBytes = (int)requiredBytes;
        Interlocked.Increment(ref _rentCount);
        Interlocked.Add(ref _rentedBytes, reqBytes);

        int bucketIndex = GetBucketIndex(reqBytes);
        UnmanagedMemoryManager<byte>? byteManager = null;

        if (bucketIndex >= 0 && bucketIndex < BucketCount)
        {
            if (_buckets[bucketIndex].TryPop(out byteManager))
            {
                Interlocked.Increment(ref _poolHits);
            }
        }

        int rawByteCapacity;
        if (byteManager == null)
        {
            Interlocked.Increment(ref _poolMisses);
            int allocSize = bucketIndex >= 0 ? _bucketSizes[bucketIndex] : reqBytes;
            byteManager = new UnmanagedMemoryManager<byte>(allocSize, zeroMemory: false, alignment: 64);
            rawByteCapacity = allocSize;

            long currentAlloc = Interlocked.Add(ref _allocatedBytes, allocSize);
            UpdatePeakAllocation(currentAlloc);
        }
        else
        {
            rawByteCapacity = (int)byteManager.ByteLength;
        }

        if (clearMemory)
        {
            byteManager.Clear();
        }

        int capacityInElements = (int)((nuint)rawByteCapacity / (nuint)sizeof(T));
        var typedManager = new UnmanagedMemoryManager<T>((T*)byteManager.Pointer, capacityInElements, ownsMemory: false, alignment: 64);
        return new NativeMemoryOwner<T>(typedManager, minimumLength, rawByteCapacity, reqBytes, this);
    }

    /// <summary>
    /// Rents a scoped struct lease for lightweight, zero-allocation unmanaged memory usage.
    /// </summary>
    public NativeBufferLease<T> RentLease<T>(int minimumLength, bool clearMemory = false) where T : unmanaged
    {
        return new NativeBufferLease<T>(Rent<T>(minimumLength, clearMemory));
    }

    internal void ReturnOwner<T>(NativeMemoryOwner<T> owner) where T : unmanaged
    {
        if (owner == null) return;

        Interlocked.Increment(ref _returnCount);
        Interlocked.Add(ref _rentedBytes, -owner.RentedByteCount);

        int rawBytes = owner.RawByteCapacity;
        int bucketIndex = GetBucketIndex(rawBytes);

        if (Volatile.Read(ref _disposed) == 0 &&
            bucketIndex >= 0 && bucketIndex < BucketCount &&
            _buckets[bucketIndex].Count < MaxBuffersPerBucket)
        {
            var rawByteManager = new UnmanagedMemoryManager<byte>((byte*)owner.Manager.Pointer, rawBytes, ownsMemory: true, alignment: 64);
            _buckets[bucketIndex].Push(rawByteManager);
        }
        else
        {
            if (owner.Manager.Pointer != null)
            {
                NativeMemory.AlignedFree(owner.Manager.Pointer);
            }
            Interlocked.Add(ref _allocatedBytes, -rawBytes);
        }
    }

    /// <summary>
    /// Flushes all cached unmanaged memory buffers back to the OS.
    /// </summary>
    public void Trim()
    {
        for (int i = 0; i < BucketCount; i++)
        {
            while (_buckets[i].TryPop(out var manager))
            {
                int byteLen = (int)manager.ByteLength;
                manager.Dispose();
                Interlocked.Add(ref _allocatedBytes, -byteLen);
            }
        }
    }

    /// <summary>
    /// Disposes the pool and releases all cached memory.
    /// </summary>
    public void Dispose()
    {
        if (Interlocked.Exchange(ref _disposed, 1) == 0)
        {
            Trim();
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static int GetBucketIndex(int bytes)
    {
        if (bytes <= MinBucketSize) return 0;
        if (bytes > MaxBucketSize) return -1;

        int powerOfTwo = (int)BitOperations.RoundUpToPowerOf2((uint)bytes);
        return BitOperations.TrailingZeroCount(powerOfTwo) - BitOperations.TrailingZeroCount(MinBucketSize);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void UpdatePeakAllocation(long currentAlloc)
    {
        long initial;
        do
        {
            initial = Volatile.Read(ref _peakAllocatedBytes);
            if (currentAlloc <= initial) break;
        } while (Interlocked.CompareExchange(ref _peakAllocatedBytes, currentAlloc, initial) != initial);
    }
}

/// <summary>
/// Generic typed wrapper around <see cref="NativeBufferPool"/> for type-specific buffer pooling.
/// </summary>
/// <typeparam name="T">Unmanaged element type.</typeparam>
public sealed unsafe class NativeBufferPool<T> : IDisposable where T : unmanaged
{
    private static readonly Lazy<NativeBufferPool<T>> _shared = new(() => new NativeBufferPool<T>());

    /// <summary>
    /// Global shared typed pool instance.
    /// </summary>
    public static NativeBufferPool<T> Shared => _shared.Value;

    private readonly NativeBufferPool _underlyingPool;

    public NativeBufferPool()
    {
        _underlyingPool = new NativeBufferPool();
    }

    public NativeBufferPool(NativeBufferPool underlyingPool)
    {
        _underlyingPool = underlyingPool ?? throw new ArgumentNullException(nameof(underlyingPool));
    }

    /// <summary>
    /// Rents a buffer with at least the specified minimum length.
    /// </summary>
    public NativeMemoryOwner<T> Rent(int minimumLength, bool clearMemory = false)
    {
        return _underlyingPool.Rent<T>(minimumLength, clearMemory);
    }

    /// <summary>
    /// Rents a scoped struct lease for the specified minimum length.
    /// </summary>
    public NativeBufferLease<T> RentLease(int minimumLength, bool clearMemory = false)
    {
        return _underlyingPool.RentLease<T>(minimumLength, clearMemory);
    }

    /// <summary>
    /// Flushes cached memory in the pool.
    /// </summary>
    public void Trim() => _underlyingPool.Trim();

    /// <summary>
    /// Disposes the pool.
    /// </summary>
    public void Dispose() => _underlyingPool.Dispose();
}
