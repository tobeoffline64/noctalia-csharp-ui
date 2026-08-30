namespace Noctalia.Notes;

using System;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Noctalia.Core.IPC;
using Noctalia.Notes.Models;
using Noctalia.Notes.Services;
using Noctalia.Notes.ViewModels;

public partial class MainWindow : Noctalia.UI.Controls.NoctaliaWindow
{
    private readonly NotesViewModel _viewModel;
    private readonly NoctaliaDaemonListener _daemonListener;

    public MainWindow()
    {
        InitializeComponent();

        var storageService = new NotesStorageService();
        _viewModel = new NotesViewModel(storageService);
        DataContext = _viewModel;

        _daemonListener = new NoctaliaDaemonListener("com.noctalia.notes");
        _daemonListener.OnWakeupReceived += OnIpcWakeupReceived;

        AddHandler(KeyDownEvent, OnGlobalKeyDown, RoutingStrategies.Tunnel);
    }

    protected override async void OnClosed(EventArgs e)
    {
        base.OnClosed(e);
        await _daemonListener.DisposeAsync();
    }

    private void OnIpcWakeupReceived(object? sender, string[] args)
    {
        Avalonia.Threading.Dispatcher.UIThread.Post(() =>
        {
            if (WindowState == WindowState.Minimized)
                WindowState = WindowState.Normal;
            Activate();

            if (args.Length > 0)
            {
                string command = args[0].ToLowerInvariant();
                if (command == "new-note")
                {
                    string? title = args.Length > 1 ? string.Join(" ", args.Skip(1)) : null;
                    _viewModel.CreateNewNote(initialTitle: title);
                    FocusEditor();
                }
                else if (command == "search" && args.Length > 1)
                {
                    _viewModel.SearchText = string.Join(" ", args.Skip(1));
                    SearchInputBox?.Focus();
                }
                else if (command == "open" && args.Length > 1 && Guid.TryParse(args[1], out var id))
                {
                    _viewModel.SelectNoteById(id);
                }
            }
        });
    }

    private void OnGlobalKeyDown(object? sender, KeyEventArgs e)
    {
        bool isCtrl = e.KeyModifiers.HasFlag(KeyModifiers.Control);

        if (isCtrl)
        {
            switch (e.Key)
            {
                case Key.N:
                    _viewModel.NewNoteCommand.Execute(null);
                    FocusEditor();
                    e.Handled = true;
                    break;
                case Key.F:
                    SearchInputBox?.Focus();
                    e.Handled = true;
                    break;
                case Key.P:
                    _viewModel.TogglePinCommand.Execute(null);
                    e.Handled = true;
                    break;
                case Key.D:
                    _viewModel.DeleteNoteCommand.Execute(null);
                    e.Handled = true;
                    break;
                case Key.S:
                    _viewModel.SaveNoteCommand.Execute(null);
                    e.Handled = true;
                    break;
                case Key.D1:
                    _viewModel.Editor.SetMode(NoteEditorMode.Edit);
                    if (ModeSegmented != null) ModeSegmented.SelectedIndex = 0;
                    e.Handled = true;
                    break;
                case Key.D2:
                    _viewModel.Editor.SetMode(NoteEditorMode.Split);
                    if (ModeSegmented != null) ModeSegmented.SelectedIndex = 1;
                    UpdateMarkdownPreview();
                    e.Handled = true;
                    break;
                case Key.D3:
                    _viewModel.Editor.SetMode(NoteEditorMode.Preview);
                    if (ModeSegmented != null) ModeSegmented.SelectedIndex = 2;
                    UpdateMarkdownPreview();
                    e.Handled = true;
                    break;
            }
        }
    }

    private void FocusEditor()
    {
        Avalonia.Threading.Dispatcher.UIThread.Post(() =>
        {
            if (_viewModel.Editor.IsEditMode) NoteTitleBox?.Focus();
        });
    }

    private TextBox? GetActiveEditor() => _viewModel.Editor.IsSplitMode ? SplitEditorBox : EditorBox;

