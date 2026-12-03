// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using AngleSharp.Html.Parser;
using Vercel.AI.Util;
using Vercel.AI.WebFetch;

namespace Vercel.AI.Tests;

/// <summary>
/// Tests of the defuddle site extractors Medium, Substack, NYTimes, Wikipedia, C2 wiki, LeetCode and BBCode data. Defuddle's own
/// tests are not part of vercel/ai, so these have no upstream <c>it</c> to port.
/// </summary>
public sealed class WebFetchSiteExtractorTests
{
    private static (string? Title, string Content) Convert(string html, string url) =>
        WebFetchHtml.ToMarkdown(html, url, null);

    private static BaseExtractor? Find(string html, string url) =>
        ExtractorRegistry.FindExtractor(new HtmlParser().ParseDocument(html), url, null, null);

    [Fact]
    public void Wikipedia_extracts_the_content_text_and_strips_the_title_suffix()
    {
        var html =
            "<html><head><meta property=\"og:title\" content=\"Cat - Wikipedia\"></head><body><nav>menu</nav>"
            + "<div id=\"mw-content-text\"><p>The cat is a small mammal.</p></div></body></html>";
        var (title, content) = Convert(html, "https://en.wikipedia.org/wiki/Cat");
        Assert.Equal("Cat", title);
        Assert.Contains("The cat is a small mammal.", content);
        Assert.DoesNotContain("menu", content);
        Assert.Null(
            Find("<html><body><p>x</p></body></html>", "https://en.wikipedia.org/wiki/Cat")
        );
    }

    [Fact]
    public void LeetCode_extracts_the_problem_description()
    {
        var html =
            "<html><head><meta property=\"og:title\" content=\"Two Sum - LeetCode\"></head><body>"
            + "<div data-track-load=\"description_content\"><p>Given an array of integers.</p></div><p>sidebar</p></body></html>";
        var (title, content) = Convert(html, "https://leetcode.com/problems/two-sum/");
        Assert.Equal("Two Sum", title);
        Assert.Contains("Given an array of integers.", content);
    }

    [Fact]
    public void Medium_cleans_the_article_and_uses_the_publication_as_the_site()
    {
        var html =
            "<html><head><meta property=\"og:site_name\" content=\"Medium\"></head><body><article>"
            + "<h1>Hello Medium</h1><span>Member-only story</span><span>3 min read</span>"
            + "<p>First paragraph of the story, long enough to be a description.</p>"
            + "<div><a href=\"https://medium.com/plans\">Upgrade</a></div></article></body></html>";
        var extractor = Find(html, "https://medium.com/@a/hello");
        Assert.IsType<MediumExtractor>(extractor);
        var (title, content) = Convert(html, "https://medium.com/@a/hello");
        Assert.Equal("Hello Medium", title);
        Assert.Contains("First paragraph of the story", content);
        Assert.DoesNotContain("Member-only story", content);
        Assert.DoesNotContain("min read", content);
        Assert.DoesNotContain("Upgrade", content);
        Assert.Null(
            Find("<html><body><article><p>x</p></article></body></html>", "https://medium.com/x")
        );
    }

    [Fact]
    public void Substack_extracts_the_body_html_of_the_preloaded_post()
    {
        const string Json =
            "{\"feedData\":{\"initialPost\":{\"post\":{\"title\":\"Post title\",\"subtitle\":\"Sub\","
            + "\"post_date\":\"2026-02-24T10:00:00.000Z\",\"publishedBylines\":[{\"name\":\"Ada\"}],"
            + "\"body_html\":\"<p>Preloaded body text.</p>\"}}}}";
        var script =
            "window._preloads = JSON.parse(\""
            + Json.Replace("\\", "\\\\").Replace("\"", "\\\"")
            + "\")";
        var html = "<html><head></head><body><script>" + script + "</script></body></html>";
        var (title, content) = Convert(html, "https://example.substack.com/p/post");
        Assert.Equal("Post title", title);
        Assert.Contains("Preloaded body text.", content);
    }

    [Fact]
    public void Substack_extracts_a_note()
    {
        var html =
            "<html><head><meta property=\"og:title\" content=\"Ada (@ada)\"></head><body>"
            + "<div class=\"ProseMirror FeedProseMirror\"><p>A short note.</p></div></body></html>";
        var extractor = Find(html, "https://substack.com/@ada/note/c-1");
        var result = extractor!.Extract();
        Assert.Equal("Ada", result.Variables!["author"]);
        Assert.Equal("Substack", result.Variables["site"]);
        Assert.Contains("A short note.", result.ContentHtml);
    }

