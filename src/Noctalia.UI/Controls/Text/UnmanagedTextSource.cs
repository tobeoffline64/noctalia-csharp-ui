using System;
using Avalonia.Media;
using Avalonia.Media.TextFormatting;

namespace Noctalia.UI.Controls.Text
{
    public sealed class NoctaliaTextRunProperties : GenericTextRunProperties
    {
        public NoctaliaTextRunProperties(Typeface typeface, double fontSize, IBrush foregroundBrush)
            : base(typeface, fontSize, foregroundBrush: foregroundBrush)
        {
        }
    }

    /// <summary>
    /// High-performance zero-allocation ITextSource implementation streaming directly
    /// from an unmanaged memory buffer (ReadOnlyMemory<char>).
    /// </summary>
    public sealed class UnmanagedTextSource : ITextSource
    {
        private readonly ReadOnlyMemory<char> _memory;
        private readonly TextRunProperties _properties;

        public UnmanagedTextSource(ReadOnlyMemory<char> memory, Typeface typeface, double fontSize, IBrush foregroundBrush)
        {
            _memory = memory;
            _properties = new NoctaliaTextRunProperties(typeface, fontSize, foregroundBrush);
        }

        public UnmanagedTextSource(ReadOnlyMemory<char> memory, TextRunProperties properties)
        {
            _memory = memory;
            _properties = properties;
        }

        public TextRun? GetTextRun(int textSourceIndex)
        {
            if (textSourceIndex < 0 || textSourceIndex >= _memory.Length)
                return new TextEndOfParagraph();

            var slice = _memory.Slice(textSourceIndex);
            return new TextCharacters(slice, _properties);
        }
    }
}
