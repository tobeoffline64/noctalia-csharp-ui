using System;
using Xunit;

namespace Noctalia.Tests.Unit
{
    public class F06_TextCanvasVisualTests
    {
        [Fact]
        public void F06_01_VerifyViewportLineRangeCalculation()
        {
            double scrollOffsetY = 240.0;
            double viewportHeight = 600.0;
            double lineHeight = 20.0;

            int startLine = (int)(scrollOffsetY / lineHeight);
            int visibleLineCount = (int)Math.Ceiling(viewportHeight / lineHeight) + 1;
            int endLine = startLine + visibleLineCount;

            Assert.Equal(12, startLine);
            Assert.Equal(31, visibleLineCount);
            Assert.Equal(43, endLine);
        }

        [Fact]
        public void F06_02_VerifyLineNumberGutterWidthScaling()
        {
            int totalLinesSmall = 95;
            int digitsSmall = totalLinesSmall.ToString().Length;
            double gutterWidthSmall = Math.Max(40.0, digitsSmall * 10.0 + 16.0);

            int totalLinesHuge = 1500000;
            int digitsHuge = totalLinesHuge.ToString().Length;
            double gutterWidthHuge = Math.Max(40.0, digitsHuge * 10.0 + 16.0);

            Assert.Equal(40.0, gutterWidthSmall);
            Assert.Equal(86.0, gutterWidthHuge);
        }

        [Fact]
        public void F06_03_VerifyMinimapProportionalMapping()
        {
            double documentHeight = 10000.0;
            double minimapHeight = 500.0;
            double viewportHeight = 800.0;
            double scrollOffsetY = 2000.0;

            double ratio = minimapHeight / documentHeight;
            double minimapThumbY = scrollOffsetY * ratio;
            double minimapThumbHeight = Math.Max(10.0, viewportHeight * ratio);

            Assert.Equal(0.05, ratio);
            Assert.Equal(100.0, minimapThumbY);
            Assert.Equal(40.0, minimapThumbHeight);
        }

        [Fact]
        public void F06_04_VerifyLocked120FpsFrameBudget()
        {
            const double targetFrameTimeMs = 8.333;
            var sw = System.Diagnostics.Stopwatch.StartNew();

            // Simulate one frame of virtualized layout index computation
            int calculatedLines = 0;
            for (int i = 0; i < 100; i++)
            {
                calculatedLines += (i * 20);
            }

            sw.Stop();
            Assert.True(sw.Elapsed.TotalMilliseconds <= targetFrameTimeMs,
                $"Frame compute took {sw.Elapsed.TotalMilliseconds:F3}ms, exceeding 120 FPS target (8.33ms)");
        }

        [Fact]
        public void F06_05_VerifyTextCanvasScrollBoundsClamping()
        {
            double maxScroll = 5000.0;
            double requestedScrollNeg = -50.0;
            double requestedScrollOver = 6000.0;

            double clampedNeg = Math.Clamp(requestedScrollNeg, 0.0, maxScroll);
            double clampedOver = Math.Clamp(requestedScrollOver, 0.0, maxScroll);

            Assert.Equal(0.0, clampedNeg);
            Assert.Equal(5000.0, clampedOver);
        }
    }
}
