// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.Upstream.GenerateText.StreamText.ToolExecutionApprovalStreamSupport;

namespace Vercel.AI.Tests.Upstream.GenerateText.StreamText;

/// <summary>Port of <c>stream-text.test.ts</c> &gt; <c>streamText &gt; options.onChunk</c>.</summary>
public sealed class OptionsOnChunkTests
{
    private const string Prefix =
        "packages/ai/src/generate-text/stream-text.test.ts::streamText > options.onChunk::";

    private static readonly JsonElement ProviderMetadata = JsonDocument
        .Parse("{\"provider\":{\"custom\":\"value\"}}")
        .RootElement.Clone();

    [Fact]
    [UpstreamTest(Prefix + "should return events in order", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_return_events_in_order()
    {
        var result = new List<TextStreamPart>();

        var resultObject = Client()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = new ScriptedModel(_ =>
                        new LanguageModelStreamPart[]
                        {
                            new TextStartStreamPart("1"),
                            new TextDeltaStreamPart("1", "Hello"),
                            new TextEndStreamPart("1"),
                            new ToolInputStartStreamPart("2", "tool1"),
                            new ToolInputDeltaStreamPart("2", "{\"value\": \""),
                            new ReasoningStartStreamPart("3"),
                            new ReasoningDeltaStreamPart("3", "Feeling clever"),
                            new ReasoningEndStreamPart("3"),
                            new ToolInputDeltaStreamPart("2", "test"),
                            new ToolInputDeltaStreamPart("2", "\"}"),
                            new SourceStreamPart(
                                "123",
                                "https://example.com",
                                "Example",
                                ProviderMetadata
                            ),
                            new ToolInputEndStreamPart("2"),
                            new ToolCallStreamPart(
                                "2",
                                "tool1",
                                "{ \"value\": \"test\" }",
                                providerMetadata: ProviderMetadata
                            ),
                            new TextStartStreamPart("4"),
                            new TextDeltaStreamPart("4", " World"),
                            new TextEndStreamPart("4"),
                            new FinishStreamPart(
                                FinishReason.Stop,
                                new LanguageModelUsage(
                                    3,
                                    10,
                                    13,
                                    cacheReadTokens: 0,
                                    cacheWriteTokens: 0,
                                    reasoningTokens: 10,
                                    noCacheInputTokens: 3,
                                    textTokens: 10
                                ),
                                "stop"
                            ),
                        }
                    ),
                    Tools = new[]
                    {
                        Tool.Function(
                            "tool1",
                            null,
                            "{\"type\":\"object\",\"properties\":{\"value\":{\"type\":\"string\"}},\"required\":[\"value\"],\"additionalProperties\":false}",
                            (input, _) =>
                                Task.FromResult(input.GetProperty("value").GetString() + "-result")
                        ),
                    },
                    Prompt = "test-input",
                    GenerateId = StreamMockId("id"),
                    GenerateCallId = () => "test-telemetry-call-id",
                    NowMs = () => 0,
                    CurrentDate = () => DateTimeOffset.FromUnixTimeMilliseconds(0),
                    OnChunk = (@event, _) =>
                    {
                        result.Add(@event.Chunk);
                        return Task.CompletedTask;
                    },
                }
            );

        await resultObject.ConsumeStreamAsync();

        Assert.Equal(
            new[]
            {
                "start",
                "start-step",
                "text-start",
                "text-delta",
                "text-end",
                "tool-input-start",
                "tool-input-delta",
                "reasoning-start",
                "reasoning-delta",
                "reasoning-end",
                "tool-input-delta",
                "tool-input-delta",
                "source",
                "tool-input-end",
                "tool-call",
                "text-start",
                "text-delta",
                "text-end",
                "tool-result",
                "finish-step",
                "finish",
            },
            Types(result)
        );
        AssertStartStep(result[1]);
        Assert.Equal("1", Assert.IsType<TextStartPart>(result[2]).Id);
        var hello = Assert.IsType<TextDeltaPart>(result[3]);
        Assert.Equal("1", hello.Id);
        Assert.Equal("Hello", hello.Text);
        Assert.Null(hello.ProviderMetadata);
        Assert.Equal("1", Assert.IsType<TextEndPart>(result[4]).Id);
        var inputStart = Assert.IsType<ToolInputStartPart>(result[5]);
        Assert.Equal("2", inputStart.Id);
        Assert.Equal("tool1", inputStart.ToolName);
        Assert.False(inputStart.Dynamic);
        Assert.Null(inputStart.Title);
        Assert.Equal("{\"value\": \"", Assert.IsType<ToolInputDeltaPart>(result[6]).Delta);
        Assert.Equal("2", Assert.IsType<ToolInputDeltaPart>(result[6]).Id);
        Assert.Equal("3", Assert.IsType<ReasoningStartPart>(result[7]).Id);
        var reasoning = Assert.IsType<ReasoningDeltaPart>(result[8]);
        Assert.Equal("3", reasoning.Id);
        Assert.Equal("Feeling clever", reasoning.Text);
        Assert.Null(reasoning.ProviderMetadata);
        Assert.Equal("3", Assert.IsType<ReasoningEndPart>(result[9]).Id);
        Assert.Equal("test", Assert.IsType<ToolInputDeltaPart>(result[10]).Delta);
        Assert.Equal("2", Assert.IsType<ToolInputDeltaPart>(result[10]).Id);
        Assert.Equal("\"}", Assert.IsType<ToolInputDeltaPart>(result[11]).Delta);
        Assert.Equal("2", Assert.IsType<ToolInputDeltaPart>(result[11]).Id);
        var source = Assert.IsType<SourcePart>(result[12]).Source;
        Assert.Equal("123", source.Id);
        Assert.Equal("https://example.com", source.Url);
        Assert.Equal("Example", source.Title);
        Assert.Equal(
            "value",
            source.ProviderMetadata!.Value.GetProperty("provider").GetProperty("custom").GetString()
        );
        Assert.Equal("2", Assert.IsType<ToolInputEndPart>(result[13]).Id);
        var call = Assert.IsType<ToolCallPart>(result[14]).ToolCall;
        Assert.Equal("2", call.ToolCallId);
        Assert.Equal("tool1", call.ToolName);
        AssertInput("{\"value\":\"test\"}", JsonDocument.Parse(call.ArgumentsJson).RootElement);
        Assert.False(call.ProviderExecuted);
        Assert.Null(call.Title);
        Assert.Equal(
            "value",
            call.ProviderMetadata!.Value.GetProperty("provider").GetProperty("custom").GetString()
        );
        Assert.Equal("4", Assert.IsType<TextStartPart>(result[15]).Id);
        var world = Assert.IsType<TextDeltaPart>(result[16]);
        Assert.Equal("4", world.Id);
        Assert.Equal(" World", world.Text);
        Assert.Null(world.ProviderMetadata);
        Assert.Equal("4", Assert.IsType<TextEndPart>(result[17]).Id);
        var toolResult = Assert.IsType<ToolResultPart>(result[18]).Result;
        Assert.False(toolResult.Dynamic);
        AssertInput("{\"value\":\"test\"}", JsonDocument.Parse(toolResult.InputJson!).RootElement);
        Assert.Equal("test-result", toolResult.OutputJson);
        Assert.Equal(
            "value",
            toolResult
                .ProviderMetadata!.Value.GetProperty("provider")
                .GetProperty("custom")
                .GetString()
        );
        Assert.Equal("2", toolResult.ToolCallId);
        Assert.Equal("tool1", toolResult.ToolName);

        var finishStep = Assert.IsType<StepFinishPart>(result[19]);
        Assert.Equal(FinishReason.Stop, finishStep.Step.FinishReason);
        Assert.Equal("stop", finishStep.RawFinishReason);
        Assert.Null(finishStep.ProviderMetadata);
        Assert.Null(finishStep.Response.Headers);
        Assert.Equal("id-0", finishStep.Response.Id);
        Assert.Equal("mock-model-id", finishStep.Response.ModelId);
        Assert.Equal(DateTimeOffset.FromUnixTimeMilliseconds(0), finishStep.Response.Timestamp);
        Assert.Equal(0, finishStep.Performance.EffectiveOutputTokensPerSecond);
        Assert.Equal(0, finishStep.Performance.EffectiveTotalTokensPerSecond);
        Assert.Equal(0, finishStep.Performance.InputTokensPerSecond);
        Assert.Equal(0, finishStep.Performance.OutputTokensPerSecond);
        Assert.Equal(0, finishStep.Performance.ResponseTimeMs);
        Assert.Equal(0, finishStep.Performance.StepTimeMs);
        Assert.Equal(0, finishStep.Performance.TimeToFirstOutputMs);
        var timing = finishStep.Performance.TimeBetweenOutputChunksMs!;
        Assert.Equal(
            new double[] { 0, 0, 0, 0, 0, 0 },
            new[] { timing.Avg, timing.Max, timing.Median, timing.Min, timing.P10, timing.P90 }
        );
        var toolExecution = Assert.Single(finishStep.Performance.ToolExecutionMs);
        Assert.Equal("2", toolExecution.Key);
        Assert.Equal(0, toolExecution.Value);
        AssertUsage2(finishStep.Step.Usage);

        var finish = Assert.IsType<FinishPart>(result[20]);
        Assert.Equal(FinishReason.Stop, finish.FinishReason);
        Assert.Equal(global::Vercel.AI.GenerateText.StoppedBy.StopCondition, finish.StoppedBy);
        AssertUsage2(finish.Usage);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should include custom parts in onChunk events",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_include_custom_parts_in_onChunk_events()
    {
        var chunks = new List<TextStreamPart>();

        var resultObject = Client()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = new ScriptedModel(_ =>
                        new LanguageModelStreamPart[]
                        {
                            new TextStartStreamPart("1"),
                            new TextDeltaStreamPart("1", "Hello!"),
                            new TextEndStreamPart("1"),
                            new CustomStreamPart(
                                "openai.compaction",
                                JsonDocument
                                    .Parse("{\"openai\":{\"itemId\":\"cmp_123\"}}")
                                    .RootElement.Clone()
                            ),
                            new FinishStreamPart(
                                FinishReason.Stop,
                                ToolExecutionApprovalStreamSupport.Usage,
                                "stop"
                            ),
                        }
                    ),
                    Prompt = "test-input",
                    GenerateId = StreamMockId("id"),
                    GenerateCallId = () => "test-telemetry-call-id",
                    NowMs = () => 0,
                    CurrentDate = () => DateTimeOffset.FromUnixTimeMilliseconds(0),
                    OnChunk = (@event, _) =>
                    {
                        chunks.Add(@event.Chunk);
                        return Task.CompletedTask;
                    },
                }
            );

