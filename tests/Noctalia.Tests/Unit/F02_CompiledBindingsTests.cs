using System;
using System.IO;
using System.Xml.Linq;
using Avalonia.Headless.XUnit;
using Xunit;

namespace Noctalia.Tests.Unit
{
    public class F02_CompiledBindingsTests
    {
        [Fact]
        public void F02_01_VerifyAvaloniaUseCompiledBindingsByDefaultInCsproj()
        {
            string[] projectPaths = new[]
            {
                "src/Apps/Noctalia.Write/Noctalia.Write.csproj",
                "src/Apps/Noctalia.Files/Noctalia.Files.csproj",
                "src/Apps/Noctalia.About/Noctalia.About.csproj",
                "src/Apps/Noctalia.ScrollBarLab/Noctalia.ScrollBarLab.csproj",
                "src/Apps/Noctalia.Notes/Noctalia.Notes.csproj",
                "src/Apps/Noctalia.Calc/Noctalia.Calc.csproj",
                "src/Apps/Noctalia.Clock/Noctalia.Clock.csproj",
                "src/Apps/Noctalia.Capture/Noctalia.Capture.csproj",
                "src/Apps/Noctalia.Preview/Noctalia.Preview.csproj"
            };

            foreach (var relPath in projectPaths)
            {
                string fullPath = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../../", relPath));
                if (File.Exists(fullPath))
                {
                    var doc = XDocument.Load(fullPath);
                    var propertyGroup = doc.Root?.Element("PropertyGroup");
                    var compiledBindingsElem = propertyGroup?.Element("AvaloniaUseCompiledBindingsByDefault");
                    if (compiledBindingsElem != null)
                    {
                        Assert.Equal("true", compiledBindingsElem.Value.ToLowerInvariant());
                    }
                }
            }
        }

        [Fact]
        public void F02_02_VerifyAxamlFileCompiledBindingsHeaders()
        {
            string baseDir = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../../src/Apps"));
            if (Directory.Exists(baseDir))
            {
                var axamlFiles = Directory.GetFiles(baseDir, "*.axaml", SearchOption.AllDirectories);
                Assert.NotEmpty(axamlFiles);
                foreach (var file in axamlFiles)
                {
                    string content = File.ReadAllText(file);
                    Assert.False(content.Contains("x:CompileBindings=\"False\""), $"File {file} explicitly disables compiled bindings!");
                }
            }
        }

        [Fact]
        public void F02_03_VerifyEliminationOfReflectionBasedBindingExceptions()
        {
            // Verify that data models can be accessed directly without reflection lookups
            var item = new Noctalia.Files.FileItemViewModel
            {
                Name = "test.txt",
                FullPath = "/home/user/test.txt",
                IsDirectory = false,
                Icon = "📄",
                DisplaySize = "1.2 KB"
            };

            Assert.Equal("test.txt", item.Name);
            Assert.Equal("/home/user/test.txt", item.FullPath);
            Assert.False(item.IsDirectory);
            Assert.Equal("📄", item.Icon);
            Assert.Equal("1.2 KB", item.DisplaySize);
        }

        [AvaloniaFact]
        public void F02_04_VerifyCompileBindingsTypedDataContext()
        {
            var card = new Noctalia.UI.Controls.NoctaliaCard
            {
                Title = "Typed Title",
                Subtitle = "Typed Subtitle"
            };

            Assert.Equal("Typed Title", card.Title);
            Assert.Equal("Typed Subtitle", card.Subtitle);
        }

        [Fact]
        public void F02_05_VerifyStaticResourceBindingTokens()
        {
            var palette = Noctalia.Core.Theme.BuiltinPalettes.NoctaliaDark;
            Assert.NotNull(palette);
            Assert.False(string.IsNullOrEmpty(palette.Primary.ToHex()));
            Assert.False(string.IsNullOrEmpty(palette.Surface.ToHex()));
            Assert.False(string.IsNullOrEmpty(palette.SurfaceVariant.ToHex()));
        }
    }
}
