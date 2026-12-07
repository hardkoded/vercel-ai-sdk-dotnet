// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Gateway;
using Vercel.AI.Provider;
using Vercel.AI.Testing;

namespace Vercel.AI.Tests.Upstream.GenerateText.StreamText;

/// <summary>
/// Port of <c>stream-text.test.ts</c> &gt; <c>streamText &gt; raw chunks forwarding</c>.
/// </summary>
public sealed class RawChunksForwardingTests
{
    private const string Prefix =
        "packages/ai/src/generate-text/stream-text.test.ts::streamText > raw chunks forwarding::";

    [Fact]
    [UpstreamTest(
        Prefix + "should forward raw chunks when include.rawChunks is enabled",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_forward_raw_chunks_when_include_rawChunks_is_enabled()
    {
        var result = Client()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = ModelWithRawChunks("should appear"),
                    Prompt = "test prompt",
                    Include = new StreamTextInclude { RawChunks = true },
                }
            );

        var raw = (await ReadAsync(result)).OfType<RawPart>().ToList();

        var chunk = Assert.Single(raw);
        Assert.Equal("raw", chunk.Type);
        Assert.Equal(
            "{\"type\":\"raw-data\",\"content\":\"should appear\"}",
            chunk.RawValue.GetRawText()
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should not forward raw chunks when includeRawChunks is disabled",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_not_forward_raw_chunks_when_includeRawChunks_is_disabled()
    {
        var result = Client()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = ModelWithRawChunks("should not appear"),
                    Prompt = "test prompt",
                    Include = new StreamTextInclude { RawChunks = false },
                }
            );

        Assert.Empty((await ReadAsync(result)).OfType<RawPart>());
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should call onChunk with raw chunks when include.rawChunks is enabled",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_call_onChunk_with_raw_chunks_when_include_rawChunks_is_enabled()
    {
        var onChunkCalls = new List<TextStreamPart>();
        var raws = new[]
        {
            "{\"type\":\"stream-start\",\"data\":\"start\"}",
            "{\"type\":\"response-metadata\",\"id\":\"test-id\",\"modelId\":\"test-model\"}",
            "{\"type\":\"text-delta\",\"content\":\"Hello\"}",
            "{\"type\":\"text-delta\",\"content\":\", world!\"}",
            "{\"type\":\"finish\",\"reason\":\"stop\"}",
        };
        var parts = new List<LanguageModelStreamPart> { new StreamStartStreamPart(null) };
        parts.AddRange(raws.Select(r => (LanguageModelStreamPart)new RawStreamPart(r)));
        parts.AddRange(
            new LanguageModelStreamPart[]
            {
                new ResponseMetadataStreamPart(
                    "test-id",
                    "test-model",
                    DateTimeOffset.FromUnixTimeMilliseconds(0)
                ),
                new TextStartStreamPart("1"),
                new TextDeltaStreamPart("1", "Hello, world!"),
                new TextEndStreamPart("1"),
                new FinishStreamPart(
                    FinishReason.Stop,
                    ToolExecutionApprovalStreamSupport.Usage,
                    "stop"
                ),
            }
        );

        var result = Client()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = new TestLanguageModel { StreamParts = parts },
                    Prompt = "test prompt",
                    Include = new StreamTextInclude { RawChunks = true },
                    GenerateCallId = () => "test-telemetry-call-id",
                    NowMs = () => 0,
                    OnChunk = (@event, _) =>
                    {
                        onChunkCalls.Add(@event.Chunk);
                        return Task.CompletedTask;
                    },
                }
            );

        await result.ConsumeStreamAsync();

