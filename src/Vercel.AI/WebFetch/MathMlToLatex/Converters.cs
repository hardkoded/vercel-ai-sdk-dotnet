// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace Vercel.AI.WebFetch.MathMlToLatex;

/// <summary>Base of the element converters. Children go through the conversion memo.</summary>
internal abstract class ElementConverter(MathMLElement element, ConversionMemo? memo)
    : IToLaTeXConverter
{
    protected MathMLElement MathmlElement { get; } = element;

    protected ConversionMemo? Memo { get; } = memo;

    public abstract string Convert();

    protected string ConvertChild(MathMLElement child) =>
        MathMLElementToLaTeXConverter.Create(child, Memo).Convert();

    protected string JoinChildren(string separator) =>
        string.Join(separator, MathmlElement.Children.Select(ConvertChild));

    /// <summary>The base of msup/msub/msubsup: parenthesized when it has several children.</summary>
    protected string ConvertScriptBase(MathMLElement baseElement)
    {
        var baseStr = ConvertChild(baseElement);
        return baseElement.Children.Count <= 1
            ? baseStr
            : new ParenthesisWrapper().WrapIfMoreThanOneChar(baseStr);
    }

    protected void RequireChildren(int expected)
    {
        if (MathmlElement.Children.Count != expected)
        {
            throw new InvalidNumberOfChildrenException(
                MathmlElement.Name,
                expected,
                MathmlElement.Children.Count
            );
        }
    }
}

internal sealed class PrecomputedConverter(string latex) : IToLaTeXConverter
{
    public string Convert() => latex;
}

/// <summary>Resolves the converter for an element, honoring the conversion memo.</summary>
internal static class MathMLElementToLaTeXConverter
{
    public static IToLaTeXConverter Create(MathMLElement? mathMLElement, ConversionMemo? memo)
    {
        if (
            mathMLElement != null
            && memo != null
            && memo.Values.TryGetValue(mathMLElement, out var precomputed)
        )
        {
            return new PrecomputedConverter(precomputed);
        }

        return MathMLElementToLatexConverterAdapter.ToLatexConverter(mathMLElement, memo);
    }
}

internal static class MathMLElementToLatexConverterAdapter
{
    public static IToLaTeXConverter ToLatexConverter(
        MathMLElement? mathMLElement,
        ConversionMemo? memo
    )
    {
        var element = mathMLElement ?? new MathMLElement { Name = "void" };
        return element.Name switch
        {
            "math" => new MathConverter(element, memo),
            "mi" => new MI(element),
            "mo" => new MO(element),
            "mn" => new MN(element),
            "msqrt" => new MSqrt(element, memo),
            "mfenced" => new MFenced(element, memo),
            "mfrac" => new MFrac(element, memo),
            "mroot" => new MRoot(element, memo),
            "maction" => new MAction(element, memo),
            "menclose" => new MEnclose(element, memo),
            "merror" => new MError(element, memo),
            "mphantom" => new MPhantom(),
            "msup" => new MSup(element, memo),
            "msub" => new MSub(element, memo),
            "msubsup" => new MSubsup(element, memo),
            "mmultiscripts" => new MMultiscripts(element, memo),
            "mtext" => new MText(element),
            "munderover" => new MUnderover(element, memo),
            "mtable" => new MTable(element, memo),
            "mtr" => new MTr(element, memo),
            "mover" or "munder" => new GenericUnderOver(element, memo),
            "mrow" => new MRow(element, memo),
            "mspace" => new MSpace(element),
            "void" => new Void(),
            _ => new GenericSpacingWrapper(element, memo),
        };
    }
}

/// <summary>Converts a MathML <c>&lt;math&gt;</c> root element into LaTeX.</summary>
internal sealed class MathConverter(MathMLElement element, ConversionMemo? memo)
    : ElementConverter(element, memo)
{
    public override string Convert() => NormalizeWhiteSpaces.Apply(JoinChildren(" "));
}

internal sealed class MI(MathMLElement element) : IToLaTeXConverter
{
    private readonly HashUTF8ToLtXConverter _utf8Converter = new();

    public string Convert()
    {
        var normalizedValue = NormalizeWhiteSpaces.Apply(element.Value);
        if (normalizedValue == " ")
        {
            return Character.Apply(normalizedValue);
        }

        var trimmedValue = normalizedValue.TrimJs();
        var convertedChar = Character.Apply(trimmedValue);
        var parsedChar = _utf8Converter.Convert(convertedChar);
        if (parsedChar != convertedChar)
        {
            return parsedChar;
        }

        return WrapInMathVariant(convertedChar, GetMathVariant(element));
    }

