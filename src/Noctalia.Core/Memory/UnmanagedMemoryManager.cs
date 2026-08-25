namespace Noctalia.Core.Memory;

using System;
using System.Buffers;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;

/// <summary>
/// High-performance unmanaged memory manager bridging native pointer allocations
/// with .NET <see cref="Memory{T}"/>, <see cref="ReadOnlyMemory{T}"/>, <see cref="Span{T}"/>, and <see cref="ReadOnlySpan{T}"/>.
/// Guarantees 64-byte alignment, zero-allocation slicing, atomic double-free protections,
/// and safe deterministic disposal.
/// </summary>
/// <typeparam name="T">Unmanaged element type.</typeparam>
public sealed unsafe class UnmanagedMemoryManager<T> : MemoryManager<T>, IDisposable where T : unmanaged
{
    private T* _pointer;
    private int _length;
    private readonly nuint _byteLength;
    private readonly nuint _alignment;
    private readonly bool _ownsMemory;
    private int _disposed; // 0 = active, 1 = disposed
    private int _pinCount;

    /// <summary>
    /// Allocates an aligned unmanaged memory block of the specified element length.
    /// </summary>
    /// <param name="length">Number of elements of type T.</param>
    /// <param name="zeroMemory">Whether to initialize allocated memory to zero.</param>
    /// <param name="alignment">Byte alignment (defaults to 64 for SIMD AVX-512 / AVX2 cache lines). 0 for unaligned.</param>
    public UnmanagedMemoryManager(int length, bool zeroMemory = false, nuint alignment = 64)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(length);

        _length = length;
        _alignment = alignment;
        _ownsMemory = true;
        _byteLength = (nuint)length * (nuint)sizeof(T);

