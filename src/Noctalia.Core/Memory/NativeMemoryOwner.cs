namespace Noctalia.Core.Memory;

using System;
using System.Buffers;
using System.Runtime.CompilerServices;
using System.Threading;

/// <summary>
/// Disposable token representing a leased or owned unmanaged memory segment.
/// Implements <see cref="IMemoryOwner{T}"/> and guarantees safe return to pool or deterministic deallocation.
/// </summary>
/// <typeparam name="T">Unmanaged element type.</typeparam>
public sealed unsafe class NativeMemoryOwner<T> : IMemoryOwner<T>, IDisposable where T : unmanaged
{
    private readonly NativeBufferPool? _pool;
    private readonly UnmanagedMemoryManager<T> _manager;
    private readonly int _capacity;
    private readonly int _rawByteCapacity;
    private readonly int _rentedByteCount;
    private int _length;
    private int _disposed; // 0 = active, 1 = disposed

    internal NativeMemoryOwner(
        UnmanagedMemoryManager<T> manager,
        int length,
        int rawByteCapacity,
        int rentedByteCount,
        NativeBufferPool? pool = null)
    {
        _manager = manager ?? throw new ArgumentNullException(nameof(manager));
        _length = length;
        _capacity = manager.Length;
        _rawByteCapacity = rawByteCapacity;
        _rentedByteCount = rentedByteCount;
        _pool = pool;
    }

    internal NativeMemoryOwner(
        UnmanagedMemoryManager<T> manager,
        int length,
        NativeBufferPool? pool = null)
        : this(
            manager,
            length,
            manager != null ? (int)manager.ByteLength : 0,
            manager != null ? (int)((long)length * sizeof(T)) : 0,
            pool)
    {
    }

    /// <summary>
    /// Gets the allocated capacity in elements.
    /// </summary>
    public int Capacity => _capacity;

    /// <summary>
    /// Gets the underlying raw allocated native capacity in bytes.
    /// </summary>
    public int RawByteCapacity => _rawByteCapacity;

    /// <summary>
    /// Gets the exact byte count debited against pool telemetry at rental time.
    /// </summary>
    public int RentedByteCount => _rentedByteCount;

    internal int RentedBytes => _rentedByteCount;
    internal int AllocatedBucketBytes => _rawByteCapacity;

    /// <summary>
    /// Gets or sets the active logical length in elements.
    /// </summary>
    public int Length
    {
        get => _length;
        set
        {
            if ((uint)value > (uint)_capacity)
                throw new ArgumentOutOfRangeException(nameof(value), $"Length {value} exceeds capacity {_capacity}.");
            _length = value;
        }
    }

    /// <summary>
    /// Gets the Memory&lt;T&gt; slice corresponding to the logical length.
    /// </summary>
    public Memory<T> Memory
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get
        {
            ThrowIfDisposed();
            return _manager.Memory.Slice(0, _length);
        }
    }

    /// <summary>
    /// Gets the Span&lt;T&gt; slice corresponding to the logical length.
    /// </summary>
    public Span<T> Span
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get
        {
            ThrowIfDisposed();
            return _manager.GetSpan().Slice(0, _length);
        }
    }

    /// <summary>
    /// Gets the ReadOnlySpan&lt;T&gt; slice corresponding to the logical length.
    /// </summary>
    public ReadOnlySpan<T> ReadOnlySpan
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get
        {
            ThrowIfDisposed();
            return _manager.GetReadOnlySpan().Slice(0, _length);
        }
    }

    /// <summary>
    /// Gets the ReadOnlyMemory&lt;T&gt; slice corresponding to the logical length.
    /// </summary>
    public ReadOnlyMemory<T> ReadOnlyMemory => Memory;

    /// <summary>
    /// Gets the raw unmanaged pointer to the memory buffer.
    /// </summary>
    public T* Pointer
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get
        {
            ThrowIfDisposed();
            return _manager.Pointer;
        }
    }

    /// <summary>
    /// Gets whether this memory owner has been disposed.
    /// </summary>
    public bool IsDisposed => Volatile.Read(ref _disposed) != 0;

    internal UnmanagedMemoryManager<T> Manager => _manager;

    /// <summary>
    /// Disposes the owner, returning memory to the pool or releasing native memory atomically.
    /// </summary>
    public void Dispose()
    {
        if (Interlocked.Exchange(ref _disposed, 1) == 0)
        {
            try
            {
                if (_pool != null)
                {
                    _pool.ReturnOwner(this);
                }
            }
            finally
            {
                ((IDisposable)_manager).Dispose();
            }
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void ThrowIfDisposed()
    {
        if (Volatile.Read(ref _disposed) != 0)
            throw new ObjectDisposedException(nameof(NativeMemoryOwner<T>), "Native memory owner has been disposed.");
    }
}
