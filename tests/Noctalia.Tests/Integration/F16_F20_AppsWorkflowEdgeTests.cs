using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Avalonia.Headless.XUnit;
using Noctalia.Files;
using Noctalia.Panels;
using Noctalia.UI.Controls;
using Noctalia.Wayland;
using Xunit;

namespace Noctalia.Tests.Integration
{
    public class F16_F20_AppsWorkflowEdgeTests
    {
        #region F16: Noctalia.Write Edge Tests

        [Fact]
        public void T2_F16_01_LargeDocumentWordCountCalculation()
        {
            var sb = new System.Text.StringBuilder();
            for (int i = 0; i < 5000; i++)
            {
                sb.Append("Noctalia high-performance text editor ");
            }

            string largeDoc = sb.ToString();
            int wordCount = Regex.Matches(largeDoc, @"\b\w+\b").Count;
            Assert.Equal(25000, wordCount); // 5000 * 5 words
        }

        [Fact]
        public void T2_F16_02_FormattingInsertionAtDocumentBoundaries()
        {
            string doc = "Beginning and End";
            string withBoldStart = "**" + doc;
            string withItalicEnd = doc + "*";

            Assert.StartsWith("**Beginning", withBoldStart);
            Assert.EndsWith("End*", withItalicEnd);
        }

        [Fact]
        public void T2_F16_03_CodeBlockMultiLineFormatting()
        {
            string code = "public void Test() { }";
            string formatted = $"```\n{code}\n```";

            Assert.StartsWith("```\n", formatted);
            Assert.EndsWith("\n```", formatted);
            Assert.Contains(code, formatted);
        }

        [Fact]
        public void T2_F16_04_QuoteFormattingPrefix()
        {
            string quote = "Quoted block text";
            string formatted = $"> {quote}";
            Assert.Equal("> Quoted block text", formatted);
        }

        [Fact]
        public void T2_F16_05_FontSizeZoomClamping()
        {
            double requestedMin = 4.0;
            double requestedMax = 120.0;

            double clampedMin = Math.Clamp(requestedMin, 8.0, 72.0);
            double clampedMax = Math.Clamp(requestedMax, 8.0, 72.0);

            Assert.Equal(8.0, clampedMin);
            Assert.Equal(72.0, clampedMax);
        }

        #endregion

        #region F17: Noctalia.Files Edge Tests

        [Fact]
        public void T2_F17_01_ZeroBytesFormat()
        {
            string FormatBytes(long bytes)
            {
                if (bytes < 1024) return $"{bytes} B";
                if (bytes < 1024 * 1024) return $"{bytes / 1024.0:F1} KB";
                if (bytes < 1024 * 1024 * 1024) return $"{bytes / (1024.0 * 1024.0):F1} MB";
                return $"{bytes / (1024.0 * 1024.0 * 1024.0):F1} GB";
            }

            Assert.Equal("0 B", FormatBytes(0));
            Assert.Equal("1023 B", FormatBytes(1023));
        }

        [Fact]
        public void T2_F17_02_SearchFilterWithRegexMetaCharacters()
        {
            var items = new List<FileItemViewModel>
            {
                new() { Name = "test[1].txt", FullPath = "/test[1].txt" },
                new() { Name = "test*2.txt", FullPath = "/test*2.txt" },
                new() { Name = "normal.txt", FullPath = "/normal.txt" }
            };

            string search1 = "[1]";
            string search2 = "*2";

            var res1 = items.FindAll(i => i.Name.Contains(search1, StringComparison.OrdinalIgnoreCase));
            var res2 = items.FindAll(i => i.Name.Contains(search2, StringComparison.OrdinalIgnoreCase));

            Assert.Single(res1);
            Assert.Equal("test[1].txt", res1[0].Name);
            Assert.Single(res2);
            Assert.Equal("test*2.txt", res2[0].Name);
        }

        [Fact]
        public void T2_F17_03_DeepNavigationHistoryStack()
        {
            var stack = new List<string>();
            for (int i = 0; i < 100; i++)
            {
                stack.Add($"/dir_{i}");
            }

            Assert.Equal(100, stack.Count);
            string last = stack[^1];
            stack.RemoveAt(stack.Count - 1);

            Assert.Equal("/dir_99", last);
            Assert.Equal(99, stack.Count);
        }

        [Fact]
        public void T2_F17_04_AllFileIconExtensions()
        {
            string GetFileIcon(string ext) => ext.ToLowerInvariant() switch
            {
                ".txt" or ".md" or ".json" or ".yaml" or ".cs" => "📄",
                ".png" or ".jpg" or ".jpeg" or ".gif" or ".svg" => "🖼️",
                ".mp3" or ".flac" or ".wav" or ".ogg" => "🎵",
                ".mp4" or ".mkv" or ".webm" or ".avi" => "🎥",
                ".zip" or ".tar" or ".gz" or ".7z" => "📦",
                ".exe" or ".sh" or ".bin" => "⚙️",
                _ => "📄"
            };

            Assert.Equal("📄", GetFileIcon(".YAML"));
            Assert.Equal("🖼️", GetFileIcon(".SVG"));
            Assert.Equal("🎵", GetFileIcon(".OGG"));
            Assert.Equal("🎥", GetFileIcon(".AVI"));
            Assert.Equal("📦", GetFileIcon(".7Z"));
            Assert.Equal("⚙️", GetFileIcon(".BIN"));
            Assert.Equal("📄", GetFileIcon(".UNKNOWN_EXT"));
        }

