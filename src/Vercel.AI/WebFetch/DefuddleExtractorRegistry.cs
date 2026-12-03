// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using AngleSharp.Dom;

namespace Vercel.AI.WebFetch;

/// <summary>Creates an extractor. Stands for the <c>extractor</c> class constructor of an <c>ExtractorMapping</c>.</summary>
internal delegate BaseExtractor ExtractorFactory(
    IDocument document,
    string url,
    IReadOnlyList<JsonNode?>? schemaOrgData,
    ExtractorOptions? options
);

/// <summary>
/// Maps URL patterns to an extractor. A pattern is a string (matched as a substring of the host name) or a
/// <see cref="Regex"/> (matched against the whole URL). Maps to <c>ExtractorMapping</c> in <c>defuddle/src/extractor-registry.ts</c>.
/// </summary>
internal sealed class ExtractorMapping
{
    public IReadOnlyList<object> Patterns { get; init; } = [];

    public ExtractorFactory Extractor { get; init; } = null!;
}

/// <summary>Finds the site extractor of a URL. Maps to <c>ExtractorRegistry</c> in <c>defuddle/src/extractor-registry.ts</c>.</summary>
internal static class ExtractorRegistry
{
    private static readonly List<ExtractorMapping> s_mappings = [];

    static ExtractorRegistry()
    {
        Initialize();
    }

    /// <summary>Registers all extractors with their URL patterns. Maps to <c>initialize</c>.</summary>
    public static void Initialize()
    {
        // The site extractors are registered here, in upstream order, as they are ported (see the Web fetch issues of #1832).
        // An extractor registered earlier takes priority.

        // X Article extractor must be registered BEFORE Twitter to take priority.
        // DOM-based CanExtract() determines if page has article content.
        Register(
            new ExtractorMapping
            {
                Patterns = ["x.com", "twitter.com"],
                Extractor = (document, url, schemaOrgData, options) =>
                    new XArticleExtractor(document, url, schemaOrgData, options),
            }
        );
        Register(
            new ExtractorMapping
            {
                Patterns = ["twitter.com", new Regex(@"/x\.com/.*")],
                Extractor = (document, url, schemaOrgData, options) =>
                    new TwitterExtractor(document, url, schemaOrgData, options),
            }
        );
        Register(
            new ExtractorMapping
            {
                Patterns = ["x.com", "twitter.com"],
                Extractor = (document, url, schemaOrgData, options) =>
                    new XOembedExtractor(document, url, schemaOrgData, options),
            }
        );
        Register(
            new ExtractorMapping
            {
                Patterns = ["linkedin.com"],
                Extractor = (document, url, schemaOrgData, options) =>
                    new LinkedInExtractor(document, url, schemaOrgData, options),
            }
        );
        Register(
            new ExtractorMapping
            {
                Patterns = ["threads.net", "www.threads.com", "threads.com"],
                Extractor = (document, url, schemaOrgData, options) =>
                    new ThreadsExtractor(document, url, schemaOrgData, options),
            }
        );
        Register(
            new ExtractorMapping
            {
                Patterns = ["bsky.app"],
                Extractor = (document, url, schemaOrgData, options) =>
                    new BlueskyExtractor(document, url, schemaOrgData, options),
            }
        );
    }

    public static void Register(ExtractorMapping mapping)
    {
        lock (s_mappings)
        {
            s_mappings.Add(mapping);
        }
    }

    /// <summary>Removes a mapping, so a test can leave the registry as it found it.</summary>
    internal static bool Unregister(ExtractorMapping mapping)
    {
        lock (s_mappings)
        {
            return s_mappings.Remove(mapping);
        }
    }

    public static BaseExtractor? FindExtractor(
        IDocument document,
        string url,
        IReadOnlyList<JsonNode?>? schemaOrgData,
        ExtractorOptions? options
    ) => FindByPredicate(document, url, schemaOrgData, e => e.CanExtract(), options);

    public static BaseExtractor? FindAsyncExtractor(
        IDocument document,
        string url,
        IReadOnlyList<JsonNode?>? schemaOrgData,
        ExtractorOptions? options
    ) => FindByPredicate(document, url, schemaOrgData, e => e.CanExtractAsync(), options);

    public static BaseExtractor? FindPreferredAsyncExtractor(
        IDocument document,
        string url,
        IReadOnlyList<JsonNode?>? schemaOrgData,
        ExtractorOptions? options
    ) =>
        FindByPredicate(
            document,
            url,
            schemaOrgData,
            e => e.CanExtractAsync() && e.PrefersAsync(),
            options
        );

    private static BaseExtractor? FindByPredicate(
        IDocument document,
        string url,
        IReadOnlyList<JsonNode?>? schemaOrgData,
        Func<BaseExtractor, bool> predicate,
        ExtractorOptions? options
    )
    {
        // An invalid URL (new URL throws upstream) finds no extractor.
        if (!Uri.TryCreate(url, UriKind.Absolute, out var parsed))
        {
            return null;
        }

        try
        {
            var domain = parsed.IdnHost;
            ExtractorMapping[] mappings;
            lock (s_mappings)
            {
                mappings = [.. s_mappings];
            }

            foreach (var mapping in mappings)
            {
                var matches = mapping.Patterns.Any(pattern =>
                    pattern is Regex regex
                        ? regex.IsMatch(url)
                        : domain.Contains((string)pattern, StringComparison.Ordinal)
                );

                if (!matches)
                {
                    continue;
                }

                var instance = mapping.Extractor(document, url, schemaOrgData, options);
                if (predicate(instance))
                {
                    return instance;
                }
            }
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            // Upstream logs the error and finds no extractor.
            return null;
        }

        return null;
    }
}
