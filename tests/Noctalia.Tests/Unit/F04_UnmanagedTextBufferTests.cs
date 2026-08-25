using System;
using Noctalia.Tests.TestContracts;
using Xunit;

namespace Noctalia.Tests.Unit
{
    public class F04_UnmanagedTextBufferTests
    {
        [Fact]
        public void F04_01_TextBufferAllocatesAndAppendsText()
        {
            using var buffer = new NoctaliaTextBuffer(32);
            Assert.Equal(0, buffer.Length);
            Assert.True(buffer.Capacity >= 32);

            buffer.Append("Hello Noctalia");
            Assert.Equal(14, buffer.Length);
            Assert.Equal("Hello Noctalia", buffer.AsSpan().ToString());
        }

        [Fact]
        public void F04_02_TextBufferDynamicCapacityExpansion()
        {
            using var buffer = new NoctaliaTextBuffer(16);
            string longString = new string('A', 500);
            buffer.Append(longString);

            Assert.Equal(500, buffer.Length);
            Assert.True(buffer.Capacity >= 500);
            Assert.Equal(longString, buffer.AsSpan().ToString());
        }

        [Fact]
        public void F04_03_TextBufferSlicingValidation()
        {
            using var buffer = new NoctaliaTextBuffer(64);
            buffer.Append("Zero Allocation Buffer Engine");

            var slice = buffer.Slice(5, 10);
            Assert.Equal("Allocation", slice.ToString());

            Assert.Throws<ArgumentOutOfRangeException>(() => buffer.Slice(0, 100));
            Assert.Throws<ArgumentOutOfRangeException>(() => buffer.Slice(-1, 5));
        }

        [Fact]
        public void F04_04_TextBufferClearAndReuse()
        {
            using var buffer = new NoctaliaTextBuffer(64);
            buffer.Append("First Line");
            Assert.Equal(10, buffer.Length);

            buffer.Clear();
            Assert.Equal(0, buffer.Length);

            buffer.Append("Second Line Reused");
            Assert.Equal(18, buffer.Length);
            Assert.Equal("Second Line Reused", buffer.AsSpan().ToString());
        }

        [Fact]
        public void F04_05_TextBufferDisposalIdempotence()
        {
            var buffer = new NoctaliaTextBuffer(32);
            buffer.Dispose();
            Assert.True(buffer.IsDisposed);

            // Calling Dispose again should not throw
            buffer.Dispose();

            Assert.Throws<ObjectDisposedException>(() => buffer.Append("fail"));
            Assert.Throws<ObjectDisposedException>(() => buffer.AsSpan());
        }
    }
}
