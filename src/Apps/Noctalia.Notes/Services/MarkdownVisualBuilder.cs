namespace Noctalia.Notes.Services;

using System;
using System.Text.RegularExpressions;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Layout;
using Avalonia.Media;

public static partial class MarkdownVisualBuilder
{
    private static IBrush GetBrush(string resourceKey, IBrush fallback)
    {
        if (Application.Current != null &&
            Application.Current.TryFindResource(resourceKey, out var resource) &&
            resource is IBrush brush)
        {
            return brush;
        }
        return fallback;
    }

    public static Control BuildVisualTree(string markdown)
    {
        var root = new StackPanel { Spacing = 12, Margin = new Thickness(12) };
        if (string.IsNullOrWhiteSpace(markdown))
        {
            root.Children.Add(new TextBlock
            {
                Text = "Empty preview",
                FontStyle = FontStyle.Italic,
                Foreground = GetBrush("NoctaliaOnSurfaceVariantBrush", Brushes.Gray)
            });
            return root;
        }

        string[] lines = markdown.Split(['\r', '\n']);
        bool inCodeBlock = false;
        string codeBuffer = "";

        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i];

            if (line.TrimStart().StartsWith("```", StringComparison.Ordinal))
            {
                if (inCodeBlock)
                {
                    root.Children.Add(CreateCodeCard(codeBuffer.TrimEnd()));
                    codeBuffer = "";
                    inCodeBlock = false;
                }
                else
                {
                    inCodeBlock = true;
                    codeBuffer = "";
                }
                continue;
            }

            if (inCodeBlock)
            {
                codeBuffer += line + "\n";
                continue;
            }

            if (string.IsNullOrWhiteSpace(line)) continue;

