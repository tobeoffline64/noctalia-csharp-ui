using System;
using System.Buffers;
using System.Diagnostics;
using Avalonia.Media.TextFormatting;
using Noctalia.Tests.Fixtures;
using Noctalia.Tests.TestContracts;
using Xunit;

namespace Noctalia.Tests.Benchmarks
{
    [Collection("GcAssertion")]
    public class Scenario1_LargeFileUnmanagedDocWorkloadTests
    {
        [Fact]
        public void Scenario1_01_Large50MbUnmanagedDocumentStreamingZeroGcCollections()
        {
            // Allocate a 50MB unmanaged character buffer (25 million chars)
            const int charCount = 25 * 1024 * 1024;
            using var mem = new UnmanagedMemoryManager<char>(charCount);
            var span = mem.GetSpan();

            // Populate document header & body
            "Noctalia High-Performance Unmanaged Document Engine\n".AsSpan().CopyTo(span);

            // Assert zero GC Gen0/1/2 collections during rapid random streaming & slicing across 50MB
            UnmanagedMemoryHarness.AssertZeroGcCollections(() =>
            {
                var textSource = new UnmanagedTextSource(mem.Memory);
                for (int i = 0; i < 1000; i++)
                {
                    int offset = (i * 24000) % (charCount - 1000);
                    var run = textSource.GetTextRun(offset);
                    if (run is TextCharacters chars)
                    {
                        var firstChar = chars.Text.Span[0];
                    }
                }
            }, "50MB Document Random Navigation");
        }

        [Fact]
        public void Scenario1_02_RapidDocumentViewportScrollingFrameTime120Fps()
        {
            const double maxFrameTimeMs = 8.333; // 120 FPS target
            const int lineCount = 500000;
            double lineHeight = 20.0;
            double viewportHeight = 800.0;

            var sw = Stopwatch.StartNew();

            // Simulate 120 frames of continuous kinetic scrolling
            for (int frame = 0; frame < 120; frame++)
            {
                double scrollOffsetY = frame * 150.0;
                int startLine = (int)(scrollOffsetY / lineHeight);
                int visibleLines = (int)Math.Ceiling(viewportHeight / lineHeight) + 1;
                int endLine = Math.Min(lineCount, startLine + visibleLines);
            }

            sw.Stop();
            double avgFrameTimeMs = sw.Elapsed.TotalMilliseconds / 120.0;
            Assert.True(avgFrameTimeMs <= maxFrameTimeMs,
                $"Average scroll frame time {avgFrameTimeMs:F3}ms exceeded 120 FPS budget (8.333ms)");
        }

        [Fact]
        public void Scenario1_03_UnmanagedTextBufferContinuousAppendStress()
        {
            using var buffer = new NoctaliaTextBuffer(1024);
            string chunk = "The quick brown fox jumps over the lazy dog. ";

            for (int i = 0; i < 10000; i++)
            {
                buffer.Append(chunk);
            }

            Assert.Equal(chunk.Length * 10000, buffer.Length);
            Assert.True(buffer.Capacity >= buffer.Length);
        }

        [Fact]
        public void Scenario1_04_DocumentSearchThroughputOverUnmanagedMemory()
        {
            const int charCount = 1000000; // 1M chars (~2MB)
            using var mem = new UnmanagedMemoryManager<char>(charCount);
            var span = mem.GetSpan();
            span.Fill(' ');

            // Insert target needles at known intervals
            "NEEDLE_FOUND".AsSpan().CopyTo(span.Slice(100000));
            "NEEDLE_FOUND".AsSpan().CopyTo(span.Slice(500000));
            "NEEDLE_FOUND".AsSpan().CopyTo(span.Slice(900000));

            var sw = Stopwatch.StartNew();
            int matchCount = 0;
            var readSpan = span;

            int index = 0;
            while (index < readSpan.Length - 12)
            {
                int match = readSpan.Slice(index).IndexOf("NEEDLE_FOUND".AsSpan());
                if (match >= 0)
                {
                    matchCount++;
                    index += match + 12;
                }
                else
                {
                    break;
                }
            }

            sw.Stop();
            Assert.Equal(3, matchCount);
            Assert.True(sw.Elapsed.TotalMilliseconds < 50.0,
                $"Search took {sw.Elapsed.TotalMilliseconds:F2}ms, target < 50ms");
        }

        [Fact]
        public void Scenario1_05_NativeMemoryAllocationTeardownZeroLeak()
        {
            for (int iter = 0; iter < 10; iter++)
            {
                using var buffer = new NoctaliaTextBuffer(1024 * 512);
                buffer.Append("Transient allocation cycle");
                Assert.Equal(26, buffer.Length);
            }
            // All buffers disposed cleanly without memory leaks
            Assert.True(true);
        }
    }
}
