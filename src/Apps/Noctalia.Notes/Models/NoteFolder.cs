namespace Noctalia.Notes.Models;

using System.Collections.Generic;
using System.Text.Json.Serialization;

public sealed class NoteFolder
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Icon { get; set; } = "📁";
    public int NoteCount { get; set; } = 0;
    public bool IsSystem { get; set; } = false;

    [JsonIgnore]
    public bool IsAllFolder => Id == "all";

    [JsonIgnore]
    public bool IsTrashFolder => Id == "trash";

    public static readonly NoteFolder All = new() { Id = "all", Name = "All Notes", Icon = "📝", IsSystem = true };
    public static readonly NoteFolder Personal = new() { Id = "personal", Name = "Personal", Icon = "👤", IsSystem = true };
    public static readonly NoteFolder Work = new() { Id = "work", Name = "Work", Icon = "💼", IsSystem = true };
    public static readonly NoteFolder Ideas = new() { Id = "ideas", Name = "Ideas", Icon = "💡", IsSystem = true };
    public static readonly NoteFolder Archive = new() { Id = "archive", Name = "Archive", Icon = "📦", IsSystem = true };
    public static readonly NoteFolder Trash = new() { Id = "trash", Name = "Trash", Icon = "🗑️", IsSystem = true };

    public static List<NoteFolder> CreateDefaultFolders() =>
    [
        new() { Id = All.Id, Name = All.Name, Icon = All.Icon, IsSystem = true },
        new() { Id = Personal.Id, Name = Personal.Name, Icon = Personal.Icon, IsSystem = true },
        new() { Id = Work.Id, Name = Work.Name, Icon = Work.Icon, IsSystem = true },
        new() { Id = Ideas.Id, Name = Ideas.Name, Icon = Ideas.Icon, IsSystem = true },
        new() { Id = Archive.Id, Name = Archive.Name, Icon = Archive.Icon, IsSystem = true },
        new() { Id = Trash.Id, Name = Trash.Name, Icon = Trash.Icon, IsSystem = true }
    ];
}
