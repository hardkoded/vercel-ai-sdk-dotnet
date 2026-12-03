// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

namespace Vercel.AI.WebFetch.MathMlToLatex;

/// <summary>Converts some accents and special characters from UTF-8 to LaTeX math commands.</summary>
internal sealed class HashUTF8ToLtXConverter
{
    public string Convert(string chr)
    {
        // JavaScript's /[a-z0-9]/i, unanchored: any ASCII letter or digit keeps the text as is.
        foreach (var c in chr)
        {
            if ((c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9'))
            {
                return chr;
            }
        }

        if (MathMlTables.VowelsWithAccents.TryGetValue(chr, out var accentChar))
        {
            return ConvertAccentCharToLtX(accentChar) ?? chr;
        }

        return ConvertSpecialCharToLtX(chr) ?? chr;
    }

    private static string? ConvertAccentCharToLtX((string Char, string Accent) accentChar)
    {
        if (!MathMlTables.AccentToLtxCmd.TryGetValue(accentChar.Accent, out var cmd))
        {
            return null;
        }

        return $"\\{cmd}{{{accentChar.Char}}}";
    }

    private static string? ConvertSpecialCharToLtX(string chr)
    {
        if (!MathMlTables.SpecialFontChars.TryGetValue(chr, out var special))
        {
            return null;
        }

        return $"\\{special.FontCmd}{{{special.Letter}}}";
    }
}

/// <summary>Resolves a single identifier value to its LaTeX command.</summary>
internal static class Character
{
    public static string Apply(string value)
    {
        // Entries mapped to an empty string (the invisible operators) are valid results, not misses.
        if (MathMlTables.AllMathSymbolsByChar.TryGetValue(value, out var byChar))
        {
            return byChar;
        }

        if (MathMlTables.AllMathSymbolsByGlyph.TryGetValue(value, out var byGlyph))
        {
            return byGlyph;
        }

        if (MathMlTables.MathNumberByGlyph.TryGetValue(value, out var byNumber))
        {
            return byNumber;
        }

        return new HashUTF8ToLtXConverter().Convert(value);
    }
}

/// <summary>Resolves a single operator value to its LaTeX command.</summary>
internal static class Operator
{
    public static string Operate(string value)
    {
        if (MathMlTables.AllMathOperatorsByChar.TryGetValue(value, out var byChar))
        {
            return byChar;
        }

        if (MathMlTables.AllMathOperatorsByGlyph.TryGetValue(value, out var byGlyph))
        {
            return byGlyph;
        }

        if (MathMlTables.MathNumberByGlyph.TryGetValue(value, out var byNumber))
        {
            return byNumber;
        }

        return new HashUTF8ToLtXConverter().Convert(value);
    }
}
