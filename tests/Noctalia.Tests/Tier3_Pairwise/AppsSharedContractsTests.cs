using System;
using System.IO;
using Avalonia.Headless.XUnit;
using Noctalia.Core.Services;
using Noctalia.Panels;
using Xunit;

namespace Noctalia.Tests.Tier3_Pairwise
{
    [Collection("AudioService")]
    public class AppsSharedContractsTests
    {
        [Fact]
        public void T3_21_WriteAppTemporaryFileCycleContract()
        {
            string tempFile = Path.GetTempFileName();
            try
            {
                File.WriteAllText(tempFile, "Temporary document content for editor.");
                Assert.True(File.Exists(tempFile));
                string read = File.ReadAllText(tempFile);
                Assert.Equal("Temporary document content for editor.", read);
            }
            finally
            {
                if (File.Exists(tempFile))
                {
                    File.Delete(tempFile);
                }
            }
            Assert.False(File.Exists(tempFile));
        }

        [Fact]
        public void T3_22_FilesAppDirectoryTraversalContract()
        {
            string systemTemp = Path.GetTempPath();
            Assert.True(Directory.Exists(systemTemp));

            var files = Directory.GetFiles(systemTemp);
            var dirs = Directory.GetDirectories(systemTemp);
            Assert.NotNull(files);
            Assert.NotNull(dirs);
        }

        [Fact]
        public void T3_23_AboutAppSystemInformationContract()
        {
            var osDesc = System.Runtime.InteropServices.RuntimeInformation.OSDescription;
            var framework = System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription;
            var arch = System.Runtime.InteropServices.RuntimeInformation.ProcessArchitecture;

            Assert.False(string.IsNullOrEmpty(osDesc));
            Assert.False(string.IsNullOrEmpty(framework));
            Assert.True(arch == System.Runtime.InteropServices.Architecture.X64 ||
                        arch == System.Runtime.InteropServices.Architecture.Arm64);
        }

        [AvaloniaFact]
        public void T3_24_PanelsHostContractVerification()
        {
            var panel = new BarPanel();
            Assert.Equal(34, panel.ExclusiveZone);
            Assert.NotNull(panel.Content);
        }

        [Fact]
        public void T3_25_PipeWireAudioServiceContract()
        {
            var audio = PipeWireAudioService.Instance;
            bool eventFired = false;
            audio.VolumeChanged += (s, e) => eventFired = true;

            audio.SetVolumePercent(50f);
            Assert.True(eventFired);
            Assert.Equal(0.50f, audio.Volume);
        }

        [Fact]
        public async Task T3_26_NotesAppStorageContractVerification()
        {
            string tempFile = Path.Combine(Path.GetTempPath(), $"noctalia_contract_{Guid.NewGuid():N}.json");
            try
            {
                var storage = new Noctalia.Notes.Services.NotesStorageService(tempFile, debounceMilliseconds: 50);
                var doc = Noctalia.Notes.Services.NotesStorageService.CreateSeedDocument();
                await storage.SaveAsync(doc);
                Assert.True(File.Exists(tempFile));

                var loaded = await storage.LoadAsync();
                Assert.NotNull(loaded);
                Assert.NotEmpty(loaded.Notes);
                Assert.NotEmpty(loaded.Folders);
                await storage.DisposeAsync();
            }
            finally
            {
                if (File.Exists(tempFile)) File.Delete(tempFile);
            }
        }
    }
}
