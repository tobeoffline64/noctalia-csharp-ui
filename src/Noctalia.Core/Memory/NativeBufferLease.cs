namespace Noctalia.Core.Memory;

using System;
using System.Buffers;
using System.Runtime.CompilerServices;

/// <summary>
/// Convenient disposable value-type wrapper for scoped buffer leases.
/// Provides direct stack-friendly access to unmanaged buffers with auto-return on disposal.
/// </summary>
/// <typeparam name="T">Unmanaged element type.</typeparam>
public readonly unsafe struct NativeBufferLease<T> : IDisposable where T : unmanaged
{
    private readonly NativeMemoryOwner<T> _owner;

    internal NativeBufferLease(NativeMemoryOwner<T> owner)
    {
        _owner = owner ?? throw new ArgumentNullException(nameof(owner));
    }

    /// <summary>
    /// Gets the Span&lt;T&gt; view over the leased buffer.
    /// </summary>
    public Span<T> Span => _owner.Span;

    /// <summary>
    /// Gets the ReadOnlySpan&lt;T&gt; view over the leased buffer.
    /// </summary>
    public ReadOnlySpan<T> ReadOnlySpan => _owner.ReadOnlySpan;

    /// <summary>
    /// Gets the Memory&lt;T&gt; view over the leased buffer.
    /// </summary>
    public Memory<T> Memory => _owner.Memory;

    /// <summary>
    /// Gets the ReadOnlyMemory&lt;T&gt; view over the leased buffer.
    /// </summary>
    public ReadOnlyMemory<T> ReadOnlyMemory => _owner.ReadOnlyMemory;

    /// <summary>
    /// Gets the unmanaged pointer to the leased buffer.
    /// </summary>
    public T* Pointer => _owner.Pointer;

    /// <summary>
    /// Gets the length in elements.
    /// </summary>
    public int Length => _owner.Length;

    /// <summary>
    /// Gets the capacity in elements.
    /// </summary>
    public int Capacity => _owner.Capacity;

    /// <summary>
    /// Gets whether this lease has been disposed.
    /// </summary>
    public bool IsDisposed => _owner == null || _owner.IsDisposed;

    /// <summary>
    /// Returns the leased buffer back to its pool.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Dispose()
    {
        _owner?.Dispose();
    }
}
