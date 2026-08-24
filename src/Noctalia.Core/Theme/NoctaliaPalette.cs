using System;

namespace Noctalia.Core.Theme
{
    /// <summary>
    /// Represents the canonical 16-role color palette matching Noctalia's native desktop theme model.
    /// </summary>
    public class NoctaliaPalette
    {
        public string Name { get; set; } = "Custom";
        public bool IsDark { get; set; } = true;

        public NoctaliaColor Primary { get; set; }
        public NoctaliaColor OnPrimary { get; set; }
        public NoctaliaColor Secondary { get; set; }
        public NoctaliaColor OnSecondary { get; set; }
        public NoctaliaColor Tertiary { get; set; }
        public NoctaliaColor OnTertiary { get; set; }
        public NoctaliaColor Error { get; set; }
        public NoctaliaColor OnError { get; set; }
        public NoctaliaColor Surface { get; set; }
        public NoctaliaColor OnSurface { get; set; }
        public NoctaliaColor SurfaceVariant { get; set; }
        public NoctaliaColor OnSurfaceVariant { get; set; }
        public NoctaliaColor Outline { get; set; }
        public NoctaliaColor Shadow { get; set; }
        public NoctaliaColor Hover { get; set; }
        public NoctaliaColor OnHover { get; set; }

        public NoctaliaPalette Clone()
        {
            return new NoctaliaPalette
            {
                Name = Name,
                IsDark = IsDark,
                Primary = Primary,
                OnPrimary = OnPrimary,
                Secondary = Secondary,
                OnSecondary = OnSecondary,
                Tertiary = Tertiary,
                OnTertiary = OnTertiary,
                Error = Error,
                OnError = OnError,
                Surface = Surface,
                OnSurface = OnSurface,
                SurfaceVariant = SurfaceVariant,
                OnSurfaceVariant = OnSurfaceVariant,
                Outline = Outline,
                Shadow = Shadow,
                Hover = Hover,
                OnHover = OnHover
            };
        }

        /// <summary>
        /// Linearly interpolates each color role between two palettes in sRGB space.
        /// </summary>
        public static NoctaliaPalette Lerp(NoctaliaPalette a, NoctaliaPalette b, float t)
        {
            return new NoctaliaPalette
            {
                Name = t > 0.5f ? b.Name : a.Name,
                IsDark = t > 0.5f ? b.IsDark : a.IsDark,
                Primary = NoctaliaColor.Lerp(a.Primary, b.Primary, t),
                OnPrimary = NoctaliaColor.Lerp(a.OnPrimary, b.OnPrimary, t),
                Secondary = NoctaliaColor.Lerp(a.Secondary, b.Secondary, t),
                OnSecondary = NoctaliaColor.Lerp(a.OnSecondary, b.OnSecondary, t),
                Tertiary = NoctaliaColor.Lerp(a.Tertiary, b.Tertiary, t),
                OnTertiary = NoctaliaColor.Lerp(a.OnTertiary, b.OnTertiary, t),
                Error = NoctaliaColor.Lerp(a.Error, b.Error, t),
                OnError = NoctaliaColor.Lerp(a.OnError, b.OnError, t),
                Surface = NoctaliaColor.Lerp(a.Surface, b.Surface, t),
                OnSurface = NoctaliaColor.Lerp(a.OnSurface, b.OnSurface, t),
                SurfaceVariant = NoctaliaColor.Lerp(a.SurfaceVariant, b.SurfaceVariant, t),
                OnSurfaceVariant = NoctaliaColor.Lerp(a.OnSurfaceVariant, b.OnSurfaceVariant, t),
                Outline = NoctaliaColor.Lerp(a.Outline, b.Outline, t),
                Shadow = NoctaliaColor.Lerp(a.Shadow, b.Shadow, t),
                Hover = NoctaliaColor.Lerp(a.Hover, b.Hover, t),
                OnHover = NoctaliaColor.Lerp(a.OnHover, b.OnHover, t)
            };
        }
    }
}
