namespace Noctalia.Notes.Services;

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Noctalia.Notes.Models;

public interface INotesStorageService : IAsyncDisposable, IDisposable
{
    string StorageFilePath { get; }
    Task<NotesDocument> LoadAsync(CancellationToken cancellationToken = default);
    Task SaveAsync(NotesDocument document, CancellationToken cancellationToken = default);
    void QueueSave(NotesDocument document);
    Task FlushAsync(CancellationToken cancellationToken = default);
    Task<List<NoteItem>> LoadNotesAsync(CancellationToken cancellationToken = default);
    Task SaveNotesAsync(List<NoteItem> notes, CancellationToken cancellationToken = default);
    void RequestAutoSave(List<NoteItem> notes);
}

public sealed class NotesStorageService : INotesStorageService
{
    private readonly string _filePath;
    private readonly string _directoryPath;
    private readonly SemaphoreSlim _fileLock = new(1, 1);
    private readonly int _debounceMilliseconds;

    private CancellationTokenSource? _debounceCts;
    private NotesDocument? _pendingDocument;
    private NotesDocument? _lastLoadedDocument;
    private bool _isDisposed;

    public string StorageFilePath => _filePath;

    public NotesStorageService(string? customPath = null, int debounceMilliseconds = 300)
    {
        _debounceMilliseconds = debounceMilliseconds;

        if (!string.IsNullOrWhiteSpace(customPath))
        {
            _filePath = Path.GetFullPath(customPath);
        }
        else
        {
            string configDir = Environment.GetEnvironmentVariable("XDG_CONFIG_HOME") ??
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".config");
            _filePath = Path.Combine(configDir, "noctalia", "notes", "notes.json");
        }

