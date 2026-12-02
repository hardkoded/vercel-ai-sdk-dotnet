// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.HuggingFace;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream;
using static Vercel.AI.Tests.HuggingFaceTestSupport;

namespace Vercel.AI.Tests.HuggingFaceResponsesLanguageModelTests;

/// <summary>Port of <c>huggingface-responses-language-model.test.ts</c> &gt; <c>HuggingFaceResponsesLanguageModel</c> &gt; <c>tool calls</c>.</summary>
public sealed class ToolCallsTests
{
    [Fact]
    [UpstreamTest(
        Model + "tool calls::should handle function_call tool responses",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Function_calls_become_tool_calls()
    {
        var result = await Generate(
            "{\"output\":[{\"id\":\"fc_test\",\"type\":\"function_call\",\"call_id\":\"call_123\",\"name\":\"getWeather\",\"arguments\":\"{\\\"location\\\": \\\"New York\\\"}\",\"output\":\"{\\\"temperature\\\": \\\"72°F\\\", \\\"condition\\\": \\\"sunny\\\"}\"},{\"id\":\"msg_after_tool\",\"type\":\"message\",\"role\":\"assistant\",\"content\":[{\"type\":\"output_text\",\"text\":\"The weather in New York is 72°F and sunny.\"}]}]}"
        );
        Assert.Equal(3, result.Content.Count);
        var call = Assert.IsType<GeneratedToolCall>(result.Content[0]);
        Assert.Equal("call_123", call.ToolCallId);
        Assert.Equal("getWeather", call.ToolName);
        Assert.Equal("{\"location\": \"New York\"}", call.ArgumentsJson);
        AssertToolResult(
            result.Content[1],
            "call_123",
            "getWeather",
            "\"{\\\"temperature\\\": \\\"72°F\\\", \\\"condition\\\": \\\"sunny\\\"}\""
        );
        AssertText(
            result.Content[2],
            "The weather in New York is 72°F and sunny.",
            "msg_after_tool"
        );
    }

    [Fact]
    [UpstreamTest(
        Model + "tool calls::should stream tool calls",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Tool_calls_stream_as_input_call_and_result()
    {
        var parts = await Stream(
            "{\"type\":\"response.created\",\"response\":{\"id\":\"resp_tool_stream\",\"object\":\"response\",\"created_at\":1741269019,\"status\":\"in_progress\",\"model\":\"deepseek-ai/DeepSeek-V3-0324\"}}",
            "{\"type\":\"response.output_item.added\",\"output_index\":0,\"item\":{\"id\":\"fc_stream\",\"type\":\"function_call\",\"call_id\":\"call_456\",\"name\":\"calculator\",\"arguments\":\"\"},\"sequence_number\":1}",
            "{\"type\":\"response.function_call_arguments.delta\",\"item_id\":\"fc_stream\",\"output_index\":0,\"delta\":\"{\\\"operation\\\"\",\"sequence_number\":2}",
            "{\"type\":\"response.function_call_arguments.delta\",\"item_id\":\"fc_stream\",\"output_index\":0,\"delta\":\": \\\"add\\\", \\\"a\\\": 5, \\\"b\\\": 3}\",\"sequence_number\":3}",
            "{\"type\":\"response.output_item.done\",\"output_index\":0,\"item\":{\"id\":\"fc_stream\",\"type\":\"function_call\",\"call_id\":\"call_456\",\"name\":\"calculator\",\"arguments\":\"{\\\"operation\\\": \\\"add\\\", \\\"a\\\": 5, \\\"b\\\": 3}\",\"output\":\"8\"},\"sequence_number\":4}",
            "{\"type\":\"response.completed\",\"response\":{\"id\":\"resp_tool_stream\",\"status\":\"completed\",\"usage\":{\"input_tokens\":20,\"output_tokens\":15,\"total_tokens\":35}},\"sequence_number\":5}"
        );
        Assert.Equal(
            new[]
            {
                "stream-start",
                "response-metadata",
                "tool-input-start",
                "tool-input-end",
                "tool-call",
                "tool-result",
                "finish",
            },
            parts.Select(part => part.Type)
        );
        AssertMetadata(parts[1], "resp_tool_stream", "deepseek-ai/DeepSeek-V3-0324");
        var start = Assert.IsType<ToolInputStartStreamPart>(parts[2]);
        Assert.Equal("call_456", start.Id);
        Assert.Equal("calculator", start.ToolName);
        Assert.Equal("call_456", Assert.IsType<ToolInputEndStreamPart>(parts[3]).Id);
        var call = Assert.IsType<ToolCallStreamPart>(parts[4]);
        Assert.Equal("call_456", call.ToolCallId);
        Assert.Equal("calculator", call.ToolName);
        Assert.Equal("{\"operation\": \"add\", \"a\": 5, \"b\": 3}", call.ArgumentsJson);
        var result = Assert.IsType<ToolResultStreamPart>(parts[5]);
        Assert.Equal("call_456", result.ToolCallId);
        Assert.Equal("calculator", result.ToolName);
        JsonAssert.Equal(result.Result, "\"8\"");
        AssertFinish(
            parts[6],
            "resp_tool_stream",
            20,
            15,
            "{\"input_tokens\":20,\"output_tokens\":15,\"total_tokens\":35}"
        );
    }
}
