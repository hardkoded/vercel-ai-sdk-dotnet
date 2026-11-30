// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using System.Linq;
using System.Text;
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

    private static readonly string[] AlwaysRemoved =
    {
        "script",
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
            title = ExtractTitle(document, url);
            content = ExtractContent(document, url, options, title, ExtractDescription(document));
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
    private static string? ExtractTitle(IDocument document, string url) =>
        NullIfEmpty(
            MetadataExtractor.ExtractTitle(
                document,
                MetadataExtractor.ExtractSchemaOrgData(document),
                MetadataExtractor.CollectMetaTags(document),
                url
            )
        );

    private static string ExtractContent(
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
            return string.Empty;
        }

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

        var writer = new MarkdownWriter(new Uri(url), options.RemoveImages);
        writer.RenderChildren(main);
        return writer.ToString();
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

    // Converts the DOM to markdown. Documents deeper than MaxDomDepth never get here, so recursion stays bounded.
    private sealed class MarkdownWriter
    {
        private readonly StringBuilder _output = new();
        private readonly Uri _baseUri;
        private readonly bool _removeImages;
        private int _listDepth;
        private bool _inPre;

        public MarkdownWriter(Uri baseUri, bool removeImages)
        {
            _baseUri = baseUri;
            _removeImages = removeImages;
        }

        public override string ToString()
        {
            return Tidy(_output.ToString());
        }

        public void RenderChildren(INode parent)
        {
            for (var child = parent.FirstChild; child != null; child = child.NextSibling)
            {
                Render(child);
            }
        }

        private void Render(INode node)
        {
            if (node.NodeType == NodeType.Text)
            {
                AppendText(node.TextContent);
                return;
            }

            if (node is not IElement element)
            {
                return;
            }

            switch (element.LocalName)
            {
                case "h1":
                case "h2":
                case "h3":
                case "h4":
                case "h5":
                case "h6":
                    Block(() =>
                    {
                        _output.Append(new string('#', element.LocalName[1] - '0')).Append(' ');
                        RenderChildren(element);
                    });
                    break;
                case "p":
                case "div":
                case "section":
                case "article":
                case "main":
                case "header":
                case "figure":
                case "figcaption":
                case "details":
                case "summary":
                case "dl":
                case "dt":
                case "dd":
                case "address":
                    Block(() => RenderChildren(element));
                    break;
                case "br":
                    _output.Append("  \n");
                    break;
                case "hr":
                    Block(() => _output.Append("---"));
                    break;
                case "strong":
                case "b":
                    Wrap(element, "**");
                    break;
                case "em":
                case "i":
                    Wrap(element, "*");
                    break;
                case "del":
                case "s":
                    Wrap(element, "~~");
                    break;
                case "code":
                    Wrap(element, _inPre ? string.Empty : "`");
                    break;
                case "pre":
                    Block(() =>
                    {
                        _output.Append("```\n");
                        _inPre = true;
                        _output.Append(element.TextContent.TrimEnd('\n'));
                        _inPre = false;
                        _output.Append("\n```");
                    });
                    break;
                case "blockquote":
                    RenderBlockquote(element);
                    break;
                case "a":
                    RenderLink(element);
                    break;
                case "img":
                    RenderImage(element);
                    break;
                case "ul":
                case "ol":
                    RenderList(element);
                    break;
                case "table":
                    RenderTable(element);
                    break;
                default:
                    RenderChildren(element);
                    break;
            }
        }

        private void Block(Action render)
        {
            _output.Append("\n\n");
            render();
            _output.Append("\n\n");
        }

        private void Wrap(IElement element, string marker)
        {
            if (
                string.IsNullOrWhiteSpace(element.TextContent)
                && element.QuerySelector("img") == null
            )
            {
                return;
            }

            _output.Append(marker);
            RenderChildren(element);
            _output.Append(marker);
        }

        private void AppendText(string text)
        {
            if (_inPre)
            {
                _output.Append(text);
                return;
            }

            // Collapse whitespace like a browser does. Linear: one pass, no regular expression.
            var previousWasSpace =
                _output.Length > 0 && char.IsWhiteSpace(_output[_output.Length - 1]);
            foreach (var character in text)
            {
                if (char.IsWhiteSpace(character) && character != ' ')
                {
                    if (!previousWasSpace)
                    {
                        _output.Append(' ');
                    }

                    previousWasSpace = true;
                }
                else
                {
                    _output.Append(character);
                    previousWasSpace = false;
                }
            }
        }

        private string? Resolve(string? reference)
        {
            if (string.IsNullOrWhiteSpace(reference))
            {
                return null;
            }

            Uri resolved;
            if (!Uri.TryCreate(_baseUri, reference!.Trim(), out resolved!))
            {
                return null;
            }

            return resolved.Scheme == "http" || resolved.Scheme == "https"
                ? resolved.AbsoluteUri
                : null;
        }

        private static string FormatDestination(string url) =>
            url.IndexOf('(') >= 0 || url.IndexOf(')') >= 0 ? "<" + url + ">" : url;

        private void RenderLink(IElement element)
        {
            var href = Resolve(element.GetAttribute("href"));
            if (href == null)
            {
                RenderChildren(element);
                return;
            }

            _output.Append('[');
            RenderChildren(element);
            _output.Append("](").Append(FormatDestination(href)).Append(')');
        }

        private void RenderImage(IElement element)
        {
            var source = Resolve(element.GetAttribute("src"));
            if (_removeImages || source == null)
            {
                return;
            }

            _output
                .Append("![")
                .Append(element.GetAttribute("alt") ?? string.Empty)
                .Append("](")
                .Append(FormatDestination(source))
                .Append(')');
        }

        private void RenderList(IElement list)
        {
            var ordered = list.LocalName == "ol";
            var number = 1;
            if (
                ordered
                && int.TryParse(
                    list.GetAttribute("start"),
                    NumberStyles.Integer,
                    CultureInfo.InvariantCulture,
                    out var start
                )
            )
            {
                number = start;
            }

            _output.Append(_listDepth == 0 ? "\n\n" : "\n");
            _listDepth++;
            for (
                var child = list.FirstElementChild;
                child != null;
                child = child.NextElementSibling
            )
            {
                if (child.LocalName != "li")
                {
                    continue;
                }

                _output
                    .Append(new string(' ', (_listDepth - 1) * 2))
                    .Append(
                        ordered ? number++.ToString(CultureInfo.InvariantCulture) + ". " : "- "
                    );
                RenderChildren(child);
                _output.Append('\n');
            }

            _listDepth--;
            if (_listDepth == 0)
            {
                _output.Append('\n');
            }
        }

        private void RenderBlockquote(IElement element)
        {
            var inner = new MarkdownWriter(_baseUri, _removeImages);
            inner.RenderChildren(element);
            var lines = inner.ToString().Split('\n');
            Block(() =>
                _output.Append(
                    string.Join("\n", lines.Select(line => line.Length == 0 ? ">" : "> " + line))
                )
            );
        }

        private void RenderTable(IElement table)
        {
            var rows = table
                .QuerySelectorAll("tr")
                .Where(row => row.Closest("table") == table)
                .ToList();
            if (rows.Count == 0)
            {
                return;
            }

            var cells = rows.Select(row =>
                    row.Children.Where(cell => cell.LocalName == "th" || cell.LocalName == "td")
                        .Select(cell =>
                        {
                            var inner = new MarkdownWriter(_baseUri, _removeImages);
                            inner.RenderChildren(cell);
                            return inner.ToString().Replace("\n", " ").Replace("|", "\\|");
                        })
                        .ToList()
                )
                .Where(row => row.Count > 0)
                .ToList();
            if (cells.Count == 0)
            {
                return;
            }

            var width = cells.Max(row => row.Count);
            Block(() =>
            {
                for (var index = 0; index < cells.Count; index++)
                {
                    var row = cells[index];
                    while (row.Count < width)
                    {
                        row.Add(string.Empty);
                    }

                    _output.Append("| ").Append(string.Join(" | ", row)).Append(" |\n");
                    if (index == 0)
                    {
                        _output
                            .Append("| ")
                            .Append(string.Join(" | ", Enumerable.Repeat("---", width)))
                            .Append(" |\n");
                    }
                }
            });
        }

        // Trims the line ends, drops runs of blank lines, and leaves fenced code as it is.
        private static string Tidy(string markdown)
        {
            var result = new StringBuilder(markdown.Length);
            var inFence = false;
            var blank = 0;
            foreach (var raw in markdown.Split('\n'))
            {
                var isFence = raw.StartsWith("```", StringComparison.Ordinal);
                var line = inFence && !isFence ? raw : raw.TrimEnd(' ', '\t', '\r');
                if (isFence)
                {
                    inFence = !inFence;
                }

                if (line.Length == 0 && !inFence)
                {
                    blank++;
                    if (blank > 1)
                    {
                        continue;
                    }
                }
                else
                {
                    blank = 0;
                }

                result.Append(line).Append('\n');
            }

            return result.ToString().Trim();
        }
    }
}
