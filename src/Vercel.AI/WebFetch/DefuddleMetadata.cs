// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

// Ported from defuddle (MIT, Copyright (c) 2025 Steph Ango). See the NOTICE file.

using System.Linq;
using System.Net;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using AngleSharp.Dom;

namespace Vercel.AI.WebFetch;

/// <summary>A <c>meta</c> tag of the page. Maps to <c>MetaTagItem</c> in <c>defuddle/src/types.ts</c>.</summary>
internal sealed record MetaTagItem(string? Name, string? Property, string? Content);

/// <summary>Extracts page metadata. Maps to <c>MetadataExtractor</c> in <c>defuddle/src/metadata.ts</c>. Only the title and the description are ported.</summary>
internal static class MetadataExtractor
{
    private const string Separators = "[|\\-–—/·]";

    private static readonly TimeSpan s_timeout = TimeSpan.FromSeconds(2);

    private static readonly Regex s_placeholderBraces = new("[{}]", RegexOptions.None, s_timeout);

    private static readonly Regex s_placeholderHash = new(
        "^#[a-zA-Z]",
        RegexOptions.None,
        s_timeout
    );

    private static readonly Regex s_letterOrDigit = new(
        "[\\p{L}\\p{N}]",
        RegexOptions.None,
        s_timeout
    );

    private static readonly Regex s_allSeparators = new(
        "\\s+" + Separators + "\\s+",
        RegexOptions.None,
        s_timeout
    );

    private static readonly Regex s_strongSeparators = new(
        "\\s+([|/·])\\s+",
        RegexOptions.None,
        s_timeout
    );

    private static readonly Regex s_dashSeparators = new(
        "\\s+[-–—]\\s+",
        RegexOptions.None,
        s_timeout
    );

    private static readonly Regex s_trailingExtension = new(
        "\\.[^.]+\\z",
        RegexOptions.None,
        s_timeout
    );

    private static readonly Regex s_nonAlphanumeric = new(
        "[^a-z0-9]",
        RegexOptions.None,
        s_timeout
    );

    private static readonly Regex s_arrayIndex = new(
        "^\\[\\d+\\]\\z",
        RegexOptions.None,
        s_timeout
    );

    /// <summary>
    /// Returns the cleaned page title, or an empty string. The title is read from the meta tags, the schema.org data, the
    /// <c>title</c> element and the first heading, and the site name is dropped from it. Maps to the <c>title</c> of <c>MetadataExtractor.extract</c>.
    /// </summary>
    public static string ExtractTitle(
        IDocument doc,
        IReadOnlyList<JsonNode?> schemaOrgData,
        IReadOnlyList<MetaTagItem> metaTags,
        string? pageUrl
    )
    {
        var domain = string.Empty;
        if (
            !string.IsNullOrEmpty(pageUrl)
            && pageUrl != "about:blank"
            && Uri.TryCreate(pageUrl, UriKind.Absolute, out var uri)
            && !string.IsNullOrEmpty(uri.Host)
        )
        {
            domain = uri.Host.StartsWith("www.", StringComparison.Ordinal)
                ? uri.Host.Substring(4)
                : uri.Host;
        }

        var siteName = GetSiteName(schemaOrgData, metaTags);
        var (title, _) = CleanTitle(
            GetBestTitle(doc, schemaOrgData, metaTags, domain, siteName),
            siteName
        );
        return title;
    }

    /// <summary>
    /// Returns the page description, or an empty string. It is read from the meta tags and the schema.org data. Maps to
    /// <c>getDescription</c> in <c>metadata.ts</c>.
    /// </summary>
    public static string GetDescription(
        IReadOnlyList<JsonNode?> schemaOrgData,
        IReadOnlyList<MetaTagItem> metaTags
    ) =>
        FirstValid([
            () => GetMetaContent(metaTags, "name", "description"),
            () => GetMetaContent(metaTags, "property", "description"),
            () => GetMetaContent(metaTags, "property", "og:description"),
            () => GetSchemaProperty(schemaOrgData, "description"),
            () => GetMetaContent(metaTags, "name", "twitter:description"),
            () => GetMetaContent(metaTags, "name", "sailthru.description"),
        ]);

