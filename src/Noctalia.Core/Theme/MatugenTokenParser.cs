namespace Noctalia.Core.Theme;

using System;
using System.Text.Json;

/// <summary>
/// Zero-allocation JSON parser for Matugen token schema and Noctalia color palettes.
/// </summary>
public sealed class MatugenTokenParser : IMatugenTokenParser
{
    private static readonly Lazy<MatugenTokenParser> _instance = new(() => new MatugenTokenParser());
    public static MatugenTokenParser Instance => _instance.Value;

    private static readonly NoctaliaColor DefaultPrimary = new(0xFF, 0xF5, 0x9B);
    private static readonly NoctaliaColor DefaultOnPrimary = new(0x07, 0x07, 0x22);
    private static readonly NoctaliaColor DefaultSecondary = new(0xA9, 0xAE, 0xFE);
    private static readonly NoctaliaColor DefaultOnSecondary = new(0x07, 0x07, 0x22);
    private static readonly NoctaliaColor DefaultTertiary = new(0x9B, 0xFE, 0xCE);
    private static readonly NoctaliaColor DefaultOnTertiary = new(0x07, 0x07, 0x22);
    private static readonly NoctaliaColor DefaultError = new(0xFD, 0x46, 0x63);
    private static readonly NoctaliaColor DefaultOnError = new(0xFF, 0xFF, 0xFF);
    private static readonly NoctaliaColor DefaultSurface = new(0x07, 0x07, 0x22);
    private static readonly NoctaliaColor DefaultOnSurface = new(0xFF, 0xFF, 0xFF);
    private static readonly NoctaliaColor DefaultSurfaceVariant = new(0x11, 0x11, 0x2D);
    private static readonly NoctaliaColor DefaultOnSurfaceVariant = new(0xA5, 0xA5, 0xC0);
    private static readonly NoctaliaColor DefaultOutline = new(0x21, 0x21, 0x5F);
    private static readonly NoctaliaColor DefaultShadow = new(0x00, 0x00, 0x00);
    private static readonly NoctaliaColor DefaultHover = new(0x9B, 0xFE, 0xCE);
    private static readonly NoctaliaColor DefaultOnHover = new(0x07, 0x07, 0x22);

    private enum PropertyTarget : byte
    {
        None = 0,
        Primary,
        OnPrimary,
        Secondary,
        OnSecondary,
        Tertiary,
        OnTertiary,
        Error,
        OnError,
        Surface,
        OnSurface,
        SurfaceVariant,
        OnSurfaceVariant,
        Outline,
        Shadow,
        Hover,
        OnHover,
        IsDark
    }

