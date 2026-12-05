// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.GenerateText;
using Vercel.AI.Provider;
using Vercel.AI.Util;
using static Vercel.AI.Tests.Upstream.GenerateText.StoppedBy.StoppedBySupport;
using Stopped = Vercel.AI.GenerateText.StoppedBy;

namespace Vercel.AI.Tests.Upstream.GenerateText.StoppedBy;

/// <summary>Port of <c>stopped-by.test.ts</c> &gt; <c>stoppedBy</c>.</summary>
public sealed class StoppedByTests
{
    private const string Id = "packages/ai/src/generate-text/stopped-by.test.ts::stoppedBy::";

    [Theory]
    [InlineData("during a step")]
    [InlineData("after a step finished")]
    [UpstreamTest(
        Id + "rejects like finishReason when a stream is aborted %s",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Rejects_like_finishReason_when_a_stream_is_aborted(string timing)
    {
        var abortController = new AbortController();
        var onEndCalled = false;
        var weather = new Tool(
            "weather",
            null,
            System.Text.Json.JsonDocument.Parse(WeatherSchema).RootElement.Clone(),
            (_, _) =>
            {
                if (timing == "during a step")
                {
                    abortController.Abort();
                }

                return Task.FromResult("\"sunny\"");
            }
        );

        var result = Client()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = CreateModel([ToolCall(), Text("It is sunny.")]),
                    Prompt = "What is the weather in Paris?",
                    Tools = [weather],
                    StopWhen = StopWhen.IsStepCount(5),
                    AbortSignal = abortController.Signal,
                    OnStepEnd = (_, _) =>
                    {
                        if (timing == "after a step finished")
                        {
                            abortController.Abort();
                        }

                        return Task.CompletedTask;
                    },
                    OnEnd = (_, _) =>
                    {
                        onEndCalled = true;
                        return Task.CompletedTask;
                    },
                }
            );

        await result.ConsumeStreamAsync();

        await Assert.ThrowsAnyAsync<Exception>(() => result.FinishReason);
        await Assert.ThrowsAnyAsync<Exception>(() => result.StoppedBy);
        Assert.False(onEndCalled);
    }

    [Fact]
    [UpstreamTest(
        Id + "reports stop-condition when a ToolLoopAgent reaches its default step limit",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Reports_stop_condition_when_a_ToolLoopAgent_reaches_its_default_step_limit()
    {
        var agent = new Agent(
            new AgentOptions
            {
                Model = CreateModel(Enumerable.Range(0, 21).Select(_ => ToolCall()).ToArray()),
                Tools = [Weather()],
            },
            Client()
        );

        var result = await agent.GenerateAsync("What is the weather in Paris?");

        Assert.Equal(20, result.Steps.Count);
        Assert.Equal(Stopped.StopCondition, result.StoppedBy);
    }
}
