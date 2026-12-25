// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using System.Linq;
using System.Text;
using AngleSharp.Dom;
using AngleSharp.Html.Parser;
using Defuddle;

namespace Vercel.AI.WebFetch;

/// <summary>
/// Which replies the extractor includes. Maps to the <c>includeReplies</c> option of defuddle (<c>boolean | 'extractors'</c>).
/// </summary>
public enum WebFetchIncludeReplies
{
    /// <summary>Include replies from site-specific extractors (such as Reddit, GitHub, Hacker News). This is the default.</summary>
    Extractors,

    /// <summary>Include all replies, including page comment sections. Maps to <c>true</c>.</summary>
    True,

    /// <summary>Exclude all replies. Maps to <c>false</c>.</summary>
    False,
}

/// <summary>
/// Options for the HTML content extractor. Options that control the output format, logging, or network access are set by the tool.
/// Maps to <c>WebFetchDefuddleOptions</c>.
/// </summary>
public sealed class WebFetchDefuddleOptions
{
    /// <summary>CSS selector of the element that holds the main content. By default the extractor picks it.</summary>
    public string? ContentSelector { get; set; }

    /// <summary>
    /// Preferred language of the content (a BCP 47 tag such as <c>en</c>, <c>fr</c> or <c>ja</c>). Only site-specific extractors
    /// use it. The tool does not run the async extractors, which select transcript tracks with it.
    /// </summary>
    public string? Language { get; set; }

    /// <summary>
    /// Which replies to include in the extracted content. Defaults to <see cref="WebFetchIncludeReplies.Extractors"/>.
    /// </summary>
    public WebFetchIncludeReplies? IncludeReplies { get; set; }

    /// <summary>
    /// Standardize the extracted content: heading, link, list, table and attribute normalization before the markdown conversion.
    /// Defaults to <c>true</c>.
    /// </summary>
    public bool Standardize { get; set; } = true;

    /// <summary>Remove images from the result. Defaults to <c>false</c>.</summary>
    public bool RemoveImages { get; set; }

    /// <summary>Remove elements that are hidden from view. Defaults to <c>true</c>.</summary>
    public bool RemoveHiddenElements { get; set; } = true;

    /// <summary>Remove small images (icons, tracking pixels) and images without a usable source. Defaults to <c>true</c>.</summary>
    public bool RemoveSmallImages { get; set; } = true;

    /// <summary>Remove elements by content patterns (read time, boilerplate, article cards, metadata). Defaults to <c>true</c>.</summary>
    public bool RemoveContentPatterns { get; set; } = true;

    /// <summary>Remove non-content blocks by scoring (link density, text ratios, navigation indicators). Defaults to <c>true</c>.</summary>
    public bool RemoveLowScoring { get; set; } = true;

    /// <summary>Remove elements that match the exact clutter selectors (ads, social widgets, ...). Defaults to <c>true</c>.</summary>
    public bool RemoveExactSelectors { get; set; } = true;

    /// <summary>Remove elements whose class, id or test attributes contain a clutter pattern. Defaults to <c>true</c>.</summary>
    public bool RemovePartialSelectors { get; set; } = true;
}

internal static class WebFetchHtml
{
    /// <summary>
    /// Larger HTML is truncated before conversion. Extraction time and memory grow quickly with document size.
    /// </summary>
    private const int MaxHtmlLength = 2_000_000;

    /// <summary>
    /// Extraction cost grows quickly with nesting depth. Real pages rarely exceed a depth of 100; deeper documents fall back to plain text.
    /// </summary>
    private const int MaxDomDepth = 512;

    /// <summary>
    /// When the markdown conversion throws, defuddle does not rethrow. It returns this message followed by the raw HTML as the
    /// content, which is not useful to a model.
    /// </summary>
    private const string PartialConversionPrefix = "Partial conversion completed with errors";

    private static readonly string[] AlwaysRemoved =
    {
        "script:not([type^=\"math/\"])",
        "style",
        "noscript",
        "template",
        "iframe",
        "object",
        "embed",
        "svg",
        "canvas",
        "link",
        "meta",
    };

