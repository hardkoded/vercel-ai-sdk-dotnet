// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Gateway;
using Vercel.AI.Provider;
using Vercel.AI.Testing;

namespace Vercel.AI.Tests.Upstream.GenerateText.StreamText;

/// <summary>Port of <c>stream-text.test.ts</c> &gt; <c>streamText &gt; mixed multi content streaming with interleaving parts &gt; mixed text and reasoning blocks</c>. Only the full stream test is ported here.</summary>
public sealed class MixedTextAndReasoningBlocksTests
{
    private const string Prefix =
        "packages/ai/src/generate-text/stream-text.test.ts::streamText > mixed multi content streaming with interleaving parts > mixed text and reasoning blocks::";

    [Fact]
    [UpstreamTest(
        Prefix + "should return the full stream with the correct parts",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_return_the_full_stream_with_the_correct_parts()
    {
        var result = Run();
        var parts = new List<TextStreamPart>();
        await foreach (var part in result.Stream())
        {
            parts.Add(part);
        }

        Assert.Equal(
            [
                "start",
                "start-step",
                "reasoning-start",
                "text-start",
                "reasoning-delta",
                "text-delta",
                "text-delta",
                "text-start",
                "text-delta",
                "text-delta",
                "reasoning-start",
                "reasoning-delta",
                "reasoning-delta",
                "text-delta",
                "text-delta",
                "reasoning-end",
                "text-delta",
                "text-end",
                "reasoning-end",
                "text-end",
                "finish-step",
                "finish",
            ],
            parts.Select(part => part.Type)
        );
        var startStep = Assert.IsType<StartStepPart>(parts[1]);
        Assert.Null(startStep.Request.Body);
        Assert.Null(startStep.Request.Messages);
        Assert.Empty(startStep.Warnings);
        Assert.Equal("0", Assert.IsType<ReasoningStartPart>(parts[2]).Id);
        Assert.Equal("1", Assert.IsType<TextStartPart>(parts[3]).Id);
        AssertReasoning(parts[4], "0", "Thinking...");
        AssertText(parts[5], "1", "Hello");
        AssertText(parts[6], "1", ", ");
        Assert.Equal("2", Assert.IsType<TextStartPart>(parts[7]).Id);
        AssertText(parts[8], "2", "This ");
        AssertText(parts[9], "2", "is ");
        Assert.Equal("3", Assert.IsType<ReasoningStartPart>(parts[10]).Id);
        AssertReasoning(parts[11], "0", "I'm thinking...");
        AssertReasoning(parts[12], "3", "Separate thoughts");
        AssertText(parts[13], "2", "a");
        AssertText(parts[14], "1", "world!");
        Assert.Equal("0", Assert.IsType<ReasoningEndPart>(parts[15]).Id);
        AssertText(parts[16], "2", " test.");
        Assert.Equal("2", Assert.IsType<TextEndPart>(parts[17]).Id);
        Assert.Equal("3", Assert.IsType<ReasoningEndPart>(parts[18]).Id);
        Assert.Equal("1", Assert.IsType<TextEndPart>(parts[19]).Id);

        var finishStep = Assert.IsType<StepFinishPart>(parts[20]);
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
        AssertUsage(finishStep.Step.Usage);

        var finish = Assert.IsType<FinishPart>(parts[21]);
        Assert.Equal(FinishReason.Stop, finish.FinishReason);
        Assert.Equal(global::Vercel.AI.GenerateText.StoppedBy.Model, finish.StoppedBy);
        AssertUsage(finish.Usage);
    }

    private static void AssertReasoning(TextStreamPart part, string id, string text)
    {
        var delta = Assert.IsType<ReasoningDeltaPart>(part);
        Assert.Equal(id, delta.Id);
        Assert.Equal(text, delta.Text);
        Assert.Null(delta.ProviderMetadata);
    }

    private static void AssertText(TextStreamPart part, string id, string text)
    {
        var delta = Assert.IsType<TextDeltaPart>(part);
        Assert.Equal(id, delta.Id);
        Assert.Equal(text, delta.Text);
        Assert.Null(delta.ProviderMetadata);
    }

    private static void AssertUsage(LanguageModelUsage usage)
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

    private static StreamTextResult Run()
    {
        var model = new TestLanguageModel("mock-model-id")
        {
            StreamParts = new LanguageModelStreamPart[]
            {
                new StreamStartStreamPart(null),
                new ReasoningStartStreamPart("0"),
                new TextStartStreamPart("1"),
                new ReasoningDeltaStreamPart("0", "Thinking..."),
                new TextDeltaStreamPart("1", "Hello"),
                new TextDeltaStreamPart("1", ", "),
                new TextStartStreamPart("2"),
                new TextDeltaStreamPart("2", "This "),
                new TextDeltaStreamPart("2", "is "),
                new ReasoningStartStreamPart("3"),
                new ReasoningDeltaStreamPart("0", "I'm thinking..."),
                new ReasoningDeltaStreamPart("3", "Separate thoughts"),
                new TextDeltaStreamPart("2", "a"),
                new TextDeltaStreamPart("1", "world!"),
                new ReasoningEndStreamPart("0"),
                new TextDeltaStreamPart("2", " test."),
                new TextEndStreamPart("2"),
                new ReasoningEndStreamPart("3"),
                new TextEndStreamPart("1"),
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