    /// <summary>Collects the <c>meta</c> tags that have content. Maps to <c>_collectMetaTags</c> in <c>defuddle.ts</c>.</summary>
    public static List<MetaTagItem> CollectMetaTags(IDocument doc)
    {
        var tags = new List<MetaTagItem>();
        foreach (var meta in doc.QuerySelectorAll("meta"))
        {
            var content = meta.GetAttribute("content");
            if (!string.IsNullOrEmpty(content))
            {
                tags.Add(
                    new MetaTagItem(
                        meta.GetAttribute("name"),
                        meta.GetAttribute("property"),
                        content
                    )
                );
            }
        }

        return tags;
    }

    /// <summary>Reads the schema.org JSON-LD data of the page. Maps to <c>_extractSchemaOrgData</c> in <c>defuddle.ts</c>.</summary>
    public static List<JsonNode?> ExtractSchemaOrgData(IDocument doc)
    {
        var items = new List<JsonNode?>();
        foreach (var script in doc.QuerySelectorAll("script[type=\"application/ld+json\"]"))
        {
            var json = CleanJson(script.TextContent ?? string.Empty);
            try
            {
                var data = JsonNode.Parse(
                    json,
                    documentOptions: new JsonDocumentOptions { MaxDepth = 64 }
                );
                if (data is JsonObject obj && obj["@graph"] is JsonArray graph)
                {
                    items.AddRange(graph);
                }
                else
                {
                    items.Add(data);
                }
            }
            catch (JsonException)
            {
                // Defuddle logs the error and skips the script.
            }
        }

        return items.Select(DecodeStrings).ToList();
    }

    private static string CleanJson(string text)
    {
        text = Regex.Replace(
            text,
            "/\\*[\\s\\S]*?\\*/|^\\s*//.*$",
            string.Empty,
            RegexOptions.Multiline,
            s_timeout
        );
        text = Regex.Replace(
            text,
            "^\\s*<!\\[CDATA\\[([\\s\\S]*?)\\]\\]>\\s*\\z",
            "$1",
            RegexOptions.None,
            s_timeout
        );
        text = Regex.Replace(
            text,
            "^\\s*(\\*/|/\\*)\\s*|\\s*(\\*/|/\\*)\\s*\\z",
            string.Empty,
            RegexOptions.None,
            s_timeout
        );
        return text.Trim();
    }

    private static JsonNode? DecodeStrings(JsonNode? item)
    {
        switch (item)
        {
            case JsonValue value when value.TryGetValue<string>(out var text):
                return JsonValue.Create(WebUtility.HtmlDecode(text));
            case JsonArray array:
                var decodedArray = new JsonArray();
                foreach (var element in array)
                {
                    decodedArray.Add(DecodeStrings(element));
                }

                return decodedArray;
            case JsonObject obj:
                var decodedObject = new JsonObject();
                foreach (var property in obj)
                {
                    decodedObject[property.Key] = DecodeStrings(property.Value);
                }

                return decodedObject;
            default:
                return item?.DeepClone();
        }
    }

    // Returns true if the string is not a usable metadata value: an unresolved template literal (e.g. "#author.fullName}",
    // "{{title}}") or a placeholder with no letters or digits (e.g. ". .", "-", "_") that some CMSes emit for an empty field.
    private static bool IsPlaceholderValue(string s) =>
        s_placeholderBraces.IsMatch(s)
        || s_placeholderHash.IsMatch(s)
        || !s_letterOrDigit.IsMatch(s);

    // Returns the first candidate that is not empty and not a placeholder.
    // Takes functions so that expensive sources are only evaluated until the first usable value is found.
    private static string FirstValid(IEnumerable<Func<string>> thunks)
    {
        foreach (var thunk in thunks)
        {
            var v = thunk();
            if (!string.IsNullOrEmpty(v) && !IsPlaceholderValue(v))
            {
                return v;
            }
        }

        return string.Empty;
    }

