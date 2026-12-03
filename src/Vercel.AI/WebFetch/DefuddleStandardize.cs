// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using AngleSharp.Dom;

namespace Vercel.AI.WebFetch;

/// <summary>Standardizes extracted content. Maps to <c>defuddle/src/standardize.ts</c>.</summary>
internal static class DefuddleStandardize
{
    // Only the math and image rules are applied so far; the code and heading rules join them in this order upstream.
    private static readonly IReadOnlyList<ElementStandardizationRule> s_elementStandardizationRules =
    [
        .. DefuddleMath.MathRules,
        .. DefuddleImages.ImageRules,
    ];

    /// <summary>Removes leading and trailing <c>hr</c> elements, skipping whitespace text nodes. Maps to <c>removeOrphanedDividers</c>.</summary>
    public static void RemoveOrphanedDividers(IElement element)
    {
        // Remove leading <hr> elements (skipping whitespace text nodes)
        while (true)
        {
            var node = element.FirstChild;
            while (node is IText leading && string.IsNullOrWhiteSpace(leading.Data))
            {
                node = node.NextSibling;
            }

            if (node is IElement { LocalName: "hr" } hr)
            {
                hr.Remove();
            }
            else
            {
                break;
            }
        }

        // Remove trailing <hr> elements (skipping whitespace text nodes)
        while (true)
        {
            var node = element.LastChild;
            while (node is IText trailing && string.IsNullOrWhiteSpace(trailing.Data))
            {
                node = node.PreviousSibling;
            }

            if (node is IElement { LocalName: "hr" } hr)
            {
                hr.Remove();
            }
            else
            {
                break;
            }
        }

        // Collapse consecutive <hr> elements (skipping whitespace text nodes between them)
        foreach (var hr in element.QuerySelectorAll("hr").ToList())
        {
            if (hr.Parent is null)
            {
                continue;
            }

            var node = hr.NextSibling;
            while (node is not null)
            {
                if (node is IText text && string.IsNullOrWhiteSpace(text.Data))
                {
                    node = node.NextSibling;
                    continue;
                }

                if (node is IElement { TagName: "HR" } next)
                {
                    node = next.NextSibling;
                    next.Remove();
                    continue;
                }

                break;
            }
        }
    }

    /// <summary>Converts elements based on the standardization rules. Maps to the rule loop of <c>standardizeElements</c>.</summary>
    public static void StandardizeElements(IElement element, IDocument doc)
    {
        foreach (var rule in s_elementStandardizationRules)
        {
            IReadOnlyList<IElement> elements;
            try
            {
                elements = element.QuerySelectorAll(rule.Selector).ToList();
            }
            catch (DomException)
            {
                // Skip the rule gracefully when the selector is not supported.
                continue;
            }

            foreach (var el in elements)
            {
                // A previous transform in this rule may have detached the element.
                if (el.Parent == null)
                {
                    continue;
                }

                var transformed = rule.Transform(el, doc);
                if (!ReferenceEquals(transformed, el))
                {
                    el.Replace(transformed);
                }
            }
        }
    }

    /// <summary>
    /// Cleans up the HTML a site extractor built, as <c>standardizeContent</c> does for the main pipeline: strips attributes
    /// (keeping the classes the extractor emits), removes empty elements and extra <c>&lt;br&gt;</c> elements. Maps to
    /// <c>standardizeExtractorOutput</c>.
    /// </summary>
    public static void StandardizeExtractorOutput(IElement element)
    {
        StripUnwantedAttributes(element, true);
        RemoveEmptyElements(element);
        StripExtraBrElements(element);
    }

