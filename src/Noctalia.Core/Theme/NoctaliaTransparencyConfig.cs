namespace Noctalia.Core.Theme
{
    public enum NoctaliaTransparencyMode
    {
        Opaque,
        Transparent,
        AcrylicBlur,
        Mica
    }

    public class NoctaliaTransparencyConfig
    {
        public NoctaliaTransparencyMode Mode { get; set; } = NoctaliaTransparencyMode.Transparent;
        public float BackgroundOpacity { get; set; } = 0.85f;
        public float SurfaceVariantOpacity { get; set; } = 0.90f;
        public float CardOpacity { get; set; } = 0.80f;

        public static NoctaliaTransparencyConfig Opaque => new NoctaliaTransparencyConfig
        {
            Mode = NoctaliaTransparencyMode.Opaque,
            BackgroundOpacity = 1.0f,
            SurfaceVariantOpacity = 1.0f,
            CardOpacity = 1.0f
        };

        public static NoctaliaTransparencyConfig TransparentDefault => new NoctaliaTransparencyConfig
        {
            Mode = NoctaliaTransparencyMode.Transparent,
            BackgroundOpacity = 0.85f,
            SurfaceVariantOpacity = 0.90f,
            CardOpacity = 0.80f
        };

        public static NoctaliaTransparencyConfig AcrylicBlurDefault => new NoctaliaTransparencyConfig
        {
            Mode = NoctaliaTransparencyMode.AcrylicBlur,
            BackgroundOpacity = 0.65f,
            SurfaceVariantOpacity = 0.75f,
            CardOpacity = 0.70f
        };
    }
}