    private static string? GetMathVariant(MathMLElement element) =>
        element.HasTruthyAttribute("mathvariant") ? element.Attribute("mathvariant") : null;

    private static string WrapInMathVariant(string value, string? mathVariant) =>
        mathVariant switch
        {
            "bold" => $"\\mathbf{{{value}}}",
            "italic" => $"\\mathit{{{value}}}",
            "bold-italic" => $"\\mathbf{{\\mathit{{{value}}}}}",
            "double-struck" => $"\\mathbb{{{value}}}",
            "bold-fraktur" => $"\\mathbf{{\\mathfrak{{{value}}}}}",
            "script" => $"\\mathcal{{{value}}}",
            "bold-script" => $"\\mathbf{{\\mathcal{{{value}}}}}",
            "fraktur" => $"\\mathfrak{{{value}}}",
            "sans-serif" => $"\\mathsf{{{value}}}",
            "bold-sans-serif" => $"\\mathbf{{\\mathsf{{{value}}}}}",
            "sans-serif-italic" => $"\\mathsf{{\\mathit{{{value}}}}}",
            "sans-serif-bold-italic" => $"\\mathbf{{\\mathsf{{\\mathit{{{value}}}}}}}",
            "monospace" => $"\\mathtt{{{value}}}",
            _ => value,
        };
}

internal sealed class MO(MathMLElement element) : IToLaTeXConverter
{
    public string Convert() => Operator.Operate(NormalizeWhiteSpaces.Apply(element.Value).TrimJs());
}

internal sealed class MN(MathMLElement element) : IToLaTeXConverter
{
    public string Convert()
    {
        var normalizedValue = NormalizeWhiteSpaces.Apply(element.Value).TrimJs();
        return
            MathMlTables.MathNumberByGlyph.TryGetValue(normalizedValue, out var converted)
            && converted.Length > 0
            ? converted
            : normalizedValue;
    }
}

internal sealed class MSqrt(MathMLElement element, ConversionMemo? memo)
    : ElementConverter(element, memo)
{
    public override string Convert() => $"\\sqrt{{{JoinChildren(" ")}}}";
}

/// <summary>Joins the converted children with the requested separators and wraps them in fences.</summary>
internal sealed class Vector(
    string? open,
    string? close,
    IReadOnlyList<string> separators,
    string? defaultSeparator
)
{
    private readonly string _open = string.IsNullOrEmpty(open) ? "(" : open!;
    private readonly string _close = string.IsNullOrEmpty(close) ? ")" : close!;

    public string Apply(IReadOnlyList<string> latexContents)
    {
        var contentWithoutWrapper = JoinWithManySeparators.Join(
            latexContents,
            separators,
            defaultSeparator
        );
        return new GenericWrapper(_open, _close).Wrap(contentWithoutWrapper);
    }
}

/// <summary>Classifies a pair of open/close fences and wraps content in them.</summary>
internal sealed class Separators(string open, string close)
{
    public string Wrap(string str) => new GenericWrapper(open, close).Wrap(str);

    public bool AreParentheses() => Compare("(", ")");

    public bool AreSquareBrackets() => Compare("[", "]");

    public bool AreBrackets() => Compare("{", "}");

    public bool AreDivides() => Compare("|", "|");

    public bool AreParallels() =>
        open == close && MathMlConstants.DoubleBarFenceGlyphs.Contains(open);

    public bool AreNotEqual() => open != close;

    private bool Compare(string openToCompare, string closeToCompare) =>
        open == openToCompare && close == closeToCompare;
}

/// <summary>Renders the converted children as a LaTeX matrix environment chosen from the fences.</summary>
internal sealed class Matrix(string open, string close)
{
    private const string GenericCommand = "matrix";

    private readonly Separators _separators = new(open, close);

    public string Apply(IReadOnlyList<string> latexContents)
    {
        var command = Command;
        var matrix = $"\\begin{{{command}}}\n{string.Concat(latexContents)}\n\\end{{{command}}}";
        return command == GenericCommand ? _separators.Wrap(matrix) : matrix;
    }

    private string Command
    {
        get
        {
            if (_separators.AreParentheses())
            {
                return "pmatrix";
            }

            if (_separators.AreSquareBrackets())
            {
                return "bmatrix";
            }

            if (_separators.AreBrackets())
            {
                return "Bmatrix";
            }

            if (_separators.AreDivides())
            {
                return "vmatrix";
            }

            if (_separators.AreParallels())
            {
                return "Vmatrix";
            }

            return _separators.AreNotEqual() ? GenericCommand : "bmatrix";
        }
    }
}

internal sealed class MFenced : ElementConverter
{
    private readonly string _open;
    private readonly string _close;

