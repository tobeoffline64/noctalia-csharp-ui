namespace Noctalia.Notes.Services;

using System.Collections.Generic;
using System.Text.Json.Serialization;
using Noctalia.Notes.Models;

[JsonSourceGenerationOptions(
    WriteIndented = true,
    PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull)]
[JsonSerializable(typeof(NotesDocument))]
[JsonSerializable(typeof(List<NoteItem>))]
[JsonSerializable(typeof(NoteItem))]
[JsonSerializable(typeof(List<NoteFolder>))]
[JsonSerializable(typeof(NoteFolder))]
[JsonSerializable(typeof(List<NoteTag>))]
[JsonSerializable(typeof(NoteTag))]
public partial class NotesJsonContext : JsonSerializerContext
{
}
