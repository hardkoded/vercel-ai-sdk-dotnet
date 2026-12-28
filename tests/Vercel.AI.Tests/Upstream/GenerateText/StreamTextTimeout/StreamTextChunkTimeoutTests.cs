// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Prompt;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream.GenerateText;
using static Vercel.AI.Tests.Upstream.GenerateText.OptionsTimeoutSupport;

namespace Vercel.AI.Tests.StreamTextTimeout;

/// <summary>Port of <c>stream-text-timeout.test.ts</c> &gt; <c>streamText chunk timeout</c>.</summary>
[Collection(FakeClock.Collection)]
public sealed class StreamTextChunkTimeoutTests
{
    [Theory]
    [InlineData("raw")]
    [InlineData("ping")]
    [UpstreamTest(
        "packages/ai/src/generate-text/stream-text-timeout.test.ts::streamText chunk timeout::should not reset chunkMs for non-output chunks",
        Coverage = UpstreamCoverage.Covered,
        Commit = "97540149254736e8d566d432ccb7abf7b1cebbb3"
    )]
    public async Task Should_not_reset_chunkMs_for_non_output_chunks(string heartbeatType)
    {
        var clock = new FakeClock();
        var model = new DelegateModel
        {
            Stream = (options, _) =>
            {
                var aborted = new TaskCompletionSource(
                    TaskCreationOptions.RunContinuationsAsynchronously
                );
                options.AbortSignal!.AddAbortHandler(() => aborted.TrySetResult());
                return Task.FromResult(new LanguageModelStreamResult(ChunksThenStall()));

                async IAsyncEnumerable<LanguageModelStreamPart> ChunksThenStall()
                {
                    yield return new TextStartStreamPart("1");
                    yield return new TextDeltaStreamPart("1", "Hello");

                    // Chunks without output do not reset the timeout.
                    await clock.DelayAsync(20, options.AbortSignal);
                    yield return new ResponseMetadataStreamPart("response-1", null, null);
                    await clock.DelayAsync(20, options.AbortSignal);
                    yield return heartbeatType == "ping"
                        ? new PingStreamPart()
                        : new RawStreamPart("\": ping\"");
                    await aborted.Task;
                }
            },
        };

        var result = Client()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = model,
                    Prompt = "test-input",
                    Timeout = new TimeoutConfiguration { ChunkMs = 50 },
                    ScheduleTimeout = clock.Schedule,
                    OnError = (_, _) => Task.CompletedTask,
                }
            );

        var consume = Consume(result);

        await clock.AdvanceAsync(0);
        await clock.AdvanceAsync(60);

        var signal = Assert.Single(model.Calls).AbortSignal!;
        Assert.True(signal.Aborted);
        Assert.Equal(
            "TimeoutError",
            Assert.IsType<Vercel.AI.Util.TimeoutError>(signal.Reason).ErrorName
        );

        await consume.WaitAsync(SettleTimeout);
    }
}