    private static string GetSiteName(
        IReadOnlyList<JsonNode?> schemaOrgData,
        IReadOnlyList<MetaTagItem> metaTags
    )
    {
        var candidate = FirstValid([
            () => GetSchemaProperty(schemaOrgData, "publisher.name"),
            () => GetMetaContent(metaTags, "property", "og:site_name"),
            () => GetMetaContent(metaTags, "name", "og:site_name"),
            () => GetSchemaProperty(schemaOrgData, "WebSite.name"),
            () => GetSchemaProperty(schemaOrgData, "sourceOrganization.name"),
            () => GetMetaContent(metaTags, "name", "copyright"),
            () => GetSchemaProperty(schemaOrgData, "copyrightHolder.name"),
            () => GetSchemaProperty(schemaOrgData, "isPartOf.name"),
            () => GetMetaContent(metaTags, "name", "application-name"),
        ]);

        // Reject candidates that are too long to be a real site name: some pages set og:site_name to the full page title.
        return candidate.Length > 0 && ContentScorer.CountWords(candidate) > 6
            ? string.Empty
            : candidate;
    }

    private static string GetBestTitle(
        IDocument doc,
        IReadOnlyList<JsonNode?> schemaOrgData,
        IReadOnlyList<MetaTagItem> metaTags,
        string domain,
        string siteName
    )
    {
        var candidates = new[]
        {
            GetMetaContent(metaTags, "property", "og:title"),
            GetMetaContent(metaTags, "name", "twitter:title"),
            GetSchemaProperty(schemaOrgData, "headline"),
            GetMetaContent(metaTags, "name", "title"),
            GetMetaContent(metaTags, "name", "sailthru.title"),
            doc.QuerySelector("title")?.TextContent?.Trim() ?? string.Empty,
            doc.QuerySelector("h1")?.TextContent?.Trim() ?? string.Empty,
        }
            .Where(c => !string.IsNullOrEmpty(c) && !IsPlaceholderValue(c))
            .ToList();

        if (candidates.Count == 0)
        {
            return string.Empty;
        }

        var authorMeta = GetMetaContent(metaTags, "property", "author");
        if (authorMeta.Length == 0)
        {
            authorMeta = GetMetaContent(metaTags, "name", "author");
        }

        // Pre-normalize identifiers once rather than per candidate
        var authorNorm = authorMeta.Trim().ToLowerInvariant();
        var siteNorm = siteName.Trim().ToLowerInvariant();
        var domainNorm =
            domain.Length > 0
                ? s_nonAlphanumeric.Replace(
                    s_trailingExtension.Replace(domain, string.Empty).ToLowerInvariant(),
                    string.Empty
                )
                : string.Empty;

        // Return the first candidate that is not a site identifier (brand or domain name).
        // Falls back to the first candidate if all are identifiers.
        return candidates.FirstOrDefault(c =>
            !IsSiteIdentifier(c, authorNorm, siteNorm, domainNorm)
        ) ?? candidates[0];
    }

    private static bool IsSiteIdentifier(
        string candidate,
        string authorNorm,
        string siteNorm,
        string domainNorm
    )
    {
        var norm = candidate.Trim().ToLowerInvariant();
        if (authorNorm.Length > 0 && norm == authorNorm)
        {
            return true;
        }

        if (siteNorm.Length > 0 && norm == siteNorm)
        {
            return true;
        }

        return domainNorm.Length > 0 && s_nonAlphanumeric.Replace(norm, string.Empty) == domainNorm;
    }

