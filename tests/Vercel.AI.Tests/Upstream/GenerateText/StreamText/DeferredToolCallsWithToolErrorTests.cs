// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Gateway;
using Vercel.AI.GenerateText;
using Vercel.AI.Provider;
using Vercel.AI.Testing;

namespace Vercel.AI.Tests.Upstream.GenerateText.StreamText;

/// <summary>Port of <c>stream-text.test.ts</c> &gt; <c>streamText &gt; programmatic tool calling &gt; deferred tool calls with tool-error</c>.</summary>
public sealed class DeferredToolCallsWithToolErrorTests
{
    private const string Id =
        "packages/ai/src/generate-text/stream-text.test.ts::streamText > programmatic tool calling > deferred tool calls with tool-error::";

    private const string Input = "{ \"value\": \"test\" }";

    // The result carries the parsed input, written back as JSON.
    private const string ParsedInput = "{\"value\":\"test\"}";

    [Fact]
    [UpstreamTest(
        Id + "should resolve deferred tool call when tool-error is in the same step",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_resolve_deferred_tool_call_when_tool_error_is_in_the_same_step()
    {
        using var error = JsonDocument.Parse("\"ERROR\"");
        var parts = new List<LanguageModelStreamPart>
        {
            new ToolCallStreamPart("call-1", "deferred_tool", Input) { ProviderExecuted = true },
            ErrorResult(error.RootElement.Clone()),
        };
        parts.AddRange(FinalResponse());
        var model = new TestLanguageModel { StreamParts = parts };

        var result = Stream(model, 2);
        await foreach (var _ in result.Stream()) { }

        // Only one step: an unresolved deferred tool call would wait for another one.
        Assert.Single(await result.Steps);
        Assert.Collection(
            await result.Content,
            AssertCall,
            content => AssertError(content, ParsedInput),
            AssertText
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "should resolve deferred tool call when tool-error arrives in a later step",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_resolve_deferred_tool_call_when_tool_error_arrives_in_a_later_step()
    {
        using var error = JsonDocument.Parse("\"ERROR\"");
        var errorResult = ErrorResult(error.RootElement.Clone());
        var responseCount = 0;
        var model = new Vercel.AI.Tests.StreamText.StreamTextAbortSupport.ScriptedStreamModel(() =>
        {
            switch (responseCount++)
            {
                case 0:
                    return Responses(
                        new ToolCallStreamPart("call-1", "deferred_tool", Input)
                        {
                            ProviderExecuted = true,
                        },
                        new FinishStreamPart(
                            FinishReason.ToolCalls,
                            new LanguageModelUsage(3, 10, 13)
                        )
                    );
                case 1:
                    return Responses([errorResult, .. FinalResponse()]);
                default:
                    throw new InvalidOperationException(
                        "Unexpected response count: " + responseCount
                    );
            }
        });

        var result = Stream(model, 3);
        await foreach (var _ in result.Stream()) { }

        Assert.Equal(2, (await result.Steps).Count);
        Assert.Collection(
            await result.Content,
            AssertCall,
            content => AssertError(content, null),
            AssertText
        );
    }

    private static async IAsyncEnumerable<LanguageModelStreamPart> Responses(
        params LanguageModelStreamPart[] parts
    )
    {
        foreach (var part in parts)
        {
            await Task.Yield();
            yield return part;
        }
    }

    private static ToolResultStreamPart ErrorResult(JsonElement error) =>
        new("call-1", "deferred_tool", error) { IsError = true };

    private static LanguageModelStreamPart[] FinalResponse() =>
        [
            new TextStartStreamPart("1"),
            new TextDeltaStreamPart("1", "Final response"),
            new TextEndStreamPart("1"),
            new FinishStreamPart(FinishReason.Stop, new LanguageModelUsage(3, 10, 13)),
        ];

    private static StreamTextResult Stream(ILanguageModel model, int stepCount)
    {
        using var args = JsonDocument.Parse("{}");
        using var schema = JsonDocument.Parse(
            "{\"type\":\"object\",\"properties\":{\"value\":{\"type\":\"string\"}},\"required\":[\"value\"],\"additionalProperties\":false}"
        );
        var tool = Tool.ProviderExecuted(
            "test.deferred_tool",
            "deferred_tool",
            args.RootElement.Clone(),
            schema.RootElement.Clone()
        );
        tool.OutputSchema = schema.RootElement.Clone();
        tool.SupportsDeferredResults = true;

        return new AiClient(
            GatewayProvider.Create(new GatewayOptions { ApiKey = "test" })
        ).StreamTextAsync(
            new StreamTextOptions
            {
                Model = model,
                Prompt = "prompt",
                Tools = new[] { tool },
                StopWhen = StopWhen.IsStepCount(stepCount),
            }
        );
    }

    private static void AssertCall(GeneratedContent content)
    {
        var call = Assert.IsType<GeneratedToolCall>(content);
        Assert.Equal("call-1", call.ToolCallId);
        Assert.Equal("deferred_tool", call.ToolName);
        Assert.Equal(ParsedInput, call.ArgumentsJson);
        Assert.True(call.ProviderExecuted);
    }

    private static void AssertError(GeneratedContent content, string? input)
    {
        var result = Assert.IsType<GeneratedToolResult>(content);
        Assert.Equal("call-1", result.ToolCallId);
        Assert.Equal("deferred_tool", result.ToolName);
        Assert.Equal("\"ERROR\"", result.ResultJson);
        Assert.Equal(input, result.InputJson);
        Assert.True(result.IsError);
        Assert.True(result.ProviderExecuted);
    }

    private static void AssertText(GeneratedContent content) =>
        Assert.Equal("Final response", Assert.IsType<GeneratedText>(content).Text);
}
