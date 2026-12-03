// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text;

namespace Vercel.AI.WebFetch.MathMlToLatex;

internal sealed class MMultiscripts(MathMLElement element, ConversionMemo? memo)
    : ElementConverter(element, memo)
{
    public override string Convert()
    {
        var children = MathmlElement.Children;
        if (children.Count == 0)
        {
            throw new InvalidNumberOfChildrenException(MathmlElement.Name, 1, 0, "at least");
        }

        var baseLatex = BaseLatex(children[0]);
        var (prescripts, postscripts) = SplitScripts(children.Skip(1).ToList());
        return PairsLatex(prescripts, true) + baseLatex + PairsLatex(postscripts, false);
    }

    private string BaseLatex(MathMLElement baseElement)
    {
        var latex = ConvertChild(baseElement);
        if (latex.Length == 0)
        {
            return "{}";
        }

        return latex.Length == 1 ? latex : $"{{{latex}}}";
    }

    private (
        List<(string Sub, string Sup)> Prescripts,
        List<(string Sub, string Sup)> Postscripts
    ) SplitScripts(List<MathMLElement> scripts)
    {
        var markerIndex = scripts.FindIndex(child => child.Name == "mprescripts");
        var postscripts = markerIndex == -1 ? scripts : scripts.Take(markerIndex).ToList();
        var prescripts = markerIndex == -1 ? [] : scripts.Skip(markerIndex + 1).ToList();
        return (ToPairs(prescripts), ToPairs(postscripts));
    }

    private List<(string Sub, string Sup)> ToPairs(List<MathMLElement> elements)
    {
        var pairs = new List<(string Sub, string Sup)>();
        for (var i = 0; i < elements.Count; i += 2)
        {
            pairs.Add(
                (
                    ScriptLatex(elements[i]),
                    ScriptLatex(i + 1 < elements.Count ? elements[i + 1] : null)
                )
            );
        }

        return pairs;
    }

    private string ScriptLatex(MathMLElement? element)
    {
        if (element == null || element.Name == "none")
        {
            return string.Empty;
        }

        return ConvertChild(element);
    }

    private static string PairsLatex(List<(string Sub, string Sup)> pairs, bool isPrescript)
    {
        var latex = new StringBuilder();
        var attachesToBase = !isPrescript;
        foreach (var (sub, sup) in pairs)
        {
            var scripts =
                (sub.Length > 0 ? $"_{{{sub}}}" : string.Empty)
                + (sup.Length > 0 ? $"^{{{sup}}}" : string.Empty);
            if (scripts.Length == 0)
            {
                continue;
            }

            latex.Append(attachesToBase ? string.Empty : "{}").Append(scripts);
            attachesToBase = false;
        }

        return latex.ToString();
    }
}

/// <summary>Wraps text in the LaTeX text command matching a <c>mathvariant</c>.</summary>
internal sealed class TextCommand(string? mathvariant)
{
    private readonly string _mathvariant = string.IsNullOrEmpty(mathvariant)
        ? "normal"
        : mathvariant!;

    public string Apply(string value)
    {
        var acc = string.Empty;
        var commands = Commands;
        for (var index = 0; index < commands.Length; index++)
        {
            acc = index == 0 ? $"{commands[index]}{{{value}}}" : $"{commands[index]}{{{acc}}}";
        }

        return acc;
    }

    private string[] Commands =>
        _mathvariant switch
        {
            "bold" => ["\\textbf"],
            "italic" => ["\\textit"],
            "bold-italic" => ["\\textit", "\\textbf"],
            "double-struck" => ["\\mathbb"],
            "monospace" => ["\\mathtt"],
            "bold-fraktur" or "fraktur" => ["\\mathfrak"],
            _ => ["\\text"],
        };
}

internal sealed class MText(MathMLElement element) : IToLaTeXConverter
{
    public string Convert()
    {
        // Split into code points, merging consecutive letters, digits and spaces.
        var parts = new List<(StringBuilder Value, bool IsAlphanumeric)>();
        var value = element.Value;
        for (var i = 0; i < value.Length; i++)
        {
            var length = char.IsHighSurrogate(value[i]) && i + 1 < value.Length ? 2 : 1;
            var chr = value.Substring(i, length);
            i += length - 1;
            var isAlphanumeric =
                length == 1
                && (
                    (chr[0] >= 'a' && chr[0] <= 'z')
                    || (chr[0] >= 'A' && chr[0] <= 'Z')
                    || (chr[0] >= '0' && chr[0] <= '9')
                    || chr[0] == ' '
                );
            if (isAlphanumeric && parts.Count > 0 && parts[parts.Count - 1].IsAlphanumeric)
            {
                parts[parts.Count - 1].Value.Append(chr);
                continue;
            }

            parts.Add((new StringBuilder(chr), isAlphanumeric));
        }

        var result = new StringBuilder();
        foreach (var (text, isAlphanumeric) in parts)
        {
            result.Append(
                isAlphanumeric
                    ? new TextCommand(element.Attribute("mathvariant")).Apply(text.ToString())
                    : new MI(new MathMLElement { Name = "mi", Value = text.ToString() }).Convert()
            );
        }

        return result.ToString();
    }
}

internal sealed class MUnderover(MathMLElement element, ConversionMemo? memo)
    : ElementConverter(element, memo)
{
    public override string Convert()
    {
        RequireChildren(3);
        var baseLatex = ConvertChild(MathmlElement.Children[0]);
        var underContent = ConvertChild(MathmlElement.Children[1]);
        var overContent = ConvertChild(MathmlElement.Children[2]);
        return $"{baseLatex}_{{{underContent}}}^{{{overContent}}}";
    }
}

