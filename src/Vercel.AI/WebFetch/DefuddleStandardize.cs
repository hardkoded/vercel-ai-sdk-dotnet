// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using AngleSharp.Dom;

namespace Vercel.AI.WebFetch;

/// <summary>Applies the element standardization rules. Maps to <c>standardizeElements</c> in <c>defuddle/src/standardize.ts</c>.</summary>
internal static class DefuddleStandardize
{
    /// <summary>The rules applied so far. Maps to <c>ELEMENT_STANDARDIZATION_RULES</c>.</summary>
    private static readonly IReadOnlyList<DefuddleStandardizationRule> s_elementStandardizationRules =
    [
        .. DefuddleImages.ImageRules,
    ];

    /// <summary>Converts elements based on the standardization rules.</summary>
    public static void StandardizeElements(IElement element, IDocument doc)
    {
        foreach (var rule in s_elementStandardizationRules)
        {
            IEnumerable<IElement> elements;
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
}
