using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace Noctalia.Files
{
    public class FileItemViewModel
    {
        public string Name { get; set; } = string.Empty;
        public string FullPath { get; set; } = string.Empty;
        public bool IsDirectory { get; set; }
        public string Icon { get; set; } = "📄";
        public string DisplaySize { get; set; } = string.Empty;
    }

    public partial class MainWindow : Noctalia.UI.Controls.NoctaliaWindow
    {
        private string _currentPath = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        private readonly List<string> _backStack = new List<string>();
        private readonly List<string> _forwardStack = new List<string>();
        private List<FileItemViewModel> _allItems = new List<FileItemViewModel>();

        public MainWindow()
        {
            InitializeComponent();
            NavigateTo(_currentPath);
        }

        private void NavigateTo(string path, bool addHistory = true)
        {
            if (!Directory.Exists(path)) return;

            if (addHistory && !string.Equals(_currentPath, path, StringComparison.OrdinalIgnoreCase))
            {
                _backStack.Add(_currentPath);
                _forwardStack.Clear();
            }

            _currentPath = path;
            PathInput.Text = _currentPath;
            UpdateNavButtons();

            try
            {
                var dirInfo = new DirectoryInfo(_currentPath);
                var items = new List<FileItemViewModel>();

                foreach (var dir in dirInfo.GetDirectories())
                {
                    if ((dir.Attributes & FileAttributes.Hidden) != 0) continue;
                    items.Add(new FileItemViewModel
                    {
                        Name = dir.Name,
                        FullPath = dir.FullName,
                        IsDirectory = true,
                        Icon = "📁",
                        DisplaySize = "Folder"
                    });
                }

                foreach (var file in dirInfo.GetFiles())
                {
                    if ((file.Attributes & FileAttributes.Hidden) != 0) continue;
                    items.Add(new FileItemViewModel
                    {
                        Name = file.Name,
                        FullPath = file.FullName,
                        IsDirectory = false,
                        Icon = GetFileIcon(file.Extension),
                        DisplaySize = FormatBytes(file.Length)
                    });
                }

                _allItems = items;
                ApplyFilter();
            }
            catch (Exception ex)
            {
                StatusText.Text = $"Error reading directory: {ex.Message}";
            }
        }

        private string GetFileIcon(string ext) => ext.ToLowerInvariant() switch
        {
            ".txt" or ".md" or ".json" or ".yaml" or ".cs" => "📄",
            ".png" or ".jpg" or ".jpeg" or ".gif" or ".svg" => "🖼️",
            ".mp3" or ".flac" or ".wav" or ".ogg" => "🎵",
            ".mp4" or ".mkv" or ".webm" or ".avi" => "🎥",
            ".zip" or ".tar" or ".gz" or ".7z" => "📦",
            ".exe" or ".sh" or ".bin" => "⚙️",
            _ => "📄"
        };

        private string FormatBytes(long bytes)
        {
            if (bytes < 1024) return $"{bytes} B";
            if (bytes < 1024 * 1024) return $"{bytes / 1024.0:F1} KB";
            if (bytes < 1024 * 1024 * 1024) return $"{bytes / (1024.0 * 1024.0):F1} MB";
            return $"{bytes / (1024.0 * 1024.0 * 1024.0):F1} GB";
        }

        private void ApplyFilter()
        {
            string search = SearchInput.Text ?? "";
            var filtered = string.IsNullOrWhiteSpace(search)
                ? _allItems
                : _allItems.Where(i => i.Name.Contains(search, StringComparison.OrdinalIgnoreCase)).ToList();

            FileListBox.ItemsSource = filtered;
            StatusText.Text = $"{filtered.Count} items | Path: {_currentPath}";
        }

        private void OnFileDoubleTapped(object? sender, TappedEventArgs e)
        {
            if (FileListBox.SelectedItem is FileItemViewModel item)
            {
                if (item.IsDirectory)
                {
                    NavigateTo(item.FullPath);
                }
                else
                {
                    try
                    {
                        Process.Start(new ProcessStartInfo(item.FullPath) { UseShellExecute = true });
                    }
                    catch (Exception ex)
                    {
                        StatusText.Text = $"Could not launch file: {ex.Message}";
                    }
                }
            }
        }

        private void OnBackClicked(object? sender, RoutedEventArgs e)
        {
            if (_backStack.Count > 0)
            {
                string target = _backStack[_backStack.Count - 1];
                _backStack.RemoveAt(_backStack.Count - 1);
                _forwardStack.Add(_currentPath);
                NavigateTo(target, addHistory: false);
            }
        }

        private void OnForwardClicked(object? sender, RoutedEventArgs e)
        {
            if (_forwardStack.Count > 0)
            {
                string target = _forwardStack[_forwardStack.Count - 1];
                _forwardStack.RemoveAt(_forwardStack.Count - 1);
                _backStack.Add(_currentPath);
                NavigateTo(target, addHistory: false);
            }
        }

        private void OnUpClicked(object? sender, RoutedEventArgs e)
        {
            var parent = Directory.GetParent(_currentPath);
            if (parent != null)
            {
                NavigateTo(parent.FullName);
            }
        }

        private void OnPathKeyDown(object? sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                string p = PathInput.Text ?? "";
                if (Directory.Exists(p))
                {
                    NavigateTo(p);
                }
            }
        }

        private void OnSearchTextChanged(object? sender, TextChangedEventArgs e)
        {
            ApplyFilter();
        }

        private void OnNavLocationClicked(object? sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is string tag)
            {
                string target = tag switch
                {
                    "Home" => Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                    "Desktop" => Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                    "Documents" => Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                    "Downloads" => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads"),
                    "Pictures" => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Pictures"),
                    "Music" => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Music"),
                    "Videos" => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Videos"),
                    "Root" => "/",
                    _ => _currentPath
                };

                if (Directory.Exists(target))
                {
                    NavigateTo(target);
                }
            }
        }

        private void OnNewFolderClicked(object? sender, RoutedEventArgs e)
        {
            string newFolder = Path.Combine(_currentPath, $"New Folder_{DateTime.Now:HHmmss}");
            try
            {
                Directory.CreateDirectory(newFolder);
                NavigateTo(_currentPath, addHistory: false);
            }
            catch (Exception ex)
            {
                StatusText.Text = $"Create folder failed: {ex.Message}";
            }
        }

        private void UpdateNavButtons()
        {
            BackBtn.IsEnabled = _backStack.Count > 0;
            ForwardBtn.IsEnabled = _forwardStack.Count > 0;
        }

        private void OnTileZoomSliderChanged(object? sender, RangeBaseValueChangedEventArgs e)
        {
            if (StatusText != null)
            {
                StatusText.Text = $"{_allItems.Count} items | Tile Zoom: {e.NewValue:F0}px";
            }
        }

        private void OnMinimizeClicked(object? sender, RoutedEventArgs e) => WindowState = WindowState.Minimized;
        private void OnMaximizeClicked(object? sender, RoutedEventArgs e) => WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
        private void OnCloseClicked(object? sender, RoutedEventArgs e) => Close();
    }
}
