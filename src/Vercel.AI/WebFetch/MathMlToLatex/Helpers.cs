// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text;

namespace Vercel.AI.WebFetch.MathMlToLatex;

/// <summary>Collapses every run of whitespace in the string into a single space.</summary>
internal static class NormalizeWhiteSpaces
{
    public static string Apply(string str)
    {
        var sb = new StringBuilder(str.Length);
        var inRun = false;
        foreach (var c in str)
        {
            if (TurndownDom.IsJsWhitespace(c))
            {
                if (!inRun)
                {
                    sb.Append(' ');
                }

                inRun = true;
            }
            else
            {
                sb.Append(c);
                inRun = false;
            }
        }

        return sb.ToString();
    }
}

internal sealed class Wrapper(string open, string close)
{
    public string Wrap(string str) => open + str + close;
}

internal sealed class BracketWrapper
{
    public string Wrap(string str) => new Wrapper("{", "}").Wrap(str);
}

internal sealed class ParenthesisWrapper
{
    public string Wrap(string str) => new Wrapper("\\left(", "\\right)").Wrap(str);

    public string WrapIfMoreThanOneChar(string str) => str.Length <= 1 ? str : Wrap(str);
}

/// <summary>Wraps a string with auto-sizing LaTeX delimiters (\left ... \right).</summary>
internal sealed class GenericWrapper
{
    private static readonly Dictionary<string, string> DelimiterTranslations = BuildTranslations();

    private readonly string _open;
    private readonly string _close;

    public GenericWrapper(string open, string close)
    {
        _open = "\\left" + ToLatexDelimiter(open);
        _close = "\\right" + ToLatexDelimiter(close);
    }

    public string Wrap(string str) => new Wrapper(_open, _close).Wrap(str);

    private static Dictionary<string, string> BuildTranslations()
    {
        var map = new Dictionary<string, string> { ["{"] = "\\{", ["}"] = "\\}" };
        foreach (var glyph in MathMlConstants.DoubleBarFenceGlyphs)
        {
            map[glyph] = "\\|";
        }

        return map;
    }

    private static string ToLatexDelimiter(string delimiter) =>
        DelimiterTranslations.TryGetValue(delimiter, out var translated) ? translated : delimiter;
}

/// <summary>Joins strings with one separator per gap; the last separator is reused.</summary>
internal static class JoinWithManySeparators
{
    public static string Join(
        IReadOnlyList<string> arr,
        IReadOnlyList<string> separators,
        string? defaultSeparator = ""
    )
    {
        IReadOnlyList<string> effective =
            separators.Count > 0 ? separators
            : defaultSeparator != null ? [defaultSeparator]
            : [];
        var sb = new StringBuilder();
        for (var i = 0; i < arr.Count; i++)
        {
            sb.Append(arr[i]);
            if (i != arr.Count - 1)
            {
                sb.Append(Get(effective, i));
            }
        }

        return sb.ToString();
    }

    private static string Get(IReadOnlyList<string> separators, int index)
    {
        if (index >= separators.Count || separators[index].Length == 0)
        {
            return separators[separators.Count - 1];
        }

        return separators[index];
    }
}

internal static class MathMlConstants
{
    /// <summary>The glyphs MathML uses for double-bar (norm) fences.</summary>
    public static readonly HashSet<string> DoubleBarFenceGlyphs = ["||", "‖", "∥"];

    /// <summary>LaTeX accent commands that wrap their argument directly.</summary>
    public static readonly string[] LatexAccents =
    [
        "\\hat",
        "\\bar",
        "\\underbrace",
        "\\overbrace",
    ];
}
