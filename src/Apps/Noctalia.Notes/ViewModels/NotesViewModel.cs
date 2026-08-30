namespace Noctalia.Notes.ViewModels;

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;
using Noctalia.Notes.Models;
using Noctalia.Notes.Services;

public class NotesViewModel : ViewModelBase
{
    private readonly INotesStorageService _storageService;
    private readonly List<NoteItemViewModel> _allNotes = [];
    private NoteFolderViewModel? _selectedFolder;
    private NoteTagViewModel? _selectedTag;
    private NoteItemViewModel? _selectedNote;
    private string _searchText = string.Empty;
    private string _statusMessage = "Ready";
    private CancellationTokenSource? _searchDebounceCts;

    public ObservableCollection<NoteFolderViewModel> Folders { get; } = [];
    public ObservableCollection<NoteTagViewModel> Tags { get; } = [];
    public ObservableCollection<NoteItemViewModel> FilteredNotes { get; } = [];
    public ObservableCollection<NoteItemViewModel> PinnedNotes { get; } = [];
    public ObservableCollection<NoteItemViewModel> UnpinnedNotes { get; } = [];

    public NoteEditorViewModel Editor { get; } = new();

    public NoteFolderViewModel? SelectedFolder
    {
        get => _selectedFolder;
        set
        {
            if (SetProperty(ref _selectedFolder, value))
            {
                foreach (var f in Folders) f.IsSelected = f == value;
                ApplyFilter();
            }
        }
    }

    public NoteTagViewModel? SelectedTag
    {
        get => _selectedTag;
        set
        {
            if (SetProperty(ref _selectedTag, value))
            {
                foreach (var t in Tags) t.IsSelected = t == value;
                ApplyFilter();
            }
        }
    }

    public NoteItemViewModel? SelectedNote
    {
        get => _selectedNote;
        set
        {
            if (SetProperty(ref _selectedNote, value))
            {
                Editor.CurrentNote = value;
                OnPropertyChanged(nameof(HasSelectedNote));
            }
        }
    }

    public bool HasSelectedNote => SelectedNote != null;
    public bool HasPinnedNotes => PinnedNotes.Count > 0;

    public string SearchText
    {
        get => _searchText;
        set
        {
            if (SetProperty(ref _searchText, value))
            {
                DebouncedApplyFilter();
            }
        }
    }

    public string StatusMessage
    {
        get => _statusMessage;
        set => SetProperty(ref _statusMessage, value);
    }

    public ICommand NewNoteCommand { get; }
    public ICommand DeleteNoteCommand { get; }
    public ICommand TogglePinCommand { get; }
    public ICommand SaveNoteCommand { get; }
    public ICommand CreateFolderCommand { get; }
    public ICommand DeleteFolderCommand { get; }
    public ICommand SelectFolderCommand { get; }
    public ICommand SelectTagCommand { get; }
    public ICommand ClearTagFilterCommand { get; }

    public NotesViewModel(INotesStorageService storageService)
    {
        _storageService = storageService ?? throw new ArgumentNullException(nameof(storageService));

        NewNoteCommand = new RelayCommand(() => CreateNewNote());
        DeleteNoteCommand = new RelayCommand(() => DeleteCurrentNote(), () => HasSelectedNote);
        TogglePinCommand = new RelayCommand(() => ToggleCurrentNotePin(), () => HasSelectedNote);
        SaveNoteCommand = new RelayCommand(async () => await FlushSaveAsync());
        CreateFolderCommand = new RelayCommand<string>(name => CreateFolder(name));
        DeleteFolderCommand = new RelayCommand<string>(id => DeleteFolder(id));
        SelectFolderCommand = new RelayCommand<NoteFolderViewModel>(folder => SelectedFolder = folder);
        SelectTagCommand = new RelayCommand<NoteTagViewModel>(tag => SelectedTag = SelectedTag == tag ? null : tag);
        ClearTagFilterCommand = new RelayCommand(() => SelectedTag = null);

        InitializeDefaultFolders();
        _ = LoadNotesAsync();
    }