    public MFenced(MathMLElement element, ConversionMemo? memo)
        : base(element, memo)
    {
        _open = element.Attribute("open") ?? string.Empty;
        _close = element.Attribute("close") ?? string.Empty;
    }

    public override string Convert()
    {
        var latexChildren = MathmlElement.Children.Select(ConvertChild).ToList();
        if (IsThereRelativeOfName(MathmlElement.Children, "mtable"))
        {
            return new Matrix(_open, _close).Apply(latexChildren);
        }

        var separatorsAttr = MathmlElement.Attribute("separators");
        var hasSeparatorsAttribute = separatorsAttr != null;

        // Array.from iterates code points.
        var separatorsArray = new List<string>();
        if (!string.IsNullOrEmpty(separatorsAttr))
        {
            for (var i = 0; i < separatorsAttr!.Length; i++)
            {
                var length =
                    char.IsHighSurrogate(separatorsAttr[i]) && i + 1 < separatorsAttr.Length
                        ? 2
                        : 1;
                separatorsArray.Add(separatorsAttr.Substring(i, length));
                i += length - 1;
            }
        }

        // Use comma default only if no separators attribute was provided.
        var defaultSeparator = !hasSeparatorsAttribute ? "," : string.Empty;
        return new Vector(_open, _close, separatorsArray, defaultSeparator).Apply(latexChildren);
    }

    /// <summary>Iterative depth-first search, so a deeply nested subtree cannot overflow the stack.</summary>
    private static bool IsThereRelativeOfName(
        IEnumerable<MathMLElement> mathmlElements,
        string elementName
    )
    {
        var stack = new Stack<MathMLElement>(mathmlElements);
        while (stack.Count > 0)
        {
            var element = stack.Pop();
            if (element.Name == elementName)
            {
                return true;
            }

            foreach (var child in element.Children)
            {
                stack.Push(child);
            }
        }

        return false;
    }
}

/// <summary>Converts the <c>linethickness</c> attribute of an <c>mfrac</c> into a LaTeX length.</summary>
internal sealed class LineThickness(string? raw)
{
    private const double DefaultRulePt = 0.4;
    private const double PtPerPx = 0.75;

    private static readonly string[] TexLengthUnits =
    [
        "pt",
        "pc",
        "in",
        "cm",
        "mm",
        "em",
        "ex",
        "bp",
        "dd",
        "cc",
    ];

    private static readonly Regex Length = new(
        @"^(-?[0-9]*\.?[0-9]+)\s*([a-z%]*)\z",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1)
    );

    public string? ToLaTeX()
    {
        if (string.IsNullOrEmpty(raw))
        {
            return null;
        }

        var value = raw!.TrimJs().ToLowerInvariant();

        // Keywords. medium equals the default bar; thin/thick are renderer-defined.
        if (value == "medium")
        {
            return null;
        }

        if (value == "thin")
        {
            return FormatPoints(DefaultRulePt * 0.5);
        }

        if (value == "thick")
        {
            return FormatPoints(DefaultRulePt * 2);
        }

        var match = Length.Match(value);
        if (!match.Success)
        {
            return null;
        }

        var amount = double.Parse(
            match.Groups[1].Value,
            NumberStyles.Float,
            CultureInfo.InvariantCulture
        );
        var unit = match.Groups[2].Value;
        if (amount == 0)
        {
            return "0pt";
        }

        // Unitless number: a multiplier of the default rule thickness.
        if (unit.Length == 0)
        {
            return amount == 1 ? null : FormatPoints(amount * DefaultRulePt);
        }

        // Pixels are not a TeX unit, approximated with points (1px = 0.75pt at 96dpi).
        if (unit == "px")
        {
            return FormatPoints(amount * PtPerPx);
        }

        // Percentage: relative to the default rule thickness.
        if (unit == "%")
        {
            return FormatPoints(amount / 100 * DefaultRulePt);
        }

        // Absolute lengths LaTeX understands pass through unchanged.
        if (Array.IndexOf(TexLengthUnits, unit) >= 0)
        {
            return amount.ToString("R", CultureInfo.InvariantCulture) + unit;
        }

        // Unknown unit: fall back to the default bar.
        return null;
    }

    private static string FormatPoints(double valuePt) =>
        (Math.Floor((valuePt * 10000) + 0.5) / 10000).ToString("R", CultureInfo.InvariantCulture)
        + "pt";
}

