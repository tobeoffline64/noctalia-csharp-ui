namespace Noctalia.Core.Theme;

using System;

/// <summary>
/// Zero-allocation Utf8JsonReader parser for Matugen theme JSON payloads.
/// </summary>
public interface IMatugenTokenParser
{
    (NoctaliaPalette Palette, NoctaliaThemeMode Mode) Parse(ReadOnlySpan<byte> utf8JsonBytes);
}