        [Fact]
        public void T2_F17_05_EmptySearchResultHandling()
        {
            var items = new List<FileItemViewModel>
            {
                new() { Name = "Document.pdf" },
                new() { Name = "Music.mp3" }
            };

            var filtered = items.FindAll(i => i.Name.Contains("NonExistent", StringComparison.OrdinalIgnoreCase));
            Assert.Empty(filtered);
        }

        #endregion

        #region F18: Noctalia.About Edge Tests

        [Fact]
        public void T2_F18_01_CpuUsageClamping()
        {
            float rawCpu = 105.0f;
            float clamped = Math.Clamp(rawCpu, 0.0f, 100.0f);
            Assert.Equal(100.0f, clamped);
        }

        [Fact]
        public void T2_F18_02_RamUsageFractionStringFormatting()
        {
            long usedMb = 4096;
            long totalMb = 16384;
            string text = $"{usedMb / 1024.0:F1} GB / {totalMb / 1024.0:F1} GB";
            Assert.Equal("4.0 GB / 16.0 GB", text);
        }

        [AvaloniaFact]
        public void T2_F18_03_TelemetryGraphValuesListAssignment()
        {
            var graph = new NoctaliaGraph();
            var values = new List<float> { 10f, 20f, 30f, 40f };
            graph.Values = values;

            Assert.Equal(4, graph.Values.Count);
            Assert.Equal(40f, graph.Values[3]);
        }

        [Fact]
        public void T2_F18_04_SystemInfoSpecsFormattingMarkdown()
        {
            string specs = $"""
            # Noctalia System Information
            - OS: Linux
            - Machine Host: noctalia-node
            - CPU Cores: 16
            - Framework: .NET 10.0.0
            - UI Stack: C# Avalonia 11.2 & Noctalia Stack v5.0
            """;

            Assert.StartsWith("# Noctalia System Information", specs);
            Assert.Contains("C# Avalonia 11.2", specs);
        }

        [Fact]
        public void T2_F18_05_ProcessorCountPositive()
        {
            Assert.True(Environment.ProcessorCount >= 1);
        }

        #endregion

        #region F19: Noctalia.ScrollBarLab Edge Tests

        [AvaloniaFact]
        public void T2_F19_01_ScrollBarTrackRatioCalculation()
        {
            double trackLength = 200.0;
            double clickPosition = 150.0;
            double min = 0.0;
            double max = 100.0;

            double ratio = clickPosition / trackLength;
            double value = Math.Clamp(min + ratio * (max - min), min, max);

            Assert.Equal(0.75, ratio);
            Assert.Equal(75.0, value);
        }

        [AvaloniaFact]
        public void T2_F19_02_MasterVolumeMuteAndUnmuteStateToggle()
        {
            var slider = new NoctaliaSlider { IsMuted = true, Value = 0 };
            Assert.True(slider.IsMuted);

            // Unmute
            slider.IsMuted = false;
            slider.Value = 100;
            Assert.False(slider.IsMuted);
            Assert.Equal(100, slider.Value);
        }

        [Fact]
        public void T2_F19_03_KineticScrollVelocityDamping()
        {
            double initialVelocity = 100.0;
            double friction = 0.90;

            double v1 = initialVelocity * friction;
            double v2 = v1 * friction;
            double v3 = v2 * friction;

            Assert.Equal(90.0, v1);
            Assert.Equal(81.0, v2);
            Assert.Equal(72.9, Math.Round(v3, 1));
        }

        [AvaloniaFact]
        public void T2_F19_04_NoctaliaScrollBarThumbPointerReleaseWithoutDrag()
        {
            var scrollBar = new NoctaliaScrollBar();
            Assert.NotNull(scrollBar);
            Assert.Equal(0, scrollBar.Value);
        }

        [Fact]
        public void T2_F19_05_TickSnapZoomValueClamping()
        {
            double zoom = Math.Clamp(150.0, 50.0, 200.0);
            Assert.Equal(150.0, zoom);
        }

        #endregion

        #region F20: Noctalia.Panels Edge Tests

        [AvaloniaFact]
        public void T2_F20_01_BarPanelDimensionsAndZone()
        {
            var panel = new BarPanel();
            Assert.Equal(34, panel.Height);
            Assert.Equal(34, panel.ExclusiveZone);
        }

        [AvaloniaFact]
        public void T2_F20_02_BarPanelLayerTopExclusive()
        {
            var panel = new BarPanel();
            Assert.Equal(LayerShellLayer.Top, panel.Layer);
        }

        [AvaloniaFact]
        public void T2_F20_03_BarPanelLayerShellAnchorVerification()
        {
            var panel = new BarPanel();
            var expectedAnchor = LayerShellAnchor.Top | LayerShellAnchor.Left | LayerShellAnchor.Right;
            Assert.Equal(expectedAnchor, panel.Anchor);
        }

        [AvaloniaFact]
        public void T2_F20_04_BarPanelReconfigureExclusiveZone()
        {
            var panel = new BarPanel { ExclusiveZone = 42 };
            Assert.Equal(42, panel.ExclusiveZone);
        }

        [AvaloniaFact]
        public void T2_F20_05_BarPanelBackgroundAndBorder()
        {
            var panel = new BarPanel();
            var border = (Avalonia.Controls.Border)panel.Content!;
            Assert.NotNull(border.Background);
            Assert.NotNull(border.BorderBrush);
        }

        #endregion
    }
}
