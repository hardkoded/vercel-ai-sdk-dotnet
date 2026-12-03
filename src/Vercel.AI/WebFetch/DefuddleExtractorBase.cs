// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using AngleSharp.Dom;
using Vercel.AI.Util;

namespace Vercel.AI.WebFetch;

/// <summary>The result of a site extractor. Maps to <c>ExtractorResult</c> in <c>defuddle/src/types/extractors.ts</c>.</summary>
internal sealed class ExtractorResult
{
    public string Content { get; init; } = string.Empty;

    public string ContentHtml { get; init; } = string.Empty;

    /// <summary>When set, the generic pipeline runs again with this selector as the content root.</summary>
    public string? ContentSelector { get; init; }

    public Dictionary<string, string>? ExtractedContent { get; init; }

    /// <summary>
    /// Extractor variables. The standard keys (<c>title</c>, <c>author</c>, <c>published</c>, <c>site</c>, <c>description</c>,
    /// <c>image</c>, <c>language</c>) override the page metadata, the others are custom.
    /// </summary>
    public Dictionary<string, string>? Variables { get; init; }
}

/// <summary>Options an extractor receives. Maps to <c>ExtractorOptions</c> in <c>defuddle/src/extractors/_base.ts</c>.</summary>
internal sealed class ExtractorOptions
{
    /// <summary>Which replies to include. Defaults to <see cref="WebFetchIncludeReplies.Extractors"/>.</summary>
    public WebFetchIncludeReplies? IncludeReplies { get; init; }

    /// <summary>Preferred language of the content.</summary>
    public string? Language { get; init; }

    /// <summary>Fetch function of async extractors. Falls back to <see cref="Download.Fetch"/>.</summary>
    public DownloadFetch? Fetch { get; init; }
}

/// <summary>Base class of the site extractors. Maps to <c>BaseExtractor</c> in <c>defuddle/src/extractors/_base.ts</c>.</summary>
internal abstract class BaseExtractor
{
    protected BaseExtractor(
        IDocument document,
        string url,
        IReadOnlyList<JsonNode?>? schemaOrgData,
        ExtractorOptions? options
    )
    {
        Document = document;
        Url = url;
        SchemaOrgData = schemaOrgData;
        Options = options ?? new ExtractorOptions();
    }

    protected IDocument Document { get; }

    protected string Url { get; }

    protected IReadOnlyList<JsonNode?>? SchemaOrgData { get; }

    protected ExtractorOptions Options { get; }

    /// <summary>The fetch function async extractors use. Maps to the <c>fetch</c> getter.</summary>
    protected DownloadFetch? Fetch => Options.Fetch ?? Download.Fetch;

    public abstract bool CanExtract();

    public abstract ExtractorResult Extract();

    public virtual bool CanExtractAsync() => false;

    /// <summary>
    /// When true, the async parse prefers <see cref="ExtractAsync"/> over <see cref="Extract"/>, even if sync extraction produces
    /// content. Use this when the async path provides strictly better results (for example YouTube transcripts).
    /// </summary>
    public virtual bool PrefersAsync() => false;

    public virtual Task<ExtractorResult> ExtractAsync(
        CancellationToken cancellationToken = default
    ) => Task.FromResult(Extract());

    /// <summary>Generates a title for a post that has none. Maps to <c>postTitle</c>.</summary>
    protected static string PostTitle(string author, string site) => $"Post by {author} on {site}";
}
