namespace Noctalia.Notes.Models;

using System;
using System.Collections.Generic;

public sealed class NotesDocument
{
    public int Version { get; set; } = 1;
    public DateTime LastSavedAt { get; set; } = DateTime.UtcNow;
    public List<NoteFolder> Folders { get; set; } = [];
    public List<NoteItem> Notes { get; set; } = [];
}