    private void InitializeDefaultFolders()
    {
        Folders.Clear();
        Folders.Add(new NoteFolderViewModel { Id = "all", Name = "All Notes", Icon = "📝", IsSystem = true, IsSelected = true });
        Folders.Add(new NoteFolderViewModel { Id = "personal", Name = "Personal", Icon = "👤", IsSystem = false });
        Folders.Add(new NoteFolderViewModel { Id = "work", Name = "Work", Icon = "💼", IsSystem = false });
        Folders.Add(new NoteFolderViewModel { Id = "ideas", Name = "Ideas", Icon = "💡", IsSystem = false });
        Folders.Add(new NoteFolderViewModel { Id = "archive", Name = "Archive", Icon = "📦", IsSystem = true });
        Folders.Add(new NoteFolderViewModel { Id = "trash", Name = "Trash", Icon = "🗑️", IsSystem = true });

        _selectedFolder = Folders[0];
    }

    public async Task LoadNotesAsync()
    {
        try
        {
            var models = await _storageService.LoadNotesAsync();
            _allNotes.Clear();
            foreach (var model in models)
            {
                _allNotes.Add(new NoteItemViewModel(model, OnNoteModelChanged));
            }

            ApplyFilter();
            if (FilteredNotes.Count > 0 && SelectedNote == null)
            {
                SelectedNote = FilteredNotes[0];
            }
            StatusMessage = $"{_allNotes.Count} notes loaded";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Load error: {ex.Message}";
        }
    }

    public NoteItemViewModel CreateNewNote(string? targetFolderId = null, string? initialTitle = null, string? initialContent = null)
    {
        string folder = targetFolderId ?? SelectedFolder?.Id ?? "personal";
        if (folder == "all" || folder == "trash" || folder == "archive")
            folder = "personal";

        var item = new NoteItem
        {
            Id = Guid.NewGuid(),
            Title = string.IsNullOrWhiteSpace(initialTitle) ? "New Note" : initialTitle,
            Content = initialContent ?? "",
            FolderId = folder,
            Tags = SelectedTag != null ? [SelectedTag.Name] : [],
            IsPinned = false,
            CreatedAt = DateTime.UtcNow,
            ModifiedAt = DateTime.UtcNow
        };

        var vm = new NoteItemViewModel(item, OnNoteModelChanged);
        _allNotes.Insert(0, vm);
        ApplyFilter();
        SelectedNote = vm;
        OnNoteModelChanged();
        StatusMessage = "Created new note";
        return vm;
    }

    public void DeleteCurrentNote()
    {
        if (SelectedNote == null) return;
        var note = SelectedNote;

        if (note.FolderId == "trash")
        {
            _allNotes.Remove(note);
            StatusMessage = "Note deleted permanently";
        }
        else
        {
            note.FolderId = "trash";
            note.IsPinned = false;
            StatusMessage = "Note moved to Trash";
        }

        OnNoteModelChanged();
        ApplyFilter();
        SelectedNote = FilteredNotes.FirstOrDefault();
    }

    public void ToggleCurrentNotePin()
    {
        if (SelectedNote != null)
        {
            SelectedNote.TogglePin();
            ApplyFilter();
        }
    }

    public void CreateFolder(string? name)
    {
        if (string.IsNullOrWhiteSpace(name)) return;
        string id = name.Trim().ToLowerInvariant().Replace(" ", "-");
        if (!Folders.Any(f => f.Id == id))
        {
            var folder = new NoteFolderViewModel
            {
                Id = id,
                Name = name.Trim(),
                Icon = "📁",
                IsSystem = false
            };
            Folders.Insert(Folders.Count - 2, folder);
            SelectedFolder = folder;
        }
    }

    public void DeleteFolder(string? folderId)
    {
        if (string.IsNullOrEmpty(folderId)) return;
        var folder = Folders.FirstOrDefault(f => f.Id == folderId && !f.IsSystem);
        if (folder != null)
        {
            foreach (var note in _allNotes.Where(n => n.FolderId == folderId))
            {
                note.FolderId = "personal";
            }
            Folders.Remove(folder);
            SelectedFolder = Folders[0];
            OnNoteModelChanged();
        }
    }

    public void SelectNoteById(Guid id)
    {
        var note = _allNotes.FirstOrDefault(n => n.Id == id);
        if (note != null)
        {
            SelectedFolder = Folders.FirstOrDefault(f => f.Id == "all") ?? Folders[0];
            SearchText = string.Empty;
            ApplyFilter();
            SelectedNote = note;
        }
    }

