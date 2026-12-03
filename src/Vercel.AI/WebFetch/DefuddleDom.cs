// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text;
using AngleSharp.Dom;

namespace Vercel.AI.WebFetch;

/// <summary>DOM and string helpers of the content extractor. Maps to <c>defuddle/src/utils/dom.ts</c>.</summary>
internal static class DefuddleDom
{
    /// <summary>Escapes the characters that are special in HTML text and attribute values. Maps to <c>escapeHtml</c>.</summary>
    public static string EscapeHtml(string text) =>
        text.Replace("&", "&amp;")
            .Replace("<", "&lt;")
            .Replace(">", "&gt;")
            .Replace("\"", "&quot;");

    /// <summary>Parses an HTML string into a fragment owned by <paramref name="document"/>. Maps to <c>parseHTML</c>.</summary>
    public static IDocumentFragment ParseHtml(IDocument document, string html)
    {
        var container = document.CreateElement("div");
        container.InnerHtml = html;
        var fragment = document.CreateDocumentFragment();
        foreach (var child in container.ChildNodes.ToArray())
        {
            fragment.AppendChild(child);
        }

        return fragment;
    }

    /// <summary>Checks for a dangerous protocol (javascript:, blob:, non-image data:). Maps to <c>isDangerousUrl</c>.</summary>
    public static bool IsDangerousUrl(string url, bool allowInlineImage = true)
    {
        var builder = new StringBuilder(url.Length);
        foreach (var c in url)
        {
            if (!(TurndownDom.IsJsWhitespace(c) || c <= '\u001f'))
            {
                builder.Append(char.ToLowerInvariant(c));
            }
        }

        var normalized = builder.ToString();
        if (
            normalized.StartsWith("javascript:", StringComparison.Ordinal)
            || normalized.StartsWith("blob:", StringComparison.Ordinal)
        )
        {
            return true;
        }

        if (normalized.StartsWith("data:", StringComparison.Ordinal))
        {
            return !(
                allowInlineImage && normalized.StartsWith("data:image/", StringComparison.Ordinal)
            );
        }

        return false;
    }

    /// <summary>Reads an element's inner HTML. Maps to <c>serializeHTML</c>.</summary>
    public static string SerializeHtml(IElement element) => element.InnerHtml;

    /// <summary>Unwraps an element: replaces it with its child nodes.</summary>
    internal static void ReplaceWithChildren(IElement element) =>
        element.Replace([.. element.ChildNodes]);

    /// <summary>
    /// <c>new Date(value).toISOString().split('T')[0]</c>. Throws <see cref="FormatException"/> where JavaScript throws a
    /// <c>RangeError</c> for an invalid date.
    /// </summary>
    internal static string ToIsoDateString(string value)
    {
        if (
            !DateTimeOffset.TryParse(
                value,
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.AssumeUniversal,
                out var date
            )
        )
        {
            throw new FormatException("Invalid time value");
        }

        return date.UtcDateTime.ToString(
            "yyyy-MM-dd",
            System.Globalization.CultureInfo.InvariantCulture
        );
    }
}
