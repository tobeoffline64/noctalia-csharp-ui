using System;
using System.Buffers;
using Noctalia.Core.Memory;
using Xunit;

namespace Noctalia.Tests.Unit
{
    public class F03_MemoryAbstractionsTests
    {
        [Fact]
        public void F03_01_UnmanagedMemoryManagerAllocatesAndProvidesSpan()
        {
            using var manager = new UnmanagedMemoryManager<char>(1024);
            Assert.Equal(1024, manager.Length);
            Assert.False(manager.IsDisposed);

            Span<char> span = manager.GetSpan();
            Assert.Equal(1024, span.Length);
            span[0] = 'N';
            span[1] = 'o';
            span[2] = 'c';
            span[3] = 't';

            Assert.Equal('N', span[0]);
            Assert.Equal('t', span[3]);
        }

        [Fact]
        public void F03_02_UnmanagedMemoryManagerPinAndUnpin()
        {
            using var manager = new UnmanagedMemoryManager<byte>(256);
            MemoryHandle handle = manager.Pin(0);
            unsafe
            {
                byte* ptr = (byte*)handle.Pointer;
                Assert.True(ptr != null);
                *ptr = 0xFF;
                Assert.Equal(0xFF, manager.GetSpan()[0]);
            }
            handle.Dispose();
        }

        [Fact]
        public void F03_03_UnmanagedMemoryManagerThrowsWhenDisposed()
        {
            var manager = new UnmanagedMemoryManager<int>(10);
            ((IDisposable)manager).Dispose();
            Assert.True(manager.IsDisposed);

            Assert.Throws<ObjectDisposedException>(() => manager.GetSpan());
            Assert.Throws<ObjectDisposedException>(() => manager.Pin(0));
        }

        [Fact]
        public void F03_04_UnmanagedMemoryManagerPinIndexValidation()
        {
            using var manager = new UnmanagedMemoryManager<short>(50);
            Assert.Throws<ArgumentOutOfRangeException>(() => manager.Pin(51));
            Assert.Throws<ArgumentOutOfRangeException>(() => manager.Pin(-1));
        }

        [Fact]
        public void F03_05_UnmanagedMemoryManagerNegativeLengthThrows()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new UnmanagedMemoryManager<double>(-5));
        }
    }
}