        _directoryPath = Path.GetDirectoryName(_filePath) ?? AppContext.BaseDirectory;
    }

    public async Task<NotesDocument> LoadAsync(CancellationToken cancellationToken = default)
    {
        await _fileLock.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            if (!File.Exists(_filePath))
            {
                var seedDoc = CreateSeedDocument();
                await WriteDocumentInternalAsync(seedDoc, cancellationToken).ConfigureAwait(false);
                _lastLoadedDocument = seedDoc;
                return seedDoc;
            }

            try
            {
                byte[] bytes = await File.ReadAllBytesAsync(_filePath, cancellationToken).ConfigureAwait(false);
                var doc = JsonSerializer.Deserialize(bytes, NotesJsonContext.Default.NotesDocument);
                if (doc != null)
                {
                    EnsureDefaultFolders(doc);
                    _lastLoadedDocument = doc;
                    return doc;
                }
            }
            catch (Exception ex) when (ex is JsonException or FormatException or IOException)
            {
                // Corrupted file recovery: backup corrupt file and restore seed
                string corruptBackup = $"{_filePath}.corrupt.{DateTime.UtcNow:yyyyMMddHHmmss}";
                try
                {
                    if (File.Exists(_filePath))
                    {
                        File.Move(_filePath, corruptBackup, overwrite: true);
                    }
                }
                catch { /* Ignore backup move failure */ }

                var seedDoc = CreateSeedDocument();
                await WriteDocumentInternalAsync(seedDoc, cancellationToken).ConfigureAwait(false);
                _lastLoadedDocument = seedDoc;
                return seedDoc;
            }

            var fallbackDoc = CreateSeedDocument();
            _lastLoadedDocument = fallbackDoc;
            return fallbackDoc;
        }
        finally
        {
            _fileLock.Release();
        }
    }

    public async Task<List<NoteItem>> LoadNotesAsync(CancellationToken cancellationToken = default)
    {
        var doc = await LoadAsync(cancellationToken).ConfigureAwait(false);
        return doc.Notes;
    }

    public async Task SaveAsync(NotesDocument document, CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(_isDisposed, this);
        CancelPendingDebounce();

        await _fileLock.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            await WriteDocumentInternalAsync(document, cancellationToken).ConfigureAwait(false);
            _lastLoadedDocument = document;
        }
        finally
        {
            _fileLock.Release();
        }
    }

    public async Task SaveNotesAsync(List<NoteItem> notes, CancellationToken cancellationToken = default)
    {
        var doc = _lastLoadedDocument ?? new NotesDocument { Folders = NoteFolder.CreateDefaultFolders() };
        doc.Notes = notes;
        await SaveAsync(doc, cancellationToken).ConfigureAwait(false);
    }

    public void QueueSave(NotesDocument document)
    {
        if (_isDisposed) return;

        lock (_fileLock)
        {
            _pendingDocument = document;
            _debounceCts?.Cancel();
            _debounceCts?.Dispose();
            _debounceCts = new CancellationTokenSource();
            var token = _debounceCts.Token;

            _ = Task.Run(async () =>
            {
                try
                {
                    await Task.Delay(_debounceMilliseconds, token).ConfigureAwait(false);
                    if (!token.IsCancellationRequested && _pendingDocument != null)
                    {
                        NotesDocument docToSave;
                        lock (_fileLock)
                        {
                            docToSave = _pendingDocument;
                            _pendingDocument = null;
                        }
                        await SaveAsync(docToSave, CancellationToken.None).ConfigureAwait(false);
                    }
                }
                catch (OperationCanceledException) { }
                catch (Exception) { }
            }, token);
        }
    }

    public void RequestAutoSave(List<NoteItem> notes)
    {
        var doc = _lastLoadedDocument ?? new NotesDocument { Folders = NoteFolder.CreateDefaultFolders() };
        doc.Notes = notes;
        QueueSave(doc);
    }

    public async Task FlushAsync(CancellationToken cancellationToken = default)
    {
        NotesDocument? docToFlush = null;
        lock (_fileLock)
        {
            if (_pendingDocument != null)
            {
                docToFlush = _pendingDocument;
                _pendingDocument = null;
                CancelPendingDebounce();
            }
        }

        if (docToFlush != null)
        {
            await SaveAsync(docToFlush, cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task WriteDocumentInternalAsync(NotesDocument document, CancellationToken cancellationToken)
    {
        if (!Directory.Exists(_directoryPath))
        {
            Directory.CreateDirectory(_directoryPath);
        }

        document.LastSavedAt = DateTime.UtcNow;
        byte[] jsonBytes = JsonSerializer.SerializeToUtf8Bytes(document, NotesJsonContext.Default.NotesDocument);

        string tempFile = Path.Combine(_directoryPath, $"notes_{Guid.NewGuid():N}.tmp");
        try
        {
            await using (var fileStream = new FileStream(
                tempFile,
                FileMode.CreateNew,
                FileAccess.Write,
                FileShare.None,
                bufferSize: 4096,
                FileOptions.WriteThrough | FileOptions.Asynchronous))
            {
                await fileStream.WriteAsync(jsonBytes, cancellationToken).ConfigureAwait(false);
                await fileStream.FlushAsync(cancellationToken).ConfigureAwait(false);
            }

            // POSIX atomic rename replace
            File.Move(tempFile, _filePath, overwrite: true);
        }
        finally
        {
            if (File.Exists(tempFile))
            {
                try { File.Delete(tempFile); } catch { }
            }
        }
    }

    private static void EnsureDefaultFolders(NotesDocument doc)
    {
        doc.Folders ??= [];
        var defaults = NoteFolder.CreateDefaultFolders();
        foreach (var def in defaults)
        {
            if (!doc.Folders.Exists(f => f.Id == def.Id))
            {
                doc.Folders.Add(def);
            }
        }
    }

    public static NotesDocument CreateSeedDocument()
    {
        var doc = new NotesDocument
        {
            Version = 1,
            LastSavedAt = DateTime.UtcNow,
            Folders = NoteFolder.CreateDefaultFolders(),
            Notes =
            [
                new NoteItem
                {
                    Id = Guid.NewGuid(),
                    Title = "Welcome to Noctalia Notes",
                    FolderId = "personal",
                    Tags = ["welcome", "noctalia", "quickstart"],
                    IsPinned = true,
                    CreatedAt = DateTime.UtcNow.AddHours(-3),
                    ModifiedAt = DateTime.UtcNow.AddHours(-1),
                    Content = """
                    # Welcome to Noctalia Notes 📒

                    **Noctalia Notes** is a high-performance, Native AOT compiled note-taking workstation built natively for the Noctalia Wayland shell.

                    ## Key Features
                    - 🚀 **Native AOT Performance**: Sub-20ms startup and zero GC memory footprint under editing load.
                    - 📂 **Spatial Organization**: Smart folders, custom notebooks, and multi-tag chip categorization (`#ideas`, `#work`).
                    - 📌 **Note Pinning**: Pin your most important notes to the top of your list.
                    - 🔍 **Live Search**: Instant debounced search filtering across titles, tags, and body content.
                    - ✍️ **Markdown Engine**: Live dual-mode editing and rendered preview with code highlighting, quotes, lists, and tables.
                    - 💾 **Safe Auto-Save**: Atomic debounced 300ms persistence preventing data corruption.

                    > *"Simplicity is prerequisite for reliability."* — Edsger W. Dijkstra
                    """
                },
                new NoteItem
                {
                    Id = Guid.NewGuid(),
                    Title = "Wayland & Native AOT Architecture",
                    FolderId = "work",
                    Tags = ["wayland", "dotnet", "aot", "performance"],
                    IsPinned = true,
                    CreatedAt = DateTime.UtcNow.AddDays(-1),
                    ModifiedAt = DateTime.UtcNow.AddHours(-2),
                    Content = """
                    # Noctalia Wayland & AOT Architecture

                    Noctalia applications bypass traditional desktop bottlenecks using pure Wayland protocols:

                    ### Architectural Highlights
                    1. **DMA-BUF Swapchains**: GPU zero-copy buffer sharing (`UseDmabufSwapchain = true`).
                    2. **SceneFX Blur**: Transparent surfaces offload background blur directly to the Umbriel compositor.
                    3. **Workstation GC**: Low-latency garbage collection tuning with strict memory limits.

                    ```csharp
                    public static AppBuilder BuildAvaloniaApp()
                        => AppBuilder.Configure<App>()
                            .UsePlatformDetect()
                            .UseNoctaliaWayland()
                            .WithInterFont()
                            .LogToTrace();
                    ```

                    ### Shortcuts
                    - `Ctrl+N`: Create New Note
                    - `Ctrl+F`: Focus Search Bar
                    - `Ctrl+P`: Toggle Note Pin Status
                    - `Ctrl+D`: Delete Note / Move to Trash
                    - `Ctrl+S`: Instant Save / Flush
                    """
                },
                new NoteItem
                {
                    Id = Guid.NewGuid(),
                    Title = "Markdown Cheat Sheet & Formatting",
                    FolderId = "ideas",
                    Tags = ["markdown", "cheatsheet", "formatting"],
                    IsPinned = false,
                    CreatedAt = DateTime.UtcNow.AddDays(-2),
                    ModifiedAt = DateTime.UtcNow.AddDays(-1),
                    Content = """
                    # Markdown Cheat Sheet

                    Test your Markdown formatting capabilities in Noctalia Notes!

                    ## Text Formatting
                    - **Bold text** with `**bold**` or `__bold__`
                    - *Italic text* with `*italic*` or `_italic_`
                    - Inline `code snippets` with backticks
                    - [Noctalia GitHub Repository](https://github.com/noctalia-desktop)

                    ## Blockquotes
                    > High performance Wayland desktop applications built with .NET 10.

                    ## Lists
                    1. First ordered item
                    2. Second ordered item
                    3. Third ordered item

                    - Bullet point A
                    - Bullet point B
                    - Bullet point C

                    ---
                    *Enjoy writing in Noctalia Notes!*
                    """
                }
            ]
        };

        return doc;
    }

    private void CancelPendingDebounce()
    {
        _debounceCts?.Cancel();
        _debounceCts?.Dispose();
        _debounceCts = null;
    }

    public void Dispose()
    {
        if (_isDisposed) return;
        _isDisposed = true;
        CancelPendingDebounce();
        _fileLock.Dispose();
    }

    public async ValueTask DisposeAsync()
    {
        if (_isDisposed) return;
        await FlushAsync().ConfigureAwait(false);
        Dispose();
    }
}