        Assert.Equal(
            new[]
            {
                "start",
                "start-step",
                "raw",
                "raw",
                "raw",
                "raw",
                "raw",
                "text-start",
                "text-delta",
                "text-end",
                "finish-step",
                "finish",
            },
            onChunkCalls.Select(c => c.Type).ToArray()
        );
        Assert.Equal(
            raws,
            onChunkCalls.OfType<RawPart>().Select(c => c.RawValue.GetRawText()).ToArray()
        );
        var startStep = Assert.IsType<StartStepPart>(onChunkCalls[1]);
        Assert.Null(startStep.Request.Body);
        Assert.Null(startStep.Request.Messages);
        Assert.Empty(startStep.Warnings);
        Assert.Equal("1", Assert.IsType<TextStartPart>(onChunkCalls[7]).Id);
        var delta = Assert.IsType<TextDeltaPart>(onChunkCalls[8]);
        Assert.Equal("1", delta.Id);
        Assert.Equal("Hello, world!", delta.Text);
        Assert.Null(delta.ProviderMetadata);
        Assert.Equal("1", Assert.IsType<TextEndPart>(onChunkCalls[9]).Id);
        var finishStep = Assert.IsType<StepFinishPart>(onChunkCalls[10]);
        Assert.Equal(FinishReason.Stop, finishStep.Step.FinishReason);
        Assert.Equal("stop", finishStep.RawFinishReason);
        Assert.Null(finishStep.ProviderMetadata);
        Assert.Null(finishStep.Response.Headers);
        Assert.Equal("test-id", finishStep.Response.Id);
        Assert.Equal("test-model", finishStep.Response.ModelId);
        Assert.Equal(DateTimeOffset.FromUnixTimeMilliseconds(0), finishStep.Response.Timestamp);
        Assert.Equal(0, finishStep.Performance.EffectiveOutputTokensPerSecond);
        Assert.Equal(0, finishStep.Performance.EffectiveTotalTokensPerSecond);
        Assert.Equal(0, finishStep.Performance.InputTokensPerSecond);
        Assert.Equal(0, finishStep.Performance.OutputTokensPerSecond);
        Assert.Equal(0, finishStep.Performance.ResponseTimeMs);
        Assert.Equal(0, finishStep.Performance.StepTimeMs);
        Assert.Equal(0, finishStep.Performance.TimeToFirstOutputMs);
        Assert.Null(finishStep.Performance.TimeBetweenOutputChunksMs);
        Assert.Empty(finishStep.Performance.ToolExecutionMs);
        AssertUsage(finishStep.Step.Usage);
        var finish = Assert.IsType<FinishPart>(onChunkCalls[^1]);
        Assert.Equal(FinishReason.Stop, finish.FinishReason);
        Assert.Equal(global::Vercel.AI.GenerateText.StoppedBy.Model, finish.StoppedBy);
        AssertUsage(finish.Usage);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should pass through the include.rawChunks flag correctly to the model",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_pass_through_the_include_rawChunks_flag_correctly_to_the_model()
    {
        var model = new TestLanguageModel
        {
            StreamParts = new LanguageModelStreamPart[]
            {
                new StreamStartStreamPart(null),
                new FinishStreamPart(FinishReason.Stop, new LanguageModelUsage(3, 10, 13), "stop"),
            },
        };

        await ReadAsync(
            Client()
                .StreamTextAsync(
                    new StreamTextOptions
                    {
                        Model = model,
                        Prompt = "test prompt",
                        Include = new StreamTextInclude { RawChunks = true },
                    }
                )
        );

        Assert.True(model.Calls[0].IncludeRawChunks);
    }

    private static void AssertUsage(LanguageModelUsage usage)
    {
        Assert.Equal(3, usage.InputTokens);
        Assert.Equal(10, usage.OutputTokens);
        Assert.Equal(13, usage.TotalTokens);
        Assert.Equal(3, usage.NoCacheInputTokens);
        Assert.Null(usage.CacheReadTokens);
        Assert.Null(usage.CacheWriteTokens);
        Assert.Equal(10, usage.TextTokens);
        Assert.Null(usage.ReasoningTokens);
    }

    private static TestLanguageModel ModelWithRawChunks(string content)
    {
        return new TestLanguageModel
        {
            StreamParts = new LanguageModelStreamPart[]
            {
                new StreamStartStreamPart(null),
                new RawStreamPart(JsonSerializer.Serialize(new { type = "raw-data", content })),
                new ResponseMetadataStreamPart(
                    "test-id",
                    "test-model",
                    DateTimeOffset.FromUnixTimeMilliseconds(0)
                ),
                new TextStartStreamPart("1"),
                new TextDeltaStreamPart("1", "Hello, world!"),
                new TextEndStreamPart("1"),
                new FinishStreamPart(FinishReason.Stop, new LanguageModelUsage(3, 10, 13), "stop"),
            },
        };
    }

    private static async Task<List<TextStreamPart>> ReadAsync(StreamTextResult result)
    {
        var parts = new List<TextStreamPart>();
        await foreach (var part in result.Stream())
        {
            parts.Add(part);
        }

        return parts;
    }

    private static AiClient Client()
    {
        return new AiClient(GatewayProvider.Create(new GatewayOptions { ApiKey = "test" }));
    }
}