/// <summary>Detects an equation table whose columns alternate right and left alignment.</summary>
internal static class EquationAlignment
{
    public static bool Matches(MathMLElement table)
    {
        var tokens = new HashSet<string>(ColumnAlignTokens(table));
        return tokens.Contains("right") && tokens.Contains("left");
    }

    private static IEnumerable<string> ColumnAlignTokens(MathMLElement table)
    {
        var rows = table.Children.Where(child => child.Name == "mtr").ToList();
        var cells = rows.SelectMany(row => row.Children.Where(child => child.Name == "mtd"));
        return new[] { table }
            .Concat(rows)
            .Concat(cells)
            .Select(element => element.Attribute("columnalign"))
            .Where(value => !string.IsNullOrEmpty(value))
            .SelectMany(value => SplitWhitespace(value!.TrimJs()));
    }

    private static IEnumerable<string> SplitWhitespace(string value)
    {
        var start = -1;
        for (var i = 0; i <= value.Length; i++)
        {
            var isSpace = i == value.Length || TurndownDom.IsJsWhitespace(value[i]);
            if (!isSpace && start < 0)
            {
                start = i;
            }
            else if (isSpace && start >= 0)
            {
                yield return value.Substring(start, i - start);
                start = -1;
            }
        }
    }
}

internal sealed class MTable(MathMLElement element, ConversionMemo? memo)
    : ElementConverter(element, memo)
{
    public override string Convert()
    {
        var tableContent = JoinChildren(" \\\\\n");

        // Both flags are set by the pre-pass in the tree conversion.
        if (MathmlElement.HasTruthyAttribute("innerTable"))
        {
            return Wrap(tableContent, "matrix");
        }

        if (MathmlElement.HasTruthyAttribute("bareTable"))
        {
            return Wrap(
                tableContent,
                EquationAlignment.Matches(MathmlElement) ? "aligned" : "matrix"
            );
        }

        return tableContent;
    }

    private static string Wrap(string latex, string environment) =>
        $"\\begin{{{environment}}}{latex}\\end{{{environment}}}";
}

internal sealed class MTr(MathMLElement element, ConversionMemo? memo)
    : ElementConverter(element, memo)
{
    public override string Convert()
    {
        var row = JoinChildren(" & ");

        // The bareRow flag is set by the pre-pass in the tree conversion.
        return MathmlElement.HasTruthyAttribute("bareRow")
            ? $"\\begin{{matrix}}{row}\\end{{matrix}}"
            : row;
    }
}

internal sealed class GenericSpacingWrapper(MathMLElement element, ConversionMemo? memo)
    : ElementConverter(element, memo)
{
    public override string Convert() => JoinChildren(" ");
}

internal sealed class GenericUnderOver(MathMLElement element, ConversionMemo? memo)
    : ElementConverter(element, memo)
{
    public override string Convert()
    {
        RequireChildren(2);
        var content = ConvertChild(MathmlElement.Children[0]);
        var accent = ConvertChild(MathmlElement.Children[1]);
        return ApplyCommand(content, accent);
    }

    private string ApplyCommand(string content, string accent)
    {
        // The upstream pattern /under/ is an unanchored match on the tag name.
        var isUnder = MathmlElement.Name.Contains("under");
        if (Array.IndexOf(MathMlConstants.LatexAccents, accent) >= 0)
        {
            return $"{accent}{{{content}}}";
        }

        return $"{(isUnder ? "\\underset" : "\\overset")}{{{accent}}}{{{content}}}";
    }
}

/// <summary>Matches an mrow made of an opening brace and an mtable, as in a linear system.</summary>
internal static class LinearSystemPattern
{
    public static bool Matches(MathMLElement element)
    {
        if (element.Name != "mrow")
        {
            return false;
        }

        var children = element.Children;
        if (children.Count != 2 && children.Count != 3)
        {
            return false;
        }

        return IsOpeningBrace(children[0])
            && IsTable(children[1])
            && IsEmptyClosing(children.Count > 2 ? children[2] : null);
    }

    private static bool IsOpeningBrace(MathMLElement child) =>
        child.Name == "mo" && child.Value.TrimJs() == "{";

    private static bool IsTable(MathMLElement child) => child.Name == "mtable";

    private static bool IsEmptyClosing(MathMLElement? child) =>
        child == null || (child.Name == "mo" && child.Value.TrimJs().Length == 0);
}

internal sealed class MRow(MathMLElement element, ConversionMemo? memo)
    : ElementConverter(element, memo)
{
    public override string Convert()
    {
        // Linear system pattern: { + mtable, optionally closed by an empty operator.
        if (LinearSystemPattern.Matches(MathmlElement))
        {
            return ConvertAsLinearSystem();
        }

        return JoinChildren(" ");
    }

    private string ConvertAsLinearSystem()
    {
        var mtableChild = MathmlElement.Children[1];
        var tableContent = string.Join(" \\\\ ", mtableChild.Children.Select(ConvertChild));
        return $"\\begin{{cases}} {tableContent} \\end{{cases}}";
    }
}

internal sealed class MSpace(MathMLElement element) : IToLaTeXConverter
{
    public string Convert() => element.Attribute("linebreak") == "newline" ? " \\\\ " : " ";
}

internal sealed class Void : IToLaTeXConverter
{
    public string Convert() => string.Empty;
}
