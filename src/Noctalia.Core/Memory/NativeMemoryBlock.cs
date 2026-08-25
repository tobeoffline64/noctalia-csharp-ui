namespace Noctalia.Core.Memory;

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

/// <summary>
/// Lightweight unmanaged memory struct providing low-level memory block operations,
/// SIMD-aligned allocations, zero-copy block copying, and slicing.
/// </summary>
public readonly unsafe struct NativeMemoryBlock : IDisposable, IEquatable<NativeMemoryBlock>
{
    public void* Pointer { get; }
    public nuint ByteSize { get; }
    public nuint Alignment { get; }

    public bool IsNull => Pointer == null;
    public bool IsAllocated => Pointer != null && ByteSize > 0;

    public NativeMemoryBlock(void* pointer, nuint byteSize, nuint alignment = 0)
    {
        Pointer = pointer;
        ByteSize = byteSize;
        Alignment = alignment;
    }

    /// <summary>
    /// Allocates an aligned native memory block.
    /// </summary>
    public static NativeMemoryBlock Allocate(nuint byteSize, nuint alignment = 64, bool zeroMemory = false)
    {
        if (byteSize == 0)
            return default;

        void* ptr = alignment > 0
            ? NativeMemory.AlignedAlloc(byteSize, alignment)
            : NativeMemory.Alloc(byteSize);

        if (zeroMemory)
        {
            NativeMemory.Clear(ptr, byteSize);
        }

        return new NativeMemoryBlock(ptr, byteSize, alignment);
    }

    /// <summary>
    /// Reallocates the native memory block to a new byte size.
    /// </summary>
    public NativeMemoryBlock Reallocate(nuint newByteSize)
    {
        if (Pointer == null)
            return Allocate(newByteSize, Alignment);

        if (newByteSize == 0)
        {
            Dispose();
            return default;
        }

        void* newPtr = Alignment > 0
            ? NativeMemory.AlignedRealloc(Pointer, newByteSize, Alignment)
            : NativeMemory.Realloc(Pointer, newByteSize);

        return new NativeMemoryBlock(newPtr, newByteSize, Alignment);
    }

    /// <summary>
    /// Returns a Span&lt;T&gt; view over the memory block.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Span<T> AsSpan<T>() where T : unmanaged
    {
        if (Pointer == null || ByteSize == 0)
            return Span<T>.Empty;

        int length = (int)(ByteSize / (nuint)sizeof(T));
        return new Span<T>(Pointer, length);
    }

    /// <summary>
    /// Returns a ReadOnlySpan&lt;T&gt; view over the memory block.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlySpan<T> AsReadOnlySpan<T>() where T : unmanaged => AsSpan<T>();

    /// <summary>
    /// Clears the memory block to zero.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Clear()
    {
        if (Pointer != null && ByteSize > 0)
        {
            NativeMemory.Clear(Pointer, ByteSize);
        }
    }

    /// <summary>
    /// Releases the allocated unmanaged memory block.
    /// </summary>
    public void Dispose()
    {
        if (Pointer != null)
        {
            if (Alignment > 0)
            {
                NativeMemory.AlignedFree(Pointer);
            }
            else
            {
                NativeMemory.Free(Pointer);
            }
        }
    }

    public bool Equals(NativeMemoryBlock other) => Pointer == other.Pointer && ByteSize == other.ByteSize;
    public override bool Equals(object? obj) => obj is NativeMemoryBlock other && Equals(other);
    public override int GetHashCode() => HashCode.Combine((nint)Pointer, ByteSize);
    public static bool operator ==(NativeMemoryBlock left, NativeMemoryBlock right) => left.Equals(right);
    public static bool operator !=(NativeMemoryBlock left, NativeMemoryBlock right) => !left.Equals(right);
}
