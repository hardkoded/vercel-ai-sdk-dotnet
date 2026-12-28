// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Prompt;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream.GenerateText;
using Vercel.AI.Util;
using static Vercel.AI.Tests.Upstream.GenerateText.OptionsTimeoutSupport;

namespace Vercel.AI.Tests.StreamTextTimeout;

/// <summary>
/// Port of <c>stream-text-timeout.test.ts</c> &gt; <c>streamText model output timeout boundaries</c>.
/// The tests use a fake clock with upstream's budgets. Like upstream, the totalMs and toolMs tests use real timers.
/// </summary>
[Collection(FakeClock.Collection)]
public sealed class StreamTextModelOutputTimeoutBoundariesTests
{
    private const string Prefix =
        "packages/ai/src/generate-text/stream-text-timeout.test.ts::streamText model output timeout boundaries::";

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [UpstreamTest(
        Prefix
            + "should clear chunkMs before a long streaming tool (streamRetries: ${streamRetries})",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_clear_chunkMs_before_a_long_streaming_tool(int streamRetries)
    {
        var clock = new FakeClock();
        AbortSignal? signal = null;
        var model = new DelegateModel
        {
            Stream = (options, _) =>
            {
                signal = options.AbortSignal;
                return Task.FromResult(new LanguageModelStreamResult(Yield(ToolChunks)));
            },
        };
        var tool = Tool.Function("slow", null, "{\"type\":\"object\",\"properties\":{}}", null);
        tool.ExecuteStream = (_, options) => SlowValues(clock, options.AbortSignal);
        var parts = new List<string>();

        var result = Client()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = model,
                    Prompt = "test",
                    Tools = new[] { tool },
                    StreamRetries = streamRetries,
                    Timeout = new TimeoutConfiguration { FirstChunkMs = 50, ChunkMs = 50 },
                    ScheduleTimeout = clock.Schedule,
                }
            );
        var consuming = Task.Run(async () =>
        {
            await foreach (var part in result.Stream())
            {
                parts.Add(part.Type);
            }
        });

        await clock.AdvanceAsync(250);
        await consuming.WaitAsync(SettleTimeout);

        Assert.False(signal?.Aborted);
        Assert.Equal(5, parts.Count(type => type == "tool-result"));
        Assert.Equal(new[] { "finish-step", "finish" }, parts.Skip(parts.Count - 2));
    }