    private void ApplyFormatting(string prefix, string suffix, string fallback)
    {
        var editor = GetActiveEditor();
        if (editor == null) return;

        string text = editor.Text ?? "";
        int start = editor.SelectionStart;
        int end = editor.SelectionEnd;

        string modified = _viewModel.Editor.ApplyFormatting(text, start, end, prefix, suffix, fallback, out int nStart, out int nEnd);
        editor.Text = modified;
        editor.SelectionStart = nStart;
        editor.SelectionEnd = nEnd;
        editor.Focus();
        UpdateMarkdownPreview();
    }

    private void ApplyLinePrefix(string linePrefix)
    {
        var editor = GetActiveEditor();
        if (editor == null) return;

        string text = editor.Text ?? "";
        int start = editor.SelectionStart;

        string modified = _viewModel.Editor.ApplyLinePrefix(text, start, linePrefix, out int newCaret);
        editor.Text = modified;
        editor.CaretIndex = newCaret;
        editor.Focus();
        UpdateMarkdownPreview();
    }

    private void OnFormatBoldClicked(object? sender, RoutedEventArgs e) => ApplyFormatting("**", "**", "Bold Text");
    private void OnFormatItalicClicked(object? sender, RoutedEventArgs e) => ApplyFormatting("*", "*", "Italic Text");
    private void OnHeading1Clicked(object? sender, RoutedEventArgs e) => ApplyLinePrefix("# ");
    private void OnHeading2Clicked(object? sender, RoutedEventArgs e) => ApplyLinePrefix("## ");
    private void OnCodeClicked(object? sender, RoutedEventArgs e) => ApplyFormatting("```\n", "\n```", "code");
    private void OnQuoteClicked(object? sender, RoutedEventArgs e) => ApplyLinePrefix("> ");
    private void OnListClicked(object? sender, RoutedEventArgs e) => ApplyLinePrefix("- ");
    private void OnChecklistClicked(object? sender, RoutedEventArgs e) => ApplyLinePrefix("- [ ] ");

    private void OnModeSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (ModeSegmented == null) return;

        if (ModeSegmented.SelectedIndex == 0) _viewModel.Editor.SetMode(NoteEditorMode.Edit);
        else if (ModeSegmented.SelectedIndex == 1)
        {
            _viewModel.Editor.SetMode(NoteEditorMode.Split);
            UpdateMarkdownPreview();
        }
        else if (ModeSegmented.SelectedIndex == 2)
        {
            _viewModel.Editor.SetMode(NoteEditorMode.Preview);
            UpdateMarkdownPreview();
        }
    }

    private void OnEditorContentChanged(object? sender, TextChangedEventArgs e)
    {
        if (_viewModel.Editor.IsSplitMode || _viewModel.Editor.IsPreviewMode)
        {
            UpdateMarkdownPreview();
        }
    }

    private void UpdateMarkdownPreview()
    {
        string content = _viewModel.Editor.Content;
        if (_viewModel.Editor.IsSplitMode && SplitPreviewHost != null)
        {
            SplitPreviewHost.Content = MarkdownVisualBuilder.BuildVisualTree(content);
        }
        else if (_viewModel.Editor.IsPreviewMode && FullPreviewHost != null)
        {
            FullPreviewHost.Content = MarkdownVisualBuilder.BuildVisualTree(content);
        }
    }

    private void OnFolderItemPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (sender is Border border && border.DataContext is NoteFolderViewModel folder)
        {
            _viewModel.SelectedFolder = folder;
        }
    }

    private void OnTagItemPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (sender is Border border && border.DataContext is NoteTagViewModel tag)
        {
            _viewModel.SelectedTag = _viewModel.SelectedTag == tag ? null : tag;
        }
    }

    private void OnNewTagKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            _viewModel.Editor.AddTagFromInput();
            e.Handled = true;
        }
    }

    private void OnRemoveTagClicked(object? sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Tag is string tag)
        {
            _viewModel.Editor.RemoveTag(tag);
        }
    }

    private void OnNewFolderDialogClicked(object? sender, RoutedEventArgs e)
    {
        _viewModel.CreateFolder($"Folder {_viewModel.Folders.Count - 4}");
    }

    private void OnMinimizeClicked(object? sender, RoutedEventArgs e) => WindowState = WindowState.Minimized;
    private void OnMaximizeClicked(object? sender, RoutedEventArgs e) => WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
    private void OnCloseClicked(object? sender, RoutedEventArgs e) => Close();
}
