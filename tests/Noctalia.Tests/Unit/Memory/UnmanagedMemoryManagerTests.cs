namespace Noctalia.Tests.Unit.Memory;

using System;
using System.Buffers;
using System.Runtime.InteropServices;
using Noctalia.Core.Memory;
using Noctalia.Tests.Fixtures;
using Xunit;

[Collection("GcAssertion")]
public unsafe class UnmanagedMemoryManagerTests
{
    [Fact]
    public void TestAllocationAndSpanAccess()
    {
        using var manager = new UnmanagedMemoryManager<int>(1024, zeroMemory: true);
        Assert.Equal(1024, manager.Length);
        Assert.Equal((nuint)(1024 * sizeof(int)), manager.ByteLength);
        Assert.False(manager.IsDisposed);
        Assert.True(manager.Pointer != null);

        var span = manager.GetSpan();
        Assert.Equal(1024, span.Length);
        for (int i = 0; i < span.Length; i++)
        {
            Assert.Equal(0, span[i]);
            span[i] = i * 2;
        }

        var roSpan = manager.AsReadOnlySpan();
        for (int i = 0; i < roSpan.Length; i++)
        {
            Assert.Equal(i * 2, roSpan[i]);
        }
    }

    [Fact]
    public void TestMemorySlicingAndReadOnlyMemory()
    {
        using var manager = new UnmanagedMemoryManager<char>(256);
        var span = manager.GetSpan();
        "Noctalia High Performance Text Engine".AsSpan().CopyTo(span);

        ReadOnlyMemory<char> mem = manager.AsReadOnlyMemory();
        Assert.Equal(256, mem.Length);

        ReadOnlyMemory<char> slice = manager.Slice(0, 8);
        Assert.Equal("Noctalia", slice.ToString());

        ReadOnlySpan<char> spanSlice = manager.SliceSpan(9, 16);
        Assert.Equal("High Performance", spanSlice.ToString());
    }

    [Fact]
    public void TestPinningContract()
    {
        using var manager = new UnmanagedMemoryManager<byte>(64, zeroMemory: true);
        using (var handle = manager.Pin(16))
        {
            Assert.True(handle.Pointer != null);
            byte* expectedPtr = (byte*)manager.Pointer + 16;
            Assert.Equal((IntPtr)expectedPtr, (IntPtr)handle.Pointer);
        }
    }

    [Fact]
    public void TestDisposalSafetyAndIdempotency()
    {
        var manager = new UnmanagedMemoryManager<int>(10);
        ((IDisposable)manager).Dispose();
        Assert.True(manager.IsDisposed);

        // Double dispose is idempotent and safe
        ((IDisposable)manager).Dispose();

        Assert.Throws<ObjectDisposedException>(() => { var s = manager.GetSpan(); });
        Assert.Throws<ObjectDisposedException>(() => _ = manager.Pointer);
        Assert.Throws<ObjectDisposedException>(() => { using var h = manager.Pin(); });
    }

    [Fact]
    public void TestExternalPointerWrapping()
    {
        int length = 100;
        int* rawPtr = (int*)NativeMemory.Alloc((nuint)length, (nuint)sizeof(int));
        try
        {
            for (int i = 0; i < length; i++) rawPtr[i] = i * 5;

            using (var manager = new UnmanagedMemoryManager<int>(rawPtr, length, ownsMemory: false))
            {
                Assert.Equal(length, manager.Length);
                Assert.Equal(0, manager.GetSpan()[0]);
                Assert.Equal(495, manager.GetSpan()[99]);
            }

            // Verify pointer was NOT freed because ownsMemory was false
            Assert.Equal(50, rawPtr[10]);
        }
        finally
        {
            NativeMemory.Free(rawPtr);
        }
    }

    [Fact]
    public void TestAlignedAllocation64Byte()
    {
        using var manager = new UnmanagedMemoryManager<byte>(4096, zeroMemory: true, alignment: 64);
        Assert.True(manager.Pointer != null);
        Assert.True(((nuint)manager.Pointer % 64) == 0, "Memory must be 64-byte aligned for SIMD AVX-512 / AVX2");
    }

    [Fact]
    public void TestNativeMemoryBlockAlignedAllocation()
    {
        using var block = NativeMemoryBlock.Allocate(4096, alignment: 64, zeroMemory: true);
        Assert.True(block.IsAllocated);
        Assert.Equal((nuint)4096, block.ByteSize);
        Assert.Equal((nuint)64, block.Alignment);
        Assert.True(((nuint)block.Pointer % 64) == 0, "Pointer must be 64-byte aligned");

        var span = block.AsSpan<float>();
        Assert.Equal(1024, span.Length);
        span[0] = 3.14159f;
        Assert.Equal(3.14159f, span[0]);
    }

    [Fact]
    public void TestZeroGcCollectionsOnDirectSpanOperations()
    {
        using var manager = new UnmanagedMemoryManager<int>(10000);

        void ManipulateSpan()
        {
            var span = manager.GetSpan();
            for (int i = 0; i < span.Length; i++)
            {
                span[i] = i * 3;
            }
        }

        UnmanagedMemoryHarness.AssertZeroGcCollections(ManipulateSpan, "UnmanagedMemoryManager span manipulation");
    }

    [Fact]
    public void TestNegativeLengthAndInvalidArguments()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new UnmanagedMemoryManager<int>(-1));
        using var manager = new UnmanagedMemoryManager<int>(10);
        Assert.Throws<ArgumentOutOfRangeException>(() => manager.Pin(11));
        Assert.Throws<ArgumentOutOfRangeException>(() => manager.Pin(-1));
    }
}
