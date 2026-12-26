// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using Vercel.AI.OpenAI;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Tests.Upstream;

namespace Vercel.AI.Tests.Upstream.OpenAI.WebSearch;

/// <summary>
/// Port of <c>web-search.test-d.ts</c> &gt; <c>web-search tool type</c>. Upstream checks the TypeScript types with
/// <c>expectTypeOf</c>. Each test checks the tool the C# factory builds from the same options. Where upstream checks the
/// output type, the test checks that <see cref="OpenAIWebSearchOutput"/> has the properties of the tool's output schema and
/// reads an output of that shape.
/// </summary>
public sealed class WebSearchToolTypeTests
{
    private const string Prefix =
        "packages/openai/src/tool/web-search.test-d.ts::web-search tool type::";

    private static void AssertArgs(Tool tool, string expected)
    {
        Assert.Equal("openai.web_search", tool.ProviderToolId);
        JsonAssert.Equal(tool.ProviderToolArgs, expected);
        Assert.True(tool.IsProviderExecuted);
        Assert.NotNull(tool.OutputSchema);
    }

    private static void AssertOutputType(Tool tool)
    {
        var schema = tool.OutputSchema!.Value.GetProperty("properties");
        AssertProperties<OpenAIWebSearchOutput>(schema);
        AssertProperties<OpenAIWebSearchAction>(schema.GetProperty("action"));
        AssertProperties<OpenAIWebSearchResult>(schema.GetProperty("results").GetProperty("items"));
        AssertProperties<OpenAIWebSearchSource>(schema.GetProperty("sources").GetProperty("items"));

        var output = JsonSerializer.Deserialize<OpenAIWebSearchOutput>(
            """
            {
              "action": { "type": "search", "query": "q", "queries": ["a"] },
              "results": [
                {
                  "type": "imageResult", "imageUrl": "i", "sourceWebsiteUrl": "w", "thumbnailUrl": "t", "caption": "c",
                  "imageWidth": 4, "imageHeight": 3, "thumbnailWidth": 2, "thumbnailHeight": 1
                },
                { "type": "textResult", "url": "u", "title": "h", "snippet": "s" }
              ],
              "sources": [{ "type": "url", "url": "u" }, { "type": "api", "name": "n" }]
            }
            """,
            JsonSchemas.TypeOptions
        )!;
        Assert.Equal(["a"], output.Action!.Queries!);
        Assert.Equal(4, output.Results![0].ImageWidth);
        Assert.Equal("s", output.Results[1].Snippet);
        Assert.Equal("n", output.Sources![1].Name);
    }

    // A union (anyOf) is one C# class that has the properties of every branch.
    private static void AssertProperties<T>(JsonElement schema)
    {
        var expected =
            schema.TryGetProperty("anyOf", out var branches)
                ? branches.EnumerateArray().SelectMany(PropertyNames)
            : schema.TryGetProperty("type", out _) ? PropertyNames(schema)
            : schema.EnumerateObject().Select(property => property.Name);
        var actual = typeof(T)
            .GetProperties()
            .Select(property => property.GetCustomAttribute<JsonPropertyNameAttribute>()!.Name);
        Assert.Equal(expected.Distinct().Order(), actual.Order());
    }

    private static IEnumerable<string> PropertyNames(JsonElement schema) =>
        schema.GetProperty("properties").EnumerateObject().Select(property => property.Name);

    [Fact]
    [UpstreamTest(
        Prefix + "should have Tool type",
        Coverage = UpstreamCoverage.Covered,
        Commit = "a4646a769b08918b3e7c2da695894482584dc1a1"
    )]
    public void Should_have_Tool_type()
    {
        var tool = OpenAITools.WebSearch();

        AssertArgs(tool, "{}");
        AssertOutputType(tool);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should accept blocked domains",
        Coverage = UpstreamCoverage.Covered,
        Commit = "a4646a769b08918b3e7c2da695894482584dc1a1"
    )]
    public void Should_accept_blocked_domains() =>
        AssertArgs(
            OpenAITools.WebSearch(
                new OpenAIWebSearchToolOptions { BlockedDomains = ["example.com"] }
            ),
            """{"filters":{"blockedDomains":["example.com"]}}"""
        );

    [Fact]
    [UpstreamTest(
        Prefix + "should accept searchContentTypes and imageSettings",
        Coverage = UpstreamCoverage.Covered,
        Commit = "a4646a769b08918b3e7c2da695894482584dc1a1"
    )]
    public void Should_accept_searchContentTypes_and_imageSettings()
    {
        var tool = OpenAITools.WebSearch(
            new OpenAIWebSearchToolOptions
            {
                SearchContentTypes = ["image", "text"],
                ImageSettings = new() { MaxResults = 3, Caption = true },
            }
        );

        AssertArgs(
            tool,
            """{"searchContentTypes":["image","text"],"imageSettings":{"maxResults":3,"caption":true}}"""
        );
        AssertOutputType(tool);
    }
}
