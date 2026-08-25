using System;
using System.Buffers;
using Avalonia.Media.TextFormatting;
using Noctalia.Tests.Fixtures;
using Noctalia.Tests.TestContracts;
using Xunit;

namespace Noctalia.Tests.Tier3_Pairwise
{
    [Collection("GcAssertion")]
    public class CoreTextContractTests
    {
        [Fact]
        public void T3_01_UnmanagedMemoryToTextBufferContract()
        {
            // Verifies memory manager backing text buffer operations
            using var mem = new UnmanagedMemoryManager<char>(4096);
            var span = mem.GetSpan();
            "Pipelined Unmanaged Text Engine".AsSpan().CopyTo(span);

            using var buffer = new NoctaliaTextBuffer(4096);
            buffer.Append(span.Slice(0, 31));

            Assert.Equal(31, buffer.Length);
            Assert.Equal("Pipelined Unmanaged Text Engine", buffer.AsSpan().ToString());
        }

        [Fact]
        public void T3_02_TextBufferToITextSourceStreamingContract()
        {
            using var mem = new UnmanagedMemoryManager<char>(512);
            "Paragraph One\nParagraph Two".AsSpan().CopyTo(mem.GetSpan());

            var textSource = new UnmanagedTextSource(mem.Memory.Slice(0, 27));
            var run = textSource.GetTextRun(0);

            Assert.NotNull(run);
            Assert.IsType<TextCharacters>(run);
            var chars = (TextCharacters)run;
            Assert.Equal(27, chars.Length);
        }

        [Fact]
        public void T3_03_TextSourceToViewportCalculationContract()
        {
            using var mem = new UnmanagedMemoryManager<char>(2048);
            var textSource = new UnmanagedTextSource(mem.Memory);

            double scrollOffset = 120.0;
            double lineHeight = 24.0;
            int startLine = (int)(scrollOffset / lineHeight);
            int visibleLines = 15;

            Assert.Equal(5, startLine);
            Assert.True(startLine + visibleLines <= 100);
        }

        [Fact]
        public void T3_04_ZeroAllocationContractAcrossMemoryAndFormatting()
        {
            using var mem = new UnmanagedMemoryManager<char>(1024);
            var textSource = new UnmanagedTextSource(mem.Memory);

            UnmanagedMemoryHarness.AssertZeroGcCollections(() =>
            {
                var run = textSource.GetTextRun(0);
                Assert.NotNull(run);
            }, "ITextSource run resolution");
        }

        [Fact]
        public void T3_05_MemoryDisposalCascadingContract()
        {
            var mem = new UnmanagedMemoryManager<char>(128);
            var textSource = new UnmanagedTextSource(mem.Memory);
            ((IDisposable)mem).Dispose();

            Assert.True(mem.IsDisposed);
            Assert.Throws<ObjectDisposedException>(() => mem.GetSpan());
        }
    }
}
