using System;
using System.Globalization;

namespace Noctalia.Core.Theme
{
    /// <summary>
    /// Represents a color in sRGB space with 8-bit RGBA channels, matching Noctalia native rendering colors.
    /// </summary>
    public readonly struct NoctaliaColor : IEquatable<NoctaliaColor>
    {
        public byte R { get; }
        public byte G { get; }
        public byte B { get; }
        public byte A { get; }

        public NoctaliaColor(byte r, byte g, byte b, byte a = 255)
        {
            R = r;
            G = g;
            B = b;
            A = a;
        }

        public float RFloat => R / 255.0f;
        public float GFloat => G / 255.0f;
        public float BFloat => B / 255.0f;
        public float AFloat => A / 255.0f;

        /// <summary>
        /// Creates a NoctaliaColor from a hex string e.g. "#fff59b" or "#070722" or "#80fff59b".
        /// </summary>
        public static NoctaliaColor FromHex(string? hex)
        {
            if (string.IsNullOrWhiteSpace(hex))
                return new NoctaliaColor(0, 0, 0, 255);

            return FromHex(hex.AsSpan());
        }

        /// <summary>
        /// Creates a NoctaliaColor from a hex character span with zero allocations.
        /// </summary>
        public static NoctaliaColor FromHex(ReadOnlySpan<char> hex)
        {
            hex = hex.Trim();
            if (hex.StartsWith('#'))
            {
                hex = hex.Slice(1);
            }

            if (hex.Length == 6)
            {
                if (byte.TryParse(hex.Slice(0, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out byte r) &&
                    byte.TryParse(hex.Slice(2, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out byte g) &&
                    byte.TryParse(hex.Slice(4, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out byte b))
                {
                    return new NoctaliaColor(r, g, b, 255);
                }
            }
            else if (hex.Length == 8)
            {
                if (byte.TryParse(hex.Slice(0, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out byte a) &&
                    byte.TryParse(hex.Slice(2, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out byte r) &&
                    byte.TryParse(hex.Slice(4, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out byte g) &&
                    byte.TryParse(hex.Slice(6, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out byte b))
                {
                    return new NoctaliaColor(r, g, b, a);
                }
            }
            else if (hex.Length == 3)
            {
                if (TryHexNibble(hex[0], out int rN) &&
                    TryHexNibble(hex[1], out int gN) &&
                    TryHexNibble(hex[2], out int bN))
                {
                    return new NoctaliaColor((byte)((rN << 4) | rN), (byte)((gN << 4) | gN), (byte)((bN << 4) | bN), 255);
                }
            }

            return new NoctaliaColor(0, 0, 0, 255);
        }

        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        private static bool TryHexNibble(char c, out int val)
        {
            if (c >= '0' && c <= '9') { val = c - '0'; return true; }
            if (c >= 'a' && c <= 'f') { val = c - 'a' + 10; return true; }
            if (c >= 'A' && c <= 'F') { val = c - 'A' + 10; return true; }
            val = 0;
            return false;
        }

        public string ToHex(bool includeAlpha = false)
        {
            return includeAlpha
                ? $"#{A:X2}{R:X2}{G:X2}{B:X2}"
                : $"#{R:X2}{G:X2}{B:X2}";
        }

        /// <summary>
        /// Linearly interpolates between two colors in sRGB space.
        /// </summary>
        public static NoctaliaColor Lerp(NoctaliaColor a, NoctaliaColor b, float t)
        {
            t = Math.Clamp(t, 0.0f, 1.0f);
            byte r = (byte)(a.R + (b.R - a.R) * t);
            byte g = (byte)(a.G + (b.G - a.G) * t);
            byte bChannel = (byte)(a.B + (b.B - a.B) * t);
            byte alpha = (byte)(a.A + (b.A - a.A) * t);
            return new NoctaliaColor(r, g, bChannel, alpha);
        }

        public NoctaliaColor WithAlpha(byte alpha) => new NoctaliaColor(R, G, B, alpha);
        public NoctaliaColor WithAlpha(float alpha) => new NoctaliaColor(R, G, B, (byte)(Math.Clamp(alpha, 0f, 1f) * 255));

        public bool Equals(NoctaliaColor other)
        {
            return R == other.R && G == other.G && B == other.B && A == other.A;
        }

        public override bool Equals(object? obj) => obj is NoctaliaColor other && Equals(other);
        public override int GetHashCode() => HashCode.Combine(R, G, B, A);

        public static bool operator ==(NoctaliaColor left, NoctaliaColor right) => left.Equals(right);
        public static bool operator !=(NoctaliaColor left, NoctaliaColor right) => !left.Equals(right);

        public override string ToString() => ToHex(A < 255);
    }
}
