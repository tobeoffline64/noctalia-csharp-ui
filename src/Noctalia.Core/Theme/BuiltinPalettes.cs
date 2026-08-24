using System.Collections.Generic;

namespace Noctalia.Core.Theme
{
    public static class BuiltinPalettes
    {
        /// <summary>
        /// Native Noctalia Dark Brand Palette (Warm gold primary, midnight navy surface, mint hover).
        /// </summary>
        public static NoctaliaPalette NoctaliaDark => new NoctaliaPalette
        {
            Name = "Noctalia (Dark)",
            IsDark = true,
            Primary = NoctaliaColor.FromHex("#fff59b"),          // Noctalia Gold
            OnPrimary = NoctaliaColor.FromHex("#0e0e43"),        // Deep Navy
            Secondary = NoctaliaColor.FromHex("#a9aefe"),        // Soft Periwinkle
            OnSecondary = NoctaliaColor.FromHex("#0e0e43"),
            Tertiary = NoctaliaColor.FromHex("#9BFECE"),         // Mint Green
            OnTertiary = NoctaliaColor.FromHex("#0e0e43"),
            Error = NoctaliaColor.FromHex("#FD4663"),            // Coral Pink/Red
            OnError = NoctaliaColor.FromHex("#0e0e43"),
            Surface = NoctaliaColor.FromHex("#070722"),          // Midnight Background
            OnSurface = NoctaliaColor.FromHex("#f3edf7"),        // Warm White Text
            SurfaceVariant = NoctaliaColor.FromHex("#11112d"),   // Indigo Container
            OnSurfaceVariant = NoctaliaColor.FromHex("#7c80b4"), // Muted Text
            Outline = NoctaliaColor.FromHex("#21215F"),          // Soft Border
            Shadow = NoctaliaColor.FromHex("#070722"),
            Hover = NoctaliaColor.FromHex("#9BFECE"),
            OnHover = NoctaliaColor.FromHex("#0e0e43")
        };

        /// <summary>
        /// Native Noctalia Light Brand Palette.
        /// </summary>
        public static NoctaliaPalette NoctaliaLight => new NoctaliaPalette
        {
            Name = "Noctalia (Light)",
            IsDark = false,
            Primary = NoctaliaColor.FromHex("#5d65f5"),
            OnPrimary = NoctaliaColor.FromHex("#dadcff"),
            Secondary = NoctaliaColor.FromHex("#8E93D8"),
            OnSecondary = NoctaliaColor.FromHex("#dadcff"),
            Tertiary = NoctaliaColor.FromHex("#0e0e43"),
            OnTertiary = NoctaliaColor.FromHex("#fef29a"),
            Error = NoctaliaColor.FromHex("#FD4663"),
            OnError = NoctaliaColor.FromHex("#0e0e43"),
            Surface = NoctaliaColor.FromHex("#e6e8fa"),
            OnSurface = NoctaliaColor.FromHex("#0e0e43"),
            SurfaceVariant = NoctaliaColor.FromHex("#eff0ff"),
            OnSurfaceVariant = NoctaliaColor.FromHex("#4b55c8"),
            Outline = NoctaliaColor.FromHex("#8288fc"),
            Shadow = NoctaliaColor.FromHex("#cccccc"),
            Hover = NoctaliaColor.FromHex("#5d65f5"),
            OnHover = NoctaliaColor.FromHex("#ffffff")
        };

        public static NoctaliaPalette CatppuccinMocha => new NoctaliaPalette
        {
            Name = "Catppuccin Mocha",
            IsDark = true,
            Primary = NoctaliaColor.FromHex("#cba6f7"),          // Mauve
            OnPrimary = NoctaliaColor.FromHex("#1e1e2e"),
            Secondary = NoctaliaColor.FromHex("#89b4fa"),        // Blue
            OnSecondary = NoctaliaColor.FromHex("#1e1e2e"),
            Tertiary = NoctaliaColor.FromHex("#a6e3a1"),         // Green
            OnTertiary = NoctaliaColor.FromHex("#1e1e2e"),
            Error = NoctaliaColor.FromHex("#f38ba8"),            // Red
            OnError = NoctaliaColor.FromHex("#1e1e2e"),
            Surface = NoctaliaColor.FromHex("#1e1e2e"),          // Base
            OnSurface = NoctaliaColor.FromHex("#cdd6f4"),        // Text
            SurfaceVariant = NoctaliaColor.FromHex("#313244"),   // Surface0
            OnSurfaceVariant = NoctaliaColor.FromHex("#a6adc8"), // Subtext0
            Outline = NoctaliaColor.FromHex("#45475a"),          // Surface1
            Shadow = NoctaliaColor.FromHex("#11111b"),
            Hover = NoctaliaColor.FromHex("#f5e0dc"),
            OnHover = NoctaliaColor.FromHex("#1e1e2e")
        };

