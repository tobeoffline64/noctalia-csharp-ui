using System;
using System.Buffers;
using System.IO;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;
using Avalonia.Media.TextFormatting;
using Noctalia.Core.Theme;

namespace Noctalia.Tests.TestContracts
{
    /// <summary>
    /// Contract implementation of UnmanagedMemoryManager for zero-allocation Memory&lt;T&gt; spans over unmanaged memory.
    /// </summary>
    public sealed unsafe class UnmanagedMemoryManager<T> : MemoryManager<T> where T : unmanaged
    {
        private void* _pointer;
        private readonly int _length;
        private bool _disposed;

        public void* Pointer => _pointer;
        public int Length => _length;
        public bool IsDisposed => _disposed;

        public UnmanagedMemoryManager(int length)
        {
            if (length < 0) throw new ArgumentOutOfRangeException(nameof(length));
            _length = length;
            nuint byteCount = (nuint)(length * sizeof(T));
            _pointer = NativeMemory.AllocZeroed(byteCount);
        }

        public UnmanagedMemoryManager(void* pointer, int length)
        {
            if (length < 0) throw new ArgumentOutOfRangeException(nameof(length));
            _pointer = pointer;
            _length = length;
        }

        public override Span<T> GetSpan()
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            return new Span<T>(_pointer, _length);
        }

        public override MemoryHandle Pin(int elementIndex = 0)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            if ((uint)elementIndex > (uint)_length)
                throw new ArgumentOutOfRangeException(nameof(elementIndex));

            void* ptr = (byte*)_pointer + (elementIndex * sizeof(T));
            return new MemoryHandle(ptr, default, this);
        }

        public override void Unpin()
        {
            // Unmanaged memory does not move, unpin is a no-op
        }

        protected override void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                _disposed = true;
                if (_pointer != null)
                {
                    NativeMemory.Free(_pointer);
                    _pointer = null;
                }
            }
        }
    }

    /// <summary>
    /// Contract implementation of NoctaliaTextBuffer managing unmanaged character storage with streaming & slicing.
    /// </summary>
    public sealed unsafe class NoctaliaTextBuffer : IDisposable
    {
        private char* _buffer;
        private int _length;
        private int _capacity;
        private bool _disposed;

        public int Length => _length;
        public int Capacity => _capacity;
        public bool IsDisposed => _disposed;

        public NoctaliaTextBuffer(int initialCapacity = 4096)
        {
            _capacity = Math.Max(16, initialCapacity);
            _buffer = (char*)NativeMemory.AllocZeroed((nuint)(_capacity * sizeof(char)));
            _length = 0;
        }

        public ReadOnlySpan<char> AsSpan()
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            return new ReadOnlySpan<char>(_buffer, _length);
        }

        public ReadOnlySpan<char> Slice(int start, int length)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            if ((uint)start > (uint)_length || (uint)(start + length) > (uint)_length)
                throw new ArgumentOutOfRangeException();
            return new ReadOnlySpan<char>(_buffer + start, length);
        }

        public void Append(ReadOnlySpan<char> text)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            EnsureCapacity(_length + text.Length);
            text.CopyTo(new Span<char>(_buffer + _length, text.Length));
            _length += text.Length;
        }

        public void EnsureCapacity(int requiredCapacity)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            if (requiredCapacity <= _capacity) return;

            int newCapacity = Math.Max(_capacity * 2, requiredCapacity);
            char* newBuffer = (char*)NativeMemory.AllocZeroed((nuint)(newCapacity * sizeof(char)));
            if (_length > 0)
            {
                Buffer.MemoryCopy(_buffer, newBuffer, (nuint)(newCapacity * sizeof(char)), (nuint)(_length * sizeof(char)));
            }
            NativeMemory.Free(_buffer);
            _buffer = newBuffer;
            _capacity = newCapacity;
        }

        public void Clear()
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            _length = 0;
        }

        public void Dispose()
        {
            if (!_disposed)
            {
                _disposed = true;
                if (_buffer != null)
                {
                    NativeMemory.Free(_buffer);
                    _buffer = null;
                }
            }
        }
    }

    /// <summary>
    /// Contract implementation of Avalonia ITextSource reading directly from an unmanaged memory manager.
    /// </summary>
    public sealed class UnmanagedTextSource : ITextSource
    {
        private static readonly TextRunProperties s_defaultProps = new();
        private readonly ReadOnlyMemory<char> _memory;

        public UnmanagedTextSource(ReadOnlyMemory<char> memory)
        {
            _memory = memory;
        }

        public TextRun? GetTextRun(int textSourceIndex)
        {
            if (textSourceIndex < 0 || textSourceIndex >= _memory.Length)
                return new TextEndOfParagraph();

            var slice = _memory.Slice(textSourceIndex);
            return new TextCharacters(slice, s_defaultProps);
        }
    }

    public sealed class TextRunProperties : GenericTextRunProperties
    {
        public TextRunProperties() : base(Avalonia.Media.Typeface.Default, 14)
        {
        }
    }

    /// <summary>
    /// Contract implementation of MatugenTokenParser using zero-allocation Utf8JsonReader.


    /// <summary>
    /// Pure Wayland platform options contract.
    /// </summary>
    public sealed class NoctaliaWaylandOptions
    {
        public bool UseDmabufSwapchain { get; set; } = true;
        public bool BypassX11 { get; set; } = true;
        public string AppId { get; set; } = "org.noctalia.app";
        public bool EnableLayerShell { get; set; } = true;
    }
}
