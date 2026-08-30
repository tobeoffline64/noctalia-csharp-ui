namespace Noctalia.Notes.ViewModels;

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text.RegularExpressions;
using Noctalia.Notes.Models;

public partial class NoteItemViewModel : ViewModelBase
{
    private readonly NoteItem _model;
    private readonly Action? _onChanged;

    public NoteItem Model => _model;

    public NoteItemViewModel(NoteItem model, Action? onChanged = null)
    {
        _model = model ?? throw new ArgumentNullException(nameof(model));
        _onChanged = onChanged;
        Tags = new ObservableCollection<string>(_model.Tags ?? []);
    }

    public Guid Id => _model.Id;

    public string Title
    {
        get => _model.Title;
        set
        {
            if (_model.Title != value)
            {
                _model.Title = value;
                _model.ModifiedAt = DateTime.UtcNow;
                OnPropertyChanged();
                OnPropertyChanged(nameof(DisplayTitle));
                OnPropertyChanged(nameof(FormattedModifiedDate));
                _onChanged?.Invoke();
            }
        }
    }

    public string DisplayTitle => _model.DisplayTitle;

    public string Content
    {
        get => _model.Content;
        set
        {
            if (_model.Content != value)
            {
                _model.Content = value;
                _model.ModifiedAt = DateTime.UtcNow;
                OnPropertyChanged();
                OnPropertyChanged(nameof(WordCount));
                OnPropertyChanged(nameof(CharCount));
                OnPropertyChanged(nameof(LineCount));
                OnPropertyChanged(nameof(PreviewSnippet));
                OnPropertyChanged(nameof(FormattedModifiedDate));
                _onChanged?.Invoke();
            }
        }
    }

    public string FolderId
    {
        get => _model.FolderId;
        set
        {
            if (_model.FolderId != value)
            {
                _model.FolderId = value;
                _model.ModifiedAt = DateTime.UtcNow;
                OnPropertyChanged();
                _onChanged?.Invoke();
            }
        }
    }

    public bool IsPinned
    {
        get => _model.IsPinned;
        set
        {
            if (_model.IsPinned != value)
            {
                _model.IsPinned = value;
                _model.ModifiedAt = DateTime.UtcNow;
                OnPropertyChanged();
                _onChanged?.Invoke();
            }
        }
    }

    public DateTime CreatedAt => _model.CreatedAt;
    public DateTime ModifiedAt => _model.ModifiedAt;

    public ObservableCollection<string> Tags { get; }

    public int WordCount => _model.WordCount;
    public int CharCount => _model.CharacterCount;
    public int LineCount => string.IsNullOrEmpty(_model.Content) ? 0 : _model.Content.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries).Length;

    public string FormattedModifiedDate
    {
        get
        {
            var local = _model.ModifiedAt.ToLocalTime();
            var now = DateTime.Now;
            if (local.Date == now.Date)
                return local.ToString("t");
            if (local.Date == now.AddDays(-1).Date)
                return "Yesterday";
            if (local.Year == now.Year)
                return local.ToString("MMM d");
            return local.ToString("d");
        }
    }

    public string PreviewSnippet => _model.Snippet;

    public string TagsSummary => Tags.Count == 0 ? "" : string.Join(" ", Tags.Select(t => $"#{t}"));

    public void AddTag(string tag)
    {
        string cleanTag = tag.Trim().TrimStart('#').ToLowerInvariant();
        if (!string.IsNullOrWhiteSpace(cleanTag) && !Tags.Contains(cleanTag))
        {
            Tags.Add(cleanTag);
            _model.Tags = new List<string>(Tags);
            _model.ModifiedAt = DateTime.UtcNow;
            OnPropertyChanged(nameof(TagsSummary));
            _onChanged?.Invoke();
        }
    }

    public void RemoveTag(string tag)
    {
        string cleanTag = tag.Trim().TrimStart('#').ToLowerInvariant();
        if (Tags.Remove(cleanTag))
        {
            _model.Tags = new List<string>(Tags);
            _model.ModifiedAt = DateTime.UtcNow;
            OnPropertyChanged(nameof(TagsSummary));
            _onChanged?.Invoke();
        }
    }

    public void TogglePin() => IsPinned = !IsPinned;
}
