namespace Noctalia.Tests.Integration;

using System;
using System.Text;
using Noctalia.Notes.Models;
using Noctalia.Notes.Services;
using Xunit;

public class F21_F25_AppsWorkflowEdgeTests
{
    #region F21: Noctalia.Notes Edge Integration Tests

    [Fact]
    public void T2_F21_01_LargeNoteBodyWordAndCharacterCountStress()
    {
        var sb = new StringBuilder();
        for (int i = 0; i < 2000; i++)
        {
            sb.AppendLine($"Line {i}: Noctalia Notes markdown high performance editor block.");
        }

        var largeNote = new NoteItem { Content = sb.ToString() };
        Assert.Equal(18000, largeNote.WordCount); // 2000 * 9 words
        Assert.True(largeNote.CharacterCount > 100000);
    }

    [Fact]
    public void T2_F21_02_NestedMarkdownListAndFencedCodeParsingEdge()
    {
        string md = """
        - Item 1
          - Nested SubItem A
          - Nested SubItem B
        - Item 2

        ```xml
        <Button Content="Click" />
        ```
        """;

        var doc = MarkdownEngine.Instance.Parse(md);
        Assert.NotNull(doc);
        Assert.True(doc.Blocks.Count >= 2);
    }

    #endregion
}
