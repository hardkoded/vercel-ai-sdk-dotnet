// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.OpenAI;
using Vercel.AI.Tests.Upstream;

namespace Vercel.AI.Tests.Upstream.OpenAI.WebSearch;

/// <summary>
/// Port of <c>web-search.test-d.ts</c> &gt; <c>web-search tool type</c>. Upstream checks the TypeScript types with
/// <c>expectTypeOf</c>. Each test checks the tool the C# factory builds from the same options.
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

    [Fact]
    [UpstreamTest(
        Prefix + "should have Tool type",
        Coverage = UpstreamCoverage.Covered,
        Commit = "a4646a769b08918b3e7c2da695894482584dc1a1"
    )]
    public void Should_have_Tool_type() => AssertArgs(OpenAITools.WebSearch(), "{}");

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
    public void Should_accept_searchContentTypes_and_imageSettings() =>
        AssertArgs(
            OpenAITools.WebSearch(
                new OpenAIWebSearchToolOptions
                {
                    SearchContentTypes = ["image", "text"],
                    ImageSettings = new() { MaxResults = 3, Caption = true },
                }
            ),
            """{"searchContentTypes":["image","text"],"imageSettings":{"maxResults":3,"caption":true}}"""
        );
}
