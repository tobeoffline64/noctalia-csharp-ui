namespace Noctalia.Notes.ViewModels;

using System;
using Noctalia.Notes.Models;

public class NoteEditorViewModel : ViewModelBase
{
    private NoteItemViewModel? _currentNote;
    private NoteEditorMode _mode = NoteEditorMode.Edit;
    private string _newTagInput = string.Empty;

    public NoteItemViewModel? CurrentNote
    {
        get => _currentNote;
        set
        {
            if (SetProperty(ref _currentNote, value))
            {
                OnPropertyChanged(nameof(HasActiveNote));
                OnPropertyChanged(nameof(Title));
                OnPropertyChanged(nameof(Content));
                OnPropertyChanged(nameof(WordCount));
                OnPropertyChanged(nameof(CharCount));
                OnPropertyChanged(nameof(LineCount));
            }
        }
    }

    public bool HasActiveNote => CurrentNote != null;

    public NoteEditorMode Mode
    {
        get => _mode;
        set
        {
            if (SetProperty(ref _mode, value))
            {
                OnPropertyChanged(nameof(IsEditMode));
                OnPropertyChanged(nameof(IsSplitMode));
                OnPropertyChanged(nameof(IsPreviewMode));
            }
        }
    }

    public bool IsEditMode => Mode == NoteEditorMode.Edit;
    public bool IsSplitMode => Mode == NoteEditorMode.Split;
    public bool IsPreviewMode => Mode == NoteEditorMode.Preview;

    public string Title
    {
        get => CurrentNote?.Title ?? "";
        set
        {
            if (CurrentNote != null && CurrentNote.Title != value)
            {
                CurrentNote.Title = value;
                OnPropertyChanged();
            }
        }
    }

    public string Content
    {
        get => CurrentNote?.Content ?? "";
        set
        {
            if (CurrentNote != null && CurrentNote.Content != value)
            {
                CurrentNote.Content = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(WordCount));
                OnPropertyChanged(nameof(CharCount));
                OnPropertyChanged(nameof(LineCount));
            }
        }
    }

    public int WordCount => CurrentNote?.WordCount ?? 0;
    public int CharCount => CurrentNote?.CharCount ?? 0;
    public int LineCount => CurrentNote?.LineCount ?? 0;

    public string NewTagInput
    {
        get => _newTagInput;
        set => SetProperty(ref _newTagInput, value);
    }

    public void SetMode(NoteEditorMode mode) => Mode = mode;

    public void AddTagFromInput()
    {
        if (CurrentNote != null && !string.IsNullOrWhiteSpace(NewTagInput))
        {
            CurrentNote.AddTag(NewTagInput);
            NewTagInput = string.Empty;
        }
    }

    public void RemoveTag(string tag)
    {
        CurrentNote?.RemoveTag(tag);
    }

    public string ApplyFormatting(string rawText, int selectionStart, int selectionEnd, string prefix, string suffix, string fallbackText, out int newCaretStart, out int newCaretEnd)
    {
        rawText ??= "";
        if (selectionStart < 0) selectionStart = 0;
        if (selectionEnd < selectionStart) selectionEnd = selectionStart;
        if (selectionEnd > rawText.Length) selectionEnd = rawText.Length;

        if (selectionStart != selectionEnd)
        {
            string selected = rawText.Substring(selectionStart, selectionEnd - selectionStart);
            string modified = rawText.Remove(selectionStart, selectionEnd - selectionStart).Insert(selectionStart, $"{prefix}{selected}{suffix}");
            newCaretStart = selectionStart + prefix.Length;
            newCaretEnd = selectionEnd + prefix.Length;
            return modified;
        }
        else
        {
            string modified = rawText.Insert(selectionStart, $"{prefix}{fallbackText}{suffix}");
            newCaretStart = selectionStart + prefix.Length;
            newCaretEnd = selectionStart + prefix.Length + fallbackText.Length;
            return modified;
        }
    }

    public string ApplyLinePrefix(string rawText, int selectionStart, string linePrefix, out int newCaret)
    {
        rawText ??= "";
        if (selectionStart < 0) selectionStart = 0;
        if (selectionStart > rawText.Length) selectionStart = rawText.Length;

        int lineStart = rawText.LastIndexOf('\n', Math.Max(0, selectionStart - 1));
        lineStart = lineStart == -1 ? 0 : lineStart + 1;

        string modified = rawText.Insert(lineStart, linePrefix);
        newCaret = selectionStart + linePrefix.Length;
        return modified;
    }
}