    private void DebouncedApplyFilter()
    {
        _searchDebounceCts?.Cancel();
        _searchDebounceCts = new CancellationTokenSource();
        var token = _searchDebounceCts.Token;

        _ = Task.Run(async () =>
        {
            try
            {
                await Task.Delay(50, token).ConfigureAwait(false);
                if (!token.IsCancellationRequested)
                {
                    if (Avalonia.Threading.Dispatcher.UIThread.CheckAccess())
                    {
                        ApplyFilter();
                    }
                    else
                    {
                        Avalonia.Threading.Dispatcher.UIThread.Post(ApplyFilter);
                    }
                }
            }
            catch (OperationCanceledException) { }
        }, token);
    }

    public void ApplyFilter()
    {
        string currentFolderId = SelectedFolder?.Id ?? "all";
        string currentTag = SelectedTag?.Name?.ToLowerInvariant() ?? "";
        string query = SearchText.Trim().ToLowerInvariant();

        IEnumerable<NoteItemViewModel> queryable = _allNotes;

        if (currentFolderId == "trash")
        {
            queryable = queryable.Where(n => n.FolderId == "trash");
        }
        else if (currentFolderId == "archive")
        {
            queryable = queryable.Where(n => n.FolderId == "archive");
        }
        else if (currentFolderId == "all")
        {
            queryable = queryable.Where(n => n.FolderId != "trash" && n.FolderId != "archive");
        }
        else
        {
            queryable = queryable.Where(n => n.FolderId == currentFolderId);
        }

        if (!string.IsNullOrEmpty(currentTag))
        {
            queryable = queryable.Where(n => n.Tags.Any(t => t.Equals(currentTag, StringComparison.OrdinalIgnoreCase)));
        }

        if (!string.IsNullOrEmpty(query))
        {
            queryable = queryable.Where(n =>
                n.Title.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                n.Content.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                n.Tags.Any(t => t.Contains(query, StringComparison.OrdinalIgnoreCase)));
        }

        var list = queryable.ToList();

        var pinned = list.Where(n => n.IsPinned).OrderByDescending(n => n.ModifiedAt).ToList();
        var unpinned = list.Where(n => !n.IsPinned).OrderByDescending(n => n.ModifiedAt).ToList();

        PinnedNotes.Clear();
        foreach (var p in pinned) PinnedNotes.Add(p);

        UnpinnedNotes.Clear();
        foreach (var u in unpinned) UnpinnedNotes.Add(u);

        FilteredNotes.Clear();
        foreach (var p in pinned) FilteredNotes.Add(p);
        foreach (var u in unpinned) FilteredNotes.Add(u);

        OnPropertyChanged(nameof(HasPinnedNotes));

        foreach (var folder in Folders)
        {
            if (folder.Id == "trash") folder.NoteCount = _allNotes.Count(n => n.FolderId == "trash");
            else if (folder.Id == "archive") folder.NoteCount = _allNotes.Count(n => n.FolderId == "archive");
            else if (folder.Id == "all") folder.NoteCount = _allNotes.Count(n => n.FolderId != "trash" && n.FolderId != "archive");
            else folder.NoteCount = _allNotes.Count(n => n.FolderId == folder.Id);
        }

        var tagGroups = _allNotes
            .Where(n => n.FolderId != "trash")
            .SelectMany(n => n.Tags)
            .GroupBy(t => t.ToLowerInvariant())
            .Select(g => new NoteTagViewModel { Name = g.Key, Count = g.Count() })
            .OrderByDescending(t => t.Count)
            .ThenBy(t => t.Name)
            .ToList();

        Tags.Clear();
        foreach (var tag in tagGroups)
        {
            tag.IsSelected = SelectedTag?.Name == tag.Name;
            Tags.Add(tag);
        }

        if (SelectedNote != null && !FilteredNotes.Contains(SelectedNote))
        {
            SelectedNote = FilteredNotes.FirstOrDefault();
        }
    }

    private void OnNoteModelChanged()
    {
        _storageService.RequestAutoSave(_allNotes.Select(vm => vm.Model).ToList());
        StatusMessage = $"Saved {DateTime.Now:T}";
    }

    public async Task FlushSaveAsync()
    {
        await _storageService.SaveNotesAsync(_allNotes.Select(vm => vm.Model).ToList());
        StatusMessage = $"Manual save completed at {DateTime.Now:T}";
    }
}
