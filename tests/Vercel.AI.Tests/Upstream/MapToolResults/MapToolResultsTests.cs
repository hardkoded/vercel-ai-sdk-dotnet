// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Compaction;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.Upstream.MessageSupport.MessagesTestSupport;

namespace Vercel.AI.Tests.Upstream.MapToolResults;

/// <summary>Port of <c>map-tool-results.test.ts</c> &gt; <c>mapToolResults</c>.</summary>
public sealed class MapToolResultsTests
{
    private const string Commit = "8706855aa6d96d58d56c0e150001d9269b7b92d5";

    [Fact]
    [UpstreamTest(
        Prefix
            + "map-tool-results.test.ts::mapToolResults::truncates older tool results based on exchangesFromEnd and preserves untouched message references",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void TruncatesOlderToolResultsBasedOnExchangesFromEndAndPreservesUntouchedMessageReferences()
    {
        var userMsg = new UserModelMessage("Read three files");
        ModelMessage[] messages =
        [
            userMsg,
            Assistant(Call("call-1", "readFile", "{\"path\":\"a.ts\"}")),
            Result("call-1", "readFile", new string('A', 100)),
            Assistant(Call("call-2", "readFile", "{\"path\":\"b.ts\"}")),
            Result("call-2", "readFile", new string('B', 100)),
        ];

        var seen = new List<(string ToolCallId, int ExchangesFromEnd, string Role)>();

        var mapped = Ai.MapToolResults(messages, ctx =>
        {
            seen.Add((ctx.ToolCallId, ctx.ExchangesFromEnd, ctx.Role));

            if (ctx.ExchangesFromEnd > 0 && ctx.Output.OutputType == "text")
            {
                return new ToolModelMessage(
                    ctx.ToolCallId,
                    ctx.ToolName,
                    $"{ctx.Output.OutputJson[..10]}...",
                    false,
                    "text"
                );
            }

            return null;
        });

        Assert.Equal([("call-1", 1, "tool"), ("call-2", 0, "tool")], seen);

        // Untouched messages retain reference identity
        Assert.Same(userMsg, mapped[0]);
        Assert.Same(messages[4], mapped[4]);

        // Older tool result was shortened without mutating input
        Assert.NotSame(messages[2], mapped[2]);
        var shortened = Assert.IsType<ToolModelMessage>(mapped[2]);
        Assert.Equal("text", shortened.OutputType);
        Assert.Equal("AAAAAAAAAA...", shortened.OutputJson);

        var original = Assert.IsType<ToolModelMessage>(messages[2]);
        Assert.Equal("text", original.OutputType);
        Assert.Equal(new string('A', 100), original.OutputJson);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "map-tool-results.test.ts::mapToolResults::also supports transforming provider-executed tool results inside assistant messages",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void AlsoSupportsTransformingProviderExecutedToolResultsInsideAssistantMessages()
    {
        ModelMessage[] messages =
        [
            new UserModelMessage("Search the web"),
            Assistant(
                Call("srv-1", "web_search", "{\"query\":\"ai sdk\"}", providerExecuted: true),
                new AssistantToolResultPart(
                    "srv-1",
                    "web_search",
                    new ToolModelMessage(
                        "srv-1",
                        "web_search",
                        "{\"results\":[\"big payload\"]}",
                        false,
                        "json"
                    )
                )
            ),
        ];

        var mapped = Ai.MapToolResults(messages, ctx =>
            ctx.Role == "assistant" && ctx.ToolName == "web_search"
                ? new ToolModelMessage(
                    ctx.ToolCallId,
                    ctx.ToolName,
                    "[offloaded search results]",
                    false,
                    "text"
                )
                : null
        );

        Assert.Equal("assistant", mapped[1].Role);
        var assistant = Assert.IsType<AssistantModelMessage>(mapped[1]);
        var result = Assert.IsType<AssistantToolResultPart>(assistant.Parts[1]);
        Assert.Equal("text", result.Output.OutputType);
        Assert.Equal("[offloaded search results]", result.Output.OutputJson);
    }
}
