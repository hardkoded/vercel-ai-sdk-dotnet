// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;
using static Vercel.AI.Tests.ConvertToOpenAIResponsesInput.ConvertToOpenAIResponsesInputSupport;

namespace Vercel.AI.Tests.ConvertToOpenAIResponsesInput;

/// <summary>Port of <c>convert-to-openai-responses-input.test.ts</c> &gt; <c>convertToOpenAIResponsesInput &gt; function tools</c>.</summary>
public sealed class FunctionToolsTests
{
    private const string P =
        "packages/openai/src/responses/convert-to-openai-responses-input.test.ts::convertToOpenAIResponsesInput > function tools::";

    [Fact]
    [UpstreamTest(
        P + "should include client-side tool calls in prompt",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_include_client_side_tool_calls_in_prompt()
    {
        var result = ConvertInput(
            new ModelMessage[] { Assistant(ToolCall("call-1", "calculator", """{"a":1,"b":2}""")) },
            store: true
        );

        AssertInput(
            """
            [{
              "arguments": "{\"a\":1,\"b\":2}",
              "call_id": "call-1",
              "name": "calculator",
              "type": "function_call"
            }]
            """,
            result.Input
        );
        Assert.Empty(result.Warnings);
    }
}
