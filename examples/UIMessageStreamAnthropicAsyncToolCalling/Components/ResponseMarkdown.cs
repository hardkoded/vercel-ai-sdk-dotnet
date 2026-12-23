// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Markdig;
using Markdig.Syntax;
using Markdig.Syntax.Inlines;

namespace UIMessageStreamAnthropicAsyncToolCalling.Components;

/// <summary>Renders a reply as HTML. The text comes from a model, so it is not trusted.</summary>
internal static class ResponseMarkdown
{
    private static readonly MarkdownPipeline s_pipeline = new MarkdownPipelineBuilder()
        .DisableHtml()
        .UsePipeTables()
        .Build();

    public static string ToHtml(string markdown)
    {
        var document = Markdown.Parse(markdown, s_pipeline);
        foreach (var link in document.Descendants<LinkInline>())
        {
            // An image would be fetched without a click, so it stays a link.
            link.IsImage = false;
            link.Url = IsWebUrl(link.Url) ? link.Url : "";
        }

        foreach (var link in document.Descendants<AutolinkInline>())
        {
            link.Url = link.IsEmail || IsWebUrl(link.Url) ? link.Url : "";
        }

        return document.ToHtml(s_pipeline);
    }

    private static bool IsWebUrl(string? url) =>
        Uri.TryCreate(url, UriKind.Absolute, out var uri) && uri.Scheme is "http" or "https";
}