internal sealed class MFrac(MathMLElement element, ConversionMemo? memo)
    : ElementConverter(element, memo)
{
    public override string Convert()
    {
        RequireChildren(2);
        var num = ConvertChild(MathmlElement.Children[0]);
        var den = ConvertChild(MathmlElement.Children[1]);
        if (MathmlElement.HasTruthyAttribute("bevelled"))
        {
            var wrapper = new ParenthesisWrapper();
            return $"{wrapper.WrapIfMoreThanOneChar(num)}/{wrapper.WrapIfMoreThanOneChar(den)}";
        }

        var thickness = new LineThickness(MathmlElement.Attribute("linethickness")).ToLaTeX();
        if (thickness != null)
        {
            return $"\\genfrac{{}}{{}}{{{thickness}}}{{}}{{{num}}}{{{den}}}";
        }

        return $"\\frac{{{num}}}{{{den}}}";
    }
}

internal sealed class MRoot(MathMLElement element, ConversionMemo? memo)
    : ElementConverter(element, memo)
{
    public override string Convert()
    {
        RequireChildren(2);
        var content = ConvertChild(MathmlElement.Children[0]);
        var rootIndex = ConvertChild(MathmlElement.Children[1]);
        return $"\\sqrt[{rootIndex}]{{{content}}}";
    }
}

internal sealed class MAction(MathMLElement element, ConversionMemo? memo)
    : ElementConverter(element, memo)
{
    public override string Convert()
    {
        if (IsToggle())
        {
            return JoinChildren(" \\Longrightarrow ");
        }

        return MathmlElement.Children.Count > 0
            ? ConvertChild(MathmlElement.Children[0])
            : string.Empty;
    }

    private bool IsToggle()
    {
        var actiontype = MathmlElement.Attribute("actiontype");
        return actiontype == "toggle" || string.IsNullOrEmpty(actiontype);
    }
}

internal sealed class MEnclose(MathMLElement element, ConversionMemo? memo)
    : ElementConverter(element, memo)
{
    public override string Convert()
    {
        var latexJoinedChildren = JoinChildren(" ");
        var notation = MathmlElement.HasTruthyAttribute("notation")
            ? MathmlElement.Attribute("notation")
            : "longdiv";
        return notation switch
        {
            "actuarial" => $"\\overline{{\\left.{latexJoinedChildren}\\right|}}",
            "radical" => $"\\sqrt{{{latexJoinedChildren}}}",
            "box" or "roundedbox" or "circle" => $"\\boxed{{{latexJoinedChildren}}}",
            "left" => $"\\left|{latexJoinedChildren}",
            "right" => $"{latexJoinedChildren}\\right|",
            "top" => $"\\overline{{{latexJoinedChildren}}}",
            "bottom" => $"\\underline{{{latexJoinedChildren}}}",
            "updiagonalstrike" => $"\\cancel{{{latexJoinedChildren}}}",
            "downdiagonalstrike" => $"\\bcancel{{{latexJoinedChildren}}}",
            "updiagonalarrow" => $"\\cancelto{{}}{{{latexJoinedChildren}}}",
            "verticalstrike" or "horizontalstrike" => $"\\hcancel{{{latexJoinedChildren}}}",
            "madruwb" => $"\\underline{{{latexJoinedChildren}\\right|}}",
            "phasorangle" => $"{{\\angle \\underline{{{latexJoinedChildren}}}}}",
            _ => $"\\overline{{\\left.\\right){latexJoinedChildren}}}",
        };
    }
}

internal sealed class MError(MathMLElement element, ConversionMemo? memo)
    : ElementConverter(element, memo)
{
    public override string Convert() => $"\\color{{red}}{{{JoinChildren(" ")}}}";
}

internal sealed class MPhantom : IToLaTeXConverter
{
    public string Convert() => string.Empty;
}

internal sealed class MSup(MathMLElement element, ConversionMemo? memo)
    : ElementConverter(element, memo)
{
    public override string Convert()
    {
        RequireChildren(2);
        return $"{ConvertScriptBase(MathmlElement.Children[0])}^{new BracketWrapper().Wrap(ConvertChild(MathmlElement.Children[1]))}";
    }
}

internal sealed class MSub(MathMLElement element, ConversionMemo? memo)
    : ElementConverter(element, memo)
{
    public override string Convert()
    {
        RequireChildren(2);
        return $"{ConvertScriptBase(MathmlElement.Children[0])}_{new BracketWrapper().Wrap(ConvertChild(MathmlElement.Children[1]))}";
    }
}

internal sealed class MSubsup(MathMLElement element, ConversionMemo? memo)
    : ElementConverter(element, memo)
{
    public override string Convert()
    {
        RequireChildren(3);
        var wrapper = new BracketWrapper();
        return $"{ConvertScriptBase(MathmlElement.Children[0])}_{wrapper.Wrap(ConvertChild(MathmlElement.Children[1]))}^{wrapper.Wrap(ConvertChild(MathmlElement.Children[2]))}";
    }
}
