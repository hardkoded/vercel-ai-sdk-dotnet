// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.OpenAI;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.Upstream.OpenAI.OpenAIResponsesPrepareTools.OpenAIResponsesPrepareToolsSupport;

namespace Vercel.AI.Tests.Upstream.OpenAI.OpenAIResponsesPrepareTools;

/// <summary>Port of <c>openai-responses-prepare-tools.test.ts</c> &gt; <c>prepareResponsesTools &gt; web search &gt; $name</c>.</summary>
public sealed class WebSearchNameTests
{
    private const string Prefix =
        "packages/openai/src/responses/openai-responses-prepare-tools.test.ts::prepareResponsesTools > web search > $name::";

    private static Tool Create(string name, OpenAIApproximateLocation? location)
    {
        var searchContextSize = location == null ? null : "high";
        return name == "webSearch"
            ? OpenAITools.WebSearch(
                new OpenAIWebSearchToolOptions
                {
                    SearchContextSize = searchContextSize,
                    UserLocation = location,
                }
            )
            : OpenAITools.WebSearchPreview(
                new OpenAIWebSearchPreviewToolOptions
                {
                    SearchContextSize = searchContextSize,
                    UserLocation = location,
                }
            );
    }

    [Theory]
    [InlineData("webSearch", "web_search")]
    [InlineData("webSearchPreview", "web_search_preview")]
    [UpstreamTest(
        Prefix + "should prepare the tool without options",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_prepare_the_tool_without_options(string name, string type)
    {
        var tool = Create(name, null);

        var result = Prepare(null, tool.ToModelTool());

        Assert.Equal("openai." + type, tool.ProviderToolId);
        Assert.Equal(type, tool.Name);
        AssertTools(result, "[{\"type\":\"" + type + "\"}]");
        Assert.Null(result.ToolChoice);
    }

    [Theory]
    [InlineData("webSearch", "web_search")]
    [InlineData("webSearchPreview", "web_search_preview")]
    [UpstreamTest(
        Prefix + "should preserve search options and support tool choice",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_preserve_search_options_and_support_tool_choice(string name, string type)
    {
        var tool = Create(
            name,
            new OpenAIApproximateLocation
            {
                Country = "US",
                City = "San Francisco",
                Region = "California",
                Timezone = "America/Los_Angeles",
            }
        );

        var result = Prepare(ToolChoice.Tool(type), tool.ToModelTool());

        AssertTools(
            result,
            "[{\"type\":\""
                + type
                + "\",\"search_context_size\":\"high\",\"user_location\":{\"type\":\"approximate\",\"country\":\"US\",\"city\":\"San Francisco\",\"region\":\"California\",\"timezone\":\"America/Los_Angeles\"}}]"
        );
        AssertToolChoice(result, "{\"type\":\"" + type + "\"}");
    }
}