    [Fact]
    public void Nytimes_renders_the_preloaded_article_blocks()
    {
        const string Data =
            "window.__preloadedData = {\"initialData\":{\"data\":{\"article\":{\"headline\":{\"default\":\"The Headline\"},"
            + "\"firstPublished\":\"2026-01-02T00:00:00.000Z\",\"summary\":\"Summary\",\"bylines\":[{\"creators\":[{\"displayName\":\"Jane Doe\"}]}],"
            + "\"sprinkledBody\":{\"content\":[{\"__typename\":\"ParagraphBlock\",\"content\":[{\"text\":\"Body & <text> of a fairly long paragraph in the article, which keeps going for a while so it counts as real prose.\",\"formats\":[{\"__typename\":\"BoldFormat\"}]}]},"
            + "{\"__typename\":\"Heading2Block\",\"content\":[{\"text\":\"Sub heading\"}]}],\"extra\":undefined}}}}};";
        var html = "<html><head></head><body><script>" + Data + "</script></body></html>";
        var extractor = Find(html, "https://www.nytimes.com/2026/01/02/story.html");
        var result = extractor!.Extract();
        Assert.Equal("The Headline", result.Variables!["title"]);
        Assert.Equal("Jane Doe", result.Variables["author"]);
        var (_, content) = Convert(html, "https://www.nytimes.com/2026/01/02/story.html");
        Assert.Contains(
            "Body & <text> of a fairly long",
            content.Replace("\\<", "<").Replace("\\>", ">")
        );
        Assert.Contains("Sub heading", content);
    }

    [Fact]
    public async Task C2Wiki_renders_the_page_from_the_json_api()
    {
        string? requested = null;
        var options = new ExtractorOptions
        {
            Fetch = (url, _) =>
            {
                requested = url;
                return Task.FromResult(
                    DownloadResponse.Text(
                        "{\"text\":\"Hello '''bold''' and see http://example.com/x.\\n\\t* item\",\"date\":\"Jan 1, 2020\"}",
                        "application/json"
                    )
                );
            },
        };
        var document = new HtmlParser().ParseDocument("<html><body></body></html>");
        var extractor = ExtractorRegistry.FindPreferredAsyncExtractor(
            document,
            "https://wiki.c2.com/?WikiWikiWeb",
            null,
            options
        );
        Assert.NotNull(extractor);
        Assert.False(extractor!.CanExtract());
        var result = await extractor.ExtractAsync();
        Assert.Equal("https://c2.com/wiki/remodel/pages/WikiWikiWeb", requested);
        Assert.Equal("Wiki Wiki Web", result.Variables!["title"]);
        Assert.Equal("C2 Wiki", result.Variables["site"]);
        Assert.Equal("Jan 1, 2020", result.Variables["published"]);
        Assert.Contains("<strong>bold</strong>", result.ContentHtml);
        Assert.Contains("<a href=\"http://example.com/x\"", result.ContentHtml);
        Assert.Contains("<ul><li> item\n</ul>", result.ContentHtml);
        Assert.Contains("<hr><p>Last edit Jan 1, 2020</p>", result.ContentHtml);
    }

    [Fact]
    public void BbcodeData_converts_the_announcement_to_html()
    {
        const string Event =
            "[{\"event_name\":\"Fallback\",\"announcement_body\":{\"headline\":\"Patch notes\",\"posttime\":1700000000,"
            + "\"body\":\"[h2]Fixes[/h2][list][*]One[*]Two[/list][url=javascript:alert(1)]bad[/url][b]bold[/b]\"}}]";
        var html =
            "<html><body><div id=\"application_config\" data-partnereventstore='"
            + Event.Replace("'", "&#39;")
            + "' data-groupvanityinfo='{\"group_name\":\"The Group\"}'></div></body></html>";
        var extractor = Find(html, "https://store.steampowered.com/news/app/1");
        var result = extractor!.Extract();
        Assert.Equal("Patch notes", result.Variables!["title"]);
        Assert.Equal("The Group", result.Variables["author"]);
        Assert.Equal("2023-11-14T22:13:20.000Z", result.Variables["published"]);
        Assert.Equal(
            "<h2>Fixes</h2><ul><li>One</li><li>Two</li></ul>bad<strong>bold</strong>",
            result.ContentHtml
        );
        Assert.Null(Find("<html><body><p>x</p></body></html>", "https://example.com/"));
    }
}
