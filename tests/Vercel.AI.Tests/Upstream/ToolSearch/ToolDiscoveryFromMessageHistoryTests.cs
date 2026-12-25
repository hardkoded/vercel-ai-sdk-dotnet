// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;
using static Vercel.AI.Tests.Upstream.ToolSearch.ToolSearchSupport;
using Prepare = Vercel.AI.Operations.PrepareToolSearch;
using ToolSearchTool = Vercel.AI.Operations.ToolSearch;

namespace Vercel.AI.Tests.Upstream.ToolSearch;

/// <summary>Port of <c>tool-search.test.ts</c> &gt; <c>tool discovery from message history</c>.</summary>
public sealed class ToolDiscoveryFromMessageHistoryTests
{
    private const string Matches = "{\"tools\":[{\"name\":\"getWeather\"}]}";

    private static readonly IReadOnlyList<Tool> s_tools =
    [
        ToolSearchTool.Create("search"),
        Deferred("getWeather"),
    ];

    private static readonly ModelMessage s_call = Call("getWeather", "w", "{}");

    private static string[] Loaded(params ModelMessage[] messages)
    {
        var prepare = Prepare.CreateToolSearchState(s_tools, null);
        return Names(prepare(s_tools, messages: messages)!);
    }

    private static AssistantModelMessage Call(string toolName, string toolCallId, string input) =>
        new(null, [new GeneratedToolCall(toolCallId, toolName, input)], null);

    private static ToolModelMessage Result(
        string toolName,
        string toolCallId,
        string output,
        string outputType
    ) => new(toolCallId, toolName, output, false, outputType);

    [Fact]
    [UpstreamTest(
        "packages/ai/src/tool-search/tool-search.test.ts::tool discovery from message history::restores a search match that was never called",
        Coverage = UpstreamCoverage.Covered,
        Commit = "4175d369698215815633fb1ed479581b232b5eb9"
    )]
    public void Restores_a_search_match_that_was_never_called() =>
        Assert.Equal(
            new[] { "search", "getWeather" },
            Loaded(
                Call("search", "s", "{\"query\":\"weather\"}"),
                Result("search", "s", Matches, "json")
            )
        );

    [Fact]
    [UpstreamTest(
        "packages/ai/src/tool-search/tool-search.test.ts::tool discovery from message history::ignores search matches returned by a code tool",
        Coverage = UpstreamCoverage.Covered,
        Commit = "4175d369698215815633fb1ed479581b232b5eb9"
    )]
    public void Ignores_search_matches_returned_by_a_code_tool() =>
        Assert.Equal(
            new[] { "search" },
            Loaded(
                Call("code", "c", "{\"code\":\"return await tools.search({ query: 'weather' })\"}"),
                Result("code", "c", Matches, "json")
            )
        );

    [Fact]
    [UpstreamTest(
        "packages/ai/src/tool-search/tool-search.test.ts::tool discovery from message history::restores a successful call without a search result",
        Coverage = UpstreamCoverage.Covered,
        Commit = "4175d369698215815633fb1ed479581b232b5eb9"
    )]
    public void Restores_a_successful_call_without_a_search_result() =>
        Assert.Equal(
            new[] { "search", "getWeather" },
            Loaded(s_call, Result("getWeather", "w", "sunny", "text"))
        );

    [Fact]
    [UpstreamTest(
        "packages/ai/src/tool-search/tool-search.test.ts::tool discovery from message history::ignores a denied call",
        Coverage = UpstreamCoverage.Covered,
        Commit = "4175d369698215815633fb1ed479581b232b5eb9"
    )]
    public void Ignores_a_denied_call() =>
        Assert.Equal(
            new[] { "search" },
            Loaded(s_call, new ToolModelMessage("w", "getWeather", null, false, "execution-denied"))
        );

    [Fact]
    [UpstreamTest(
        "packages/ai/src/tool-search/tool-search.test.ts::tool discovery from message history::does not match a result to another tool with the same call ID",
        Coverage = UpstreamCoverage.Covered,
        Commit = "4175d369698215815633fb1ed479581b232b5eb9"
    )]
    public void Does_not_match_a_result_to_another_tool_with_the_same_call_ID() =>
        Assert.Equal(
            new[] { "search" },
            Loaded(
                Call("search", "w", "{\"query\":\"weather\"}"),
                Result("getWeather", "w", "sunny", "text")
            )
        );

    [Fact]
    [UpstreamTest(
        "packages/ai/src/tool-search/tool-search.test.ts::tool discovery from message history::ignores incomplete and failed guesses",
        Coverage = UpstreamCoverage.Covered,
        Commit = "4175d369698215815633fb1ed479581b232b5eb9"
    )]
    public void Ignores_incomplete_and_failed_guesses()
    {
        Assert.Equal(new[] { "search" }, Loaded(s_call));
        Assert.Equal(
            new[] { "search" },
            Loaded(
                s_call,
                new ToolModelMessage("w", "getWeather", "not loaded", true, "error-text")
            )
        );
    }
}
