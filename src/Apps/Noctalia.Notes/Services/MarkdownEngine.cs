namespace Noctalia.Notes.Services;

using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

#region Markdown AST Models

public abstract class MarkdownNode { }

public abstract class MarkdownBlock : MarkdownNode { }

public abstract class MarkdownInline : MarkdownNode { }

public sealed class MarkdownDocument : MarkdownNode
{
    public List<MarkdownBlock> Blocks { get; set; } = [];
}

public sealed class HeadingBlock : MarkdownBlock
{
    public int Level { get; init; } // 1 to 6
    public string RawText { get; init; } = string.Empty;
    public List<MarkdownInline> Inlines { get; init; } = [];
}

public sealed class ParagraphBlock : MarkdownBlock
{
    public string RawText { get; init; } = string.Empty;
    public List<MarkdownInline> Inlines { get; init; } = [];
}

public sealed class CodeBlock : MarkdownBlock
{
    public string Language { get; init; } = string.Empty;
    public string Code { get; init; } = string.Empty;
}

public sealed class BlockquoteBlock : MarkdownBlock
{
    public string RawText { get; init; } = string.Empty;
    public List<MarkdownInline> Inlines { get; init; } = [];
}

public sealed class ListBlock : MarkdownBlock
{
    public bool IsOrdered { get; init; }
    public List<ListItemBlock> Items { get; init; } = [];
}

public sealed class ListItemBlock : MarkdownBlock
{
    public int? Number { get; init; }
    public bool? IsTask { get; init; }
    public bool IsChecked { get; init; }
    public string RawText { get; init; } = string.Empty;
    public List<MarkdownInline> Inlines { get; init; } = [];
}

public sealed class HorizontalRuleBlock : MarkdownBlock { }

public sealed class TextInline : MarkdownInline
{
    public string Text { get; init; } = string.Empty;
}

public sealed class BoldInline : MarkdownInline
{
    public string Text { get; init; } = string.Empty;
    public List<MarkdownInline> Children { get; init; } = [];
}

public sealed class ItalicInline : MarkdownInline
{
    public string Text { get; init; } = string.Empty;
    public List<MarkdownInline> Children { get; init; } = [];
}

public sealed class InlineCodeInline : MarkdownInline
{
    public string Code { get; init; } = string.Empty;
}

public sealed class LinkInline : MarkdownInline
{
    public string Text { get; init; } = string.Empty;
    public string Url { get; init; } = string.Empty;
}

public sealed class TaskBoxInline : MarkdownInline
{
    public bool IsChecked { get; init; }
}

#endregion

#region Markdown Parser Implementation

public sealed partial class MarkdownEngine
{
    private static readonly Lazy<MarkdownEngine> _instance = new(() => new MarkdownEngine());
    public static MarkdownEngine Instance => _instance.Value;