        await resultObject.ConsumeStreamAsync();

        Assert.Equal(
            new[]
            {
                "start",
                "start-step",
                "text-start",
                "text-delta",
                "text-end",
                "custom",
                "finish-step",
                "finish",
            },
            Types(chunks)
        );
        AssertStartStep(chunks[1]);
        Assert.Equal("1", Assert.IsType<TextStartPart>(chunks[2]).Id);
        var delta = Assert.IsType<TextDeltaPart>(chunks[3]);
        Assert.Equal("1", delta.Id);
        Assert.Equal("Hello!", delta.Text);
        Assert.Null(delta.ProviderMetadata);
        Assert.Equal("1", Assert.IsType<TextEndPart>(chunks[4]).Id);
        var custom = Assert.IsType<CustomPart>(chunks[5]);
        Assert.Equal("openai.compaction", custom.Kind);
        Assert.Equal(
            "cmp_123",
            custom.ProviderMetadata!.Value.GetProperty("openai").GetProperty("itemId").GetString()
        );
        var finishStep = Assert.IsType<StepFinishPart>(chunks[6]);
        Assert.Equal(FinishReason.Stop, finishStep.Step.FinishReason);
        Assert.Equal("stop", finishStep.RawFinishReason);
        Assert.Null(finishStep.ProviderMetadata);
        Assert.Null(finishStep.Response.Headers);
        Assert.Equal("id-0", finishStep.Response.Id);
        Assert.Equal("mock-model-id", finishStep.Response.ModelId);
        Assert.Equal(DateTimeOffset.FromUnixTimeMilliseconds(0), finishStep.Response.Timestamp);
        Assert.Equal(0, finishStep.Performance.EffectiveOutputTokensPerSecond);
        Assert.Equal(0, finishStep.Performance.EffectiveTotalTokensPerSecond);
        Assert.Equal(0, finishStep.Performance.InputTokensPerSecond);
        Assert.Equal(0, finishStep.Performance.OutputTokensPerSecond);
        Assert.Equal(0, finishStep.Performance.ResponseTimeMs);
        Assert.Equal(0, finishStep.Performance.StepTimeMs);
        Assert.Null(finishStep.Performance.TimeBetweenOutputChunksMs);
        Assert.Equal(0, finishStep.Performance.TimeToFirstOutputMs);
        Assert.Empty(finishStep.Performance.ToolExecutionMs);
        AssertUsage(finishStep.Step.Usage);
        var finish = Assert.IsType<FinishPart>(chunks[7]);
        Assert.Equal(FinishReason.Stop, finish.FinishReason);
        Assert.Equal(global::Vercel.AI.GenerateText.StoppedBy.Model, finish.StoppedBy);
        AssertUsage(finish.Usage);
    }

    private static void AssertUsage2(LanguageModelUsage usage)
    {
        Assert.Equal(3, usage.InputTokens);
        Assert.Equal(10, usage.OutputTokens);
        Assert.Equal(13, usage.TotalTokens);
        Assert.Equal(3, usage.NoCacheInputTokens);
        Assert.Equal(0, usage.CacheReadTokens);
        Assert.Equal(0, usage.CacheWriteTokens);
        Assert.Equal(10, usage.TextTokens);
        Assert.Equal(10, usage.ReasoningTokens);
    }

    private static AiClient Client() =>
        new(
            Vercel.AI.Gateway.GatewayProvider.Create(
                new Vercel.AI.Gateway.GatewayOptions { ApiKey = "test" }
            )
        );
}