        if (length > 0)
        {
            if (alignment > 0)
            {
                _pointer = (T*)NativeMemory.AlignedAlloc(_byteLength, alignment);
                if (zeroMemory)
                {
                    NativeMemory.Clear(_pointer, _byteLength);
                }
            }
            else
            {
                _pointer = zeroMemory
                    ? (T*)NativeMemory.AllocZeroed((nuint)length, (nuint)sizeof(T))
                    : (T*)NativeMemory.Alloc((nuint)length, (nuint)sizeof(T));
            }
        }
        else
        {
            _pointer = null;
        }
    }

    /// <summary>
    /// Convenience constructor taking only length (zero-initialized by default).
    /// </summary>
    /// <param name="length">Number of elements of type T.</param>
    public UnmanagedMemoryManager(int length) : this(length, zeroMemory: true, alignment: 64)
    {
    }

    /// <summary>
    /// Wraps an existing unmanaged pointer without taking ownership of its allocation by default.
    /// </summary>
    /// <param name="pointer">Unmanaged pointer to the memory block.</param>
    /// <param name="length">Number of elements of type T.</param>
    /// <param name="ownsMemory">Whether this manager is responsible for freeing the pointer on disposal.</param>
    /// <param name="alignment">Byte alignment (0 for unaligned / standard free).</param>
    public UnmanagedMemoryManager(T* pointer, int length, bool ownsMemory = false, nuint alignment = 0)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(length);
        if (length > 0 && pointer == null)
            throw new ArgumentNullException(nameof(pointer));

        _pointer = pointer;
        _length = length;
        _byteLength = (nuint)length * (nuint)sizeof(T);
        _alignment = alignment;
        _ownsMemory = ownsMemory;
    }

    /// <summary>
    /// Wraps an existing void pointer.
    /// </summary>
    public UnmanagedMemoryManager(void* pointer, int length, bool ownsMemory = false, nuint alignment = 0)
        : this((T*)pointer, length, ownsMemory, alignment)
    {
    }

    /// <summary>
    /// Gets the raw unmanaged typed pointer. Throws if disposed.
    /// </summary>
    public T* Pointer
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get
        {
            ThrowIfDisposed();
            return _pointer;
        }
    }

    /// <summary>
    /// Gets the native memory address as an IntPtr.
    /// </summary>
    public IntPtr Address
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get
        {
            ThrowIfDisposed();
            return (IntPtr)_pointer;
        }
    }

    /// <summary>
    /// Gets the element count.
    /// </summary>
    public int Length
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get
        {
            ThrowIfDisposed();
            return _length;
        }
    }

    /// <summary>
    /// Gets the total byte size of the allocated memory block.
    /// </summary>
    public nuint ByteLength
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get
        {
            ThrowIfDisposed();
            return (nuint)_length * (nuint)sizeof(T);
        }
    }

    /// <summary>
    /// Gets whether this memory manager has been disposed.
    /// </summary>
    public bool IsDisposed => Volatile.Read(ref _disposed) != 0;

    /// <summary>
    /// Gets the byte alignment used for allocation (or 0 if unaligned).
    /// </summary>
    public nuint Alignment => _alignment;

    /// <summary>
    /// Gets whether this manager owns and is responsible for freeing the underlying pointer.
    /// </summary>
    public bool OwnsMemory => _ownsMemory;

    /// <summary>
    /// Returns a direct Span&lt;T&gt; view over the unmanaged memory block without heap allocations.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override Span<T> GetSpan()
    {
        ThrowIfDisposed();
        return _pointer != null && _length > 0
            ? new Span<T>(_pointer, _length)
            : Span<T>.Empty;
    }

    /// <summary>
    /// Returns a direct ReadOnlySpan&lt;T&gt; view over the unmanaged memory block without heap allocations.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlySpan<T> GetReadOnlySpan() => GetSpan();

    /// <summary>
    /// Returns a direct ReadOnlySpan&lt;T&gt; view over the unmanaged memory block.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlySpan<T> AsReadOnlySpan() => GetSpan();

    /// <summary>
    /// Returns a sliced ReadOnlySpan&lt;T&gt; from start for the specified length.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlySpan<T> SliceSpan(int start, int length)
    {
        ThrowIfDisposed();
        return GetSpan().Slice(start, length);
    }

    /// <summary>
    /// Returns a ReadOnlyMemory&lt;T&gt; view over the unmanaged memory block.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlyMemory<T> AsReadOnlyMemory() => Memory;

    /// <summary>
    /// Returns a sliced ReadOnlyMemory&lt;T&gt;.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlyMemory<T> Slice(int start, int length)
    {
        ThrowIfDisposed();
        return CreateMemory(start, length);
    }

    /// <summary>
    /// Pins the unmanaged memory block. Unmanaged memory is fixed by definition.
    /// </summary>
    public override MemoryHandle Pin(int elementIndex = 0)
    {
        ThrowIfDisposed();
        if ((uint)elementIndex > (uint)_length)
            throw new ArgumentOutOfRangeException(nameof(elementIndex));

        Interlocked.Increment(ref _pinCount);
        void* ptr = _pointer != null ? _pointer + elementIndex : null;
        return new MemoryHandle(ptr, default, this);
    }

    /// <summary>
    /// Unpins the memory block.
    /// </summary>
    public override void Unpin()
    {
        Interlocked.Decrement(ref _pinCount);
    }

    /// <summary>
    /// Clears the memory block to zero.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Clear()
    {
        ThrowIfDisposed();
        if (_pointer != null && _length > 0)
        {
            NativeMemory.Clear(_pointer, ByteLength);
        }
    }

    /// <summary>
    /// Updates the length when wrapping dynamic external buffers.
    /// </summary>
    internal void UpdateLength(int newLength)
    {
        ThrowIfDisposed();
        ArgumentOutOfRangeException.ThrowIfNegative(newLength);
        _length = newLength;
    }

    /// <summary>
    /// Updates the pointer and length when an external buffer reallocates.
    /// </summary>
    internal void UpdatePointer(T* newPointer, int newLength)
    {
        ThrowIfDisposed();
        ArgumentOutOfRangeException.ThrowIfNegative(newLength);
        if (newLength > 0 && newPointer == null)
            throw new ArgumentNullException(nameof(newPointer));

        _pointer = newPointer;
        _length = newLength;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void ThrowIfDisposed()
    {
        if (Volatile.Read(ref _disposed) != 0)
            throw new ObjectDisposedException(nameof(UnmanagedMemoryManager<T>), "Unmanaged buffer is disposed.");
    }

    /// <summary>
    /// Public disposal method.
    /// </summary>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected override void Dispose(bool disposing)
    {
        if (Interlocked.Exchange(ref _disposed, 1) == 0)
        {
            if (_ownsMemory && _pointer != null)
            {
                if (_alignment > 0)
                {
                    NativeMemory.AlignedFree(_pointer);
                }
                else
                {
                    NativeMemory.Free(_pointer);
                }
            }
            _pointer = null;
            _length = 0;
        }
    }
}
