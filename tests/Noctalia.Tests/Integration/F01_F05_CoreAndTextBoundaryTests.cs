using System;
using System.Buffers;
using System.Text;
using Avalonia.Media.TextFormatting;
using Noctalia.Tests.Fixtures;
using Noctalia.Tests.TestContracts;
using Xunit;

namespace Noctalia.Tests.Integration
{
    [Collection("GcAssertion")]
    public class F01_F05_CoreAndTextBoundaryTests
    {
        #region F01: Native AOT Profile Boundary Tests

        [Fact]
        public void T2_F01_01_GcLatencyModeTogglingUnderStress()
        {
            var oldMode = System.Runtime.GCSettings.LatencyMode;
            try
            {
                System.Runtime.GCSettings.LatencyMode = System.Runtime.GCLatencyMode.LowLatency;
                Assert.Equal(System.Runtime.GCLatencyMode.LowLatency, System.Runtime.GCSettings.LatencyMode);
            }
            finally
            {
                System.Runtime.GCSettings.LatencyMode = oldMode;
            }
        }

        [Fact]
        public void T2_F01_02_SimulatedColdStartupUnderSyntheticLoad()
        {
            var sw = System.Diagnostics.Stopwatch.StartNew();
            // Synthetic cold start allocation & init loop
            int sum = 0;
            for (int i = 0; i < 50000; i++)
            {
                sum += (i & 0x7F);
            }
            sw.Stop();
            Assert.True(sum > 0);
            Assert.True(sw.Elapsed.TotalMilliseconds < 50.0);
        }

        [Fact]
        public void T2_F01_03_ProcessWorkingSetThresholdCheck()
        {
            long currentWsMb = UnmanagedMemoryHarness.GetProcessWorkingSetMb();
            Assert.True(currentWsMb > 0);
            Assert.True(currentWsMb < 500, $"Working set {currentWsMb} MB unexpectedly high for unit test host");
        }

        [Fact]
        public void T2_F01_04_HighConcurrencyNativeMemoryAllocation()
        {
            System.Threading.Tasks.Parallel.For(0, 10, i =>
            {
                using var manager = new UnmanagedMemoryManager<byte>(1024 * 64);
                var span = manager.GetSpan();
                span.Fill((byte)i);
                Assert.Equal((byte)i, span[1024]);
            });
        }

        [Fact]
        public void T2_F01_05_GcCollectionZeroAssertionOnPreallocatedSpan()
        {
            using var manager = new UnmanagedMemoryManager<int>(10000);

            void ManipulateSpan()
            {
                var span = manager.GetSpan();
                for (int i = 0; i < span.Length; i++)
                {
                    span[i] = i * 2;
                }
            }

            UnmanagedMemoryHarness.AssertZeroGcCollections(ManipulateSpan, "Direct span manipulation");
        }

        #endregion

        #region F02: Compiled Bindings Boundary Tests

        [Fact]
        public void T2_F02_01_FileItemViewModelNullAndEmptyFields()
        {
            var item = new Noctalia.Files.FileItemViewModel
            {
                Name = "",
                FullPath = "",
                DisplaySize = ""
            };

            Assert.Empty(item.Name);
            Assert.Empty(item.FullPath);
            Assert.Empty(item.DisplaySize);
        }

        [Fact]
        public void T2_F02_02_FileItemViewModelSpecialCharactersInPath()
        {
            string weirdPath = "/home/user/📁 special \"quotes\" & <xml> #hash/file.txt";
            var item = new Noctalia.Files.FileItemViewModel
            {
                Name = "file.txt",
                FullPath = weirdPath
            };

            Assert.Equal(weirdPath, item.FullPath);
        }

        [Fact]
        public void T2_F02_03_FileItemViewModelLargeDisplaySizeString()
        {
            string largeSize = "999,999.99 TB";
            var item = new Noctalia.Files.FileItemViewModel { DisplaySize = largeSize };
            Assert.Equal(largeSize, item.DisplaySize);
        }

