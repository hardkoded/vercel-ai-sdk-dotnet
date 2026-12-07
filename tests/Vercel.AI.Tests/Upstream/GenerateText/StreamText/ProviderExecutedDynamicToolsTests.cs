// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Gateway;
using Vercel.AI.Provider;
using Vercel.AI.Testing;

namespace Vercel.AI.Tests.Upstream.GenerateText.StreamText;

/// <summary>Port of <c>stream-text.test.ts</c> &gt; <c>streamText &gt; provider-executed dynamic tools &gt; single provider-executed dynamic tool with input streaming</c>. Only the full stream test is ported here.</summary>
public sealed class ProviderExecutedDynamicToolsTests
{
    private const string Prefix =
        "packages/ai/src/generate-text/stream-text.test.ts::streamText > provider-executed dynamic tools > single provider-executed dynamic tool with input streaming::";

    private const string Input = "{ \"city\": \"San Francisco\" }";

    [Fact]
    [UpstreamTest(
        Prefix + "should set dynamic and providerExecuted in full stream",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_set_dynamic_and_providerExecuted_in_full_stream()
    {
        var parts = new List<TextStreamPart>();
        await foreach (var part in Run().Stream())
        {
            parts.Add(part);
        }

        Assert.Equal(
            [
                "start",
                "start-step",
                "tool-input-start",
                "tool-input-delta",
                "tool-input-end",
                "tool-call",
                "tool-result",
                "finish-step",
                "finish",
            ],
            parts.Select(part => part.Type)
        );
        var startStep = Assert.IsType<StartStepPart>(parts[1]);
        Assert.Null(startStep.Request.Body);
        Assert.Null(startStep.Request.Messages);
        Assert.Empty(startStep.Warnings);
        var inputStart = Assert.IsType<ToolInputStartPart>(parts[2]);
        Assert.True(inputStart.Dynamic);
        Assert.Equal("call-1", inputStart.Id);
        Assert.True(inputStart.ProviderExecuted);
        AssertMetadata(inputStart.ProviderMetadata);
        Assert.Null(inputStart.Title);
        Assert.Equal("cityAttractions", inputStart.ToolName);
        var delta = Assert.IsType<ToolInputDeltaPart>(parts[3]);
        Assert.Equal(Input, delta.Delta);
        Assert.Equal("call-1", delta.Id);
        Assert.Equal("call-1", Assert.IsType<ToolInputEndPart>(parts[4]).Id);

        var call = Assert.IsType<ToolCallPart>(parts[5]).ToolCall;
        Assert.True(call.Dynamic);
        Assert.True(
            JsonElement.DeepEquals(
                JsonDocument.Parse(call.ArgumentsJson).RootElement,
                JsonDocument.Parse("{\"city\":\"San Francisco\"}").RootElement
            )
        );
        Assert.True(call.ProviderExecuted);
        AssertMetadata(call.ProviderMetadata);
        Assert.Equal("call-1", call.ToolCallId);
        Assert.Equal("cityAttractions", call.ToolName);

        var result = Assert.IsType<ToolResultPart>(parts[6]).Result;
        Assert.True(result.Dynamic);
        Assert.True(
            JsonElement.DeepEquals(
                JsonDocument.Parse(result.InputJson!).RootElement,
                JsonDocument.Parse("{\"city\":\"San Francisco\"}").RootElement
            )
        );
        Assert.True(
            JsonElement.DeepEquals(
                JsonDocument.Parse(result.OutputJson).RootElement,
                JsonDocument
                    .Parse(
                        "{\"status\":\"success\",\"text\":\"The weather in San Francisco is 72°F\"}"
                    )
                    .RootElement
            )
        );
        Assert.True(result.ProviderExecuted);
        AssertMetadata(result.ProviderMetadata);
        Assert.Equal("call-1", result.ToolCallId);
        Assert.Equal("cityAttractions", result.ToolName);

        var finishStep = Assert.IsType<StepFinishPart>(parts[7]);
        Assert.Equal(FinishReason.Stop, finishStep.Step.FinishReason);
        Assert.Equal("stop", finishStep.RawFinishReason);
        Assert.Null(finishStep.Step.ProviderMetadata);
        Assert.Null(finishStep.Response.Headers);
        Assert.Equal("id-0", finishStep.Response.Id);
        Assert.Equal("mock-model-id", finishStep.Response.ModelId);
        Assert.Equal(DateTimeOffset.FromUnixTimeMilliseconds(0), finishStep.Response.Timestamp);
        var performance = finishStep.Step.Performance;
        Assert.Equal(0, performance.EffectiveOutputTokensPerSecond);
        Assert.Equal(0, performance.EffectiveTotalTokensPerSecond);
        Assert.Equal(0, performance.InputTokensPerSecond);
        Assert.Equal(0, performance.OutputTokensPerSecond);
        Assert.Equal(0, performance.ResponseTimeMs);
        Assert.Equal(0, performance.StepTimeMs);
        var gaps = performance.TimeBetweenOutputChunksMs!;
        Assert.Equal(
            [0, 0, 0, 0, 0, 0],
            [gaps.Avg, gaps.Max, gaps.Median, gaps.Min, gaps.P10, gaps.P90]
        );
        Assert.Equal(0, performance.TimeToFirstOutputMs);
        Assert.Empty(performance.ToolExecutionMs);
        var finish = Assert.IsType<FinishPart>(parts[8]);
        Assert.Equal(FinishReason.Stop, finish.FinishReason);
        Assert.Equal(global::Vercel.AI.GenerateText.StoppedBy.Model, finish.StoppedBy);
        foreach (var usage in new[] { finishStep.Step.Usage, finish.Usage })
        {
            Assert.Equal(3, usage.InputTokens);
            Assert.Equal(3, usage.NoCacheInputTokens);
            Assert.Null(usage.CacheReadTokens);
            Assert.Null(usage.CacheWriteTokens);
            Assert.Equal(10, usage.OutputTokens);
            Assert.Null(usage.ReasoningTokens);
            Assert.Equal(10, usage.TextTokens);
            Assert.Equal(13, usage.TotalTokens);
        }
    }

    private static void AssertMetadata(JsonElement? metadata) =>
        Assert.Equal(
            "echo",
            metadata!.Value.GetProperty("anthropic").GetProperty("serverName").GetString()
        );

    private static StreamTextResult Run()
    {
        var metadata = JsonDocument
            .Parse("{\"anthropic\":{\"serverName\":\"echo\"}}")
            .RootElement.Clone();
        var model = new TestLanguageModel("mock-model-id")
        {
            StreamParts = new LanguageModelStreamPart[]
            {
                new StreamStartStreamPart(null),
                new ToolInputStartStreamPart(
                    "call-1",
                    "cityAttractions",
                    metadata,
                    providerExecuted: true,
                    dynamic: true
                ),
                new ToolInputDeltaStreamPart("call-1", Input),
                new ToolInputEndStreamPart("call-1"),
                new ToolCallStreamPart("call-1", "cityAttractions", Input, metadata)
                {
                    ProviderExecuted = true,
                    Dynamic = true,
                },
                new ToolResultStreamPart(
                    "call-1",
                    "cityAttractions",
                    JsonDocument
                        .Parse(
                            "{\"status\":\"success\",\"text\":\"The weather in San Francisco is 72°F\"}"
                        )
                        .RootElement.Clone()
                )
                {
                    ProviderMetadata = metadata,
                    Dynamic = true,
                },
                new FinishStreamPart(
                    FinishReason.Stop,
                    new LanguageModelUsage(3, 10, 13, noCacheInputTokens: 3, textTokens: 10),
                    "stop"
                ),
            },
        };
        return new AiClient(
            GatewayProvider.Create(new GatewayOptions { ApiKey = "test" })
        ).StreamTextAsync(
            new StreamTextOptions
            {
                Model = model,
                Prompt = "test-input",
                NowMs = () => 0,
                CurrentDate = () => DateTimeOffset.UnixEpoch,
                GenerateId =
                    Vercel.AI.Tests.Upstream.StreamText.StreamTextTransformTestSupport.MockId(),
            }
        );
    }
}