    public MarkdownDocument Parse(string? markdown)
    {
        var document = new MarkdownDocument();
        if (string.IsNullOrEmpty(markdown)) return document;

        var lines = markdown.Split(['\r', '\n']);
        int index = 0;

        while (index < lines.Length)
        {
            string line = lines[index];

            // 1. Skip Blank Lines
            if (string.IsNullOrWhiteSpace(line))
            {
                index++;
                continue;
            }

            // 2. Fenced Code Blocks (```)
            if (line.TrimStart().StartsWith("```", StringComparison.Ordinal))
            {
                string language = line.TrimStart()[3..].Trim();
                var codeLines = new List<string>();
                index++;

                while (index < lines.Length)
                {
                    if (lines[index].TrimStart().StartsWith("```", StringComparison.Ordinal))
                    {
                        index++;
                        break;
                    }
                    codeLines.Add(lines[index]);
                    index++;
                }

                document.Blocks.Add(new CodeBlock
                {
                    Language = language,
                    Code = string.Join('\n', codeLines)
                });
                continue;
            }

            // 3. Headings (# H1 to ###### H6)
            var headingMatch = HeadingRegex().Match(line);
            if (headingMatch.Success)
            {
                int level = headingMatch.Groups[1].Value.Length;
                string headingText = headingMatch.Groups[2].Value.Trim();
                document.Blocks.Add(new HeadingBlock
                {
                    Level = level,
                    RawText = headingText,
                    Inlines = ParseInlines(headingText)
                });
                index++;
                continue;
            }

            // 4. Horizontal Rules (---, ***, ___)
            if (HorizontalRuleRegex().IsMatch(line.Trim()))
            {
                document.Blocks.Add(new HorizontalRuleBlock());
                index++;
                continue;
            }

            // 5. Blockquotes (> quote)
            if (line.TrimStart().StartsWith('>') && !line.TrimStart().StartsWith(">=", StringComparison.Ordinal))
            {
                var quoteLines = new List<string>();
                while (index < lines.Length && lines[index].TrimStart().StartsWith('>'))
                {
                    string quoteContent = lines[index].TrimStart()[1..].TrimStart();
                    quoteLines.Add(quoteContent);
                    index++;
                }

                string combinedQuote = string.Join(' ', quoteLines);
                document.Blocks.Add(new BlockquoteBlock
                {
                    RawText = combinedQuote,
                    Inlines = ParseInlines(combinedQuote)
                });
                continue;
            }

            // 6. Ordered List (1. item)
            var orderedMatch = OrderedListRegex().Match(line);
            if (orderedMatch.Success)
            {
                var listBlock = new ListBlock { IsOrdered = true };
                while (index < lines.Length)
                {
                    var itemMatch = OrderedListRegex().Match(lines[index]);
                    if (!itemMatch.Success) break;

                    int num = int.Parse(itemMatch.Groups[1].Value);
                    string itemText = itemMatch.Groups[2].Value.Trim();

                    listBlock.Items.Add(new ListItemBlock
                    {
                        Number = num,
                        RawText = itemText,
                        Inlines = ParseInlines(itemText)
                    });
                    index++;
                }
                document.Blocks.Add(listBlock);
                continue;
            }

            // 7. Unordered Bullet List (- , * , + ) / Task Checkbox
            var bulletMatch = BulletListRegex().Match(line);
            if (bulletMatch.Success)
            {
                var listBlock = new ListBlock { IsOrdered = false };
                while (index < lines.Length)
                {
                    var itemMatch = BulletListRegex().Match(lines[index]);
                    if (!itemMatch.Success) break;

                    string itemText = itemMatch.Groups[1].Value.Trim();
                    bool? isTask = null;
                    bool isChecked = false;

                    if (itemText.StartsWith("[ ] ", StringComparison.Ordinal))
                    {
                        isTask = true;
                        isChecked = false;
                        itemText = itemText[4..];
                    }
                    else if (itemText.StartsWith("[x] ", StringComparison.OrdinalIgnoreCase))
                    {
                        isTask = true;
                        isChecked = true;
                        itemText = itemText[4..];
                    }

                    listBlock.Items.Add(new ListItemBlock
                    {
                        IsTask = isTask,
                        IsChecked = isChecked,
                        RawText = itemText,
                        Inlines = ParseInlines(itemText)
                    });
                    index++;
                }
                document.Blocks.Add(listBlock);
                continue;
            }

            // 8. Default: Paragraph
            var paragraphLines = new List<string>();
            while (index < lines.Length &&
                   !string.IsNullOrWhiteSpace(lines[index]) &&
                   !lines[index].TrimStart().StartsWith('#') &&
                   !lines[index].TrimStart().StartsWith("```", StringComparison.Ordinal) &&
                   !lines[index].TrimStart().StartsWith('>') &&
                   !BulletListRegex().IsMatch(lines[index]) &&
                   !OrderedListRegex().IsMatch(lines[index]) &&
                   !HorizontalRuleRegex().IsMatch(lines[index].Trim()))
            {
                paragraphLines.Add(lines[index].Trim());
                index++;
            }

            string paraText = string.Join(' ', paragraphLines);
            if (!string.IsNullOrWhiteSpace(paraText))
            {
                document.Blocks.Add(new ParagraphBlock
                {
                    RawText = paraText,
                    Inlines = ParseInlines(paraText)
                });
            }
        }

        return document;
    }

