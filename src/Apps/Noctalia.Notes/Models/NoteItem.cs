namespace Noctalia.Notes.Models;

using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

public sealed partial class NoteItem
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string FolderId { get; set; } = "personal";
    public List<string> Tags { get; set; } = [];
    public bool IsPinned { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime ModifiedAt { get; set; } = DateTime.UtcNow;

    [JsonIgnore]
    public string DisplayTitle => string.IsNullOrWhiteSpace(Title) ? "Untitled Note" : Title;

    [JsonIgnore]
    public string Snippet
    {
        get
        {
            if (string.IsNullOrWhiteSpace(Content)) return "No additional text";
            var lines = Content.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries);
            foreach (var line in lines)
            {
                var trimmed = line.Trim().TrimStart('#', '*', '-', '>', ' ', '\t', '`');
                if (!string.IsNullOrWhiteSpace(trimmed))
                {
                    return trimmed.Length > 90 ? string.Concat(trimmed.AsSpan(0, 87), "...") : trimmed;
                }
            }
            return "No additional text";
        }
    }

    [JsonIgnore]
    public int WordCount => string.IsNullOrWhiteSpace(Content) ? 0 : WordRegex().Matches(Content).Count;

    [JsonIgnore]
    public int CharacterCount => Content?.Length ?? 0;

    public NoteItem Clone()
    {
        return new NoteItem
        {
            Id = this.Id,
            Title = this.Title,
            Content = this.Content,
            FolderId = this.FolderId,
            Tags = new List<string>(this.Tags),
            IsPinned = this.IsPinned,
            CreatedAt = this.CreatedAt,
            ModifiedAt = this.ModifiedAt
        };
    }

    [GeneratedRegex(@"\b\w+\b")]
    private static partial Regex WordRegex();
}