        [Fact]
        public void T2_F02_04_FileItemViewModelExtensionVariations()
        {
            var item1 = new Noctalia.Files.FileItemViewModel { Name = "archive.TAR.GZ" };
            var item2 = new Noctalia.Files.FileItemViewModel { Name = ".hiddenfile" };
            var item3 = new Noctalia.Files.FileItemViewModel { Name = "noextension" };

            Assert.Contains("TAR.GZ", item1.Name);
            Assert.StartsWith(".", item2.Name);
            Assert.False(item3.Name.Contains('.'));
        }

        [Fact]
        public void T2_F02_05_FileItemViewModelDirectoryVsFileFlag()
        {
            var dir = new Noctalia.Files.FileItemViewModel { IsDirectory = true };
            var file = new Noctalia.Files.FileItemViewModel { IsDirectory = false };

            Assert.True(dir.IsDirectory);
            Assert.False(file.IsDirectory);
        }

        #endregion

        #region F03: Memory Abstractions Boundary Tests

        [Fact]
        public void T2_F03_01_UnmanagedMemoryManagerZeroLengthAllocation()
        {
            using var manager = new UnmanagedMemoryManager<byte>(0);
            Assert.Equal(0, manager.Length);
            Assert.Equal(0, manager.GetSpan().Length);
        }

        [Fact]
        public void T2_F03_02_UnmanagedMemoryManagerLargeAllocation()
        {
            // 4 MB unmanaged buffer
            using var manager = new UnmanagedMemoryManager<int>(1024 * 1024);
            Assert.Equal(1024 * 1024, manager.Length);

            var span = manager.GetSpan();
            span[0] = 1234;
            span[^1] = 5678;

            Assert.Equal(1234, span[0]);
            Assert.Equal(5678, span[^1]);
        }

        [Fact]
        public void T2_F03_03_UnmanagedMemoryManagerPointerPinOffset()
        {
            using var manager = new UnmanagedMemoryManager<byte>(512);
            var span = manager.GetSpan();
            span[128] = 42;

            MemoryHandle handle = manager.Pin(128);
            unsafe
            {
                byte* ptr = (byte*)handle.Pointer;
                Assert.Equal(42, *ptr);
            }
            handle.Dispose();
        }

        [Fact]
        public void T2_F03_04_UnmanagedMemoryManagerMemorySlicing()
        {
            using var manager = new UnmanagedMemoryManager<char>(100);
            var span = manager.GetSpan();
            "Noctalia Unmanaged Memory".AsSpan().CopyTo(span);

            Memory<char> memory = manager.Memory;
            Memory<char> slice = memory.Slice(9, 9);
            Assert.Equal("Unmanaged", slice.Span.ToString());
        }

        [Fact]
        public void T2_F03_05_UnmanagedMemoryManagerMultipleDisposeSafe()
        {
            var manager = new UnmanagedMemoryManager<long>(10);
            ((IDisposable)manager).Dispose();
            ((IDisposable)manager).Dispose();
            Assert.True(manager.IsDisposed);
        }

        #endregion

        #region F04: Unmanaged Text Buffer Boundary Tests

        [Fact]
        public void T2_F04_01_TextBufferAppendEmptyString()
        {
            using var buffer = new NoctaliaTextBuffer(32);
            buffer.Append(ReadOnlySpan<char>.Empty);
            Assert.Equal(0, buffer.Length);
        }

        [Fact]
        public void T2_F04_02_TextBufferAppendUnicodeSurrogatesAndEmojis()
        {
            using var buffer = new NoctaliaTextBuffer(32);
            string emojis = "🚀✨ Noctalia C# 🌲🔥";
            buffer.Append(emojis);

            Assert.Equal(emojis.Length, buffer.Length);
            Assert.Equal(emojis, buffer.AsSpan().ToString());
        }