    public static List<MarkdownInline> ParseInlines(string text)
    {
        var inlines = new List<MarkdownInline>();
        if (string.IsNullOrEmpty(text)) return inlines;

        int i = 0;
        int len = text.Length;
        int textStart = 0;

        void FlushText(int end)
        {
            if (end > textStart)
            {
                inlines.Add(new TextInline { Text = text[textStart..end] });
            }
        }

        while (i < len)
        {
            // 1. Inline Code (`code`)
            if (text[i] == '`')
            {
                int closeIdx = text.IndexOf('`', i + 1);
                if (closeIdx > i)
                {
                    FlushText(i);
                    string code = text.Substring(i + 1, closeIdx - i - 1);
                    inlines.Add(new InlineCodeInline { Code = code });
                    i = closeIdx + 1;
                    textStart = i;
                    continue;
                }
            }

            // 2. Bold (**bold** or __bold__)
            if (i + 1 < len &&
                ((text[i] == '*' && text[i + 1] == '*') || (text[i] == '_' && text[i + 1] == '_')))
            {
                string marker = text.Substring(i, 2);
                int closeIdx = text.IndexOf(marker, i + 2, StringComparison.Ordinal);
                if (closeIdx > i)
                {
                    FlushText(i);
                    string boldText = text.Substring(i + 2, closeIdx - i - 2);
                    inlines.Add(new BoldInline
                    {
                        Text = boldText,
                        Children = ParseInlines(boldText)
                    });
                    i = closeIdx + 2;
                    textStart = i;
                    continue;
                }
            }

            // 3. Italic (*italic* or _italic_)
            if (text[i] == '*' || text[i] == '_')
            {
                char marker = text[i];
                int closeIdx = text.IndexOf(marker, i + 1);
                if (closeIdx > i && (closeIdx + 1 >= len || text[closeIdx + 1] != marker))
                {
                    FlushText(i);
                    string italicText = text.Substring(i + 1, closeIdx - i - 1);
                    inlines.Add(new ItalicInline
                    {
                        Text = italicText,
                        Children = ParseInlines(italicText)
                    });
                    i = closeIdx + 1;
                    textStart = i;
                    continue;
                }
            }

            // 4. Links ([text](url))
            if (text[i] == '[')
            {
                int linkTextEnd = text.IndexOf(']', i + 1);
                if (linkTextEnd > i && linkTextEnd + 1 < len && text[linkTextEnd + 1] == '(')
                {
                    int urlEnd = text.IndexOf(')', linkTextEnd + 2);
                    if (urlEnd > linkTextEnd)
                    {
                        FlushText(i);
                        string linkText = text.Substring(i + 1, linkTextEnd - i - 1);
                        string url = text.Substring(linkTextEnd + 2, urlEnd - linkTextEnd - 2);
                        inlines.Add(new LinkInline { Text = linkText, Url = url });
                        i = urlEnd + 1;
                        textStart = i;
                        continue;
                    }
                }
            }

            i++;
        }

        FlushText(len);
        return inlines;
    }

    [GeneratedRegex(@"^(#{1,6})\s+(.*)$")]
    private static partial Regex HeadingRegex();

    [GeneratedRegex(@"^(\d+)\.\s+(.*)$")]
    private static partial Regex OrderedListRegex();

    [GeneratedRegex(@"^[-*+]\s+(.*)$")]
    private static partial Regex BulletListRegex();

    [GeneratedRegex(@"^(\*{3,}|-{3,}|_{3,})$")]
    private static partial Regex HorizontalRuleRegex();
}

#endregion