            if (line.StartsWith("# "))
            {
                root.Children.Add(CreateHeading(line[2..], 24, FontWeight.Black));
            }
            else if (line.StartsWith("## "))
            {
                root.Children.Add(CreateHeading(line[3..], 20, FontWeight.Bold));
            }
            else if (line.StartsWith("### "))
            {
                root.Children.Add(CreateHeading(line[4..], 16, FontWeight.SemiBold));
            }
            else if (line.StartsWith("> "))
            {
                root.Children.Add(CreateBlockquote(line[2..]));
            }
            else if (line.StartsWith("- [ ] ") || line.StartsWith("- [x] ", StringComparison.OrdinalIgnoreCase))
            {
                bool isChecked = line.StartsWith("- [x] ", StringComparison.OrdinalIgnoreCase);
                string taskText = line[6..];
                root.Children.Add(CreateChecklistItem(taskText, isChecked));
            }
            else if (line.StartsWith("- ") || line.StartsWith("* ") || line.StartsWith("+ "))
            {
                root.Children.Add(CreateBulletItem(line[2..]));
            }
            else if (NumberedListRegex().IsMatch(line))
            {
                var match = NumberedListRegex().Match(line);
                root.Children.Add(CreateNumberedItem(match.Groups[1].Value, match.Groups[2].Value));
            }
            else
            {
                root.Children.Add(CreateParagraph(line));
            }
        }

        if (inCodeBlock && !string.IsNullOrEmpty(codeBuffer))
        {
            root.Children.Add(CreateCodeCard(codeBuffer.TrimEnd()));
        }

        return root;
    }

    private static TextBlock CreateHeading(string text, double fontSize, FontWeight weight)
    {
        return new TextBlock
        {
            Text = text,
            FontSize = fontSize,
            FontWeight = weight,
            Foreground = GetBrush("NoctaliaPrimaryBrush", Brushes.MediumPurple),
            Margin = new Thickness(0, 8, 0, 4)
        };
    }

    private static Border CreateBlockquote(string text)
    {
        var border = new Border
        {
            BorderBrush = GetBrush("NoctaliaPrimaryBrush", Brushes.MediumPurple),
            BorderThickness = new Thickness(3, 0, 0, 0),
            Background = GetBrush("NoctaliaSurfaceVariantBrush", Brushes.DarkSlateGray),
            CornerRadius = new CornerRadius(0, 4, 4, 0),
            Padding = new Thickness(12, 6),
            Margin = new Thickness(0, 4)
        };
        border.Child = new TextBlock
        {
            Text = text,
            FontStyle = FontStyle.Italic,
            Foreground = GetBrush("NoctaliaOnSurfaceBrush", Brushes.White)
        };
        return border;
    }

    private static Border CreateCodeCard(string code)
    {
        var border = new Border
        {
            Background = GetBrush("NoctaliaSurfaceVariantBrush", Brushes.Black),
            BorderBrush = GetBrush("NoctaliaOutlineBrush", Brushes.DimGray),
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(6),
            Padding = new Thickness(10),
            Margin = new Thickness(0, 4)
        };
        border.Child = new TextBlock
        {
            Text = code,
            FontFamily = new FontFamily("Consolas, Courier New, monospace"),
            FontSize = 12,
            Foreground = GetBrush("NoctaliaTertiaryBrush", Brushes.Cyan)
        };
        return border;
    }

    private static StackPanel CreateChecklistItem(string text, bool isChecked)
    {
        var sp = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
        var cb = new CheckBox { IsChecked = isChecked, IsEnabled = false };
        var tb = new TextBlock
        {
            Text = text,
            VerticalAlignment = VerticalAlignment.Center,
            Foreground = GetBrush("NoctaliaOnSurfaceBrush", Brushes.White),
            TextDecorations = isChecked ? TextDecorations.Strikethrough : null
        };
        sp.Children.Add(cb);
        sp.Children.Add(tb);
        return sp;
    }

    private static StackPanel CreateBulletItem(string text)
    {
        var sp = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
        var bullet = new TextBlock
        {
            Text = "•",
            Foreground = GetBrush("NoctaliaPrimaryBrush", Brushes.MediumPurple),
            FontWeight = FontWeight.Bold
        };
        var tb = new TextBlock
        {
            Text = text,
            Foreground = GetBrush("NoctaliaOnSurfaceBrush", Brushes.White)
        };
        sp.Children.Add(bullet);
        sp.Children.Add(tb);
        return sp;
    }

    private static StackPanel CreateNumberedItem(string num, string text)
    {
        var sp = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
        var numBlock = new TextBlock
        {
            Text = $"{num}.",
            Foreground = GetBrush("NoctaliaPrimaryBrush", Brushes.MediumPurple),
            FontWeight = FontWeight.Bold
        };
        var tb = new TextBlock
        {
            Text = text,
            Foreground = GetBrush("NoctaliaOnSurfaceBrush", Brushes.White)
        };
        sp.Children.Add(numBlock);
        sp.Children.Add(tb);
        return sp;
    }

    private static TextBlock CreateParagraph(string text)
    {
        var tb = new TextBlock
        {
            TextWrapping = TextWrapping.Wrap,
            FontSize = 13,
            Foreground = GetBrush("NoctaliaOnSurfaceBrush", Brushes.White)
        };

        var matches = InlineFormattingRegex().Matches(text);
        int lastIndex = 0;

        foreach (Match match in matches)
        {
            if (match.Index > lastIndex)
            {
                tb.Inlines?.Add(new Run(text[lastIndex..match.Index]));
            }

            string chunk = match.Value;
            if (chunk.StartsWith("**") && chunk.EndsWith("**") && chunk.Length >= 4)
            {
                tb.Inlines?.Add(new Run(chunk[2..^2]) { FontWeight = FontWeight.Bold });
            }
            else if (chunk.StartsWith('*') && chunk.EndsWith('*') && chunk.Length >= 2)
            {
                tb.Inlines?.Add(new Run(chunk[1..^1]) { FontStyle = FontStyle.Italic });
            }
            else if (chunk.StartsWith('`') && chunk.EndsWith('`') && chunk.Length >= 2)
            {
                tb.Inlines?.Add(new Run(chunk[1..^1])
                {
                    FontFamily = new FontFamily("Consolas, monospace"),
                    Foreground = GetBrush("NoctaliaSecondaryBrush", Brushes.LightGreen)
                });
            }

            lastIndex = match.Index + match.Length;
        }

        if (lastIndex < text.Length)
        {
            tb.Inlines?.Add(new Run(text[lastIndex..]));
        }

        return tb;
    }

    [GeneratedRegex(@"^(\d+)\.\s+(.*)$")]
    private static partial Regex NumberedListRegex();

    [GeneratedRegex(@"(\*\*.*?\*\*|\*.*?\*|`.*?`)")]
    private static partial Regex InlineFormattingRegex();
}
