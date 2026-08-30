namespace Noctalia.Tests.Unit;

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Noctalia.Notes.Models;
using Noctalia.Notes.Services;
using Noctalia.Notes.ViewModels;
using Xunit;

public class F21_NoctaliaNotesTests
{
    #region Tier 1: Feature Coverage (Unit & Functional Tests)

    [Fact]
    public void T1_F21_01_NoteItemCreation_DefaultPropertiesAndIdentifiers()
    {
        // Arrange & Act
        var note = new NoteItem
        {
            Title = "Release Roadmap",
            Content = "Ship Noctalia v5.0 on Wayland."
        };

        // Assert
        Assert.NotEqual(Guid.Empty, note.Id);
        Assert.Equal("personal", note.FolderId);
        Assert.False(note.IsPinned);
        Assert.Empty(note.Tags);
        Assert.Equal("Release Roadmap", note.DisplayTitle);
        Assert.Equal("Ship Noctalia v5.0 on Wayland.", note.Snippet);
        Assert.True((DateTime.UtcNow - note.CreatedAt).TotalSeconds < 10);
        Assert.True((DateTime.UtcNow - note.ModifiedAt).TotalSeconds < 10);
    }

    [Fact]
    public void T1_F21_02_TitleExtraction_FromHeadingAndFirstBodyLine()
    {
        // Case 1: Heading Level 1
        var note1 = new NoteItem { Content = "# Architecture Overview\nSystem components and IPC." };
        string title1 = ExtractTitle(note1.Content);
        Assert.Equal("Architecture Overview", title1);

        // Case 2: Heading Level 2 with formatting
        var note2 = new NoteItem { Content = "## **Quickstart Guide**\n1. Clone repo\n2. Run dotnet build" };
        string title2 = ExtractTitle(note2.Content);
        Assert.Equal("**Quickstart Guide**", title2);

        // Case 3: Plain text first line
        var note3 = new NoteItem { Content = "Meeting Minutes 2026-08-25\nAttendees: Alice, Bob, Charlie" };
        string title3 = ExtractTitle(note3.Content);
        Assert.Equal("Meeting Minutes 2026-08-25", title3);

        // Case 4: Multiple leading blank lines and hash markers
        var note4 = new NoteItem { Content = "\n\n\r\n### Deep Dive into DMA-BUF\nZero-copy texture sharing." };
        string title4 = ExtractTitle(note4.Content);
        Assert.Equal("Deep Dive into DMA-BUF", title4);

        static string ExtractTitle(string content)
        {
            if (string.IsNullOrWhiteSpace(content)) return "Untitled Note";
            var lines = content.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries);
            foreach (var line in lines)
            {
                var trimmed = line.Trim();
                if (trimmed.StartsWith('#'))
                {
                    trimmed = trimmed.TrimStart('#').Trim();
                }
                if (!string.IsNullOrWhiteSpace(trimmed))
                {
                    return trimmed.Length > 80 ? trimmed[..77] + "..." : trimmed;
                }
            }
            return "Untitled Note";
        }
    }

    [Fact]
    public void T1_F21_03_FolderAssignment_StandardFoldersAndNoteCounts()
    {
        // Arrange
        var folders = NoteFolder.CreateDefaultFolders();
        var notes = new List<NoteItem>
        {
            new() { Title = "Note 1", FolderId = "personal" },
            new() { Title = "Note 2", FolderId = "personal" },
            new() { Title = "Note 3", FolderId = "work" },
            new() { Title = "Note 4", FolderId = "ideas" },
            new() { Title = "Note 5", FolderId = "trash" }
        };

        // Act & Assert
        Assert.Equal(6, folders.Count); // All, Personal, Work, Ideas, Archive, Trash

        int allCount = notes.Count(n => n.FolderId != "trash" && n.FolderId != "archive");
        int personalCount = notes.Count(n => n.FolderId == "personal");
        int workCount = notes.Count(n => n.FolderId == "work");
        int ideasCount = notes.Count(n => n.FolderId == "ideas");
        int archiveCount = notes.Count(n => n.FolderId == "archive");
        int trashCount = notes.Count(n => n.FolderId == "trash");

        Assert.Equal(4, allCount);
        Assert.Equal(2, personalCount);
        Assert.Equal(1, workCount);
        Assert.Equal(1, ideasCount);
        Assert.Equal(0, archiveCount);
        Assert.Equal(1, trashCount);

        // Move Note 1 from personal to work
        notes[0].FolderId = "work";
        Assert.Equal(2, notes.Count(n => n.FolderId == "work"));
        Assert.Equal(1, notes.Count(n => n.FolderId == "personal"));
    }

    [Fact]
    public void T1_F21_04_TagManagement_AddRemoveAndHashtagExtraction()
    {
        // Arrange
        var note = new NoteItem
        {
            Title = "Sprint Planning",
            Content = "Discussion on #wayland protocol and #performance tuning for #release-v5.",
            Tags = ["sprint", "meeting"]
        };

        // Act: Add & Remove explicit tags
        note.Tags.Add("urgent");
        Assert.Equal(3, note.Tags.Count);
        Assert.Contains("urgent", note.Tags);

        note.Tags.Remove("meeting");
        Assert.Equal(2, note.Tags.Count);
        Assert.DoesNotContain("meeting", note.Tags);

        // Act: Extract hashtags from content
        var matches = Regex.Matches(note.Content, @"#([a-zA-Z0-9_\-]+)");
        var extractedTags = matches.Select(m => m.Groups[1].Value.ToLowerInvariant()).ToList();

        // Assert
        Assert.Equal(3, extractedTags.Count);
        Assert.Contains("wayland", extractedTags);
        Assert.Contains("performance", extractedTags);
        Assert.Contains("release-v5", extractedTags);
    }

    [Fact]
    public void T1_F21_05_NotePinning_PrioritizedOrderingAndSorting()
    {
        // Arrange
        var now = DateTime.UtcNow;
        var notes = new List<NoteItem>
        {
            new() { Title = "Normal Note Old", IsPinned = false, ModifiedAt = now.AddHours(-10) },
            new() { Title = "Normal Note Recent", IsPinned = false, ModifiedAt = now.AddHours(-1) },
            new() { Title = "Pinned Note Old", IsPinned = true, ModifiedAt = now.AddHours(-8) },
            new() { Title = "Pinned Note Recent", IsPinned = true, ModifiedAt = now.AddMinutes(-30) }
        };

        // Act: Apply standard pinned-first, modified-date descending sort
        var sorted = notes
            .OrderByDescending(n => n.IsPinned)
            .ThenByDescending(n => n.ModifiedAt)
            .ToList();

        // Assert
        Assert.Equal("Pinned Note Recent", sorted[0].Title);
        Assert.Equal("Pinned Note Old", sorted[1].Title);
        Assert.Equal("Normal Note Recent", sorted[2].Title);
        Assert.Equal("Normal Note Old", sorted[3].Title);

        // Toggle pin state
        sorted[2].IsPinned = true; // Pin "Normal Note Recent"
        var reSorted = notes
            .OrderByDescending(n => n.IsPinned)
            .ThenByDescending(n => n.ModifiedAt)
            .ToList();

        Assert.Equal("Pinned Note Recent", reSorted[0].Title);
        Assert.Equal("Normal Note Recent", reSorted[1].Title);
        Assert.Equal("Pinned Note Old", reSorted[2].Title);
        Assert.Equal("Normal Note Old", reSorted[3].Title);
    }

    [Fact]
    public void T1_F21_06_SearchFiltering_MatchesTitleContentAndTags()
    {
        // Arrange
        var notes = new List<NoteItem>
        {
            new() { Title = "Wayland Compositor Integration", Content = "Uses DMA-BUF for zero-copy.", Tags = ["gpu", "wayland"] },
            new() { Title = "Native AOT Trimming", Content = "Ensure rd.xml contains preserved types.", Tags = ["dotnet", "aot"] },
            new() { Title = "Matugen Theming Engine", Content = "Parses colors.json with zero allocations.", Tags = ["ui", "theme"] },
            new() { Title = "Shopping List", Content = "Milk, Eggs, Bread", Tags = ["personal"] }
        };

        // Search by Title
        string q1 = "Wayland";
        var res1 = notes.Where(n => MatchesQuery(n, q1)).ToList();
        Assert.Single(res1);
        Assert.Equal("Wayland Compositor Integration", res1[0].Title);

        // Search by Content
        string q2 = "zero allocations";
        var res2 = notes.Where(n => MatchesQuery(n, q2)).ToList();
        Assert.Single(res2);
        Assert.Equal("Matugen Theming Engine", res2[0].Title);

        // Search by Tag
        string q3 = "aot";
        var res3 = notes.Where(n => MatchesQuery(n, q3)).ToList();
        Assert.Single(res3);
        Assert.Equal("Native AOT Trimming", res3[0].Title);

        // Case Insensitive Query
        string q4 = "dma-buf";
        var res4 = notes.Where(n => MatchesQuery(n, q4)).ToList();
        Assert.Single(res4);
        Assert.Equal("Wayland Compositor Integration", res4[0].Title);

        // Search non-existent
        string q5 = "UnmatchedQuery404";
        var res5 = notes.Where(n => MatchesQuery(n, q5)).ToList();
        Assert.Empty(res5);

        static bool MatchesQuery(NoteItem note, string query)
        {
            if (string.IsNullOrWhiteSpace(query)) return true;
            return note.Title.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                   note.Content.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                   note.Tags.Any(t => t.Contains(query, StringComparison.OrdinalIgnoreCase));
        }
    }

    #endregion

    #region Tier 2: Boundary & Corner Cases

    [Fact]
    public void T2_F21_01_EmptyAndWhitespaceNotes_SafeFallbacks()
    {
        // Case 1: Null or empty content
        var emptyNote = new NoteItem { Title = "", Content = "" };
        Assert.Equal("Untitled Note", emptyNote.DisplayTitle);
        Assert.Equal("No additional text", emptyNote.Snippet);
        Assert.Equal(0, emptyNote.WordCount);
        Assert.Equal(0, emptyNote.CharacterCount);

        // Case 2: Whitespace and newline content
        var wsNote = new NoteItem { Title = "   ", Content = "\t\r\n   \n\r\n" };
        Assert.Equal("Untitled Note", wsNote.DisplayTitle);
        Assert.Equal("No additional text", wsNote.Snippet);
        Assert.Equal(0, wsNote.WordCount);
        Assert.Equal(9, wsNote.CharacterCount);

        // Case 3: Clone resilience
        var cloned = emptyNote.Clone();
        Assert.Equal(emptyNote.Id, cloned.Id);
        Assert.Equal(emptyNote.DisplayTitle, cloned.DisplayTitle);
    }

    [Fact]
    public void T2_F21_02_SearchSpecialCharacters_RegexMetaCharactersAndEmoji()
    {
        // Arrange
        var notes = new List<NoteItem>
        {
            new() { Title = "[Bug] Crash on startup (*.log)", Content = "Check /var/log/noctalia/*.log for $ERROR + {stack}" },
            new() { Title = "Regex Guide: ^[a-z]+$", Content = "Escaping \\d and \\w symbols." },
            new() { Title = "🚀 Launch Note 💡", Content = "Emoji support in Wayland titles 🎨" }
        };

        // Act & Assert Regex Metacharacters without throwing regex syntax exceptions
        Assert.True(LiteralSearch(notes[0], "[Bug]"));
        Assert.True(LiteralSearch(notes[0], "(*.log)"));
        Assert.True(LiteralSearch(notes[0], "$ERROR"));
        Assert.True(LiteralSearch(notes[0], "{stack}"));
        Assert.True(LiteralSearch(notes[1], "^[a-z]+$"));
        Assert.True(LiteralSearch(notes[1], "\\d"));
        Assert.True(LiteralSearch(notes[2], "🚀"));
        Assert.True(LiteralSearch(notes[2], "🎨"));

        static bool LiteralSearch(NoteItem note, string query)
        {
            return note.Title.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                   note.Content.Contains(query, StringComparison.OrdinalIgnoreCase);
        }
    }

    [Fact]
    public async Task T2_F21_03_RapidDebouncedAutoSave_BurstCoalescence()
    {
        // Arrange
        string tempFile = Path.Combine(Path.GetTempPath(), $"noctalia_debounce_{Guid.NewGuid():N}.json");
        try
        {
            var storage = new NotesStorageService(tempFile, debounceMilliseconds: 100);
            var doc = NotesStorageService.CreateSeedDocument();

            // Act: Trigger 30 rapid save requests within 30ms (simulating typing burst)
            for (int i = 0; i < 30; i++)
            {
                doc.Notes[0].Content = $"Rapid edit version {i}";
                storage.QueueSave(doc);
                await Task.Delay(1);
            }

            // Flush pending debounced write
            await storage.FlushAsync();

            // Assert: Exactly the latest state is on disk
            Assert.True(File.Exists(tempFile));
            var loaded = await storage.LoadAsync();
            Assert.Equal("Rapid edit version 29", loaded.Notes[0].Content);

            await storage.DisposeAsync();
        }
        finally
        {
            if (File.Exists(tempFile)) File.Delete(tempFile);
        }
    }

    [Fact]
    public void T2_F21_04_NonExistentFolderFallback_GracefulRecovery()
    {
        // Arrange
        var standardFolders = NoteFolder.CreateDefaultFolders();
        var notes = new List<NoteItem>
        {
            new() { Title = "Orphan Note 1", FolderId = "deleted_folder_999" },
            new() { Title = "Orphan Note 2", FolderId = string.Empty },
            new() { Title = "Valid Note", FolderId = "work" }
        };

        // Act: Normalize folder assignments against existing folder roster
        foreach (var note in notes)
        {
            if (string.IsNullOrWhiteSpace(note.FolderId) || !standardFolders.Any(f => f.Id == note.FolderId))
            {
                note.FolderId = "personal"; // Graceful fallback
            }
        }

        // Assert
        Assert.Equal("personal", notes[0].FolderId);
        Assert.Equal("personal", notes[1].FolderId);
        Assert.Equal("work", notes[2].FolderId);
    }

    [Fact]
    public async Task T2_F21_05_CorruptedJsonFile_AutomatedBackupAndSeedRecovery()
    {
        // Arrange: Write corrupted JSON to target storage file
        string tempDir = Path.Combine(Path.GetTempPath(), $"noctalia_corrupt_test_{Guid.NewGuid():N}");
        Directory.CreateDirectory(tempDir);
        string filePath = Path.Combine(tempDir, "notes.json");

        try
        {
            await File.WriteAllTextAsync(filePath, "{ \"version\": 1, \"notes\": [ { \"id\": \"invalid-truncated-json");

            // Act: Storage service loads corrupt file
            var storage = new NotesStorageService(filePath, debounceMilliseconds: 50);
            var doc = await storage.LoadAsync();

            // Assert: Document recovered with seed notes and did not crash
            Assert.NotNull(doc);
            Assert.NotEmpty(doc.Notes);
            Assert.NotEmpty(doc.Folders);

            // Verify backup file was created
            var backupFiles = Directory.GetFiles(tempDir, "notes.json.corrupt.*");
            Assert.Single(backupFiles);

            await storage.DisposeAsync();
        }
        finally
        {
            if (Directory.Exists(tempDir)) Directory.Delete(tempDir, recursive: true);
        }
    }

    #endregion

    #region Tier 3: ViewModel Reactivity & Markdown Parsing

    [Fact]
    public void T3_F21_01_ViewModelReactivity_PropertyChangedAndFilterUpdates()
    {
        // Arrange
        var note = new NoteItem
        {
            Title = "Original Title",
            Content = "# Updated Title\nUpdated note content with five words."
        };

        var vm = new NoteItemViewModel(note);
        bool propChanged = false;
        vm.PropertyChanged += (s, e) =>
        {
            if (e.PropertyName == nameof(NoteItemViewModel.Title)) propChanged = true;
        };

        // Act
        vm.Title = "Updated Title";

        // Assert
        Assert.True(propChanged);
        Assert.Equal("Updated Title", vm.Title);
        Assert.Equal("Updated Title", vm.DisplayTitle);
        Assert.Equal(8, vm.WordCount);
        Assert.Equal(53, vm.CharCount);
        Assert.Equal("Updated Title", vm.PreviewSnippet);
    }

    [Fact]
    public void T3_F21_02_MarkdownEngine_AstHierarchyAndInlineParsing()
    {
        // Arrange
        string markdown = """
        # Noctalia Platform Notes

        This is a **bold statement** and *italic style* with `inline code` and [Web Link](https://noctalia.org).

        ```csharp
        int answer = 42;
        ```

        > Simplicity is prerequisite for reliability.

        - [ ] Open task item
        - [x] Completed task item

        1. First step
        2. Second step

        ---
        """;

        // Act
        var doc = MarkdownEngine.Instance.Parse(markdown);

        // Assert Blocks
        Assert.NotNull(doc);
        Assert.True(doc.Blocks.Count >= 7);

        // 1. HeadingBlock
        Assert.IsType<HeadingBlock>(doc.Blocks[0]);
        var heading = (HeadingBlock)doc.Blocks[0];
        Assert.Equal(1, heading.Level);
        Assert.Equal("Noctalia Platform Notes", heading.RawText);

        // 2. ParagraphBlock with Inlines
        Assert.IsType<ParagraphBlock>(doc.Blocks[1]);
        var para = (ParagraphBlock)doc.Blocks[1];
        Assert.Contains(para.Inlines, i => i is BoldInline);
        Assert.Contains(para.Inlines, i => i is ItalicInline);
        Assert.Contains(para.Inlines, i => i is InlineCodeInline);
        Assert.Contains(para.Inlines, i => i is LinkInline);

        // 3. CodeBlock
        Assert.IsType<CodeBlock>(doc.Blocks[2]);
        var code = (CodeBlock)doc.Blocks[2];
        Assert.Equal("csharp", code.Language);
        Assert.Contains("int answer = 42;", code.Code);

        // 4. BlockquoteBlock
        Assert.IsType<BlockquoteBlock>(doc.Blocks[3]);
        var quote = (BlockquoteBlock)doc.Blocks[3];
        Assert.Contains("Simplicity is prerequisite for reliability.", quote.RawText);

        // 5. Task List Block
        Assert.IsType<ListBlock>(doc.Blocks[4]);
        var taskList = (ListBlock)doc.Blocks[4];
        Assert.False(taskList.IsOrdered);
        Assert.Equal(2, taskList.Items.Count);
        Assert.False(taskList.Items[0].IsChecked);
        Assert.True(taskList.Items[1].IsChecked);

        // 6. Ordered List Block
        Assert.IsType<ListBlock>(doc.Blocks[5]);
        var orderedList = (ListBlock)doc.Blocks[5];
        Assert.True(orderedList.IsOrdered);
        Assert.Equal(2, orderedList.Items.Count);
        Assert.Equal(1, orderedList.Items[0].Number);
        Assert.Equal(2, orderedList.Items[1].Number);

        // 7. HorizontalRuleBlock
        Assert.IsType<HorizontalRuleBlock>(doc.Blocks[6]);
    }

    [Fact]
    public void T3_F21_03_WordAndCharCount_UnicodeAndMultiLingualAccuracy()
    {
        // Latin
        var noteLatin = new NoteItem { Content = "The quick brown fox jumps over the lazy dog." };
        Assert.Equal(9, noteLatin.WordCount);
        Assert.Equal(44, noteLatin.CharacterCount);

        // Multi-lingual French
        var noteFr = new NoteItem { Content = "Éléphant dans la forêt après le café." };
        Assert.Equal(7, noteFr.WordCount);
        Assert.Equal(37, noteFr.CharacterCount);

        // Cyrillic
        var noteRu = new NoteItem { Content = "Высокопроизводительный рабочий стол Wayland." };
        Assert.Equal(4, noteRu.WordCount);

        // CJK Japanese Characters
        var noteJp = new NoteItem { Content = "日本語のノート作成と保存テスト" };
        Assert.Equal(15, noteJp.CharacterCount);

        // Mixed with Emoji and punctuation
        var noteEmoji = new NoteItem { Content = "🚀 Noctalia 5.0 #wayland — Native AOT ready!" };
        Assert.Equal(7, noteEmoji.WordCount);

        // Whitespace tab formatting
        var noteWs = new NoteItem { Content = "Line1\t\tWord2\n\n\nWord3   Word4" };
        Assert.Equal(4, noteWs.WordCount);
    }

    [Fact]
    public void T3_F21_04_MarkdownFormattingToolbar_WrapAndInsertActions()
    {
        var editorVm = new NoteEditorViewModel();

        string text1 = "Hello World";
        string bold = editorVm.ApplyFormatting(text1, 6, 11, "**", "**", "bold", out int start1, out int end1);
        Assert.Equal("Hello **World**", bold);
        Assert.Equal(8, start1);
        Assert.Equal(13, end1);

        string text2 = "Important Note";
        string italic = editorVm.ApplyFormatting(text2, 0, 9, "*", "*", "italic", out int start2, out int end2);
        Assert.Equal("*Important* Note", italic);

        string text3 = "Line of code";
        string heading = editorVm.ApplyLinePrefix(text3, 0, "# ", out int caret3);
        Assert.Equal("# Line of code", heading);
        Assert.Equal(2, caret3);

        string text4 = "A famous quote";
        string quote = editorVm.ApplyLinePrefix(text4, 0, "> ", out int caret4);
        Assert.Equal("> A famous quote", quote);
        Assert.Equal(2, caret4);
    }

    [Fact]
    public void T3_F21_05_ViewModeStateTransitions_EditPreviewSplit()
    {
        var editorVm = new NoteEditorViewModel();
        Assert.Equal(NoteEditorMode.Edit, editorVm.Mode);
        Assert.True(editorVm.IsEditMode);
        Assert.False(editorVm.IsSplitMode);
        Assert.False(editorVm.IsPreviewMode);

        editorVm.SetMode(NoteEditorMode.Split);
        Assert.Equal(NoteEditorMode.Split, editorVm.Mode);
        Assert.False(editorVm.IsEditMode);
        Assert.True(editorVm.IsSplitMode);
        Assert.False(editorVm.IsPreviewMode);

        editorVm.SetMode(NoteEditorMode.Preview);
        Assert.Equal(NoteEditorMode.Preview, editorVm.Mode);
        Assert.False(editorVm.IsEditMode);
        Assert.False(editorVm.IsSplitMode);
        Assert.True(editorVm.IsPreviewMode);
    }

    #endregion

    #region Tier 4: End-to-End Notes Lifecycle Simulation

    [Fact]
    public async Task T4_F21_01_EndToEndNotesLifecycle_DiskPersistenceAndStateRecovery()
    {
        // Arrange: Setup isolated environment
        string tempDir = Path.Combine(Path.GetTempPath(), $"noctalia_e2e_notes_{Guid.NewGuid():N}");
        Directory.CreateDirectory(tempDir);
        string storagePath = Path.Combine(tempDir, "notes.json");

        try
        {
            // 1. First Boot: Initialize storage and verify default seeds
            var storage1 = new NotesStorageService(storagePath, debounceMilliseconds: 50);
            var doc1 = await storage1.LoadAsync();
            Assert.Equal(3, doc1.Notes.Count);
            Assert.Equal(6, doc1.Folders.Count);

            // 2. User Creates 3 Notes across different folders
            var noteA = new NoteItem
            {
                Title = "Personal Goal 2026",
                FolderId = "personal",
                Tags = ["goals", "life"],
                IsPinned = false,
                Content = "# Personal Goals\n1. Run marathon\n2. Learn Rust and Zig."
            };
            var noteB = new NoteItem
            {
                Title = "Work Architecture RFC",
                FolderId = "work",
                Tags = ["architecture", "wayland"],
                IsPinned = true,
                Content = "# RFC: DMA-BUF Swapchain Integration\nZero-copy texture sharing specification."
            };
            var noteC = new NoteItem
            {
                Title = "Startup Ideas",
                FolderId = "ideas",
                Tags = ["startup", "ideas"],
                IsPinned = false,
                Content = "# Next Gen Wayland Shell\nUltra-lightweight C# desktop."
            };

            doc1.Notes.Add(noteA);
            doc1.Notes.Add(noteB);
            doc1.Notes.Add(noteC);

            // 3. User performs search
            var searchMatches = doc1.Notes
                .Where(n => n.Title.Contains("RFC", StringComparison.OrdinalIgnoreCase) ||
                            n.Tags.Contains("architecture"))
                .ToList();
            Assert.Single(searchMatches);
            Assert.Equal("Work Architecture RFC", searchMatches[0].Title);

            // 4. Pin noteA as well
            noteA.IsPinned = true;
            noteA.Content += "\n3. Contribute to Noctalia Desktop.";
            noteA.ModifiedAt = DateTime.UtcNow;

            // 5. Persist document and dispose (simulate application exit)
            await storage1.SaveAsync(doc1);
            await storage1.DisposeAsync();

            Assert.True(File.Exists(storagePath));
            Assert.True(new FileInfo(storagePath).Length > 0);

            // 6. Second Boot: Cold Launch new Storage Service from disk
            var storage2 = new NotesStorageService(storagePath, debounceMilliseconds: 50);
            var doc2 = await storage2.LoadAsync();

            // 7. Verify 100% State Recovery
            Assert.Equal(6, doc2.Notes.Count);
            Assert.Equal(6, doc2.Folders.Count);

            var loadedNoteA = doc2.Notes.FirstOrDefault(n => n.Id == noteA.Id);
            Assert.NotNull(loadedNoteA);
            Assert.Equal("Personal Goal 2026", loadedNoteA.Title);
            Assert.True(loadedNoteA.IsPinned);
            Assert.Equal("personal", loadedNoteA.FolderId);
            Assert.Contains("goals", loadedNoteA.Tags);
            Assert.Contains("Contribute to Noctalia Desktop.", loadedNoteA.Content);

            var loadedNoteB = doc2.Notes.FirstOrDefault(n => n.Id == noteB.Id);
            Assert.NotNull(loadedNoteB);
            Assert.Equal("Work Architecture RFC", loadedNoteB.Title);
            Assert.True(loadedNoteB.IsPinned);
            Assert.Equal("work", loadedNoteB.FolderId);

            // 8. Verify Pinned Ordering
            var ordered = doc2.Notes
                .OrderByDescending(n => n.IsPinned)
                .ThenByDescending(n => n.ModifiedAt)
                .ToList();

            Assert.True(ordered[0].IsPinned);
            Assert.True(ordered[1].IsPinned);
            Assert.True(ordered[2].IsPinned);
            Assert.True(ordered[3].IsPinned); // 4 pinned (2 new + 2 seed)
            Assert.False(ordered[4].IsPinned);
            Assert.False(ordered[5].IsPinned);

            await storage2.DisposeAsync();
        }
        finally
        {
            if (Directory.Exists(tempDir)) Directory.Delete(tempDir, recursive: true);
        }
    }

    [Fact]
    public async Task T4_F21_02_EndToEndNotes_TrashAndPurgeWorkflow()
    {
        // Arrange
        string tempFile = Path.Combine(Path.GetTempPath(), $"noctalia_trash_{Guid.NewGuid():N}.json");
        try
        {
            var storage = new NotesStorageService(tempFile, debounceMilliseconds: 50);
            var doc = NotesStorageService.CreateSeedDocument();
            var note = new NoteItem
            {
                Title = "Temporary Draft Note",
                FolderId = "personal",
                Content = "Will be deleted soon."
            };
            doc.Notes.Add(note);
            await storage.SaveAsync(doc);

            // Act 1: Soft Delete (Move to Trash)
            note.FolderId = "trash";
            await storage.SaveAsync(doc);

            var reloaded1 = await storage.LoadAsync();
            var inTrash = reloaded1.Notes.First(n => n.Id == note.Id);
            Assert.Equal("trash", inTrash.FolderId);

            // Verify active view filter excludes trash
            var activeNotes = reloaded1.Notes.Where(n => n.FolderId != "trash").ToList();
            Assert.DoesNotContain(activeNotes, n => n.Id == note.Id);

            // Act 2: Hard Delete (Permanent Purge)
            doc.Notes.RemoveAll(n => n.Id == note.Id);
            await storage.SaveAsync(doc);

            var reloaded2 = await storage.LoadAsync();
            Assert.Null(reloaded2.Notes.FirstOrDefault(n => n.Id == note.Id));

            await storage.DisposeAsync();
        }
        finally
        {
            if (File.Exists(tempFile)) File.Delete(tempFile);
        }
    }

    #endregion
}
