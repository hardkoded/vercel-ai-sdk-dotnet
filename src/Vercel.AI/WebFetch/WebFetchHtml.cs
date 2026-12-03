// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using AngleSharp.Dom;
using AngleSharp.Html.Dom;
using AngleSharp.Html.Parser;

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
    /// Preferred language of the content (a BCP 47 tag such as <c>en</c>, <c>fr</c> or <c>ja</c>). Defuddle uses it to pick the
    /// language of site-specific extractors, which are not ported, so it has no effect on the extracted content yet.
    /// </summary>
    public string? Language { get; set; }

    /// <summary>
    /// Which replies to include in the extracted content. Defaults to <see cref="WebFetchIncludeReplies.Extractors"/>. Replies come from
    /// site-specific extractors, which are not ported, so it has no effect on the extracted content yet.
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

    // Mirrors the descendant removal list of StripUnsafeElements for unsafe-root checks.
    private static readonly HashSet<string> s_unsafeElementTags =
    [
        "SCRIPT",
        "STYLE",
        "NOSCRIPT",
        "TEMPLATE",
        "FRAME",
        "FRAMESET",
        "OBJECT",
        "EMBED",
        "APPLET",
        "BASE",
        "ANIMATE",
        "SET",
        "ANIMATEMOTION",
        "ANIMATETRANSFORM",
        "ANIMATECOLOR",
        "DISCARD",
    ];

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

    public static (string? Title, string Content) ToMarkdown(
        string html,
        string url,
        WebFetchDefuddleOptions? options
    )
    {
        var truncated = false;
        if (html.Length > MaxHtmlLength)
        {
            html = html.Substring(0, MaxHtmlLength);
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
            options ??= new WebFetchDefuddleOptions();
            // The schema.org data is read first, as the extraction removes the script elements.
            var schemaOrgData = MetadataExtractor.ExtractSchemaOrgData(document);
            title = ExtractTitle(document, url, schemaOrgData);
            var description = ExtractDescription(document);

            // Use the site-specific extractor first, if there is one. The tool never runs the async extractors
            // (defuddle useAsync: false), so they are not run here.
            var extracted = TryExtractWithSiteExtractor(
                document,
                url,
                schemaOrgData,
                options,
                ref title,
                out var extractorContent
            );
            content = extracted
                ? extractorContent!
                : ExtractContent(document, url, options, title, description);

            // Markdown conversion failed: fall back to the page text. The document was modified by
            // the extraction, so parse the HTML again.
            if (
                content.StartsWith(
                    DefuddleMarkdown.PartialConversionPrefix,
                    StringComparison.Ordinal
                )
            )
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

    // The first non-empty description meta tag, in the order defuddle looks at them.
    private static string? ExtractDescription(IDocument document)
    {
        foreach (
            var selector in new[]
            {
                "meta[name=\"description\"]",
                "meta[property=\"description\"]",
                "meta[property=\"og:description\"]",
                "meta[name=\"twitter:description\"]",
                "meta[name=\"sailthru.description\"]",
            }
        )
        {
            var content = document.QuerySelector(selector)?.GetAttribute("content")?.Trim();
            if (!string.IsNullOrEmpty(content))
            {
                return content;
            }
        }

        return null;
    }

    // Extracts the page title from the meta tags, the schema.org data, the title element and the first heading.
    private static string? ExtractTitle(
        IDocument document,
        string url,
        List<JsonNode?> schemaOrgData
    ) =>
        NullIfEmpty(
            MetadataExtractor.ExtractTitle(
                document,
                schemaOrgData,
                MetadataExtractor.CollectMetaTags(document),
                url
            )
        );

    // Runs the site-specific extractor of the URL, if there is one. Maps to the extractor branch of parseInternal in defuddle.
    private static bool TryExtractWithSiteExtractor(
        IDocument document,
        string url,
        List<JsonNode?> schemaOrgData,
        WebFetchDefuddleOptions options,
        ref string? title,
        out string? content
    )
    {
        content = null;
        var extractor = ExtractorRegistry.FindExtractor(
            document,
            url,
            schemaOrgData,
            new ExtractorOptions
            {
                IncludeReplies = options.IncludeReplies ?? WebFetchIncludeReplies.Extractors,
                Language = options.Language,
            }
        );
        if (extractor == null || !extractor.CanExtract())
        {
            return false;
        }

        var extracted = extractor.Extract();
        var variables = extracted.Variables;

        if (!string.IsNullOrEmpty(extracted.ContentSelector))
        {
            // Upstream gives up when the element is missing and the generic path runs. Check before the pipeline
            // runs, as it modifies the document.
            if (document.QuerySelector(extracted.ContentSelector!) == null)
            {
                return false;
            }

            // Run the pipeline with the extractor's element as the content root.
            var pipelineOptions = new WebFetchDefuddleOptions
            {
                ContentSelector = extracted.ContentSelector,
                Language = options.Language,
                IncludeReplies = options.IncludeReplies,
                RemoveImages = options.RemoveImages,
                RemoveHiddenElements = false,
                RemoveSmallImages = options.RemoveSmallImages,
                RemoveContentPatterns = options.RemoveContentPatterns,
                RemoveLowScoring = false,
                RemoveExactSelectors = options.RemoveExactSelectors,
                RemovePartialSelectors = options.RemovePartialSelectors,
            };
            content = ExtractContent(
                document,
                url,
                pipelineOptions,
                title,
                ExtractDescription(document)
            );
        }
        else
        {
            var contentHtml = SanitizeExtractorHtml(document, url, extracted.ContentHtml);
            content = DefuddleMarkdown.CreateMarkdownContent(contentHtml);
        }

        if (variables != null && variables.TryGetValue("title", out var variableTitle))
        {
            title = NullIfEmpty(variableTitle) ?? title;
        }

        return true;
    }

    // Sanitizes and finalizes the HTML produced by a site extractor. Extractors build their output from strings, so it
    // never passes through the DOM-based attribute sanitizer: parsing it into a DOM and running the same unsafe-element pass
    // neutralizes injected event handlers or javascript: URLs, whichever extractor produced it. Maps to
    // _sanitizeExtractorHtml in defuddle.
    private static string SanitizeExtractorHtml(IDocument document, string url, string html)
    {
        if (string.IsNullOrEmpty(html))
        {
            return html;
        }

        var container = document.CreateElement("div");
        container.InnerHtml = html;
        StripUnsafeElements(container);
        ResolveRelativeUrls(document, container, url);
        DefuddleStandardize.StandardizeExtractorOutput(container);
        return container.InnerHtml;
    }

    // Removes dangerous elements and attributes from the given element. Maps to _stripUnsafeElements in defuddle. Iframes are
    // kept: same-origin policy isolates them and they are widely used for legitimate media embeds. Math scripts are kept for
    // LaTeX content.
    private static void StripUnsafeElements(IElement body)
    {
        // querySelectorAll omits the root: neutralize it, the caller serializes only its children.
        if (IsUnsafeElement(body))
        {
            foreach (var attribute in body.Attributes.ToList())
            {
                body.RemoveAttribute(attribute.Name);
            }

            body.InnerHtml = string.Empty;
        }

        foreach (
            var element in body.QuerySelectorAll(
                    "script:not([type^=\"math/\"]), style, noscript, template, frame, frameset, object, embed, applet, base, "
                        + "animate, set, animatemotion, animatetransform, animatecolor, discard"
                )
                .ToList()
        )
        {
            element.Remove();
        }

        // Remove event handler attributes, dangerous URIs, and srcdoc, including on the root.
        var allElements = new List<IElement> { body };
        allElements.AddRange(body.QuerySelectorAll("*"));
        foreach (var element in allElements)
        {
            foreach (var attribute in element.Attributes.ToList())
            {
                var name = attribute.Name.ToLowerInvariant();
                if (name.StartsWith("on", StringComparison.Ordinal) || name == "srcdoc")
                {
                    element.RemoveAttribute(attribute.Name);
                }
                else if (name is "href" or "src" or "action" or "formaction" or "xlink:href")
                {
                    // data:image/* is allowed for inline images, but an SVG document in an iframe can run script, so no data: URI
                    // is allowed as an iframe src.
                    var allowInlineImage = !(
                        name == "src"
                        && string.Equals(
                            element.TagName,
                            "IFRAME",
                            StringComparison.OrdinalIgnoreCase
                        )
                    );
                    if (DefuddleDom.IsDangerousUrl(attribute.Value, allowInlineImage))
                    {
                        element.RemoveAttribute(attribute.Name);
                    }
                }
            }
        }
    }

    private static bool IsUnsafeElement(IElement element)
    {
        var tag = element.TagName.ToUpperInvariant();
        // Math scripts are preserved for LaTeX content.
        if (tag == "SCRIPT")
        {
            return !(element.GetAttribute("type") ?? string.Empty)
                .ToLowerInvariant()
                .StartsWith("math/", StringComparison.Ordinal);
        }

        return s_unsafeElementTags.Contains(tag);
    }

    private static string ExtractContent(
        IDocument document,
        string url,
        WebFetchDefuddleOptions options,
        string? title,
        string? description
    )
    {
        var html = ExtractContentHtml(document, url, options, title, description);
        return html == null ? string.Empty : DefuddleMarkdown.CreateMarkdownContent(html);
    }

    /// <summary>
    /// Runs the content pipeline and returns the HTML of the main content, or <c>null</c> when the document has none. The
    /// conversation extractors run it on the document they build (<c>new Defuddle(tempDoc, { url: 'about:blank' }).parse()</c>).
    /// </summary>
    internal static string? ExtractContentHtml(
        IDocument document,
        string url,
        WebFetchDefuddleOptions options,
        string? title,
        string? description
    )
    {
        // Find small images in the original document, before anything is removed
        var smallImages = DefuddleSmallImages.FindSmallImages(document);

        RemoveAll(document, string.Join(",", AlwaysRemoved));
        // Find main content
        IElement? main = null;
        if (!string.IsNullOrEmpty(options.ContentSelector))
        {
            main = document.QuerySelector(options.ContentSelector!);
        }

        main ??= FindMainContent(document);
        if (main == null)
        {
            return null;
        }

        // Pull in footnote sections that live outside the main content element, then standardize the
        // footnotes before cleanup (CSS sidenotes use display:none)
        AdoptExternalFootnotes(main, document);
        DefuddleFootnotes.StandardizeFootnotes(main);

        // Remove small images
        if (options.RemoveSmallImages)
        {
            DefuddleSmallImages.RemoveSmallImages(document, smallImages);
        }

        // Remove hidden elements
        if (options.RemoveHiddenElements)
        {
            DefuddleHidden.RemoveHiddenElements(document);
        }

        // Remove "eyebrow" category labels before selector removal: they are anchored on the first heading,
        // which some sites strip via class in the selector phase.
        if (options.RemoveContentPatterns)
        {
            DefuddleContentPatterns.RemoveEyebrowLabel(main);
        }

        if (options.RemoveExactSelectors || options.RemovePartialSelectors)
        {
            DefuddleSelectors.RemoveBySelector(
                document,
                options.RemoveExactSelectors,
                options.RemovePartialSelectors,
                main,
                !options.RemoveHiddenElements
            );
        }

        // Remove non-content blocks by scoring
        if (options.RemoveLowScoring)
        {
            ContentScorer.ScoreAndRemove(document, main);
        }

        // Remove elements by content patterns (read time, boilerplate, article cards)
        if (options.RemoveContentPatterns)
        {
            DefuddleContentPatterns.RemoveByContentPattern(
                main,
                url,
                title ?? string.Empty,
                description ?? string.Empty
            );
        }

        if (options.RemoveImages)
        {
            RemoveAll(main, "img");
        }

        // Normalize the main content
        if (options.Standardize)
        {
            DefuddleStandardize.StandardizeContent(main, title, document);
        }

        ResolveRelativeUrls(document, main, url);
        return main.InnerHtml;
    }

    // Maps to resolveRelativeUrls in defuddle. Fragment-only references stay relative.
    // Move footnote sections that live outside the main content element into it.
    private static void AdoptExternalFootnotes(IElement mainContent, IDocument document)
    {
        var body = document.Body;
        if (body is null || mainContent == body)
        {
            return;
        }

        foreach (var el in body.QuerySelectorAll("div, section, aside").ToList())
        {
            var className = ContentScorer.GetClassName(el);
            var id = el.Id ?? string.Empty;
            if (
                className.IndexOf("footnote", StringComparison.OrdinalIgnoreCase) < 0
                && id.IndexOf("footnote", StringComparison.OrdinalIgnoreCase) < 0
            )
            {
                continue;
            }

            if (mainContent.Contains(el) || el.Contains(mainContent))
            {
                continue;
            }

            var heading = el.QuerySelector("h1, h2, h3, h4, h5, h6");
            if (
                heading is null
                || !DefuddleFootnotes.FootnoteSectionRe.IsMatch(
                    (heading.TextContent ?? string.Empty).Trim()
                )
            )
            {
                continue;
            }

            mainContent.AppendChild(el);
        }
    }

    private static void ResolveRelativeUrls(IDocument document, IElement element, string url)
    {
        if (!Uri.TryCreate(url, UriKind.Absolute, out var baseUri))
        {
            return;
        }

        // Respect <base href> for relative URL resolution, as a browser does.
        var baseHref = document.QuerySelector("base[href]")?.GetAttribute("href");
        if (
            !string.IsNullOrEmpty(baseHref)
            && Uri.TryCreate(baseUri, baseHref, out var resolvedBase)
        )
        {
            baseUri = resolvedBase;
        }

        string Resolve(string reference)
        {
            // Some pages ship escaped quoted hrefs like \"mailto:...\" in server templates.
            var normalized = reference.Trim().TrimStart('\\').TrimStart('"', '\'');
            normalized = normalized.TrimEnd('"', '\'').TrimEnd('\\');
            if (normalized.StartsWith("#", StringComparison.Ordinal))
            {
                return normalized;
            }

            return Uri.TryCreate(baseUri, normalized, out var resolved) ? resolved.AbsoluteUri
                : normalized.Length > 0 ? normalized
                : reference;
        }

        foreach (var attribute in new[] { "href", "src" })
        {
            foreach (var node in element.QuerySelectorAll("[" + attribute + "]"))
            {
                var value = node.GetAttribute(attribute);
                if (!string.IsNullOrEmpty(value))
                {
                    node.SetAttribute(attribute, Resolve(value!));
                }
            }
        }

        foreach (var node in element.QuerySelectorAll("[srcset]"))
        {
            var srcset = node.GetAttribute("srcset");
            if (string.IsNullOrEmpty(srcset))
            {
                continue;
            }

            // Descriptors delimit the entries, not commas: URLs may contain commas.
            var entries = new List<string>();
            var lastIndex = 0;
            foreach (
                Match match in Regex.Matches(
                    srcset!,
                    @"(.+?)\s+([0-9]+(?:\.[0-9]+)?[wx])",
                    RegexOptions.None,
                    TimeSpan.FromSeconds(2)
                )
            )
            {
                var entryUrl = match.Groups[1].Value.Trim();
                if (lastIndex > 0 && entryUrl.StartsWith(",", StringComparison.Ordinal))
                {
                    entryUrl = entryUrl.Substring(1).TrimStart();
                }

                lastIndex = match.Index + match.Length;
                entries.Add(Resolve(entryUrl) + " " + match.Groups[2].Value);
            }

            if (entries.Count > 0)
            {
                node.SetAttribute("srcset", string.Join(", ", entries));
            }
        }
    }

    private static IElement? FindMainContent(IDocument document)
    {
        // Find all potential content containers
        var candidates = new List<(IElement Element, double Score, int SelectorIndex)>();
        var entryPoints = DefuddleConstants.EntryPointElements;
        for (var index = 0; index < entryPoints.Length; index++)
        {
            foreach (var element in document.QuerySelectorAll(entryPoints[index]))
            {
                // Base score from selector priority (earlier = higher)
                var score = (entryPoints.Length - index) * 40d;

                // Add score based on content analysis
                score += ContentScorer.ScoreElement(element);
                candidates.Add((element, score, index));
            }
        }

        if (candidates.Count == 0)
        {
            // Fall back to scoring block elements
            return FindContentByScoring(document);
        }

        // Sort by score descending (stable, like Array.prototype.sort)
        candidates = candidates
            .Select((candidate, order) => (candidate, order))
            .OrderByDescending(x => x.candidate.Score)
            .ThenBy(x => x.order)
            .Select(x => x.candidate)
            .ToList();

        // If we only matched body, try table-based detection
        if (candidates.Count == 1 && candidates[0].Element.LocalName == "body")
        {
            var tableContent = FindTableBasedContent(document);
            if (tableContent != null)
            {
                return tableContent;
            }
        }

        // If the top candidate contains a child candidate that matched a higher-priority
        // selector, prefer the most specific (deepest) child. This prevents e.g. <main> from
        // winning over a contained <article> just because sibling noise inflates the parent's
        // content score. Only prefer the child if it has meaningful content (>50 words).
        // Skip this when the parent contains multiple children matching the same selector,
        // which indicates a listing/portfolio page where the parent is the real content container.
        var top = candidates[0];
        var best = top;
        for (var i = 1; i < candidates.Count; i++)
        {
            var child = candidates[i];
            var childWords = ContentScorer.CountWords(child.Element.TextContent);
            if (
                child.SelectorIndex < best.SelectorIndex
                && best.Element.Contains(child.Element)
                && childWords > 50
            )
            {
                // Count how many candidates share this selector index inside the top element.
                var siblingsAtIndex = 0;
                foreach (var c in candidates)
                {
                    if (c.SelectorIndex == child.SelectorIndex && top.Element.Contains(c.Element))
                    {
                        if (++siblingsAtIndex > 1)
                        {
                            break;
                        }
                    }
                }

                if (siblingsAtIndex > 1)
                {
                    // Multiple articles/cards inside the parent: it's a listing page
                    continue;
                }

                best = child;
            }
        }

        return best.Element;
    }

    private static IElement? FindTableBasedContent(IDocument document)
    {
        // First check if this looks like an old-style table-based layout
        var hasTableLayout = document
            .GetElementsByTagName("table")
            .Any(table =>
            {
                var width = ParseLeadingInt(table.GetAttribute("width"));
                var styleWidth = GetInlinePixelWidth(table);
                var tableClass = ContentScorer.GetClassName(table).ToLowerInvariant();
                return width > 400
                    || styleWidth > 400
                    || table.GetAttribute("align") == "center"
                    || tableClass.Contains("content", StringComparison.Ordinal)
                    || tableClass.Contains("article", StringComparison.Ordinal)
                    // Multi-column layout: a row with 2+ cells where at least one has an explicit width
                    || table
                        .GetElementsByTagName("tr")
                        .Any(row =>
                        {
                            var cells = row.Children.Where(c => c.TagName == "TD").ToList();
                            return cells.Count >= 2
                                && cells.Any(c => !string.IsNullOrEmpty(c.GetAttribute("width")));
                        });
            });

        if (!hasTableLayout)
        {
            // Don't try table-based extraction for modern layouts
            return null;
        }

        var bestCell = ContentScorer.FindBestElement(document.GetElementsByTagName("td"));
        if (bestCell == null)
        {
            return null;
        }

        // If there's more text outside the best cell than inside it, tables are peripheral
        // (TOC, intro boxes, data tables), not the main content container. Fall back to body.
        var bestCellWords = ContentScorer.CountWords(bestCell.TextContent);
        var bodyWords = ContentScorer.CountWords(
            (document.Body ?? document.DocumentElement)?.TextContent
        );
        return bestCellWords * 2 < bodyWords ? null : bestCell;
    }

    private static IElement? FindContentByScoring(IDocument document)
    {
        IElement? best = null;
        double bestScore = 0;
        foreach (var element in document.QuerySelectorAll(DefuddleConstants.BlockElementsSelector))
        {
            var score = ContentScorer.ScoreElement(element);
            if (score > 0 && score > bestScore)
            {
                best = element;
                bestScore = score;
            }
        }

        return best;
    }

    private static int ParseLeadingInt(string? value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return 0;
        }

        var trimmed = value!.Trim();
        var end = 0;
        while (end < trimmed.Length && trimmed[end] >= '0' && trimmed[end] <= '9')
        {
            end++;
        }

        return
            end > 0
            && int.TryParse(
                trimmed.Substring(0, end),
                NumberStyles.None,
                CultureInfo.InvariantCulture,
                out var result
            )
            ? result
            : 0;
    }

    // Upstream reads the computed width. Without a layout engine only the inline style is available.
    private static int GetInlinePixelWidth(IElement element)
    {
        var style = element.GetAttribute("style");
        if (string.IsNullOrEmpty(style))
        {
            return 0;
        }

        var match = Regex.Match(
            style!,
            @"(?:^|;)\s*width\s*:\s*(\d+)\s*px",
            RegexOptions.IgnoreCase,
            TimeSpan.FromSeconds(2)
        );
        return
            match.Success
            && int.TryParse(
                match.Groups[1].Value,
                NumberStyles.None,
                CultureInfo.InvariantCulture,
                out var width
            )
            ? width
            : 0;
    }
}
