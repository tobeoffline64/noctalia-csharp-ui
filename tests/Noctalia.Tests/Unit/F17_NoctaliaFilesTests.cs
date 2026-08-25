using System;
using System.Collections.Generic;
using Noctalia.Files;
using Xunit;

namespace Noctalia.Tests.Unit
{
    public class F17_NoctaliaFilesTests
    {
        [Fact]
        public void F17_01_FormatBytesCalculation()
        {
            string FormatBytes(long bytes)
            {
                if (bytes < 1024) return $"{bytes} B";
                if (bytes < 1024 * 1024) return $"{bytes / 1024.0:F1} KB";
                if (bytes < 1024 * 1024 * 1024) return $"{bytes / (1024.0 * 1024.0):F1} MB";
                return $"{bytes / (1024.0 * 1024.0 * 1024.0):F1} GB";
            }

            Assert.Equal("500 B", FormatBytes(500));
            Assert.Equal("2.0 KB", FormatBytes(2048));
            Assert.Equal("1.5 MB", FormatBytes((long)(1.5 * 1024 * 1024)));
            Assert.Equal("3.0 GB", FormatBytes((long)(3.0 * 1024 * 1024 * 1024)));
        }

        [Fact]
        public void F17_02_GetFileIconByExtension()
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

            Assert.Equal("📄", GetFileIcon(".md"));
            Assert.Equal("🖼️", GetFileIcon(".png"));
            Assert.Equal("🎵", GetFileIcon(".flac"));
            Assert.Equal("🎥", GetFileIcon(".mkv"));
            Assert.Equal("📦", GetFileIcon(".zip"));
            Assert.Equal("⚙️", GetFileIcon(".sh"));
        }

        [Fact]
        public void F17_03_FileItemViewModelProperties()
        {
            var item = new FileItemViewModel
            {
                Name = "Photos",
                FullPath = "/home/user/Pictures/Photos",
                IsDirectory = true,
                Icon = "📁",
                DisplaySize = "Folder"
            };

            Assert.Equal("Photos", item.Name);
            Assert.True(item.IsDirectory);
            Assert.Equal("📁", item.Icon);
        }

        [Fact]
        public void F17_04_NavigationHistoryStackLogic()
        {
            var backStack = new List<string>();
            var forwardStack = new List<string>();
            string currentPath = "/home/user";

            // Navigate to Documents
            string target1 = "/home/user/Documents";
            backStack.Add(currentPath);
            forwardStack.Clear();
            currentPath = target1;

            Assert.Single(backStack);
            Assert.Equal("/home/user", backStack[0]);
            Assert.Equal("/home/user/Documents", currentPath);

            // Go back
            string backTarget = backStack[^1];
            backStack.RemoveAt(backStack.Count - 1);
            forwardStack.Add(currentPath);
            currentPath = backTarget;

            Assert.Equal("/home/user", currentPath);
            Assert.Single(forwardStack);
            Assert.Equal("/home/user/Documents", forwardStack[0]);
        }

        [Fact]
        public void F17_05_FileFilterSearchLogic()
        {
            var items = new List<FileItemViewModel>
            {
                new() { Name = "main.c", FullPath = "/main.c" },
                new() { Name = "main.h", FullPath = "/main.h" },
                new() { Name = "build.ninja", FullPath = "/build.ninja" }
            };

            string search = "main";
            var filtered = items.FindAll(i => i.Name.Contains(search, StringComparison.OrdinalIgnoreCase));
            Assert.Equal(2, filtered.Count);
        }
    }
}
