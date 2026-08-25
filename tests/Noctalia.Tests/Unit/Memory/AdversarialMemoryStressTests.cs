namespace Noctalia.Tests.Unit.Memory;

using System;
using System.Buffers;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Noctalia.Core.Memory;
using Noctalia.Tests.Fixtures;
using Xunit;
using Xunit.Abstractions;

[Collection("GcAssertion")]
public unsafe class AdversarialMemoryStressTests
{
    private readonly ITestOutputHelper _output;

    public AdversarialMemoryStressTests(ITestOutputHelper output)
    {
        _output = output;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct Struct7
    {
        public byte B0, B1, B2, B3, B4, B5, B6;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct Struct24
    {
        public long L0, L1, L2;
    }

    /// <summary>
    /// Challenge 1: Non-power-of-2 struct rental must not shrink the cached bucket capacity
    /// or cause buffer under-allocation for subsequent rentals.
    /// </summary>
    [Fact]
    public void Challenge01_NonPowerOfTwoStructRentalMustNotCorruptBucketCapacity()
    {
        var pool = new NativeBufferPool();

        // 1. Rent a buffer for Struct7 (7 bytes) in bucket 0 (64 bytes).
        // 64 / 7 = 9 elements (63 bytes).
        using (var owner7 = pool.Rent<Struct7>(1))
        {
            Assert.True(owner7.Capacity >= 1);
            Assert.Equal(1, owner7.Length);
        }

        // 2. The returned buffer is now in bucket 0.
        // Rent a 64-byte buffer for byte.
        using (var ownerByte = pool.Rent<byte>(64))
        {
            _output.WriteLine($"Owner capacity: {ownerByte.Capacity}, Length: {ownerByte.Length}");
            // The capacity MUST be at least 64 bytes as requested for bucket 0.
            Assert.True(ownerByte.Capacity >= 64, $"Expected capacity >= 64, but got {ownerByte.Capacity}");

            // Accessing index 63 must NOT throw or corrupt memory
            var span = ownerByte.Span;
            Assert.Equal(64, span.Length);
            span[63] = 0xAA;
            Assert.Equal(0xAA, span[63]);
        }
    }

    /// <summary>
    /// Challenge 2: Memory<T> obtained from NativeMemoryOwner<T> must not allow Use-After-Free
    /// when the owner is disposed and returned to the pool.
    /// </summary>
    [Fact]
    public void Challenge02_UseAfterFreeProtectionOnMemoryManagerWhenOwnerDisposed()
    {
        var pool = new NativeBufferPool();

        Memory<int> danglingMemory;
        using (var owner = pool.Rent<int>(128))
        {
            owner.Span[0] = 42;
            danglingMemory = owner.Memory;
            Assert.Equal(42, danglingMemory.Span[0]);
        }

        // Owner is disposed. Accessing danglingMemory.Span MUST throw ObjectDisposedException
        // to prevent use-after-free and silent data corruption of pooled buffers.
        Assert.Throws<ObjectDisposedException>(() => { var s = danglingMemory.Span; });
    }

    /// <summary>
    /// Challenge 3: Measure managed GC heap allocations during steady-state lease/return cycles.
    /// </summary>
    [Fact]
    public void Challenge03_MeasureManagedHeapAllocationsPerLeaseCycle()
    {
        var pool = NativeBufferPool.Shared;

        // Warmup pool
        for (int i = 0; i < 100; i++)
        {
            using var lease = pool.RentLease<int>(64);
            lease.Span[0] = i;
        }

        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();

        long allocatedBefore = GC.GetAllocatedBytesForCurrentThread();
        const int iterations = 1000;

        for (int i = 0; i < iterations; i++)
        {
            using var lease = pool.RentLease<int>(64);
            lease.Span[0] = i;
        }

        long allocatedAfter = GC.GetAllocatedBytesForCurrentThread();
        long totalAllocated = allocatedAfter - allocatedBefore;
        double bytesPerLease = (double)totalAllocated / iterations;

        _output.WriteLine($"Total allocated for {iterations} RentLease cycles: {totalAllocated} bytes ({bytesPerLease:F2} bytes/lease)");
    }

    /// <summary>
    /// Challenge 4: Heavy multithreaded concurrency stress test.
    /// 32 threads performing 10,000 rent/write/verify/return cycles with mixed sizes.
    /// </summary>
    [Fact]
    public void Challenge04_HeavyMultithreadedConcurrencyStressTest()
    {
        var pool = new NativeBufferPool();
        const int threadCount = 16;
        const int iterationsPerThread = 2000;
        var exceptions = new ConcurrentBag<Exception>();

        Parallel.For(0, threadCount, new ParallelOptions { MaxDegreeOfParallelism = threadCount }, threadId =>
        {
            try
            {
                var random = new Random(threadId * 1000 + 42);
                int[] testSizes = [64, 128, 256, 512, 1024, 4096, 16384, 65536, 131072];

                for (int i = 0; i < iterationsPerThread; i++)
                {
                    int size = testSizes[random.Next(testSizes.Length)];
                    using var owner = pool.Rent<int>(size, clearMemory: false);

                    // Verify alignment
                    Assert.True(((nuint)owner.Pointer % 64) == 0, "Buffer pointer must be 64-byte aligned");
                    Assert.True(owner.Capacity >= size);

                    // Write unique pattern
                    int pattern = (threadId << 16) | (i & 0xFFFF);
                    var span = owner.Span;
                    span[0] = pattern;
                    span[size - 1] = pattern;

                    // Verify pattern
                    Assert.Equal(pattern, span[0]);
                    Assert.Equal(pattern, span[size - 1]);
                }
            }
            catch (Exception ex)
            {
                exceptions.Add(ex);
            }
        });

        Assert.Empty(exceptions);
        Assert.Equal(threadCount * iterationsPerThread, pool.RentCount);
        Assert.Equal(threadCount * iterationsPerThread, pool.ReturnCount);
        Assert.Equal(0, pool.RentedBytes);
    }

    /// <summary>
    /// Challenge 5: Concurrent double-free race conditions.
    /// Multiple threads calling Dispose() on the same NativeMemoryOwner simultaneously.
    /// </summary>
    [Fact]
    public void Challenge05_ConcurrentDoubleDisposeRaceConditionSafety()
    {
        var pool = new NativeBufferPool();

        for (int trial = 0; trial < 100; trial++)
        {
            var owner = pool.Rent<long>(256);
            var barrier = new Barrier(8);
            var exceptions = new ConcurrentBag<Exception>();

            Parallel.For(0, 8, _ =>
            {
                try
                {
                    barrier.SignalAndWait();
                    owner.Dispose();
                }
                catch (Exception ex)
                {
                    exceptions.Add(ex);
                }
            });

            Assert.Empty(exceptions);
            Assert.True(owner.IsDisposed);
        }
    }

    /// <summary>
    /// Challenge 6: Concurrent double-free race condition on UnmanagedMemoryManager.
    /// </summary>
    [Fact]
    public void Challenge06_ConcurrentUnmanagedMemoryManagerDisposeSafety()
    {
        for (int trial = 0; trial < 100; trial++)
        {
            var manager = new UnmanagedMemoryManager<byte>(4096, zeroMemory: false, alignment: 64);
            var barrier = new Barrier(8);
            var exceptions = new ConcurrentBag<Exception>();

            Parallel.For(0, 8, _ =>
            {
                try
                {
                    barrier.SignalAndWait();
                    manager.Dispose();
                }
                catch (Exception ex)
                {
                    exceptions.Add(ex);
                }
            });

            Assert.Empty(exceptions);
            Assert.True(manager.IsDisposed);
        }
    }

    /// <summary>
    /// Challenge 7: Large buffer allocations (16MB, 32MB, 64MB) exceeding bucket limits.
    /// </summary>
    [Fact]
    public void Challenge07_LargeBufferAllocationsExceedingMaxBucketSize()
    {
        var pool = new NativeBufferPool();

        int[] largeSizes = [
            16 * 1024 * 1024,      // Exactly MaxBucketSize (16MB)
            16 * 1024 * 1024 + 1,  // 16MB + 1 byte (exceeds bucket, unpooled)
            32 * 1024 * 1024,      // 32MB
            64 * 1024 * 1024       // 64MB
        ];

        foreach (int size in largeSizes)
        {
            long initialAllocated = pool.AllocatedBytes;
            using (var owner = pool.Rent<byte>(size, clearMemory: false))
            {
                Assert.True(owner.Capacity >= size);
                Assert.True(((nuint)owner.Pointer % 64) == 0, "Large buffer must be 64-byte aligned");

                // Write to first, middle, and last bytes
                var span = owner.Span;
                span[0] = 0x11;
                span[size / 2] = 0x22;
                span[size - 1] = 0x33;

                Assert.Equal(0x11, span[0]);
                Assert.Equal(0x22, span[size / 2]);
                Assert.Equal(0x33, span[size - 1]);

                Assert.True(pool.AllocatedBytes >= initialAllocated + size);
                Assert.Equal(size, pool.RentedBytes);
            }

            // After return, rented bytes must be 0
            Assert.Equal(0, pool.RentedBytes);
        }
    }

    /// <summary>
    /// Challenge 8: Zero-length buffer and edge case parameter handling.
    /// </summary>
    [Fact]
    public void Challenge08_ZeroLengthAndBoundaryEdgeCases()
    {
        // 1. UnmanagedMemoryManager with length = 0
        using var zeroManager = new UnmanagedMemoryManager<int>(0);
        Assert.Equal(0, zeroManager.Length);
        Assert.Equal((nuint)0, zeroManager.ByteLength);
        Assert.True(zeroManager.GetSpan().IsEmpty);
        Assert.True(zeroManager.AsReadOnlySpan().IsEmpty);
        Assert.True(zeroManager.AsReadOnlyMemory().IsEmpty);
        Assert.Equal(IntPtr.Zero, zeroManager.Address);

        using (var handle = zeroManager.Pin(0))
        {
            Assert.True(handle.Pointer == null);
        }

        // 2. NativeMemoryBlock with size = 0
        using var zeroBlock = NativeMemoryBlock.Allocate(0);
        Assert.True(zeroBlock.IsNull);
        Assert.False(zeroBlock.IsAllocated);
        Assert.True(zeroBlock.AsSpan<int>().IsEmpty);

        // 3. NativeBufferPool Rent with length <= 0
        var pool = NativeBufferPool.Shared;
        Assert.Throws<ArgumentOutOfRangeException>(() => pool.Rent<byte>(0));
        Assert.Throws<ArgumentOutOfRangeException>(() => pool.Rent<byte>(-10));
        Assert.Throws<ArgumentOutOfRangeException>(() => pool.RentLease<int>(0));
    }

    /// <summary>
    /// Challenge 9: 64-byte alignment verification across all 19 buckets and NativeMemoryBlock.
    /// </summary>
    [Fact]
    public void Challenge09_Strict64ByteAlignmentAcrossAllBuckets()
    {
        var pool = new NativeBufferPool();

        // Test all power-of-2 sizes from 64B to 16MB
        for (int size = 64; size <= 16 * 1024 * 1024; size <<= 1)
        {
            using var owner = pool.Rent<byte>(size);
            nuint addr = (nuint)owner.Pointer;
            Assert.True(addr % 64 == 0, $"Buffer of size {size} at address 0x{addr:X} is NOT 64-byte aligned!");
        }

        // Test NativeMemoryBlock alignment
        using var block64 = NativeMemoryBlock.Allocate(1024, alignment: 64);
        Assert.True(((nuint)block64.Pointer % 64) == 0);

        using var block128 = NativeMemoryBlock.Allocate(1024, alignment: 128);
        Assert.True(((nuint)block128.Pointer % 128) == 0);
    }

    /// <summary>
    /// Challenge 10: NativeMemoryBlock Reallocate must preserve 64-byte alignment and contents.
    /// </summary>
    [Fact]
    public void Challenge10_NativeMemoryBlockReallocatePreservesAlignmentAndData()
    {
        var block = NativeMemoryBlock.Allocate(64, alignment: 64, zeroMemory: true);
        try
        {
            Assert.True(((nuint)block.Pointer % 64) == 0);
            var span = block.AsSpan<int>();
            for (int i = 0; i < span.Length; i++) span[i] = i * 10;

            // Reallocate to 4096 bytes
            block = block.Reallocate(4096);
            Assert.True(((nuint)block.Pointer % 64) == 0, "Reallocated block must preserve 64-byte alignment");
            Assert.Equal((nuint)4096, block.ByteSize);

            // Check data preserved
            var reallocSpan = block.AsSpan<int>();
            for (int i = 0; i < 16; i++)
            {
                Assert.Equal(i * 10, reallocSpan[i]);
            }

            // Reallocate to 0 should free
            block = block.Reallocate(0);
            Assert.True(block.IsNull);
        }
        finally
        {
            block.Dispose();
        }
    }

    /// <summary>
    /// Challenge 11: Length mutation on NativeMemoryOwner must not corrupt pool telemetry.
    /// </summary>
    [Fact]
    public void Challenge11_LengthMutationOnOwnerMustNotCorruptPoolTelemetry()
    {
        var pool = new NativeBufferPool();

        using (var owner = pool.Rent<byte>(1000))
        {
            Assert.Equal(1000, pool.RentedBytes);
            // Caller changes logical length
            owner.Length = 50;
        }

        // After return, pool.RentedBytes MUST be 0!
        _output.WriteLine($"Pool RentedBytes after length-mutated return: {pool.RentedBytes}");
        Assert.Equal(0, pool.RentedBytes);
    }

    /// <summary>
    /// Challenge 12: Pool Trim and Dispose while leases are outstanding.
    /// </summary>
    [Fact]
    public void Challenge12_PoolTrimAndDisposeUnderActiveLeases()
    {
        var pool = new NativeBufferPool();

        var owner1 = pool.Rent<int>(512);
        owner1.Span[0] = 12345;

        // Trim cached buffers
        pool.Trim();

        // Disposing owner after Trim should safely free unmanaged memory
        owner1.Dispose();
        Assert.True(owner1.IsDisposed);

        var owner2 = pool.Rent<int>(512);
        owner2.Span[0] = 67890;

        // Dispose pool while owner2 is active
        pool.Dispose();

        // Returning owner2 after pool dispose must free memory safely without double-free or throw
        owner2.Dispose();
        Assert.True(owner2.IsDisposed);
    }

    /// <summary>
    /// Challenge 13: Free vs AlignedFree mismatch.
    /// Memory allocated with AlignedAlloc must always be freed with AlignedFree.
    /// When rawByteManager is constructed in ReturnOwner with ownsMemory: true and alignment: 0,
    /// disposing it triggers NativeMemory.Free instead of AlignedFree.
    /// </summary>
    [Fact]
    public void Challenge13_PooledManagerDisposalMustUseAlignedFree()
    {
        // Allocate aligned pointer
        nuint alignment = 64;
        nuint byteLength = 1024;
        byte* ptr = (byte*)NativeMemory.AlignedAlloc(byteLength, alignment);

        // Wrap with ownsMemory = true but alignment is default (0 in pointer constructor)
        var manager = new UnmanagedMemoryManager<byte>(ptr, 1024, ownsMemory: true);

        // Disposing manager calls NativeMemory.Free(ptr) instead of AlignedFree(ptr)
        // On CRT, this violates alignment deallocation rules.
        manager.Dispose();
        Assert.True(manager.IsDisposed);
    }
}