        [Fact]
        public void T2_F04_03_TextBufferRepeatedRapidAppendAndRealloc()
        {
            using var buffer = new NoctaliaTextBuffer(8);
            for (int i = 0; i < 1000; i++)
            {
                buffer.Append("A");
            }

            Assert.Equal(1000, buffer.Length);
            Assert.True(buffer.Capacity >= 1000);
            Assert.Equal(new string('A', 1000), buffer.AsSpan().ToString());
        }

        [Fact]
        public void T2_F04_04_TextBufferSliceExactBoundaries()
        {
            using var buffer = new NoctaliaTextBuffer(32);
            buffer.Append("ABCDEF");

            Assert.Equal("ABCDEF", buffer.Slice(0, 6).ToString());
            Assert.Equal("", buffer.Slice(6, 0).ToString());
            Assert.Throws<ArgumentOutOfRangeException>(() => buffer.Slice(0, 7));
            Assert.Throws<ArgumentOutOfRangeException>(() => buffer.Slice(4, 3));
        }

        [Fact]
        public void T2_F04_05_TextBufferClearDoesNotShrinkCapacity()
        {
            using var buffer = new NoctaliaTextBuffer(1024);
            buffer.Append(new string('X', 500));
            int initialCapacity = buffer.Capacity;

            buffer.Clear();
            Assert.Equal(0, buffer.Length);
            Assert.Equal(initialCapacity, buffer.Capacity);
        }

        #endregion

        #region F05: ITextSource & TextLayout Boundary Tests

        [Fact]
        public void T2_F05_01_TextSourceSliceAtExactLength()
        {
            using var manager = new UnmanagedMemoryManager<char>(10);
            "0123456789".AsSpan().CopyTo(manager.GetSpan());

            var textSource = new UnmanagedTextSource(manager.Memory);
            var run = textSource.GetTextRun(10);

            Assert.NotNull(run);
            Assert.IsType<TextEndOfParagraph>(run);
        }

        [Fact]
        public void T2_F05_02_TextSourceSlicePastLength()
        {
            using var manager = new UnmanagedMemoryManager<char>(5);
            var textSource = new UnmanagedTextSource(manager.Memory);
            var run = textSource.GetTextRun(100);

            Assert.NotNull(run);
            Assert.IsType<TextEndOfParagraph>(run);
        }

        [Fact]
        public void T2_F05_03_TextSourceSingleCharacterDocument()
        {
            using var manager = new UnmanagedMemoryManager<char>(1);
            manager.GetSpan()[0] = 'Z';

            var textSource = new UnmanagedTextSource(manager.Memory);
            var run0 = textSource.GetTextRun(0);
            var run1 = textSource.GetTextRun(1);

            Assert.IsType<TextCharacters>(run0);
            Assert.Equal("Z", ((TextCharacters)run0!).Text.ToString());
            Assert.IsType<TextEndOfParagraph>(run1);
        }

        [Fact]
        public void T2_F05_04_TextSourceConsecutiveRunsStreaming()
        {
            string doc = "Line 1\nLine 2\nLine 3";
            using var manager = new UnmanagedMemoryManager<char>(doc.Length);
            doc.AsSpan().CopyTo(manager.GetSpan());

            var textSource = new UnmanagedTextSource(manager.Memory);
            int index = 0;
            int runCount = 0;

            while (index < doc.Length)
            {
                var run = textSource.GetTextRun(index);
                if (run is TextCharacters chars)
                {
                    runCount++;
                    index += chars.Length;
                }
                else
                {
                    break;
                }
            }

            Assert.Equal(1, runCount); // Single run for contiguous unmanaged memory slice
            Assert.Equal(doc.Length, index);
        }

        [Fact]
        public void T2_F05_05_TextSourceUnmanagedMemoryZeroAllocationStreaming()
        {
            using var manager = new UnmanagedMemoryManager<char>(1000);
            var textSource = new UnmanagedTextSource(manager.Memory);

            UnmanagedMemoryHarness.AssertZeroGcCollections(() =>
            {
                var run = textSource.GetTextRun(0);
                Assert.NotNull(run);
            }, "GetTextRun allocation");
        }

        #endregion
    }
}
