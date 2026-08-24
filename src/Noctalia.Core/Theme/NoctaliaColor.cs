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
        public static NoctaliaColor FromHex(string hex)
        {
            if (string.IsNullOrWhiteSpace(hex))
                return new NoctaliaColor(0, 0, 0, 255);

            hex = hex.TrimStart('#');

            if (hex.Length == 6)
            {
                byte r = byte.Parse(hex.Substring(0, 2), NumberStyles.HexNumber);
                byte g = byte.Parse(hex.Substring(2, 2), NumberStyles.HexNumber);
                byte b = byte.Parse(hex.Substring(4, 2), NumberStyles.HexNumber);
                return new NoctaliaColor(r, g, b, 255);
            }
            if (hex.Length == 8)
            {
                // Format: AARRGGBB or RRGGBBAA. Noctalia uses RRGGBBAA or AARRGGBB.
                // Standard hex: #AARRGGBB
                byte a = byte.Parse(hex.Substring(0, 2), NumberStyles.HexNumber);
                byte r = byte.Parse(hex.Substring(2, 2), NumberStyles.HexNumber);
                byte g = byte.Parse(hex.Substring(4, 2), NumberStyles.HexNumber);
                byte b = byte.Parse(hex.Substring(6, 2), NumberStyles.HexNumber);
                return new NoctaliaColor(r, g, b, a);
            }
            if (hex.Length == 3)
            {
                byte r = byte.Parse(new string(hex[0], 2), NumberStyles.HexNumber);
                byte g = byte.Parse(new string(hex[1], 2), NumberStyles.HexNumber);
                byte b = byte.Parse(new string(hex[2], 2), NumberStyles.HexNumber);
                return new NoctaliaColor(r, g, b, 255);
            }

            return new NoctaliaColor(0, 0, 0, 255);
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