    private static async IAsyncEnumerable<string> SlowValues(
        FakeClock clock,
        [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken token
    )
    {
        for (var i = 0; i < 4; i++)
        {
            await clock.DelayAsync(40, null, token);
            yield return i.ToString(System.Globalization.CultureInfo.InvariantCulture);
        }
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should keep toolMs active after the model finishes",
        Coverage = UpstreamCoverage.Covered,
        Note = "Real timers, like upstream, which exercises the native timeout of toolMs."
    )]
    public async Task Should_keep_toolMs_active_after_the_model_finishes()
    {
        AbortSignal? signal = null;
        var model = new DelegateModel
        {
            Stream = (options, _) =>
            {
                signal = options.AbortSignal;
                return Task.FromResult(
                    new LanguageModelStreamResult(
                        Yield(
                            new LanguageModelStreamPart[]
                            {
                                new ToolCallStreamPart("call-1", "slow", "{}"),
                                new FinishStreamPart(FinishReason.ToolCalls, Usage, "tool-calls"),
                            }
                        )
                    )
                );
            },
        };
        var parts = new List<TextStreamPart>();

        var result = Client()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = model,
                    Prompt = "test",
                    Tools = new[]
                    {
                        Tool.Function(
                            "slow",
                            null,
                            "{\"type\":\"object\",\"properties\":{}}",
                            async (_, token) =>
                            {
                                await Task.Delay(200, token);
                                return "\"done\"";
                            }
                        ),
                    },
                    Timeout = new TimeoutConfiguration
                    {
                        ToolMs = 100,
                        FirstChunkMs = 50,
                        ChunkMs = 50,
                    },
                }
            );
        await foreach (var part in result.Stream())
        {
            parts.Add(part);
        }

        Assert.False(signal?.Aborted);
        Assert.Contains(parts, part => part is ToolErrorPart);
        Assert.IsType<FinishPart>(parts[^1]);
    }

    private static readonly LanguageModelStreamPart[] ToolChunks = new LanguageModelStreamPart[]
    {
        new ToolCallStreamPart("call-1", "slow", "{}"),
        new FinishStreamPart(FinishReason.ToolCalls, Usage, "tool-calls"),
    };

    private static Tool SlowTool(int delayMs, FakeClock? clock = null)
    {
        return Tool.Function(
            "slow",
            null,
            "{\"type\":\"object\",\"properties\":{}}",
            async (_, token) =>
            {
                await (
                    clock == null
                        ? Task.Delay(delayMs, token)
                        : clock.DelayAsync(delayMs, null, token)
                );
                return "\"done\"";
            }
        );
    }

    [Theory]
    [InlineData("stepMs")]
    [InlineData("totalMs")]
    [UpstreamTest(
        Prefix + "should keep ${budget} active during local tool execution",
        Coverage = UpstreamCoverage.Covered,
        Note = "The totalMs case uses real timers, like upstream, whose native timeout does not use fake timers."
    )]
    public async Task Should_keep_budget_active_during_local_tool_execution(string budget)
    {
        // Native timeouts, like totalMs, do not use fake timers.
        var clock = budget == "stepMs" ? new FakeClock() : null;
        AbortSignal? signal = null;
        var model = new DelegateModel
        {
            Stream = (options, _) =>
            {
                signal = options.AbortSignal;
                return Task.FromResult(new LanguageModelStreamResult(Yield(ToolChunks)));
            },
        };
        var parts = new List<TextStreamPart>();

        var result = Client()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = model,
                    Prompt = "test",
                    Tools = new[] { SlowTool(200, clock) },
                    Timeout = new TimeoutConfiguration
                    {
                        StepMs = budget == "stepMs" ? 100 : null,
                        TotalMs = budget == "totalMs" ? 100 : null,
                        FirstChunkMs = 50,
                        ChunkMs = 50,
                    },
                    ScheduleTimeout = clock == null ? null : clock.Schedule,
                    OnError = (_, _) => Task.CompletedTask,
                }
            );
        var consuming = Task.Run(async () =>
        {
            await foreach (var part in result.Stream())
            {
                parts.Add(part);
            }
        });

        if (clock != null)
        {
            await clock.AdvanceAsync(150);
        }

        await consuming.WaitAsync(SettleTimeout);

        var reason = Assert.IsType<Vercel.AI.Util.TimeoutError>(signal?.Reason);
        Assert.Equal("TimeoutError", reason.ErrorName);
        if (budget == "stepMs")
        {
            Assert.Equal("Step timeout of 100ms exceeded", reason.Message);
        }
        else
        {
            Assert.DoesNotContain("Chunk", reason.Message);
        }

        Assert.IsType<AbortPart>(parts[^1]);
    }

    [Theory]
    [InlineData("finish")]
    [InlineData("error")]
    [InlineData("close")]
    [UpstreamTest(
        Prefix + "should clear output timers on ${terminal} before slow stream processing",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_clear_output_timers_on_terminal_before_slow_stream_processing(
        string terminal
    )
    {
        var clock = new FakeClock();
        AbortSignal? signal = null;
        var parts = terminal switch
        {
            "finish" => new LanguageModelStreamPart[]
            {
                new FinishStreamPart(FinishReason.Stop, Usage, "stop"),
            },
            "error" => new LanguageModelStreamPart[] { new ErrorStreamPart("provider error") },
            _ => HelloParts().Take(3).ToArray(),
        };
        var model = new DelegateModel
        {
            Stream = (options, _) =>
            {
                signal = options.AbortSignal;
                return Task.FromResult(new LanguageModelStreamResult(Yield(parts)));
            },
        };

        // Both timers run on real threads, so the clock moves only after the model output was handled.
        var callbackStarted = new TaskCompletionSource(
            TaskCreationOptions.RunContinuationsAsynchronously
        );
        Task SlowCallback(CancellationToken token)
        {
            var done = clock.DelayAsync(100, null, token);
            callbackStarted.TrySetResult();
            return done;
        }

        var result = Client()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = model,
                    Prompt = "test",
                    Timeout = new TimeoutConfiguration { FirstChunkMs = 50, ChunkMs = 50 },
                    ScheduleTimeout = clock.Schedule,
                    OnError = (_, token) => SlowCallback(token),
                    OnStepEnd = (_, token) => SlowCallback(token),
                }
            );
        try
        {
            var consuming = Consume(result);
            await callbackStarted.Task.WaitAsync(SettleTimeout);
            await clock.AdvanceUntilAsync(consuming, SettleTimeout);
            await consuming.WaitAsync(SettleTimeout);
        }
        catch (AiSdkException) when (terminal == "error")
        {
            // Upstream consumeStream swallows the provider error. Reading the stream here rethrows it.
        }

        Assert.False(signal?.Aborted);
    }

    [Theory]
    [InlineData("step")]
    [InlineData("retry")]
    [UpstreamTest(
        Prefix + "should start chunkMs only after output begins in the next ${continuation}",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_start_chunkMs_only_after_output_begins_in_the_next_continuation(
        string continuation
    )
    {
        var clock = new FakeClock();
        var attempts = 0;
        AbortSignal? signal = null;
        var model = new DelegateModel
        {
            Stream = (options, _) =>
            {
                signal = options.AbortSignal;
                attempts++;
                if (attempts == 1)
                {
                    return Task.FromResult(
                        new LanguageModelStreamResult(
                            Yield(
                                continuation == "step"
                                    ? ToolChunks
                                    : new LanguageModelStreamPart[]
                                    {
                                        new TextStartStreamPart("1"),
                                        new TextDeltaStreamPart("1", "Hello"),
                                        new TextEndStreamPart("1"),
                                        new ErrorStreamPart("retryable error"),
                                    }
                            )
                        )
                    );
                }

                var aborted = new TaskCompletionSource(
                    TaskCreationOptions.RunContinuationsAsynchronously
                );
                options.AbortSignal!.AddAbortHandler(() => aborted.TrySetResult());
                return Task.FromResult(new LanguageModelStreamResult(NextStep()));

                async IAsyncEnumerable<LanguageModelStreamPart> NextStep()
                {
                    await clock.DelayAsync(100, options.AbortSignal);
                    yield return new TextStartStreamPart("2");
                    yield return new TextDeltaStreamPart("2", "Next");
                    await aborted.Task;
                }
            },
        };
        var parts = new List<TextStreamPart>();

        var result = Client()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = model,
                    Prompt = "test",
                    Tools = new[] { SlowTool(100, clock) },
                    Timeout = new TimeoutConfiguration { FirstChunkMs = 150, ChunkMs = 50 },
                    ScheduleTimeout = clock.Schedule,
                    StreamRetries = continuation == "retry" ? 1 : 0,
                    StopWhen = StopWhen.IsStepCount(2),
                    OnError = (_, _) => Task.CompletedTask,
                }
            );
        var consuming = Task.Run(async () =>
        {
            await foreach (var part in result.Stream())
            {
                parts.Add(part);
            }
        });

        await clock.AdvanceAsync(continuation == "step" ? 225 : 2125);
        Assert.Equal(2, attempts);
        Assert.False(signal?.Aborted);
        await clock.AdvanceAsync(50);
        await consuming.WaitAsync(SettleTimeout);

        Assert.Equal(
            "Chunk timeout of 50ms exceeded",
            Assert.IsType<Vercel.AI.Util.TimeoutError>(signal?.Reason).Message
        );
        Assert.IsType<AbortPart>(parts[^1]);
    }

    private static async IAsyncEnumerable<LanguageModelStreamPart> AfterDelay(
        FakeClock clock,
        int milliseconds,
        AbortSignal signal,
        IEnumerable<LanguageModelStreamPart> parts
    )
    {
        await clock.DelayAsync(milliseconds, signal);
        foreach (var part in parts)
        {
            yield return part;
        }
    }

    [Theory]
    [InlineData("stream")]
    [InlineData("callback")]
    [UpstreamTest(
        Prefix + "should give a ${retryKind} retry a fresh firstChunkMs budget",
        Coverage = UpstreamCoverage.Covered,
        Note = "The callback case uses OnErrorRetry, the C# name of the onError that returns { retry: true }."
    )]
    public async Task Should_give_a_retry_a_fresh_firstChunkMs_budget(string retryKind)
    {
        var clock = new FakeClock();
        var attempts = 0;
        AbortSignal? signal = null;
        var model = new DelegateModel
        {
            Stream = (options, _) =>
            {
                signal = options.AbortSignal;
                attempts++;
                return Task.FromResult(
                    new LanguageModelStreamResult(
                        AfterDelay(
                            clock,
                            40,
                            options.AbortSignal!,
                            attempts == 1
                                ? new LanguageModelStreamPart[]
                                {
                                    new ErrorStreamPart("retryable stream error"),
                                }
                                : HelloParts()
                        )
                    )
                );
            },
        };

        var result = Client()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = model,
                    Prompt = "test",
                    StreamRetries = retryKind == "stream" ? 1 : 0,
                    Timeout = new TimeoutConfiguration { FirstChunkMs = 50, ChunkMs = 50 },
                    ScheduleTimeout = clock.Schedule,
                    OnError = retryKind == "stream" ? (_, _) => Task.CompletedTask : null,
                    OnErrorRetry =
                        retryKind == "callback"
                            ? (_, _) =>
                                Task.FromResult<StreamTextOnErrorResult?>(
                                    new StreamTextOnErrorResult { Retry = true }
                                )
                            : null,
                }
            );

        var consuming = Consume(result);
        await clock.AdvanceAsync(2250);
        await consuming.WaitAsync(SettleTimeout);

        Assert.Equal(2, attempts);
        Assert.False(signal?.Aborted);
        Assert.Equal("Hello", await result.Text);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should re-arm firstChunkMs after retrying an attempt that produced output",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_re_arm_firstChunkMs_after_retrying_an_attempt_that_produced_output()
    {
        var clock = new FakeClock();
        var attempts = 0;
        AbortSignal? signal = null;
        var model = new DelegateModel
        {
            Stream = (options, _) =>
            {
                signal = options.AbortSignal;
                attempts++;
                if (attempts == 1)
                {
                    return Task.FromResult(
                        new LanguageModelStreamResult(
                            Yield(
                                HelloParts().Take(3).Append(new ErrorStreamPart("retryable error"))
                            )
                        )
                    );
                }

                var aborted = new TaskCompletionSource(
                    TaskCreationOptions.RunContinuationsAsynchronously
                );
                options.AbortSignal!.AddAbortHandler(() => aborted.TrySetResult());
                return Task.FromResult(
                    new LanguageModelStreamResult(
                        PartsThenStall(Array.Empty<LanguageModelStreamPart>(), aborted.Task)
                    )
                );
            },
        };

        var result = Client()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = model,
                    Prompt = "test",
                    StreamRetries = 1,
                    Timeout = new TimeoutConfiguration { FirstChunkMs = 50 },
                    ScheduleTimeout = clock.Schedule,
                    OnError = (_, _) => Task.CompletedTask,
                }
            );

        var consuming = Consume(result);
        await clock.AdvanceAsync(2100);

        Assert.Equal(2, attempts);
        Assert.Equal(
            "First chunk timeout of 50ms exceeded",
            Assert.IsType<Vercel.AI.Util.TimeoutError>(signal?.Reason).Message
        );
        await consuming.WaitAsync(SettleTimeout);
    }

    [Theory]
    [InlineData("request")]
    [InlineData("stream")]
    [UpstreamTest(
        Prefix + "should keep stepMs cumulative across ${retryKind} retries",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_keep_stepMs_cumulative_across_retries(string retryKind)
    {
        var clock = new FakeClock();
        var attempts = 0;
        AbortSignal? signal = null;
        var retryable = new ApiException(
            "retryable error",
            "https://example.com",
            new { },
            429,
            new Dictionary<string, string> { ["retry-after-ms"] = "0" },
            isRetryable: true
        );
        var model = new DelegateModel
        {
            Stream = async (options, _) =>
            {
                signal = options.AbortSignal;
                attempts++;
                await clock.DelayAsync(40, options.AbortSignal);
                if (attempts == 1)
                {
                    if (retryKind == "request")
                    {
                        throw retryable;
                    }

                    return new LanguageModelStreamResult(
                        Yield(new LanguageModelStreamPart[] { new ErrorStreamPart(retryable) })
                    );
                }

                return new LanguageModelStreamResult(Yield(HelloParts()));
            },
        };

        var result = Client()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = model,
                    Prompt = "test",
                    MaxRetries = 1,
                    StreamRetries = retryKind == "stream" ? 1 : 0,
                    Timeout = new TimeoutConfiguration { StepMs = 60, FirstChunkMs = 50 },
                    ScheduleTimeout = clock.Schedule,
                    OnError = (_, _) => Task.CompletedTask,
                }
            );

        var consuming = Consume(result);
        await clock.AdvanceAsync(100);
        await consuming.WaitAsync(SettleTimeout);

        Assert.Equal(2, attempts);
        Assert.Equal(
            "Step timeout of 60ms exceeded",
            Assert.IsType<Vercel.AI.Util.TimeoutError>(signal?.Reason).Message
        );
    }

    private static async IAsyncEnumerable<LanguageModelStreamPart> PartsThenStall(
        IEnumerable<LanguageModelStreamPart> parts,
        Task aborted
    )
    {
        foreach (var part in parts)
        {
            yield return part;
        }

        await aborted;
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should keep chunkMs active during provider-executed tools without resetting on their results",
        Coverage = UpstreamCoverage.Partial,
        Note = "The tool result has no preliminary flag, because the port's tool-result stream part has none."
    )]
    public async Task Should_keep_chunkMs_active_during_provider_executed_tools_without_resetting_on_their_results()
    {
        var clock = new FakeClock();
        AbortSignal? signal = null;
        var model = new DelegateModel
        {
            Stream = (options, _) =>
            {
                signal = options.AbortSignal;
                return Task.FromResult(
                    new LanguageModelStreamResult(ToolThenStall(options.AbortSignal!))
                );
            },
        };

        var result = Client()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = model,
                    Prompt = "test",
                    Tools = new[]
                    {
                        Tool.Function(
                            "slow",
                            null,
                            "{\"type\":\"object\",\"properties\":{}}",
                            null
                        ),
                    },
                    Timeout = new TimeoutConfiguration { ChunkMs = 50 },
                    ScheduleTimeout = clock.Schedule,
                    OnError = (_, _) => Task.CompletedTask,
                }
            );
        var consuming = Consume(result);
        await clock.AdvanceAsync(60);
        await consuming.WaitAsync(SettleTimeout);

        Assert.Equal(
            "Chunk timeout of 50ms exceeded",
            Assert.IsType<Vercel.AI.Util.TimeoutError>(signal?.Reason).Message
        );

        async IAsyncEnumerable<LanguageModelStreamPart> ToolThenStall(AbortSignal signal)
        {
            yield return new ToolCallStreamPart("call-1", "slow", "{}") { ProviderExecuted = true };
            await clock.DelayAsync(40, signal);
            yield return new ToolResultStreamPart(
                "call-1",
                "slow",
                JsonDocument.Parse("\"progress\"").RootElement
            );
            var aborted = new TaskCompletionSource(
                TaskCreationOptions.RunContinuationsAsynchronously
            );
            signal.AddAbortHandler(() => aborted.TrySetResult());
            await aborted.Task;
        }
    }
}