    public (NoctaliaPalette Palette, NoctaliaThemeMode Mode) Parse(ReadOnlySpan<byte> utf8JsonBytes)
    {
        var reader = new Utf8JsonReader(utf8JsonBytes);

        NoctaliaColor primary = DefaultPrimary;
        NoctaliaColor onPrimary = DefaultOnPrimary;
        NoctaliaColor secondary = DefaultSecondary;
        NoctaliaColor onSecondary = DefaultOnSecondary;
        NoctaliaColor tertiary = DefaultTertiary;
        NoctaliaColor onTertiary = DefaultOnTertiary;
        NoctaliaColor error = DefaultError;
        NoctaliaColor onError = DefaultOnError;
        NoctaliaColor surface = DefaultSurface;
        NoctaliaColor onSurface = DefaultOnSurface;
        NoctaliaColor surfaceVariant = DefaultSurfaceVariant;
        NoctaliaColor onSurfaceVariant = DefaultOnSurfaceVariant;
        NoctaliaColor outline = DefaultOutline;
        NoctaliaColor shadow = DefaultShadow;
        NoctaliaColor hover = DefaultHover;
        NoctaliaColor onHover = DefaultOnHover;

        bool isDark = true;
        PropertyTarget currentTarget = PropertyTarget.None;

        while (reader.Read())
        {
            if (reader.TokenType == JsonTokenType.PropertyName)
            {
                currentTarget = IdentifyProperty(reader.ValueSpan);
            }
            else if (reader.TokenType == JsonTokenType.String && currentTarget != PropertyTarget.None)
            {
                if (currentTarget == PropertyTarget.IsDark)
                {
                    var val = reader.ValueSpan;
                    if (val.SequenceEqual("light"u8) || val.SequenceEqual("Light"u8))
                    {
                        isDark = false;
                    }
                    else if (val.SequenceEqual("dark"u8) || val.SequenceEqual("Dark"u8))
                    {
                        isDark = true;
                    }
                }
                else if (TryParseHexUtf8(reader.ValueSpan, out NoctaliaColor color))
                {
                    switch (currentTarget)
                    {
                        case PropertyTarget.Primary: primary = color; break;
                        case PropertyTarget.OnPrimary: onPrimary = color; break;
                        case PropertyTarget.Secondary: secondary = color; break;
                        case PropertyTarget.OnSecondary: onSecondary = color; break;
                        case PropertyTarget.Tertiary: tertiary = color; break;
                        case PropertyTarget.OnTertiary: onTertiary = color; break;
                        case PropertyTarget.Error: error = color; break;
                        case PropertyTarget.OnError: onError = color; break;
                        case PropertyTarget.Surface: surface = color; break;
                        case PropertyTarget.OnSurface: onSurface = color; break;
                        case PropertyTarget.SurfaceVariant: surfaceVariant = color; break;
                        case PropertyTarget.OnSurfaceVariant: onSurfaceVariant = color; break;
                        case PropertyTarget.Outline: outline = color; break;
                        case PropertyTarget.Shadow: shadow = color; break;
                        case PropertyTarget.Hover: hover = color; break;
                        case PropertyTarget.OnHover: onHover = color; break;
                    }
                }
                currentTarget = PropertyTarget.None;
            }
            else if (reader.TokenType == JsonTokenType.True || reader.TokenType == JsonTokenType.False)
            {
                if (currentTarget == PropertyTarget.IsDark)
                {
                    isDark = reader.GetBoolean();
                }
                currentTarget = PropertyTarget.None;
            }
        }

        var palette = new NoctaliaPalette
        {
            Name = "MatugenDynamic",
            Primary = primary,
            OnPrimary = onPrimary,
            Secondary = secondary,
            OnSecondary = onSecondary,
            Tertiary = tertiary,
            OnTertiary = onTertiary,
            Error = error,
            OnError = onError,
            Surface = surface,
            OnSurface = onSurface,
            SurfaceVariant = surfaceVariant,
            OnSurfaceVariant = onSurfaceVariant,
            Outline = outline,
            Shadow = shadow,
            Hover = hover,
            OnHover = onHover,
            IsDark = isDark
        };

        var mode = isDark ? NoctaliaThemeMode.Dark : NoctaliaThemeMode.Light;
        return (palette, mode);
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static PropertyTarget IdentifyProperty(ReadOnlySpan<byte> propSpan)
    {
        if (propSpan.Length > 64) return PropertyTarget.None;

        Span<byte> norm = stackalloc byte[64];
        int normLen = 0;
        for (int i = 0; i < propSpan.Length; i++)
        {
            byte b = propSpan[i];
            if (b == (byte)'_' || b == (byte)'-') continue;
            if (b >= (byte)'A' && b <= (byte)'Z') b = (byte)(b + 32);
            norm[normLen++] = b;
        }
        ReadOnlySpan<byte> prop = norm.Slice(0, normLen);

        if (prop.SequenceEqual("primary"u8)) return PropertyTarget.Primary;
        if (prop.SequenceEqual("onprimary"u8)) return PropertyTarget.OnPrimary;
        if (prop.SequenceEqual("secondary"u8)) return PropertyTarget.Secondary;
        if (prop.SequenceEqual("onsecondary"u8)) return PropertyTarget.OnSecondary;
        if (prop.SequenceEqual("tertiary"u8)) return PropertyTarget.Tertiary;
        if (prop.SequenceEqual("ontertiary"u8)) return PropertyTarget.OnTertiary;
        if (prop.SequenceEqual("error"u8)) return PropertyTarget.Error;
        if (prop.SequenceEqual("onerror"u8)) return PropertyTarget.OnError;
        if (prop.SequenceEqual("surface"u8) || prop.SequenceEqual("background"u8)) return PropertyTarget.Surface;
        if (prop.SequenceEqual("onsurface"u8) || prop.SequenceEqual("onbackground"u8)) return PropertyTarget.OnSurface;
        if (prop.SequenceEqual("surfacevariant"u8) || prop.SequenceEqual("surfacecontainer"u8) ||
            prop.SequenceEqual("surfacecontainerhigh"u8) || prop.SequenceEqual("surfacecontainerhighest"u8)) return PropertyTarget.SurfaceVariant;
        if (prop.SequenceEqual("onsurfacevariant"u8)) return PropertyTarget.OnSurfaceVariant;
        if (prop.SequenceEqual("outline"u8)) return PropertyTarget.Outline;
        if (prop.SequenceEqual("shadow"u8)) return PropertyTarget.Shadow;
        if (prop.SequenceEqual("hover"u8)) return PropertyTarget.Hover;
        if (prop.SequenceEqual("onhover"u8)) return PropertyTarget.OnHover;
        if (prop.SequenceEqual("isdark"u8) || prop.SequenceEqual("dark"u8) || prop.SequenceEqual("thememode"u8) || prop.SequenceEqual("mode"u8)) return PropertyTarget.IsDark;

        return PropertyTarget.None;
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static bool TryParseHexUtf8(ReadOnlySpan<byte> hexSpan, out NoctaliaColor color)
    {
        if (hexSpan.Length > 0 && hexSpan[0] == (byte)'#')
        {
            hexSpan = hexSpan.Slice(1);
        }

        if (hexSpan.Length == 6)
        {
            if (TryHexByte(hexSpan[0], hexSpan[1], out byte r) &&
                TryHexByte(hexSpan[2], hexSpan[3], out byte g) &&
                TryHexByte(hexSpan[4], hexSpan[5], out byte b))
            {
                color = new NoctaliaColor(r, g, b, 255);
                return true;
            }
        }
        else if (hexSpan.Length == 8)
        {
            if (TryHexByte(hexSpan[0], hexSpan[1], out byte a) &&
                TryHexByte(hexSpan[2], hexSpan[3], out byte r) &&
                TryHexByte(hexSpan[4], hexSpan[5], out byte g) &&
                TryHexByte(hexSpan[6], hexSpan[7], out byte b))
            {
                color = new NoctaliaColor(r, g, b, a);
                return true;
            }
        }
        else if (hexSpan.Length == 3)
        {
            if (TryHexNibble(hexSpan[0], out int rN) &&
                TryHexNibble(hexSpan[1], out int gN) &&
                TryHexNibble(hexSpan[2], out int bN))
            {
                color = new NoctaliaColor((byte)((rN << 4) | rN), (byte)((gN << 4) | gN), (byte)((bN << 4) | bN), 255);
                return true;
            }
        }

        color = new NoctaliaColor(0, 0, 0, 255);
        return false;
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static bool TryHexNibble(byte c, out int val)
    {
        if (c >= (byte)'0' && c <= (byte)'9') { val = c - (byte)'0'; return true; }
        if (c >= (byte)'a' && c <= (byte)'f') { val = c - (byte)'a' + 10; return true; }
        if (c >= (byte)'A' && c <= (byte)'F') { val = c - (byte)'A' + 10; return true; }
        val = 0;
        return false;
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static bool TryHexByte(byte hi, byte lo, out byte result)
    {
        if (TryHexNibble(hi, out int h) && TryHexNibble(lo, out int l))
        {
            result = (byte)((h << 4) | l);
            return true;
        }
        result = 0;
        return false;
    }
}