    public static async Task<(string? Title, string Content)> ToMarkdownAsync(
        string html,
        string url,
        WebFetchDefuddleOptions? options,
        CancellationToken cancellationToken
    )
    {
        var truncated = false;
        if (html.Length > MaxHtmlLength)
        {
            html = html.Substring(
                0,
                WebFetchAlignToCodePoint.AlignToCodePoint(html, MaxHtmlLength)
            );
            truncated = true;
        }

        var document = new HtmlParser().ParseDocument(html);

        string? title;
        string content;

        if (GetMaxDepth(document.DocumentElement) > MaxDomDepth)
        {
            title = NullIfEmpty(document.Title);
            content = GetPlainText(document);
        }
        else
        {
            var result = await new DefuddleParser(document, ToDefuddleOptions(url, options))
                .ParseAsync(cancellationToken)
                .ConfigureAwait(false);

            title = NullIfEmpty(result.Title);
            content = result.Content;

            // Markdown conversion failed: fall back to the page text. Parse the HTML again, as the plain text pass
            // modifies the document.
            if (content.StartsWith(PartialConversionPrefix, StringComparison.Ordinal))
            {
                content = GetPlainText(new HtmlParser().ParseDocument(html));
            }
        }

        if (truncated)
        {
            content +=
                "\n\n[The page exceeded "
                + MaxHtmlLength.ToString(CultureInfo.InvariantCulture)
                + " characters of HTML and was truncated before conversion.]";
        }

        return (title, content.Trim());
    }

    private static DefuddleOptions ToDefuddleOptions(string url, WebFetchDefuddleOptions? options)
    {
        options ??= new WebFetchDefuddleOptions();
        return new DefuddleOptions
        {
            ContentSelector = options.ContentSelector,
            Language = options.Language,
            IncludeReplies = options.IncludeReplies switch
            {
                WebFetchIncludeReplies.True => IncludeReplies.All,
                WebFetchIncludeReplies.False => IncludeReplies.None,
                _ => IncludeReplies.Extractors,
            },
            Standardize = options.Standardize,
            RemoveImages = options.RemoveImages,
            RemoveHiddenElements = options.RemoveHiddenElements,
            RemoveSmallImages = options.RemoveSmallImages,
            RemoveContentPatterns = options.RemoveContentPatterns,
            RemoveLowScoring = options.RemoveLowScoring,
            RemoveExactSelectors = options.RemoveExactSelectors,
            RemovePartialSelectors = options.RemovePartialSelectors,
            Url = url,
            Markdown = true,
            // Async extractors call third-party APIs and bypass URL validation.
            UseAsync = false,
        };
    }

    private static string? NullIfEmpty(string? value)
    {
        return string.IsNullOrEmpty(value) ? null : value;
    }

    // Depth of the element tree, found without recursion so a hostile document cannot overflow the stack.
    private static int GetMaxDepth(IElement root)
    {
        var maxDepth = 0;
        var stack = new Stack<(IElement Element, int Depth)>();
        stack.Push((root, 1));

        while (stack.Count > 0)
        {
            var (element, depth) = stack.Pop();
            if (depth > maxDepth)
            {
                maxDepth = depth;
                if (maxDepth > MaxDomDepth)
                {
                    return maxDepth;
                }
            }

            for (
                var child = element.FirstElementChild;
                child != null;
                child = child.NextElementSibling
            )
            {
                stack.Push((child, depth + 1));
            }
        }

        return maxDepth;
    }

    private static string GetPlainText(IDocument document)
    {
        RemoveAll(document, string.Join(",", AlwaysRemoved));

        var root = (IElement?)document.Body ?? document.DocumentElement;
        var text = new StringBuilder();
        var stack = new Stack<INode>();
        stack.Push(root);
        while (stack.Count > 0)
        {
            var node = stack.Pop();
            if (node.NodeType == NodeType.Text)
            {
                text.Append(node.TextContent);
                continue;
            }

            for (var child = node.LastChild; child != null; child = child.PreviousSibling)
            {
                stack.Push(child);
            }
        }

        return NormalizeWhitespace(text.ToString());
    }

    // Fetched content is untrusted, so this runs in linear time: a run of whitespace without a newline becomes one space and
    // a run with a newline becomes one newline.
    private static string NormalizeWhitespace(string text)
    {
        var result = new StringBuilder(text.Length);
        var pendingSpace = false;
        var pendingNewline = false;

        foreach (var character in text)
        {
            if (character == '\n')
            {
                pendingNewline = true;
            }
            else if (char.IsWhiteSpace(character))
            {
                pendingSpace = true;
            }
            else
            {
                if (result.Length > 0)
                {
                    if (pendingNewline)
                    {
                        result.Append('\n');
                    }
                    else if (pendingSpace)
                    {
                        result.Append(' ');
                    }
                }

                pendingSpace = false;
                pendingNewline = false;
                result.Append(character);
            }
        }

        return result.ToString();
    }

    private static void RemoveAll(IParentNode root, string selector)
    {
        foreach (var element in root.QuerySelectorAll(selector).ToList())
        {
            element.Remove();
        }
    }
}
