// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Numerics;
using Vercel.AI.OpenAI;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Tests.Upstream;

namespace Vercel.AI.Tests.ConvertToOpenAIChatMessages;

/// <summary>Port of the <c>convert-to-openai-chat-messages.test.ts</c> tests that sit outside any <c>describe</c>.</summary>
public sealed class ConvertToOpenAIChatMessagesTests
{
    private const string Prefix =
        "packages/openai/src/chat/convert-to-openai-chat-messages.test.ts::";

    [Fact]
    [UpstreamTest(
        Prefix + "preserves shared tool argument objects while replacing real cycles",
        Coverage = UpstreamCoverage.Covered,
        Commit = "4ae6986cd8dcebdd31a41317c1cdfafd426c1e66",
        Note = "The port's tool call input is JSON text, so the object graph goes through StringifyWithBigIntAndCycles before the converter."
    )]
    public void PreservesSharedToolArgumentObjectsWhileReplacingRealCycles()
    {
        var shared = new Dictionary<string, object?> { ["value"] = 42 };
        var input = new Dictionary<string, object?> { ["a"] = shared, ["b"] = shared };
        input["self"] = input;

        var result = OpenAIChatMessages.Convert(
            new[]
            {
                new OpenAIChatPromptMessage("assistant")
                {
                    ToolCalls = new[]
                    {
                        new GeneratedToolCall(
                            "call_shared",
                            "inspect",
                            StringifyWithBigIntAndCyclesUtil.StringifyWithBigIntAndCycles(input)
                        ),
                    },
                },
            }
        );

        Assert.Equal(
            "{\"a\":{\"value\":42},\"b\":{\"value\":42},\"self\":\"[Circular]\"}",
            result.Messages[0]!["tool_calls"]![0]!["function"]!["arguments"]!.GetValue<string>()
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "serializes tool results with BigInt and real cycles",
        Coverage = UpstreamCoverage.Covered,
        Commit = "4ae6986cd8dcebdd31a41317c1cdfafd426c1e66",
        Note = "The port's tool output is JSON text, so the object graph goes through StringifyWithBigIntAndCycles before the converter."
    )]
    public void SerializesToolResultsWithBigIntAndRealCycles()
    {
        var value = new Dictionary<string, object?> { ["count"] = new BigInteger(42) };
        value["self"] = value;

        var result = OpenAIChatMessages.Convert(
            new[]
            {
                new OpenAIChatPromptMessage("tool")
                {
                    ToolCallId = "call1",
                    ToolOutput = StringifyWithBigIntAndCyclesUtil.StringifyWithBigIntAndCycles(
                        value
                    ),
                },
            }
        );

        Assert.Equal(
            "{\"count\":\"42\",\"self\":\"[Circular]\"}",
            result.Messages[0]!["content"]!.GetValue<string>()
        );
    }
}
