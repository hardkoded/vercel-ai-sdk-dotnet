// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using AngleSharp.Dom;

namespace Vercel.AI.WebFetch;

/// <summary>Content standardization helpers. Maps to <c>defuddle/src/standardize.ts</c>.</summary>
internal static class DefuddleStandardize
{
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
}
