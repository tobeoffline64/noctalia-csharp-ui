namespace Noctalia.Tests.Unit.Memory;

using System;
using System.Buffers;
using Noctalia.Core.Memory;
using Noctalia.Tests.Fixtures;
using Xunit;

[Collection("GcAssertion")]
public unsafe class NativeBufferPoolTests
{
    [Fact]
    public void TestRentAndReturn()
    {
        var pool = NativeBufferPool.Shared;
        using (var owner = pool.Rent<char>(500, clearMemory: true))
        {
            Assert.True(owner.Capacity >= 500);
            Assert.Equal(500, owner.Length);
            Assert.Equal(0, owner.Span[0]);

            owner.Span[0] = 'N';
            owner.Span[1] = 'O';
            owner.Span[2] = 'C';

            Assert.Equal("NOC", owner.ReadOnlySpan.Slice(0, 3).ToString());
            Assert.Equal("NOC", owner.ReadOnlyMemory.Slice(0, 3).ToString());
            Assert.True(owner.Pointer != null);
        }

        // Buffer was returned on dispose
    }

    [Fact]
    public void TestBufferReuseFromPool()
    {
        var pool = new NativeBufferPool();

        long initialMisses = pool.PoolMisses;
        long initialHits = pool.PoolHits;

        // First rent: cache miss
        using (var buffer1 = pool.Rent<byte>(1024))
        {
            Assert.Equal(1024, buffer1.Length);
        }

        Assert.Equal(initialMisses + 1, pool.PoolMisses);

        // Second rent of same bucket: cache hit
        using (var buffer2 = pool.Rent<byte>(1024))
        {
            Assert.Equal(1024, buffer2.Length);
        }

        Assert.Equal(initialHits + 1, pool.PoolHits);
    }

    [Fact]
    public void TestScopedStructLease()
    {
        var pool = NativeBufferPool.Shared;
        using (var lease = pool.RentLease<int>(256, clearMemory: true))
        {
            Assert.Equal(256, lease.Length);
            Assert.True(lease.Capacity >= 256);
            Assert.False(lease.IsDisposed);

            lease.Span[0] = 42;
            Assert.Equal(42, lease.ReadOnlySpan[0]);
            Assert.Equal(42, lease.Memory.Span[0]);
        }
    }

    [Fact]
    public void TestDoubleReturnSafety()
    {
        var pool = new NativeBufferPool();
        var owner = pool.Rent<long>(128);

        // First disposal returns to pool
        owner.Dispose();
        Assert.True(owner.IsDisposed);

        // Second disposal is a no-op
        owner.Dispose();
        Assert.True(owner.IsDisposed);

        // Disposed owner throws on span access
        Assert.Throws<ObjectDisposedException>(() => { var s = owner.Span; });
        Assert.Throws<ObjectDisposedException>(() => { var m = owner.Memory; });
        Assert.Throws<ObjectDisposedException>(() => _ = owner.Pointer);
    }

    [Fact]
    public void TestPoolTrimAndDispose()
    {
        var pool = new NativeBufferPool();

        using (var owner = pool.Rent<byte>(4096))
        {
            Assert.True(pool.AllocatedBytes > 0);
            Assert.True(pool.RentedBytes > 0);
        }

        // Rented bytes zero after return, allocated bytes retained in cache
        Assert.Equal(0, pool.RentedBytes);
        Assert.True(pool.AllocatedBytes > 0);

        pool.Trim();
        Assert.Equal(0, pool.AllocatedBytes);

        pool.Dispose();
    }

    [Fact]
    public void TestPoolTelemetryCounters()
    {
        var pool = new NativeBufferPool();

        Assert.Equal(0, pool.RentCount);
        Assert.Equal(0, pool.ReturnCount);

        using (var buf = pool.Rent<int>(100))
        {
            Assert.Equal(1, pool.RentCount);
            Assert.Equal(0, pool.ReturnCount);
            Assert.True(pool.PeakAllocatedBytes > 0);
        }

        Assert.Equal(1, pool.RentCount);
        Assert.Equal(1, pool.ReturnCount);
    }

    [Fact]
    public void TestGenericTypedPool()
    {
        var typedPool = NativeBufferPool<char>.Shared;
        using (var owner = typedPool.Rent(1000, clearMemory: true))
        {
            Assert.Equal(1000, owner.Length);
            owner.Span[0] = 'Z';
            Assert.Equal('Z', owner.Span[0]);
        }

        using (var lease = typedPool.RentLease(500))
        {
            Assert.Equal(500, lease.Length);
        }
    }

    [Fact]
    public void TestZeroGcCollectionsDuringPoolRental()
    {
        var pool = NativeBufferPool.Shared;

        void ExercisePool()
        {
            for (int i = 0; i < 100; i++)
            {
                using var lease = pool.RentLease<int>(64);
                lease.Span[0] = i;
            }
        }

        UnmanagedMemoryHarness.AssertZeroGcCollections(ExercisePool, "NativeBufferPool rental and return loop");
    }
}
