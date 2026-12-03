// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

namespace Vercel.AI.WebFetch.MathMlToLatex;

/// <summary>A MathML element reduced to a name, text value, children and attributes.</summary>
internal sealed class MathMLElement
{
    public string Name { get; set; } = string.Empty;

    public string Value { get; set; } = string.Empty;

    public List<MathMLElement> Children { get; set; } = [];

    public Dictionary<string, string> Attributes { get; set; } = [];

    /// <summary>Returns an attribute value, or null when the attribute is absent.</summary>
    public string? Attribute(string name) =>
        Attributes.TryGetValue(name, out var value) ? value : null;

    /// <summary>JavaScript truthiness of an attribute: present and not an empty string.</summary>
    public bool HasTruthyAttribute(string name) => !string.IsNullOrEmpty(Attribute(name));
}

/// <summary>Converts one MathML element to LaTeX.</summary>
internal interface IToLaTeXConverter
{
    string Convert();
}

/// <summary>
/// During an iterative conversion every child is converted before its parent and its LaTeX is
/// stored here, so the converters never recurse. Upstream keeps this memo in a module variable;
/// the port passes it down instead of sharing mutable static state.
/// </summary>
internal sealed class ConversionMemo
{
    public Dictionary<MathMLElement, string> Values { get; } = [];
}

/// <summary>Thrown when an element does not have the number of children its converter requires.</summary>
internal sealed class InvalidNumberOfChildrenException : Exception
{
    public InvalidNumberOfChildrenException(
        string tagName,
        int expectedNumberOfChild,
        int currentNumberOfChild,
        string comparison = "exactly"
    )
        : base(
            $"{tagName} tag must have {comparison} {expectedNumberOfChild} children. It's actually {currentNumberOfChild}"
        ) { }
}
