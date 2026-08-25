using System;
using Avalonia.Media.TextFormatting;
using Noctalia.Tests.TestContracts;
using Xunit;

namespace Noctalia.Tests.Unit
{
    public class F05_TextSourceLayoutTests
    {
        [Fact]
        public void F05_01_TextSourceReturnsTextCharactersRun()
        {
            using var memoryManager = new UnmanagedMemoryManager<char>(64);
            var span = memoryManager.GetSpan();
            "Noctalia Layout Bridge".AsSpan().CopyTo(span);

            var textSource = new UnmanagedTextSource(memoryManager.Memory.Slice(0, 22));
            var textRun = textSource.GetTextRun(0);

            Assert.NotNull(textRun);
            Assert.IsType<TextCharacters>(textRun);
            var characters = (TextCharacters)textRun;
            Assert.Equal("Noctalia Layout Bridge", characters.Text.ToString());
        }

        [Fact]
        public void F05_02_TextSourceReturnsEndOfParagraphAtEnd()
        {
            using var memoryManager = new UnmanagedMemoryManager<char>(10);
            var textSource = new UnmanagedTextSource(memoryManager.Memory.Slice(0, 5));

            var textRun = textSource.GetTextRun(5);
            Assert.NotNull(textRun);
            Assert.IsType<TextEndOfParagraph>(textRun);
        }

        [Fact]
        public void F05_03_TextSourceReturnsEndOfParagraphForNegativeIndex()
        {
            using var memoryManager = new UnmanagedMemoryManager<char>(10);
            var textSource = new UnmanagedTextSource(memoryManager.Memory);

            var textRun = textSource.GetTextRun(-1);
            Assert.NotNull(textRun);
            Assert.IsType<TextEndOfParagraph>(textRun);
        }

        [Fact]
        public void F05_04_TextSourceMidIndexSlicing()
        {
            using var memoryManager = new UnmanagedMemoryManager<char>(32);
            "Hello World 123".AsSpan().CopyTo(memoryManager.GetSpan());

            var textSource = new UnmanagedTextSource(memoryManager.Memory.Slice(0, 15));
            var textRun = textSource.GetTextRun(6);

            Assert.NotNull(textRun);
            var characters = (TextCharacters)textRun;
            Assert.Equal("World 123", characters.Text.ToString());
        }

        [Fact]
        public void F05_05_TextSourceEmptyMemoryReturnsEndOfParagraph()
        {
            var textSource = new UnmanagedTextSource(ReadOnlyMemory<char>.Empty);
            var textRun = textSource.GetTextRun(0);

            Assert.NotNull(textRun);
            Assert.IsType<TextEndOfParagraph>(textRun);
        }
    }
}
