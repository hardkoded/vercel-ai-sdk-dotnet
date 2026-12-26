// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream.GenerateTextSteering;
using static Vercel.AI.Tests.Upstream.StreamText.StreamTextTransformTestSupport;

namespace Vercel.AI.Tests.Upstream.StreamText;

/// <summary>Port of <c>stream-text.test.ts</c> &gt; <c>streamText</c> &gt; <c>options.transform</c> &gt; <c>with transformation that aborts stream</c>.</summary>
public sealed class StreamTextTransformAbortsStreamTests
{
    private const string Prefix =
        "packages/ai/src/generate-text/stream-text.test.ts::streamText > options.transform > with transformation that aborts stream::";

    // Maps to stopWordTransform.
    private static StreamTextTransform StopWord =>
        options =>
            Map(chunk =>
            {
                if (chunk is not TextDeltaPart delta)
                {
                    return [chunk];
                }

                if (!delta.Text.Contains("STOP"))
                {
                    return [chunk];
                }

                options.StopStream();
                var step = new StepResult(
                    string.Empty,
                    null,
                    [],
                    [],
                    FinishReason.Stop,
                    LanguageModelUsage.Null,
                    [],
                    provider: "mock-provider",
                    modelId: "mock-model-id"
                );
                return
                [
                    new StepFinishPart(
                        step,
                        new LanguageModelResponseMetadata(
                            "response-id",
                            DateTimeOffset.UnixEpoch,
                            "mock-model-id"
                        )
                    ),
                    new FinishPart(FinishReason.Stop, LanguageModelUsage.Null),
                ];
            });

    private static CallsModel StopModel() =>
        CallsModel.Single([
            new TextStartStreamPart("1"),
            new TextDeltaStreamPart("1", "Hello, "),
            new TextDeltaStreamPart("1", "STOP"),
            new TextDeltaStreamPart("1", " World"),
            new TextEndStreamPart("1"),
            new FinishStreamPart(FinishReason.Stop, LanguageModelUsage.Null, "stop"),
        ]);

    private static void AssertNullUsage(LanguageModelUsage usage)
    {
        Assert.Null(usage.InputTokens);
        Assert.Null(usage.OutputTokens);
        Assert.Null(usage.TotalTokens);
        Assert.Null(usage.CacheReadTokens);
        Assert.Null(usage.CacheWriteTokens);
        Assert.Null(usage.NoCacheInputTokens);
        Assert.Null(usage.ReasoningTokens);
        Assert.Null(usage.TextTokens);
        Assert.Null(usage.Raw);
    }

    private static void AssertEmptyPerformance(StepPerformance performance)
    {
        Assert.Equal(0, performance.EffectiveOutputTokensPerSecond);
        Assert.Equal(0, performance.EffectiveTotalTokensPerSecond);
        Assert.Null(performance.InputTokensPerSecond);
        Assert.Null(performance.OutputTokensPerSecond);
        Assert.Equal(0, performance.ResponseTimeMs);
        Assert.Equal(0, performance.StepTimeMs);
        Assert.Null(performance.TimeToFirstOutputMs);
        Assert.Empty(performance.ToolExecutionMs);
    }

    private static CallsModel HelloModel() =>
        CallsModel.Single([
            new TextStartStreamPart("1"),
            new TextDeltaStreamPart("1", "Hello, "),
            new TextEndStreamPart("1"),
            Finish(),
        ]);

    [Fact]
    [UpstreamTest(
        Prefix + "stream should stop when STOP token is encountered",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Stream_should_stop_when_STOP_token_is_encountered()
    {
        var result = SteeringTestSupport
            .Client()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = StopModel(),
                    Prompt = "test-input",
                    ExperimentalTransform = [StopWord],
                }
            );

        var parts = await PartsAsync(result);

        Assert.Equal(
            ["start", "start-step", "text-start", "text-delta", "finish-step", "finish"],
            parts.Select(part => part.Type)
        );
        var startStep = Assert.IsType<StartStepPart>(parts[1]);
        Assert.Null(startStep.Request.Body);
        Assert.Null(startStep.Request.Messages);
        Assert.Empty(startStep.Warnings);
        Assert.Equal("1", Assert.IsType<TextStartPart>(parts[2]).Id);
        var delta = Assert.IsType<TextDeltaPart>(parts[3]);
        Assert.Equal("1", delta.Id);
        Assert.Null(delta.ProviderMetadata);
        Assert.Equal("Hello, ", delta.Text);
        var stepFinish = Assert.IsType<StepFinishPart>(parts[4]);
        AssertEmptyPerformance(stepFinish.Performance);
        Assert.Null(stepFinish.ProviderMetadata);
        AssertNullUsage(stepFinish.Step.Usage);
        Assert.Null(stepFinish.Response.Headers);
        Assert.Equal(FinishReason.Stop, stepFinish.Step.FinishReason);
        Assert.Null(stepFinish.RawFinishReason);
        Assert.Equal("response-id", stepFinish.Response.Id);
        Assert.Equal("mock-model-id", stepFinish.Response.ModelId);
        Assert.Equal(DateTimeOffset.UnixEpoch, stepFinish.Response.Timestamp);
        var finish = Assert.IsType<FinishPart>(parts[5]);
        Assert.Equal(FinishReason.Stop, finish.FinishReason);
        AssertNullUsage(finish.Usage);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "options.onStepEnd should be called",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Options_onStepEnd_should_be_called()
    {
        StepResult? received = null;
        var result = SteeringTestSupport
            .Client()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = HelloModel(),
                    Prompt = "test-input",
                    OnStepEnd = (step, _) =>
                    {
                        received = step;
                        return Task.CompletedTask;
                    },
                    GenerateCallId = () => "test-telemetry-call-id",
                }
            );

        await result.ConsumeStreamAsync();

        Assert.Equal(0, received!.StepNumber);
    }
}
