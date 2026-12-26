// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.Ui;

namespace Vercel.AI.Tests.Upstream.ProcessUiMessageStream;

/// <summary>Port of <c>process-ui-message-stream.test.ts</c> &gt; <c>processUIMessageStream</c> &gt; <c>static and dynamic tool parts</c>.</summary>
public sealed class StaticAndDynamicToolPartsTests
{
    private const string Prefix =
        "packages/ai/src/ui/process-ui-message-stream.test.ts::processUIMessageStream > ";

    private const string Commit = "5c62c90b50543e0c7978a8ba2b8e9ddf199ca442";

    [Fact]
    [UpstreamTest(
        Prefix
            + "static and dynamic tool parts::keeps static and dynamic parts with the same tool call ID separate",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Keeps_static_and_dynamic_parts_with_the_same_tool_call_ID_separate()
    {
        var (parts, _) = await GetToolParts(
            """
            [{"type":"start-step"},{"type":"tool-input-start","toolCallId":"call-1","toolName":"staticTool"},{"type":"tool-input-available","toolCallId":"call-1","toolName":"dynamicTool","dynamic":true,"input":{"source":"dynamic"}},{"type":"tool-input-available","toolCallId":"call-1","toolName":"staticTool","input":{"source":"static"}}]
            """
        );

        Assert.Equal(2, parts.Count);
        ProcessUIMessageStreamHarness.AssertJson(
            """{"type":"tool-staticTool","state":"input-available","input":{"source":"static"}}""",
            ProcessUIMessageStreamHarness.PickKeys(parts[0], "type", "state", "input")
        );
        Assert.False(parts[0].ContainsKey("toolName"));
        ProcessUIMessageStreamHarness.AssertJson(
            """{"type":"dynamic-tool","toolName":"dynamicTool","state":"input-available","input":{"source":"dynamic"}}""",
            ProcessUIMessageStreamHarness.PickKeys(parts[1], "type", "toolName", "state", "input")
        );
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    [UpstreamTest(
        Prefix
            + "static and dynamic tool parts::resumes $kind tool input when a delta added the tool part",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Resumes_tool_input_when_a_delta_added_the_tool_part(bool dynamic)
    {
        // The second start-step makes the next delta add a new part because the current step has none.
        var (parts, message) = await GetToolParts(
            $$"""
            [{"type":"start-step"},{"type":"tool-input-start","toolCallId":"call-1","toolName":"testTool","dynamic":{{(
                dynamic ? "true" : "false"
            )}}},{"type":"start-step"},{"type":"tool-input-delta","toolCallId":"call-1","inputTextDelta":"{\"value\":"}]
            """
        );
        Assert.Equal(2, parts.Count);
        Assert.Equal("{\"value\":", (string?)parts[1]["rawInput"]);

        var (resumedParts, _) = await GetToolParts(
            """[{"type":"tool-input-delta","toolCallId":"call-1","inputTextDelta":"1}"}]""",
            message.ToJsonString()
        );
        Assert.Equal(2, resumedParts.Count);
        ProcessUIMessageStreamHarness.AssertJson(
            """{"state":"input-streaming","input":{"value":1},"rawInput":"{\"value\":1}"}""",
            ProcessUIMessageStreamHarness.PickKeys(resumedParts[1], "state", "input", "rawInput")
        );
    }

    // Maps to getToolParts.
    private static async Task<(List<JsonObject> Parts, JsonObject Message)> GetToolParts(
        string chunksJson,
        string? lastMessage = null
    )
    {
        var harness = new ProcessUIMessageStreamHarness();
        harness.CreateState("msg-123", lastMessage);
        await harness.ProcessAsync(chunksJson);

        var parts = harness.Parts.OfType<JsonObject>().Where(UIMessageJson.IsToolPart).ToList();
        return (parts, harness.Message);
    }
}