    // Keep the extractor's own class tokens and drop the page's. Returns the new attribute value, or an empty string when
    // nothing survives.
    private static string FilterExtractorClasses(string value) =>
        string.Join(
            " ",
            value
                .Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)
                .Where(DefuddleComments.IsExtractorClass)
        );

    private static bool IsSvgElement(IElement element) =>
        element.Closest("svg") != null || element.NamespaceUri == "http://www.w3.org/2000/svg";

    // Strips attributes that carry no meaning once the page's CSS is gone. With extractorOutput set (HTML built by a site
    // extractor) only the classes the extractor itself emits are kept (see IsExtractorClass).
    private static void StripUnwantedAttributes(IElement element, bool extractorOutput)
    {
        void ProcessElement(IElement el)
        {
            // SVG elements: preserve all rendering attributes but strip class (CSS is no longer available, so classes serve no
            // purpose)
            if (IsSvgElement(el))
            {
                if (el.HasAttribute("class"))
                {
                    el.RemoveAttribute("class");
                }

                return;
            }

            var tag = el.LocalName.ToLowerInvariant();
            foreach (var attr in el.Attributes.ToList())
            {
                var attrName = attr.Name.ToLowerInvariant();
                var attrValue = attr.Value;

                // Special cases for preserving specific attributes
                if (
                    (
                        attrName == "id"
                        && (
                            attrValue.StartsWith("fnref:", StringComparison.Ordinal) // Footnote reference
                            || attrValue.StartsWith("fn:", StringComparison.Ordinal) // Footnote content
                            || attrValue == "footnotes" // Footnotes container
                        )
                    )
                    // Preserve code block language classes, footnote backref class, and callout classes
                    || (
                        attrName == "class"
                        && (
                            (
                                tag == "code"
                                && attrValue.StartsWith("language-", StringComparison.Ordinal)
                            )
                            || attrValue == "footnote-backref"
                            || IsCalloutClass(attrValue)
                        )
                    )
                    // Marks the extractor output wrapper (emitted by BuildContentHtml).
                    || (extractorOutput && attrName == "data-defuddle")
                )
                {
                    continue;
                }

                // Extractor markup classes survive. The page-authored classes sitting next to them in the same attribute do not.
                if (extractorOutput && attrName == "class")
                {
                    var kept = FilterExtractorClasses(attrValue);
                    if (kept.Length > 0)
                    {
                        if (kept != attrValue)
                        {
                            el.SetAttribute("class", kept);
                        }

                        continue;
                    }
                }

                // Only standard attributes are allowed
                if (!DefuddleConstants.AllowedAttributes.Contains(attrName))
                {
                    el.RemoveAttribute(attr.Name);
                }
            }
        }

        ProcessElement(element);
        foreach (var descendant in element.QuerySelectorAll("*").ToList())
        {
            ProcessElement(descendant);
        }
    }

    // Matches /^callout(?:-|$)/.
    private static bool IsCalloutClass(string value) =>
        value == "callout" || value.StartsWith("callout-", StringComparison.Ordinal);

    private static void RemoveEmptyElements(IElement element)
    {
        static bool IsEmptyElement(IElement el)
        {
            if (DefuddleConstants.AllowedEmptyElements.Contains(el.LocalName.ToLowerInvariant()))
            {
                return false;
            }

            // Special case: divs that only contain spans with commas
            if (el.TagName == "DIV")
            {
                var children = el.Children;
                if (children.Length > 0)
                {
                    var allCommaSpans = true;
                    foreach (var child in children)
                    {
                        if (child.TagName != "SPAN")
                        {
                            allCommaSpans = false;
                            break;
                        }

                        var content = child.TextContent.Trim();
                        if (content != "," && content != string.Empty && content != " ")
                        {
                            allCommaSpans = false;
                            break;
                        }
                    }

                    if (allCommaSpans)
                    {
                        return true;
                    }
                }
            }

            var textContent = el.TextContent;
            if (textContent.Trim().Length > 0 || textContent.Contains(' '))
            {
                return false;
            }

            // Check if element has no meaningful children (no element children, only whitespace text)
            if (!el.HasChildNodes)
            {
                return true;
            }

            foreach (var node in el.ChildNodes)
            {
                // <br> elements are non-content spacers: treat them as empty
                if (node is IElement child && child.LocalName.ToLowerInvariant() == "br")
                {
                    continue;
                }

                if (node.NodeType != NodeType.Text)
                {
                    return false;
                }

                var nodeText = node.TextContent;
                if (nodeText.Trim().Length > 0 || nodeText.Contains(' '))
                {
                    return false;
                }
            }

            return true;
        }

        // Process deepest-first in a single pass by reversing the element list (document order reversed puts descendants first)
        var allElements = element.QuerySelectorAll("*").Reverse().ToList();
        foreach (var el in allElements)
        {
            if (el.ParentElement != null && IsEmptyElement(el))
            {
                el.Remove();
            }
        }
    }

    private static void StripExtraBrElements(IElement element)
    {
        var consecutiveBrs = new List<IElement>();

        // Collapses a run of consecutive br elements to two
        void ProcessBrs()
        {
            if (consecutiveBrs.Count > 2)
            {
                for (var i = 2; i < consecutiveBrs.Count; i++)
                {
                    consecutiveBrs[i].Remove();
                }
            }

            consecutiveBrs = [];
        }

        foreach (var currentNode in element.GetElementsByTagName("br").ToList())
        {
            var isConsecutive = false;
            if (consecutiveBrs.Count > 0)
            {
                var lastBr = consecutiveBrs[consecutiveBrs.Count - 1];
                if (ReferenceEquals(SkipWhitespace(currentNode, previous: true), lastBr))
                {
                    isConsecutive = true;
                }
            }

            if (isConsecutive)
            {
                consecutiveBrs.Add(currentNode);
            }
            else
            {
                ProcessBrs();
                consecutiveBrs = [currentNode];
            }
        }

        ProcessBrs();

        // Remove <br> elements (or groups of <br>) between block-level elements, and trailing <br> inside blocks. CMS editors
        // often insert standalone <br> as spacers between paragraphs, figures, and headings. These are redundant because block
        // elements already produce spacing.
        foreach (var br in element.GetElementsByTagName("br").ToList())
        {
            var parent = br.ParentElement;
            if (parent == null)
            {
                continue;
            }

            if (br.Closest("pre, code") != null)
            {
                continue;
            }

            var parentTag = parent.LocalName.ToLowerInvariant();

            // Case 1: <br> (or consecutive group) between block-level siblings
            if (DefuddleConstants.BlockLevelElements.Contains(parentTag) || parentTag == "body")
            {
                var group = new List<IElement> { br };
                var scan = SkipWhitespace(br, previous: false);
                while (
                    scan is IElement scanElement && scanElement.LocalName.ToLowerInvariant() == "br"
                )
                {
                    group.Add(scanElement);
                    scan = SkipWhitespace(scanElement, previous: false);
                }

                var prev = SkipWhitespace(group[0], previous: true);
                var next = SkipWhitespace(group[group.Count - 1], previous: false);
                var prevIsBlock =
                    prev is IElement prevElement
                    && DefuddleConstants.BlockLevelElements.Contains(
                        prevElement.LocalName.ToLowerInvariant()
                    );
                var nextIsBlock =
                    next is IElement nextElement
                    && DefuddleConstants.BlockLevelElements.Contains(
                        nextElement.LocalName.ToLowerInvariant()
                    );

                if ((prevIsBlock && nextIsBlock) || (prevIsBlock && next == null) || prev == null)
                {
                    foreach (var b in group)
                    {
                        b.Remove();
                    }

                    continue;
                }
            }

            // Case 2: trailing <br> inside a block element, e.g. <p>Some text. <br></p>
            if (
                DefuddleConstants.BlockLevelElements.Contains(parentTag)
                && SkipWhitespace(br, previous: false) == null
            )
            {
                br.Remove();
            }
        }
    }

    // Walks siblings in one direction, skipping whitespace-only text nodes.
    private static INode? SkipWhitespace(INode node, bool previous)
    {
        var sibling = previous ? node.PreviousSibling : node.NextSibling;
        while (
            sibling != null
            && sibling.NodeType == NodeType.Text
            && string.IsNullOrWhiteSpace(sibling.TextContent)
        )
        {
            sibling = previous ? sibling.PreviousSibling : sibling.NextSibling;
        }

        return sibling;
    }
}