        public static NoctaliaPalette Nord => new NoctaliaPalette
        {
            Name = "Nord",
            IsDark = true,
            Primary = NoctaliaColor.FromHex("#88c0d0"),          // Frost cyan
            OnPrimary = NoctaliaColor.FromHex("#2e3440"),
            Secondary = NoctaliaColor.FromHex("#81a1c1"),        // Frost blue
            OnSecondary = NoctaliaColor.FromHex("#2e3440"),
            Tertiary = NoctaliaColor.FromHex("#a3be8c"),         // Aurora green
            OnTertiary = NoctaliaColor.FromHex("#2e3440"),
            Error = NoctaliaColor.FromHex("#bf616a"),            // Aurora red
            OnError = NoctaliaColor.FromHex("#2e3440"),
            Surface = NoctaliaColor.FromHex("#2e3440"),          // Nord0
            OnSurface = NoctaliaColor.FromHex("#eceff4"),        // Nord6
            SurfaceVariant = NoctaliaColor.FromHex("#3b4252"),   // Nord1
            OnSurfaceVariant = NoctaliaColor.FromHex("#d8dee9"), // Nord4
            Outline = NoctaliaColor.FromHex("#4c566a"),          // Nord3
            Shadow = NoctaliaColor.FromHex("#242933"),
            Hover = NoctaliaColor.FromHex("#8fbcbb"),
            OnHover = NoctaliaColor.FromHex("#2e3440")
        };

        public static NoctaliaPalette TokyoNight => new NoctaliaPalette
        {
            Name = "Tokyo Night",
            IsDark = true,
            Primary = NoctaliaColor.FromHex("#7aa2f7"),          // Blue
            OnPrimary = NoctaliaColor.FromHex("#1a1b26"),
            Secondary = NoctaliaColor.FromHex("#bb9af7"),        // Purple
            OnSecondary = NoctaliaColor.FromHex("#1a1b26"),
            Tertiary = NoctaliaColor.FromHex("#7dcfff"),         // Cyan
            OnTertiary = NoctaliaColor.FromHex("#1a1b26"),
            Error = NoctaliaColor.FromHex("#f7768e"),            // Red
            OnError = NoctaliaColor.FromHex("#1a1b26"),
            Surface = NoctaliaColor.FromHex("#1a1b26"),          // Background
            OnSurface = NoctaliaColor.FromHex("#c0caf5"),        // Text
            SurfaceVariant = NoctaliaColor.FromHex("#24283b"),   // Secondary BG
            OnSurfaceVariant = NoctaliaColor.FromHex("#a9b1d6"),
            Outline = NoctaliaColor.FromHex("#414868"),
            Shadow = NoctaliaColor.FromHex("#10101a"),
            Hover = NoctaliaColor.FromHex("#b4f9f8"),
            OnHover = NoctaliaColor.FromHex("#1a1b26")
        };

        public static NoctaliaPalette Dracula => new NoctaliaPalette
        {
            Name = "Dracula",
            IsDark = true,
            Primary = NoctaliaColor.FromHex("#bd93f9"),          // Purple
            OnPrimary = NoctaliaColor.FromHex("#282a36"),
            Secondary = NoctaliaColor.FromHex("#ff79c6"),        // Pink
            OnSecondary = NoctaliaColor.FromHex("#282a36"),
            Tertiary = NoctaliaColor.FromHex("#50fa7b"),         // Green
            OnTertiary = NoctaliaColor.FromHex("#282a36"),
            Error = NoctaliaColor.FromHex("#ff5555"),            // Red
            OnError = NoctaliaColor.FromHex("#282a36"),
            Surface = NoctaliaColor.FromHex("#282a36"),          // Background
            OnSurface = NoctaliaColor.FromHex("#f8f8f2"),        // Foreground
            SurfaceVariant = NoctaliaColor.FromHex("#44475a"),   // Current Line
            OnSurfaceVariant = NoctaliaColor.FromHex("#6272a4"), // Comment
            Outline = NoctaliaColor.FromHex("#6272a4"),
            Shadow = NoctaliaColor.FromHex("#191a21"),
            Hover = NoctaliaColor.FromHex("#8be9fd"),            // Cyan
            OnHover = NoctaliaColor.FromHex("#282a36")
        };

        public static NoctaliaPalette Gruvbox => new NoctaliaPalette
        {
            Name = "Gruvbox Dark",
            IsDark = true,
            Primary = NoctaliaColor.FromHex("#fabd2f"),          // Yellow
            OnPrimary = NoctaliaColor.FromHex("#282828"),
            Secondary = NoctaliaColor.FromHex("#fe8019"),        // Orange
            OnSecondary = NoctaliaColor.FromHex("#282828"),
            Tertiary = NoctaliaColor.FromHex("#b8bb26"),         // Green
            OnTertiary = NoctaliaColor.FromHex("#282828"),
            Error = NoctaliaColor.FromHex("#fb4934"),            // Red
            OnError = NoctaliaColor.FromHex("#282828"),
            Surface = NoctaliaColor.FromHex("#282828"),          // Dark0
            OnSurface = NoctaliaColor.FromHex("#ebdbb2"),        // Light1
            SurfaceVariant = NoctaliaColor.FromHex("#3c3836"),   // Dark1
            OnSurfaceVariant = NoctaliaColor.FromHex("#a89984"), // Gray
            Outline = NoctaliaColor.FromHex("#504945"),          // Dark2
            Shadow = NoctaliaColor.FromHex("#1d2021"),
            Hover = NoctaliaColor.FromHex("#83a598"),            // Blue
            OnHover = NoctaliaColor.FromHex("#282828")
        };

        public static IReadOnlyList<NoctaliaPalette> All => new List<NoctaliaPalette>
        {
            NoctaliaDark,
            NoctaliaLight,
            CatppuccinMocha,
            Nord,
            TokyoNight,
            Dracula,
            Gruvbox
        };
    }
}