    private static (string Title, string DetectedSiteName) CleanTitle(string title, string siteName)
    {
        if (title.Length == 0)
        {
            return (title, string.Empty);
        }

        // Try site-name-based removal.
        // Skip if the site name equals the title (broken metadata) or is too long to be a real site name.
        if (
            siteName.Length > 0
            && !string.Equals(siteName, title, StringComparison.OrdinalIgnoreCase)
            && ContentScorer.CountWords(siteName) <= 6
        )
        {
            var siteNameLower = siteName.ToLowerInvariant();

            // First try exact match: "Title | Site Name" or "Site Name | Title"
            var siteNameEscaped = Regex.Escape(siteName);
            var patterns = new[]
            {
                "\\s*" + Separators + "\\s*" + siteNameEscaped + "\\s*\\z",
                "^\\s*" + siteNameEscaped + "\\s*" + Separators + "\\s*",
            };

            foreach (var pattern in patterns)
            {
                var regex = new Regex(
                    pattern,
                    RegexOptions.IgnoreCase | RegexOptions.CultureInvariant,
                    s_timeout
                );
                if (regex.IsMatch(title))
                {
                    return (regex.Replace(title, string.Empty, 1).Trim(), siteName);
                }
            }

            // Fuzzy match: the title may use an abbreviated site name.
            // e.g. og:site_name="MDN Web Docs" but the title ends with "| MDN".
            // Split on all separators and strip trailing or leading segments that are substrings of the known site name.
            var allPositions = s_allSeparators
                .Matches(title)
                .Cast<Match>()
                .Select(m => (m.Index, m.Length))
                .ToList();

            if (allPositions.Count > 0)
            {
                // Try suffix: if the last segment matches the site name, also strip adjacent category segments
                // (e.g. "CORS - HTTP | MDN" → "CORS").
                var lastPos = allPositions[allPositions.Count - 1];
                var lastSegment = title
                    .Substring(lastPos.Index + lastPos.Length)
                    .Trim()
                    .ToLowerInvariant();
                if (lastSegment.Length > 0 && siteNameLower.Contains(lastSegment))
                {
                    // Walk backwards to also strip category breadcrumbs (short segments between the title and the site name)
                    var cutIndex = lastPos.Index;
                    for (var i = allPositions.Count - 2; i >= 0; i--)
                    {
                        var pos = allPositions[i];
                        var segment = title
                            .Substring(pos.Index + pos.Length, cutIndex - (pos.Index + pos.Length))
                            .Trim();
                        if (ContentScorer.CountWords(segment) > 3)
                        {
                            break;
                        }

                        cutIndex = pos.Index;
                    }

                    return (title.Substring(0, cutIndex).Trim(), siteName);
                }

                // Try prefix: if the first segment matches the site name, strip it
                var firstPos = allPositions[0];
                var prefixSegment = title.Substring(0, firstPos.Index).Trim().ToLowerInvariant();
                if (prefixSegment.Length > 0 && siteNameLower.Contains(prefixSegment))
                {
                    // Walk forward to strip adjacent category breadcrumbs
                    var cutIndex = firstPos.Index + firstPos.Length;
                    for (var i = 1; i < allPositions.Count; i++)
                    {
                        var pos = allPositions[i];
                        var segment = title.Substring(cutIndex, pos.Index - cutIndex).Trim();
                        if (ContentScorer.CountWords(segment) > 3)
                        {
                            break;
                        }

                        cutIndex = pos.Index + pos.Length;
                    }

                    return (title.Substring(cutIndex).Trim(), siteName);
                }
            }
        }

        // Heuristic fallback: if the title contains a separator with a short segment on one end (likely a site name)
        // and a longer segment on the other (the article title), strip the short segment.
        // Strong separators (|, /, ·) are unambiguous, so check both suffix and prefix.
        var strongResult = TrySeparatorSplit(
            title,
            s_strongSeparators,
            suffixOnly: false,
            (tW, sW) => sW <= 3 && tW >= 2 && tW >= sW * 2
        );
        if (strongResult is { } strong)
        {
            return strong;
        }

        // Dash separators (-, –, —) are commonly used within titles, so only strip the suffix position with stricter guards
        var dashResult = TrySeparatorSplit(title, s_dashSeparators, suffixOnly: true, (tW, sW) =>
            sW <= 2 && tW >= 2 && tW > sW
        );
        if (dashResult is { } dash)
        {
            return dash;
        }

        return (title.Trim(), string.Empty);
    }

    private static (string Title, string DetectedSiteName)? TrySeparatorSplit(
        string title,
        Regex pattern,
        bool suffixOnly,
        Func<int, int, bool> guard
    )
    {
        var positions = pattern
            .Matches(title)
            .Cast<Match>()
            .Select(m => (m.Index, m.Length))
            .ToList();
        if (positions.Count == 0)
        {
            return null;
        }

        // Try suffix: split at last separator
        var last = positions[positions.Count - 1];
        var suffixTitle = title.Substring(0, last.Index).Trim();
        var suffixSite = title.Substring(last.Index + last.Length).Trim();
        if (guard(ContentScorer.CountWords(suffixTitle), ContentScorer.CountWords(suffixSite)))
        {
            return (suffixTitle, suffixSite);
        }

        // Try prefix: split at first separator
        if (!suffixOnly)
        {
            var first = positions[0];
            var prefixSite = title.Substring(0, first.Index).Trim();
            var prefixTitle = title.Substring(first.Index + first.Length).Trim();
            if (guard(ContentScorer.CountWords(prefixTitle), ContentScorer.CountWords(prefixSite)))
            {
                return (prefixTitle, prefixSite);
            }
        }

        return null;
    }

