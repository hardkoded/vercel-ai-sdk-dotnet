// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.RegularExpressions;
using System.Xml;

namespace Vercel.AI.WebFetch.MathMlToLatex;

/// <summary>Converts MathML markup into LaTeX.</summary>
internal static class MathMLToLaTeX
{
    /// <summary>Converts every <c>math</c> element of the markup and joins the results.</summary>
    public static string Convert(string mathml)
    {
        var mathmlElements = new XmlToMathMLAdapter().Convert(mathml);
        return string.Concat(mathmlElements.Select(TreeToLatex.ConvertTreeToLatex)).TrimJs();
    }
}

/// <summary>Parses the markup as XML and turns every <c>math</c> element into a <see cref="MathMLElement"/>.</summary>
internal sealed class XmlToMathMLAdapter
{
    private static readonly Regex LineBreak = new(
        "\n|\r\n|\r",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1)
    );

    private readonly ErrorHandler _errorHandler = new();

    public List<MathMLElement> Convert(string xml)
    {
        xml = LineBreak.Replace(xml, string.Empty);
        xml = xml.Replace("mml:", string.Empty);
        return ElementsToMathMLAdapter.Convert(MathMLElements(xml));
    }

    private List<XmlElement> MathMLElements(string xml)
    {
        var document = Parse(xml, out var error);
        if (document == null && error != null)
        {
            // xmldom recovers from a value-less attribute by stripping it; do the same and re-parse.
            var fixedXml = _errorHandler.FixError(xml, error);
            if (!string.Equals(fixedXml, xml, StringComparison.Ordinal))
            {
                document = Parse(fixedXml, out _);
            }
        }

        var elements = new List<XmlElement>();
        if (document != null)
        {
            foreach (XmlNode node in document.GetElementsByTagName("math"))
            {
                if (node is XmlElement element)
                {
                    elements.Add(element);
                }
            }
        }

        return elements;
    }

    private static XmlDocument? Parse(string xml, out XmlException? error)
    {
        error = null;
        try
        {
            using var stringReader = new StringReader(xml);
            using var reader = new XmlTextReader(stringReader)
            {
                Namespaces = false,
                DtdProcessing = DtdProcessing.Prohibit,
                XmlResolver = null,
            };
            var document = new XmlDocument { PreserveWhitespace = true, XmlResolver = null };
            document.Load(reader);
            return document;
        }
        catch (XmlException ex)
        {
            error = ex;
            return null;
        }
    }
}

/// <summary>Repairs markup with attributes that have no value.</summary>
internal sealed class ErrorHandler
{
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(1);

    private static readonly Regex GenericMissingValue = new(
        @"(\<.* )(\w+=(?!\""|\'))(.*\>)",
        RegexOptions.Multiline | RegexOptions.CultureInvariant,
        Timeout
    );

    public string FixError(string xml, XmlException error)
    {
        if (!IsMissingAttributeValueError(error.Message))
        {
            return xml;
        }

        return FixMissingAttribute(xml);
    }

    private static string FixMissingAttribute(string xml)
    {
        while (GenericMissingValue.IsMatch(xml))
        {
            xml = GenericMissingValue.Replace(xml, "$1$3", 1);
        }

        return xml;
    }

    private static bool IsMissingAttributeValueError(string errorMessage) =>
        errorMessage.Contains("attribute", StringComparison.OrdinalIgnoreCase)
        || errorMessage.Contains("quote", StringComparison.OrdinalIgnoreCase)
        || errorMessage.Contains("'='", StringComparison.Ordinal);
}

/// <summary>Builds the <see cref="MathMLElement"/> tree of an XML element.</summary>
internal static class ElementsToMathMLAdapter
{
    public static List<MathMLElement> Convert(IEnumerable<XmlElement> els)
    {
        var result = new List<MathMLElement>();

        // Iterative depth-first build with an explicit stack, so deeply nested markup cannot
        // overflow the call stack. Children are pushed in reverse so they append in document order.
        var stack = new Stack<(XmlNode Node, List<MathMLElement> Target)>();
        foreach (var el in els.Reverse())
        {
            stack.Push((el, result));
        }

        while (stack.Count > 0)
        {
            var (xmlNode, target) = stack.Pop();
            if (xmlNode is not XmlElement el)
            {
                continue;
            }

            var node = ConvertElement(el);
            target.Add(node);
            if (!HasElementChild(el))
            {
                continue;
            }

            for (var i = el.ChildNodes.Count - 1; i >= 0; i--)
            {
                stack.Push((el.ChildNodes[i]!, node.Children));
            }
        }

        return result;
    }

    private static MathMLElement ConvertElement(XmlElement el) =>
        new()
        {
            Name = el.Name,
            Attributes = ConvertElementAttributes(el.Attributes),
            Value = HasElementChild(el) ? string.Empty : el.InnerText,
        };

    private static Dictionary<string, string> ConvertElementAttributes(
        XmlAttributeCollection attributes
    )
    {
        var result = new Dictionary<string, string>();
        foreach (XmlAttribute attr in attributes)
        {
            // An attribute written without a value reads back as its own name.
            result[attr.Name] = attr.Value == attr.Name ? string.Empty : attr.Value;
        }

        return result;
    }

    private static bool HasElementChild(XmlElement el)
    {
        foreach (XmlNode child in el.ChildNodes)
        {
            if (
                child.NodeType
                is not (
                    XmlNodeType.Text
                    or XmlNodeType.Whitespace
                    or XmlNodeType.SignificantWhitespace
                )
            )
            {
                return true;
            }
        }

        return false;
    }
}
