using System;
using System.IO;
using System.Text.RegularExpressions;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Platform.Storage;

namespace Noctalia.Write
{
    public partial class MainWindow : Noctalia.UI.Controls.NoctaliaWindow
    {
        private string? _currentFilePath;
        private bool _isDirty;

        public MainWindow()
        {
            InitializeComponent();
            UpdateStats();
        }

        private void OnEditorTextChanged(object? sender, TextChangedEventArgs e)
        {
            _isDirty = true;
            UpdateTitle();
            UpdateStats();
        }

        private void UpdateStats()
        {
            string text = EditorBox.Text ?? "";
            int charCount = text.Length;
            int wordCount = string.IsNullOrWhiteSpace(text)
                ? 0
                : Regex.Matches(text, @"\b\w+\b").Count;

            WordCountText.Text = $"Words: {wordCount}";
            CharCountText.Text = $"Characters: {charCount}";
        }

        private void UpdateTitle()
        {
            string name = string.IsNullOrEmpty(_currentFilePath) ? "Untitled.txt" : Path.GetFileName(_currentFilePath);
            FileNameBadge.Text = _isDirty ? $"* {name}" : name;
        }

        private void OnNewClicked(object? sender, RoutedEventArgs e)
        {
            _currentFilePath = null;
            EditorBox.Text = string.Empty;
            _isDirty = false;
            UpdateTitle();
            UpdateStats();
        }

        private async void OnOpenClicked(object? sender, RoutedEventArgs e)
        {
            var topLevel = TopLevel.GetTopLevel(this);
            if (topLevel == null) return;

            var files = await topLevel.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
            {
                Title = "Open Text / Markdown File",
                AllowMultiple = false
            });

            if (files.Count > 0)
            {
                var file = files[0];
                using var stream = await file.OpenReadAsync();
                using var reader = new StreamReader(stream);
                EditorBox.Text = await reader.ReadToEndAsync();
                _currentFilePath = file.Path.LocalPath;
                _isDirty = false;
                UpdateTitle();
                UpdateStats();
            }
        }

        private async void OnSaveClicked(object? sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(_currentFilePath))
            {
                await SaveAsAsync();
            }
            else
            {
                await File.WriteAllTextAsync(_currentFilePath, EditorBox.Text ?? "");
                _isDirty = false;
                UpdateTitle();
            }
        }

        private async System.Threading.Tasks.Task SaveAsAsync()
        {
            var topLevel = TopLevel.GetTopLevel(this);
            if (topLevel == null) return;

            var file = await topLevel.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
            {
                Title = "Save Document As",
                DefaultExtension = "txt"
            });

            if (file != null)
            {
                _currentFilePath = file.Path.LocalPath;
                await File.WriteAllTextAsync(_currentFilePath, EditorBox.Text ?? "");
                _isDirty = false;
                UpdateTitle();
            }
        }

        private void InsertFormatting(string prefix, string suffix)
        {
            string text = EditorBox.Text ?? "";
            int start = EditorBox.SelectionStart;
            int end = EditorBox.SelectionEnd;

            if (start != end && start >= 0 && end <= text.Length)
            {
                string selected = text.Substring(start, end - start);
                string newText = text.Remove(start, end - start).Insert(start, $"{prefix}{selected}{suffix}");
                EditorBox.Text = newText;
                EditorBox.SelectionStart = start + prefix.Length;
                EditorBox.SelectionEnd = end + prefix.Length;
            }
            else
            {
                int caret = EditorBox.CaretIndex;
                string newText = text.Insert(caret, $"{prefix}Text{suffix}");
                EditorBox.Text = newText;
                EditorBox.SelectionStart = caret + prefix.Length;
                EditorBox.SelectionEnd = caret + prefix.Length + 4;
            }
        }

        private void OnFormatBoldClicked(object? sender, RoutedEventArgs e) => InsertFormatting("**", "**");
        private void OnFormatItalicClicked(object? sender, RoutedEventArgs e) => InsertFormatting("*", "*");
        private void OnHeading1Clicked(object? sender, RoutedEventArgs e) => InsertFormatting("# ", "");
        private void OnHeading2Clicked(object? sender, RoutedEventArgs e) => InsertFormatting("## ", "");
        private void OnCodeBlockClicked(object? sender, RoutedEventArgs e) => InsertFormatting("```\n", "\n```");
        private void OnQuoteClicked(object? sender, RoutedEventArgs e) => InsertFormatting("> ", "");

        private void OnAlignSelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            if (AlignSegmented.SelectedIndex == 0) EditorBox.TextAlignment = TextAlignment.Left;
            else if (AlignSegmented.SelectedIndex == 1) EditorBox.TextAlignment = TextAlignment.Center;
            else if (AlignSegmented.SelectedIndex == 2) EditorBox.TextAlignment = TextAlignment.Right;
        }

        private void OnFontZoomSliderChanged(object? sender, RangeBaseValueChangedEventArgs e)
        {
            if (EditorBox != null)
            {
                EditorBox.FontSize = e.NewValue;
            }
        }

        private void OnMinimizeClicked(object? sender, RoutedEventArgs e) => WindowState = WindowState.Minimized;
        private void OnMaximizeClicked(object? sender, RoutedEventArgs e) => WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
        private void OnCloseClicked(object? sender, RoutedEventArgs e) => Close();
    }
}