    private static string GetMetaContent(
        IReadOnlyList<MetaTagItem> metaTags,
        string attr,
        string value
    ) => GetMetaContents(metaTags, attr, value).FirstOrDefault() ?? string.Empty;

    private static IEnumerable<string> GetMetaContents(
        IReadOnlyList<MetaTagItem> metaTags,
        string attr,
        string value
    ) =>
        metaTags
            .Where(tag =>
                string.Equals(
                    attr == "name" ? tag.Name : tag.Property,
                    value,
                    StringComparison.OrdinalIgnoreCase
                )
            )
            .Select(tag => tag.Content?.Trim() ?? string.Empty);

    /// <summary>Reads a dotted property path from the schema.org data. Maps to <c>getSchemaProperty</c> in <c>metadata.ts</c>.</summary>
    internal static string GetSchemaProperty(
        IReadOnlyList<JsonNode?> schemaOrgData,
        string property,
        string defaultValue = ""
    )
    {
        if (schemaOrgData.Count == 0)
        {
            return defaultValue;
        }

        var root = new JsonArray();
        foreach (var item in schemaOrgData)
        {
            root.Add(item?.DeepClone());
        }

        var props = property.Split('.');
        var results = SearchSchema(root, props, isExactMatch: true);
        if (results.Count == 0)
        {
            results = SearchSchema(root, props, isExactMatch: false);
        }

        var unique = results.Where(r => r.Length > 0).Distinct(StringComparer.Ordinal).ToList();
        return unique.Count > 0 ? string.Join(", ", unique) : defaultValue;
    }

    private static List<string> SearchSchema(JsonNode? data, string[] props, bool isExactMatch)
    {
        switch (data)
        {
            case JsonValue value:
                return value.TryGetValue<string>(out var text) && props.Length == 0 ? [text] : [];

            case JsonArray array:
                if (props.Length > 0 && s_arrayIndex.IsMatch(props[0]))
                {
                    var index = int.Parse(
                        props[0].Substring(1, props[0].Length - 2),
                        System.Globalization.CultureInfo.InvariantCulture
                    );
                    return index < array.Count && array[index] is { } indexed
                        ? SearchSchema(indexed, props.Skip(1).ToArray(), isExactMatch)
                        : [];
                }

                if (props.Length == 0 && array.All(IsStringOrNumber))
                {
                    return array.Select(item => item!.ToString()).ToList();
                }

                return array.SelectMany(item => SearchSchema(item, props, isExactMatch)).ToList();

            case JsonObject obj:
                var currentProp = props.Length > 0 ? props[0] : string.Empty;
                if (currentProp.Length == 0)
                {
                    return
                        obj["name"] is JsonValue name
                        && name.TryGetValue<string>(out var n)
                        && n.Length > 0
                        ? [n]
                        : [];
                }

                var remaining = props.Skip(1).ToArray();
                if (obj.ContainsKey(currentProp))
                {
                    return SearchSchema(obj[currentProp], remaining, isExactMatch: true);
                }

                if (!isExactMatch)
                {
                    var nested = new List<string>();
                    foreach (var property in obj)
                    {
                        if (property.Value is JsonObject or JsonArray)
                        {
                            nested.AddRange(
                                SearchSchema(property.Value, props, isExactMatch: false)
                            );
                        }
                    }

                    if (nested.Count > 0)
                    {
                        return nested;
                    }
                }

                return [];

            default:
                return [];
        }
    }

    private static bool IsStringOrNumber(JsonNode? node) =>
        node is JsonValue value
        && (
            value.GetValueKind() == JsonValueKind.String
            || value.GetValueKind() == JsonValueKind.Number
        );
}
