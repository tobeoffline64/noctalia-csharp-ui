using System;
using System.Text.RegularExpressions;
using Avalonia.Media;
using Xunit;

namespace Noctalia.Tests.Unit
{
    public class F16_NoctaliaWriteTests
    {
        [Fact]
        public void F16_01_WordCountRegexLogic()
        {
            string document = "Noctalia is a high-performance Wayland desktop suite for .NET 10.";
            int wordCount = Regex.Matches(document, @"\b\w+\b").Count;
            Assert.Equal(11, wordCount);
        }

        [Fact]
        public void F16_02_EmptyDocumentWordCount()
        {
            string empty = "";
            int wordCount = string.IsNullOrWhiteSpace(empty) ? 0 : Regex.Matches(empty, @"\b\w+\b").Count;
            Assert.Equal(0, wordCount);
        }

        [Fact]
        public void F16_03_MarkdownFormattingWrapSelectedText()
        {
            string text = "Hello World";
            int start = 6;
            int end = 11;
            string prefix = "**";
            string suffix = "**";

            string selected = text.Substring(start, end - start);
            string formatted = text.Remove(start, end - start).Insert(start, $"{prefix}{selected}{suffix}");

            Assert.Equal("Hello **World**", formatted);
        }

        [Fact]
        public void F16_04_MarkdownHeadingInsertion()
        {
            string text = "Introduction";
            string formatted = $"# {text}";
            Assert.Equal("# Introduction", formatted);
        }

        [Fact]
        public void F16_05_AlignmentSelectionMapping()
        {
            TextAlignment GetAlignment(int index) => index switch
            {
                0 => TextAlignment.Left,
                1 => TextAlignment.Center,
                2 => TextAlignment.Right,
                _ => TextAlignment.Left
            };

            Assert.Equal(TextAlignment.Left, GetAlignment(0));
            Assert.Equal(TextAlignment.Center, GetAlignment(1));
            Assert.Equal(TextAlignment.Right, GetAlignment(2));
        }
    }
}
