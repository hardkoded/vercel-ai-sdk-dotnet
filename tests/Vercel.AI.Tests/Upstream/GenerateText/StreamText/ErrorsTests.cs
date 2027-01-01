// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Threading.Channels;
using Vercel.AI.AspNetCore;
using Vercel.AI.GenerateText;
using Vercel.AI.Operations;
using Vercel.AI.Prompt;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream.GenerateTextSteering;
using Vercel.AI.Tests.Upstream.StreamText;
using Vercel.AI.Ui;
using static Vercel.AI.Tests.Upstream.GenerateText.ToolExecutionCallbackSupport;

namespace Vercel.AI.Tests.Upstream.GenerateText.StreamText;

/// <summary>
/// Port of <c>stream-text.test.ts</c> &gt; <c>streamText &gt; errors</c>.
/// </summary>
[Collection(FakeClock.Collection)]
public sealed class ErrorsTests
{
    private const string Prefix =
        "packages/ai/src/generate-text/stream-text.test.ts::streamText > errors::";

    private const string NoFinishMessage =
        "No output generated. The model stream ended without a finish chunk.";

    [Fact]
    [UpstreamTest(
        Prefix + "should swallow error to prevent server crash",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_swallow_error_to_prevent_server_crash()
    {
        var result = Client()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = ThrowingModel(),
                    Prompt = "test-input",
                    OnError = (_, _) => Task.CompletedTask,
                }
            );

        var text = new List<string>();
        await foreach (var delta in result.TextStream())
        {
            text.Add(delta);
        }

        Assert.Empty(text);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should forward error in doStream as error stream part",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_forward_error_in_doStream_as_error_stream_part()
    {
        var result = Client()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = ThrowingModel(),
                    Prompt = "test-input",
                    OnError = (_, _) => Task.CompletedTask,
                }
            );

        var parts = new List<TextStreamPart>();
        await foreach (var part in result.Stream())
        {
            parts.Add(part);
        }

        Assert.Collection(
            parts,
            part => Assert.IsType<StartPart>(part),
            part => Assert.Equal("test error", Assert.IsType<ErrorPart>(part).Message)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should invoke onError callback when error is thrown",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_invoke_onError_callback_when_error_is_thrown()
    {
        var errors = new List<Exception>();
        var result = Client()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = ThrowingModel(),
                    Prompt = "test-input",
                    OnError = (error, _) =>
                    {
                        errors.Add(error);
                        return Task.CompletedTask;
                    },
                }
            );

        await ConsumeAsync(result);

        Assert.Equal("test error", Assert.Single(errors).Message);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should call onFinish even when error chunk occurs mid-stream",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_call_onFinish_even_when_error_chunk_occurs_mid_stream()
    {
        var errors = new List<Exception>();
        GenerateTextEndEvent? finished = null;
        var result = Client()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model =
                        new Vercel.AI.Tests.StreamText.StreamTextAbortSupport.ScriptedStreamModel(
                            ErrorPartStream
                        ),
                    Prompt = "test-input",
                    OnError = (error, _) =>
                    {
                        errors.Add(error);
                        return Task.CompletedTask;
                    },
                    OnEnd = (value, _) =>
                    {
                        finished = value;
                        return Task.CompletedTask;
                    },
                }
            );

        await ConsumeAsync(result);

        Assert.Equal("chunk error", Assert.Single(errors).Message);
        Assert.NotNull(finished);
        Assert.Equal(FinishReason.Error, finished.FinishReason);
        Assert.Equal("Hello", finished.Text);
        Assert.Equal(3, finished.Usage.InputTokens);
        Assert.Equal(10, finished.Usage.OutputTokens);
        Assert.Equal(13, finished.Usage.TotalTokens);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should invoke onError callback when error is thrown in 2nd step",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_invoke_onError_callback_when_error_is_thrown_in_2nd_step()
    {
        var errors = new List<Exception>();
        var responseCount = 0;
        var model = new MockLanguageModel(
            (_, _) =>
            {
                if (responseCount++ == 0)
                {
                    return Task.FromResult(
                        new LanguageModelStreamResult(
                            ToolCallStream(("call-1", """{ "value": "value" }"""))
                        )
                    );
                }

                throw new InvalidOperationException("test error");
            }
        );
        var result = Client()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = model,
                    Prompt = "test-input",
                    Tools = new[] { Tool1(execute: (_, _) => Task.FromResult("result1")) },
                    StopWhen = StopWhen.IsStepCount(3),
                    OnError = (error, _) =>
                    {
                        errors.Add(error);
                        return Task.CompletedTask;
                    },
                }
            );

        await ConsumeAsync(result);

        Assert.Equal("test error", Assert.Single(errors).Message);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should reject text promise when error is thrown",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_reject_text_promise_when_error_is_thrown()
    {
        var result = Client()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = ThrowingModel(),
                    Prompt = "test-input",
                    OnError = (_, _) => Task.CompletedTask,
                }
            );

        var error = await Assert.ThrowsAsync<NoOutputGeneratedException>(() => result.Text);

        Assert.Equal("No output generated. Check the stream for errors.", error.Message);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should reject when provider stream closes before finish chunk",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_reject_when_provider_stream_closes_before_finish_chunk()
    {
        var errors = new List<Exception>();
        var stepFinishes = new List<StepResult>();

        var result = Client()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model =
                        new Vercel.AI.Tests.StreamText.StreamTextAbortSupport.ScriptedStreamModel(
                            MetadataOnlyStream
                        ),
                    Prompt = "test-input",
                    OnError = (error, _) =>
                    {
                        errors.Add(error);
                        return Task.CompletedTask;
                    },
                    OnStepEnd = (step, _) =>
                    {
                        stepFinishes.Add(step);
                        return Task.CompletedTask;
                    },
                }
            );

        await ConsumeIgnoringErrorsAsync(result);

        AssertNoFinish(await Assert.ThrowsAsync<NoOutputGeneratedException>(() => result.Text));
        AssertNoFinish(await Assert.ThrowsAsync<NoOutputGeneratedException>(() => result.Steps));
        AssertNoFinish(
            await Assert.ThrowsAsync<NoOutputGeneratedException>(() => result.FinishReason)
        );
        AssertNoFinish(await Assert.ThrowsAsync<NoOutputGeneratedException>(() => result.Usage));
        AssertNoFinish(Assert.IsType<NoOutputGeneratedException>(Assert.Single(errors)));
        Assert.Empty(stepFinishes);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should resolve with partial output when provider stream closes before finish chunk after producing output",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_resolve_with_partial_output_when_provider_stream_closes_before_finish_chunk_after_producing_output()
    {
        var errors = new List<Exception>();

        var result = Client()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model =
                        new Vercel.AI.Tests.StreamText.StreamTextAbortSupport.ScriptedStreamModel(
                            PartialOutputStream
                        ),
                    Prompt = "test-input",
                    OnError = (error, _) =>
                    {
                        errors.Add(error);
                        return Task.CompletedTask;
                    },
                }
            );

        await ConsumeIgnoringErrorsAsync(result);

        Assert.Equal("Hello, world", await result.Text);
        Assert.Equal(FinishReason.Other, await result.FinishReason);
        Assert.Single(await result.Steps);
        Assert.Empty(errors);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should reject result promises when provider stream errors after metadata",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_reject_result_promises_when_provider_stream_errors_after_metadata()
    {
        var consumeErrors = new List<Exception>();

        var result = Client()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model =
                        new Vercel.AI.Tests.StreamText.StreamTextAbortSupport.ScriptedStreamModel(
                            ErroringStream
                        ),
                    Prompt = "test-input",
                    OnError = (_, _) => Task.CompletedTask,
                }
            );

        await ConsumeIgnoringErrorsAsync(result, consumeErrors);

        Assert.Equal(
            "simulated provider stream error",
            (await Assert.ThrowsAsync<InvalidOperationException>(() => result.Text)).Message
        );
        Assert.Equal(
            "simulated provider stream error",
            (await Assert.ThrowsAsync<InvalidOperationException>(() => result.Steps)).Message
        );
        Assert.Equal(
            "simulated provider stream error",
            (await Assert.ThrowsAsync<InvalidOperationException>(() => result.FinishReason)).Message
        );
        Assert.Equal(
            "simulated provider stream error",
            (await Assert.ThrowsAsync<InvalidOperationException>(() => result.Usage)).Message
        );
        Assert.Equal(
            "simulated provider stream error",
            Assert.IsType<InvalidOperationException>(Assert.Single(consumeErrors)).Message
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should reject when provider stream is incomplete on a continuation step",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_reject_when_provider_stream_is_incomplete_on_a_continuation_step()
    {
        var errors = new List<Exception>();
        var stepFinishes = new List<StepResult>();
        var responseCount = 0;

        var result = Client()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model =
                        new Vercel.AI.Tests.StreamText.StreamTextAbortSupport.ScriptedStreamModel(
                            () =>
                                ++responseCount == 1
                                    ? ToolCallStream(("call-1", "{ \"value\": \"a\" }"))
                                    : MetadataOnlyStream()
                        ),
                    Prompt = "test-input",
                    Tools = new[] { Tool1() },
                    StopWhen = StopWhen.IsStepCount(3),
                    OnError = (error, _) =>
                    {
                        errors.Add(error);
                        return Task.CompletedTask;
                    },
                    OnStepEnd = (step, _) =>
                    {
                        stepFinishes.Add(step);
                        return Task.CompletedTask;
                    },
                }
            );

        await ConsumeIgnoringErrorsAsync(result);

        AssertNoFinish(await Assert.ThrowsAsync<NoOutputGeneratedException>(() => result.Steps));
        AssertNoFinish(
            await Assert.ThrowsAsync<NoOutputGeneratedException>(() => result.FinishReason)
        );
        AssertNoFinish(await Assert.ThrowsAsync<NoOutputGeneratedException>(() => result.Usage));
        AssertNoFinish(Assert.IsType<NoOutputGeneratedException>(Assert.Single(errors)));
        Assert.Single(stepFinishes);
    }

    private static List<GenerateTextStepErrorEvent> StepErrors(
        out Func<GenerateTextStepErrorEvent, CancellationToken, Task> callback
    )
    {
        var events = new List<GenerateTextStepErrorEvent>();
        callback = (e, _) =>
        {
            events.Add(e);
            return Task.CompletedTask;
        };
        return events;
    }

    private static async IAsyncEnumerable<LanguageModelStreamPart> StartOnlyStream()
    {
        yield return new StreamStartStreamPart(null);
        await Task.CompletedTask;
    }

    private static async IAsyncEnumerable<LanguageModelStreamPart> ThrowingStream(Exception error)
    {
        yield return new StreamStartStreamPart(null);
        yield return new TextStartStreamPart("1");
        yield return new TextDeltaStreamPart("1", "Hello");
        await Task.Yield();
        throw error;
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should call onStepError when provider stream closes before finish chunk",
        Coverage = UpstreamCoverage.Covered,
        Commit = "d03d74ad2fef36a1bdd0636b3aa72b44f3d95f71"
    )]
    public async Task Should_call_onStepError_when_provider_stream_closes_before_finish_chunk()
    {
        var stepStarts = new List<GenerateTextStepStartEvent>();
        var stepErrors = StepErrors(out var onStepError);
        var stepEnds = 0;

        var result = Client()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model =
                        new Vercel.AI.Tests.StreamText.StreamTextAbortSupport.ScriptedStreamModel(
                            StartOnlyStream
                        ),
                    Prompt = "test-input",
                    OnError = (_, _) => Task.CompletedTask,
                    OnStepStart = (e, _) =>
                    {
                        stepStarts.Add(e);
                        return Task.CompletedTask;
                    },
                    OnStepError = onStepError,
                    OnStepEnd = (_, _) =>
                    {
                        stepEnds++;
                        return Task.CompletedTask;
                    },
                }
            );

        await ConsumeIgnoringErrorsAsync(result);
        await Assert.ThrowsAsync<NoOutputGeneratedException>(() => result.Text);

        Assert.Single(stepStarts);
        Assert.Equal(0, stepEnds);
        var stepError = Assert.Single(stepErrors);
        Assert.Equal(stepStarts[0].StepNumber, stepError.StepNumber);
        Assert.Equal(stepStarts[0].CallId, stepError.CallId);
        Assert.Equal(NoFinishMessage, stepError.Error.Message);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should call onStepError when the provider call throws",
        Coverage = UpstreamCoverage.Covered,
        Commit = "d03d74ad2fef36a1bdd0636b3aa72b44f3d95f71"
    )]
    public async Task Should_call_onStepError_when_the_provider_call_throws()
    {
        var stepErrors = StepErrors(out var onStepError);
        var providerError = new InvalidOperationException("provider failure");

        var result = Client()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = new StepErrorModel(doStream: (_, _) => throw providerError),
                    Prompt = "test-input",
                    MaxRetries = 0,
                    OnError = (_, _) => Task.CompletedTask,
                    OnStepError = onStepError,
                }
            );

        await ConsumeIgnoringErrorsAsync(result);
        await Assert.ThrowsAnyAsync<Exception>(() => result.Text);

        var stepError = Assert.Single(stepErrors);
        Assert.Equal(0, stepError.StepNumber);
        Assert.Same(providerError, stepError.Error);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should report the step error to telemetry before onError when the provider call throws",
        Coverage = UpstreamCoverage.Covered,
        Commit = "d03d74ad2fef36a1bdd0636b3aa72b44f3d95f71"
    )]
    public async Task Should_report_the_step_error_to_telemetry_before_onError_when_the_provider_call_throws()
    {
        var events = new List<string>();

        var result = Client()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = new StepErrorModel(
                        doStream: (_, _) => throw new InvalidOperationException("provider failure")
                    ),
                    Prompt = "test-input",
                    MaxRetries = 0,
                    OnError = (_, _) => Task.CompletedTask,
                    Telemetry = new TelemetryOptions
                    {
                        Integrations =
                        [
                            new Vercel.AI.Tests.Upstream.Telemetry.TestTelemetry
                            {
                                OnStepError = (_, _) =>
                                {
                                    events.Add("onStepError");
                                    return Task.CompletedTask;
                                },
                                OnError = (_, _) =>
                                {
                                    events.Add("onError");
                                    return Task.CompletedTask;
                                },
                                OnEnd = (_, _) =>
                                {
                                    events.Add("onEnd");
                                    return Task.CompletedTask;
                                },
                            },
                        ],
                    },
                }
            );

        await ConsumeIgnoringErrorsAsync(result);
        await Assert.ThrowsAnyAsync<Exception>(() => result.Text);

        Assert.Equal(new[] { "onStepError", "onError" }, events);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should call onStepError when the provider stream errors",
        Coverage = UpstreamCoverage.Covered,
        Commit = "d03d74ad2fef36a1bdd0636b3aa72b44f3d95f71"
    )]
    public async Task Should_call_onStepError_when_the_provider_stream_errors()
    {
        var stepErrors = StepErrors(out var onStepError);
        var stepEnds = 0;
        var providerError = new InvalidOperationException("provider stream failure");

        var result = Client()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = new StepErrorModel(
                        doStream: (_, _) => StepErrorModel.StreamOf(ThrowingStream(providerError))
                    ),
                    Prompt = "test-input",
                    OnError = (_, _) => Task.CompletedTask,
                    OnStepEnd = (_, _) =>
                    {
                        stepEnds++;
                        return Task.CompletedTask;
                    },
                    OnStepError = onStepError,
                }
            );

        await ConsumeIgnoringErrorsAsync(result);
        await Assert.ThrowsAnyAsync<Exception>(() => result.Text);

        Assert.Equal(0, stepEnds);
        var stepError = Assert.Single(stepErrors);
        Assert.Equal(0, stepError.StepNumber);
        Assert.Same(providerError, stepError.Error);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should report the error of the failed step instead of an earlier step error",
        Coverage = UpstreamCoverage.Covered,
        Commit = "d03d74ad2fef36a1bdd0636b3aa72b44f3d95f71"
    )]
    public async Task Should_report_the_error_of_the_failed_step_instead_of_an_earlier_step_error()
    {
        var stepErrors = StepErrors(out var onStepError);
        var responseCount = 0;

        var result = Client()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model =
                        new Vercel.AI.Tests.StreamText.StreamTextAbortSupport.ScriptedStreamModel(
                            () =>
                                responseCount++ == 0 ? EarlierErrorStream() : StartOnlyStream()
                        ),
                    Tools = new[] { Tool1() },
                    Prompt = "test-input",
                    StopWhen = StopWhen.IsStepCount(3),
                    OnError = (_, _) => Task.CompletedTask,
                    OnStepError = onStepError,
                }
            );

        await ConsumeIgnoringErrorsAsync(result);
        await Assert.ThrowsAnyAsync<Exception>(() => result.Text);

        var stepError = Assert.Single(stepErrors);
        Assert.Equal(1, stepError.StepNumber);
        Assert.IsType<NoOutputGeneratedException>(stepError.Error);
    }

    private static async IAsyncEnumerable<LanguageModelStreamPart> EarlierErrorStream()
    {
        yield return new StreamStartStreamPart(null);
        yield return new ErrorStreamPart("earlier step error");
        yield return new ToolCallStreamPart("call-1", "tool1", "{ \"value\": \"value\" }");
        yield return new FinishStreamPart(
            FinishReason.ToolCalls,
            new LanguageModelUsage(3, 10, 13)
        );
        await Task.CompletedTask;
    }

    [Theory]
    [InlineData("an abort")]
    [InlineData("the total timeout")]
    [InlineData("the step timeout")]
    [UpstreamTest(
        Prefix + "should end the step with onAbort instead of onStepError on %s",
        Coverage = UpstreamCoverage.Covered,
        Commit = "d03d74ad2fef36a1bdd0636b3aa72b44f3d95f71"
    )]
    public async Task Should_end_the_step_with_onAbort_instead_of_onStepError(string setup)
    {
        var stepErrors = StepErrors(out var onStepError);
        var aborts = 0;
        var abortController = new Vercel.AI.Util.AbortController();

        var result = Client()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = new StepErrorModel(
                        doStream: (_, token) =>
                        {
                            if (setup == "an abort")
                            {
                                abortController.Abort();
                            }

                            return StepErrorModel.HangUntilAborted<LanguageModelStreamResult>(
                                token
                            );
                        }
                    ),
                    Prompt = "test-input",
                    MaxRetries = 0,
                    AbortSignal = setup == "an abort" ? abortController.Signal : null,
                    Timeout = setup switch
                    {
                        "the total timeout" => new TimeoutConfiguration { TotalMs = 10 },
                        "the step timeout" => new TimeoutConfiguration { StepMs = 10 },
                        _ => null,
                    },
                    OnError = (_, _) => Task.CompletedTask,
                    OnAbort = (_, _) =>
                    {
                        Interlocked.Increment(ref aborts);
                        return Task.CompletedTask;
                    },
                    OnStepError = onStepError,
                }
            );

        await ConsumeIgnoringErrorsAsync(result);

        Assert.Equal(1, aborts);
        Assert.Empty(stepErrors);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should end the step with onStepEnd when stream retries run out",
        Coverage = UpstreamCoverage.Covered,
        Commit = "d03d74ad2fef36a1bdd0636b3aa72b44f3d95f71"
    )]
    public async Task Should_end_the_step_with_onStepEnd_when_stream_retries_run_out()
    {
        var stepStarts = 0;
        var stepEnds = new List<StepResult>();
        var stepErrors = StepErrors(out var onStepError);
        var attempts = 0;

        var result = Client()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = new StepErrorModel(
                        doStream: (_, _) =>
                        {
                            attempts++;
                            return StepErrorModel.StreamOf(FailureStream($"failure {attempts}"));
                        }
                    ),
                    Prompt = "test-input",
                    MaxRetries = 0,
                    StreamRetries = 2,
                    OnError = (_, _) => Task.CompletedTask,
                    OnStepStart = (_, _) =>
                    {
                        stepStarts++;
                        return Task.CompletedTask;
                    },
                    OnStepEnd = (step, _) =>
                    {
                        stepEnds.Add(step);
                        return Task.CompletedTask;
                    },
                    OnStepError = onStepError,
                }
            );

        await ConsumeIgnoringErrorsAsync(result);

        Assert.Equal(3, attempts);
        Assert.Equal(1, stepStarts);
        Assert.Equal(FinishReason.Error, Assert.Single(stepEnds).FinishReason);
        Assert.Empty(stepErrors);
    }

    private static async IAsyncEnumerable<LanguageModelStreamPart> FailureStream(string message)
    {
        yield return new StreamStartStreamPart(null);
        yield return new ErrorStreamPart(message);
        await Task.CompletedTask;
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should not call onStepError when the step completes",
        Coverage = UpstreamCoverage.Covered,
        Commit = "d03d74ad2fef36a1bdd0636b3aa72b44f3d95f71"
    )]
    public async Task Should_not_call_onStepError_when_the_step_completes()
    {
        var stepErrors = StepErrors(out var onStepError);

        var result = Client()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model =
                        new Vercel.AI.Tests.StreamText.StreamTextAbortSupport.ScriptedStreamModel(
                            TextStream
                        ),
                    Prompt = "test-input",
                    OnStepError = onStepError,
                }
            );

        await ConsumeAsync(result);

        Assert.Equal("done", await result.Text);
        Assert.Empty(stepErrors);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should report a provider failure on a continuation step to onStepError and end the call once",
        Coverage = UpstreamCoverage.Covered,
        Commit = "d03d74ad2fef36a1bdd0636b3aa72b44f3d95f71"
    )]
    public async Task Should_report_a_provider_failure_on_a_continuation_step_to_onStepError_and_end_the_call_once()
    {
        var stepErrors = StepErrors(out var onStepError);
        var telemetryStepErrors = StepErrors(out var telemetryOnStepError);
        var telemetryErrors = 0;
        var telemetryEnds = 0;
        var providerError = new InvalidOperationException("provider failure");
        var responseCount = 0;

        var result = Client()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = new StepErrorModel(
                        doStream: (_, _) =>
                            responseCount++ > 0
                                ? throw providerError
                                : StepErrorModel.StreamOf(
                                    Vercel.AI.Tests.StreamText.StreamTextAbortSupport.FirstStep()
                                )
                    ),
                    Tools = new[] { Tool1() },
                    Prompt = "test-input",
                    MaxRetries = 0,
                    StopWhen = StopWhen.IsStepCount(3),
                    OnError = (_, _) => Task.CompletedTask,
                    OnStepError = onStepError,
                    Telemetry = new TelemetryOptions
                    {
                        Integrations =
                        [
                            new Vercel.AI.Tests.Upstream.Telemetry.TestTelemetry
                            {
                                OnStepError = telemetryOnStepError,
                                OnError = (_, _) =>
                                {
                                    telemetryErrors++;
                                    return Task.CompletedTask;
                                },
                                OnEnd = (_, _) =>
                                {
                                    telemetryEnds++;
                                    return Task.CompletedTask;
                                },
                            },
                        ],
                    },
                }
            );

        await ConsumeIgnoringErrorsAsync(result);

        var stepError = Assert.Single(stepErrors);
        Assert.Equal(1, stepError.StepNumber);
        Assert.Same(providerError, stepError.Error);
        var telemetryStepError = Assert.Single(telemetryStepErrors);
        Assert.Equal(1, telemetryStepError.StepNumber);
        Assert.Same(providerError, telemetryStepError.Error);
        Assert.Equal(0, telemetryErrors);
        Assert.Equal(1, telemetryEnds);
    }

    private static void AssertNoFinish(Exception error)
    {
        Assert.Equal(NoFinishMessage, error.Message);
    }

    // Reads the stream to its end and keeps the error that ends it, as upstream consumeStream does.
    private static async Task ConsumeIgnoringErrorsAsync(
        StreamTextResult result,
        List<Exception>? errors = null
    )
    {
        try
        {
            await ConsumeAsync(result);
        }
        catch (Exception error)
        {
            errors?.Add(error);
        }
    }

    private static async IAsyncEnumerable<LanguageModelStreamPart> MetadataOnlyStream()
    {
        yield return new StreamStartStreamPart(null);
        yield return new ResponseMetadataStreamPart(
            "id-0",
            "mock-model-id",
            DateTimeOffset.FromUnixTimeMilliseconds(0)
        );
        await Task.CompletedTask;
    }

    // The stream is cut short: no text-end and no finish chunk.
    private static async IAsyncEnumerable<LanguageModelStreamPart> PartialOutputStream()
    {
        yield return new StreamStartStreamPart(null);
        yield return new ResponseMetadataStreamPart(
            "id-0",
            "mock-model-id",
            DateTimeOffset.FromUnixTimeMilliseconds(0)
        );
        yield return new TextStartStreamPart("1");
        yield return new TextDeltaStreamPart("1", "Hello");
        yield return new TextDeltaStreamPart("1", ", world");
        await Task.CompletedTask;
    }

    private static async IAsyncEnumerable<LanguageModelStreamPart> ErroringStream()
    {
        yield return new StreamStartStreamPart(null);
        yield return new ResponseMetadataStreamPart(
            "id-0",
            "mock-model-id",
            DateTimeOffset.FromUnixTimeMilliseconds(0)
        );
        await Task.Yield();
        throw new InvalidOperationException("simulated provider stream error");
    }

    private static async IAsyncEnumerable<LanguageModelStreamPart> ErrorPartStream()
    {
        yield return new ResponseMetadataStreamPart(
            "id-0",
            "mock-model-id",
            DateTimeOffset.FromUnixTimeMilliseconds(0)
        );
        yield return new TextStartStreamPart("1");
        yield return new TextDeltaStreamPart("1", "Hello");
        yield return new ErrorStreamPart("chunk error");
        yield return new FinishStreamPart(FinishReason.Error, new LanguageModelUsage(3, 10, 13));
        await Task.CompletedTask;
    }

    private static MockLanguageModel ThrowingModel()
    {
        return new MockLanguageModel((_, _) => throw new InvalidOperationException("test error"));
    }

    private const string RetrySchema =
        "{\"type\":\"object\",\"properties\":{\"x\":{\"type\":\"string\"}},\"required\":[\"x\"],\"additionalProperties\":false}";

    private static ErrorStreamPart ProviderError(string message = "provider error") => new(message);

    private static LanguageModelStreamPart[] Recovered(string id, string text) =>
        [
            new TextStartStreamPart(id),
            new TextDeltaStreamPart(id, text),
            new TextEndStreamPart(id),
            StreamTextTransformTestSupport.Finish(),
        ];

    private static Task<List<string>> TextOf(StreamTextResult result) =>
        StreamTextTransformTestSupport.TextStreamAsync(result);

    private static AiClient RetryClient() =>
        Vercel.AI.Tests.Upstream.GenerateTextSteering.SteeringTestSupport.Client();

    private static ErrorStreamPart RetryableStreamError() =>
        new(
            new ProviderStreamError(
                "Overloaded",
                new { code = "server_is_overloaded", message = "Overloaded" },
                code: "server_is_overloaded",
                statusCode: 503,
                isRetryable: true
            )
        );

    private static ErrorStreamPart RetryableStreamError(string message) =>
        new(new ProviderStreamError(message, new { message }, statusCode: 503, isRetryable: true));

    private static ApiException RetryableRequestError(
        string message,
        IReadOnlyDictionary<string, string>? headers = null
    ) =>
        new(
            message,
            "https://api.test.com",
            new { },
            statusCode: 503,
            responseHeaders: headers,
            isRetryable: true
        );

    private static readonly Dictionary<string, string> ZeroRetryAfter = new()
    {
        ["retry-after-ms"] = "0",
    };

    [Fact]
    [UpstreamTest(
        Prefix
            + "should retry a retryable pre-output stream error using maxRetries without streamRetries",
        Coverage = UpstreamCoverage.Covered,
        Commit = "8f41d40f2be8e3c7ed0471dd7b712d4cc676d419"
    )]
    public async Task Should_retry_a_retryable_pre_output_stream_error_using_maxRetries_without_streamRetries()
    {
        var errors = new List<Exception>();
        var model = new StreamTextTransformTestSupport.CallsModel(
            (call, _) =>
                call == 0
                    ? new StreamTextTransformTestSupport.CallScript(
                        [
                            new StreamStartStreamPart([]),
                            new ResponseMetadataStreamPart(
                                "failed-id",
                                "m",
                                DateTimeOffset.FromUnixTimeMilliseconds(1)
                            ),
                            RetryableStreamError(),
                        ],
                        Headers: ZeroRetryAfter
                    )
                    : new StreamTextTransformTestSupport.CallScript([
                        new ResponseMetadataStreamPart(
                            "recovered-id",
                            "m",
                            DateTimeOffset.FromUnixTimeMilliseconds(2)
                        ),
                        .. Recovered("1", "recovered"),
                    ])
        );

        var result = RetryClient()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = model,
                    Prompt = "test-input",
                    MaxRetries = 2,
                    OnError = (error, _) =>
                    {
                        errors.Add(error);
                        return Task.CompletedTask;
                    },
                }
            );

        var parts = new List<TextStreamPart>();
        await foreach (var part in result.Stream())
        {
            parts.Add(part);
        }

        Assert.Equal(2, model.CallCount);
        Assert.Equal("recovered", await result.Text);
        Assert.Empty(errors);
        Assert.Equal("recovered-id", (await result.FinalStep).Response.Id);
        Assert.DoesNotContain(parts, part => part.Type == "error");
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should not retry a retryable stream error under maxRetries once content has started",
        Coverage = UpstreamCoverage.Covered,
        Commit = "8f41d40f2be8e3c7ed0471dd7b712d4cc676d419"
    )]
    public async Task Should_not_retry_a_retryable_stream_error_under_maxRetries_once_content_has_started()
    {
        var errors = new List<Exception>();
        var model = new StreamTextTransformTestSupport.CallsModel(
            (_, _) =>
                new StreamTextTransformTestSupport.CallScript(
                    [
                        new TextStartStreamPart("1"),
                        new TextDeltaStreamPart("1", "partial"),
                        RetryableStreamError("Overloaded"),
                    ],
                    Headers: ZeroRetryAfter
                )
        );

        var result = RetryClient()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = model,
                    Prompt = "test-input",
                    MaxRetries = 2,
                    OnError = (error, _) =>
                    {
                        errors.Add(error);
                        return Task.CompletedTask;
                    },
                }
            );

        await result.ConsumeStreamAsync();

        Assert.Equal(1, model.CallCount);
        Assert.Single(errors);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should share the maxRetries budget across request throws and pre-output stream errors",
        Coverage = UpstreamCoverage.Covered,
        Commit = "8f41d40f2be8e3c7ed0471dd7b712d4cc676d419"
    )]
    public async Task Should_share_the_maxRetries_budget_across_request_throws_and_pre_output_stream_errors()
    {
        var errors = new List<Exception>();
        var model = new StreamTextTransformTestSupport.CallsModel(
            (call, _) =>
                call switch
                {
                    0 => throw RetryableRequestError("initial overload", ZeroRetryAfter),
                    1 => new StreamTextTransformTestSupport.CallScript(
                        [new StreamStartStreamPart([]), RetryableStreamError("second overload")],
                        Headers: ZeroRetryAfter
                    ),
                    _ => new StreamTextTransformTestSupport.CallScript(
                        [new StreamStartStreamPart([]), RetryableStreamError("final overload")],
                        Headers: ZeroRetryAfter
                    ),
                }
        );

        var result = RetryClient()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = model,
                    Prompt = "test-input",
                    MaxRetries = 2,
                    OnError = (error, _) =>
                    {
                        errors.Add(error);
                        return Task.CompletedTask;
                    },
                }
            );

        var parts = new List<TextStreamPart>();
        await foreach (var part in result.Stream())
        {
            parts.Add(part);
        }

        Assert.Equal(3, model.CallCount);
        var error = Assert.Single(errors);
        Assert.IsType<Vercel.AI.Util.StreamProviderError>(error);
        Assert.Equal("final overload", error.Message);
        Assert.Contains(parts, part => part is ErrorPart { Error.Message: "final overload" });
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should not retry a pre-output retryable stream error when maxRetries is 0",
        Coverage = UpstreamCoverage.Covered,
        Commit = "8f41d40f2be8e3c7ed0471dd7b712d4cc676d419"
    )]
    public async Task Should_not_retry_a_pre_output_retryable_stream_error_when_maxRetries_is_0()
    {
        var errors = new List<Exception>();
        var model = new StreamTextTransformTestSupport.CallsModel(
            (_, _) =>
                new StreamTextTransformTestSupport.CallScript(
                    [new StreamStartStreamPart([]), RetryableStreamError("Overloaded")],
                    Headers: ZeroRetryAfter
                )
        );

        var result = RetryClient()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = model,
                    Prompt = "test-input",
                    MaxRetries = 0,
                    OnError = (error, _) =>
                    {
                        errors.Add(error);
                        return Task.CompletedTask;
                    },
                }
            );

        await result.ConsumeStreamAsync();

        Assert.Equal(1, model.CallCount);
        Assert.Single(errors);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should continue the exponential backoff schedule after a pre-output stream retry",
        Coverage = UpstreamCoverage.Covered,
        Commit = "8f41d40f2be8e3c7ed0471dd7b712d4cc676d419"
    )]
    public async Task Should_continue_the_exponential_backoff_schedule_after_a_pre_output_stream_retry()
    {
        var clock = new FakeClock();
        var model = new StreamTextTransformTestSupport.CallsModel(
            (call, _) =>
                call switch
                {
                    0 => new StreamTextTransformTestSupport.CallScript([
                        new StreamStartStreamPart([]),
                        RetryableStreamError("initial stream overload"),
                    ]),
                    1 => throw RetryableRequestError("subsequent request overload"),
                    _ => new StreamTextTransformTestSupport.CallScript(Recovered("1", "recovered")),
                }
        );

        var result = RetryClient()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = model,
                    Prompt = "test-input",
                    MaxRetries = 2,
                    ScheduleTimeout = clock.Schedule,
                }
            );
        var textTask = result.Text;

        // let the first call fail and start its retry wait before the clock moves
        while (model.CallCount < 1)
        {
            await Task.Delay(10);
        }

        await clock.AdvanceAsync(0);
        await clock.AdvanceAsync(1999);
        Assert.Equal(1, model.CallCount);

        await clock.AdvanceAsync(1);
        Assert.Equal(2, model.CallCount);

        // Next retry must wait 4000ms rather than restarting at 2000ms.
        await clock.AdvanceAsync(3999);
        Assert.Equal(2, model.CallCount);

        await clock.AdvanceAsync(1);
        Assert.Equal(3, model.CallCount);
        Assert.Equal("recovered", await textTask.WaitAsync(TimeSpan.FromSeconds(10)));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should give explicit stream retries a fresh maxRetries budget",
        Coverage = UpstreamCoverage.Covered,
        Commit = "8f41d40f2be8e3c7ed0471dd7b712d4cc676d419"
    )]
    public async Task Should_give_explicit_stream_retries_a_fresh_maxRetries_budget()
    {
        var model = FreshBudgetModel();

        var result = RetryClient()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = model,
                    Prompt = "test-input",
                    MaxRetries = 1,
                    StreamRetries = 1,
                    OnError = (_, _) => Task.CompletedTask,
                    ScheduleTimeout = (fire, _) => fire(),
                }
            );

        await result.ConsumeStreamAsync();

        Assert.Equal(4, model.CallCount);
        Assert.Equal("recovered", await result.Text);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should give callback stream retries a fresh maxRetries budget",
        Coverage = UpstreamCoverage.Covered,
        Commit = "8f41d40f2be8e3c7ed0471dd7b712d4cc676d419"
    )]
    public async Task Should_give_callback_stream_retries_a_fresh_maxRetries_budget()
    {
        var model = FreshBudgetModel();

        var result = RetryClient()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = model,
                    Prompt = "test-input",
                    MaxRetries = 1,
                    StreamRetries = 0,
                    OnErrorRetry = (_, _) =>
                        Task.FromResult<StreamTextOnErrorResult?>(
                            new StreamTextOnErrorResult { Retry = true }
                        ),
                    ScheduleTimeout = (fire, _) => fire(),
                }
            );

        await result.ConsumeStreamAsync();

        Assert.Equal(4, model.CallCount);
        Assert.Equal("recovered", await result.Text);
    }

    // The model of the two fresh-budget tests: a request error, a mid-stream failure after output, a request error, then a healthy stream.
    private static StreamTextTransformTestSupport.CallsModel FreshBudgetModel() =>
        new(
            (call, _) =>
                call switch
                {
                    0 or 2 => throw RetryableRequestError(
                        "transient request error",
                        ZeroRetryAfter
                    ),
                    1 => new StreamTextTransformTestSupport.CallScript([
                        new TextStartStreamPart("1"),
                        new TextDeltaStreamPart("1", "partial"),
                        new ErrorStreamPart(new InvalidOperationException("mid-stream failure")),
                    ]),
                    _ => new StreamTextTransformTestSupport.CallScript(Recovered("2", "recovered")),
                }
        );

    [Fact]
    [UpstreamTest(
        Prefix + "should retry the current step after a provider error stream part",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_retry_the_current_step_after_a_provider_error_stream_part()
    {
        var model = new StreamTextTransformTestSupport.CallsModel(
            (call, _) =>
                new StreamTextTransformTestSupport.CallScript(
                    call == 0
                        ?
                        [
                            new TextStartStreamPart("1"),
                            new TextDeltaStreamPart("1", "partial "),
                            ProviderError(),
                        ]
                        : Recovered("2", "recovered")
                )
        );

        var result = RetryClient()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = model,
                    Prompt = "test-input",
                    MaxRetries = 0,
                    StreamRetries = 1,
                    OnError = (_, _) => Task.CompletedTask,
                }
            );

        Assert.Equal(["partial ", "recovered"], await TextOf(result));
        Assert.Equal(2, model.CallCount);
        Assert.Equal(FinishReason.Stop, await result.FinishReason);
    }

    [Fact]
    [UpstreamTest(Prefix + "should exclude failed-attempt text from structured output state")]
    public async Task Should_exclude_failed_attempt_text_from_structured_output_state()
    {
        var model = new StreamTextTransformTestSupport.CallsModel(
            (call, _) =>
                new StreamTextTransformTestSupport.CallScript(
                    call == 0
                        ?
                        [
                            new TextStartStreamPart("1"),
                            new TextDeltaStreamPart("1", "{\"x\":"),
                            ProviderError(),
                        ]
                        : Recovered("2", "{\"x\":\"ok\"}")
                )
        );

        var result = RetryClient()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = model,
                    Prompt = "test-input",
                    Output = OutputSpec.Object(RetrySchema),
                    StreamRetries = 1,
                    OnError = (_, _) => Task.CompletedTask,
                }
            );

        await result.ConsumeStreamAsync();

        Assert.Equal("ok", (await result.Output)!.Value.GetProperty("x").GetString());
        Assert.Equal("{\"x\":\"ok\"}", (await result.FinalStep).Text);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should preserve attempt isolation when a transform reconstructs recovered parts"
    )]
    public async Task Should_preserve_attempt_isolation_when_a_transform_reconstructs_recovered_parts()
    {
        var model = new StreamTextTransformTestSupport.CallsModel(
            (call, _) =>
                new StreamTextTransformTestSupport.CallScript(
                    call == 0
                        ?
                        [
                            new ResponseMetadataStreamPart(
                                "failed-id",
                                "failed-model",
                                DateTimeOffset.FromUnixTimeMilliseconds(1)
                            ),
                            new TextStartStreamPart("failed-text"),
                            new TextDeltaStreamPart("failed-text", "{\"x\":"),
                            ProviderError(),
                        ]
                        :
                        [
                            new ResponseMetadataStreamPart(
                                "recovered-id",
                                "recovered-model",
                                DateTimeOffset.FromUnixTimeMilliseconds(2)
                            ),
                            new TextStartStreamPart("recovered-text"),
                            new TextDeltaStreamPart("recovered-text", "{\"x\":\"ok\"}"),
                            new TextEndStreamPart("recovered-text"),
                            StreamTextTransformTestSupport.Finish(),
                        ],
                    $"request-{call + 1}",
                    new Dictionary<string, string> { ["call"] = $"{call + 1}" }
                )
        );
        StreamTextTransform reconstruct = _ =>
            StreamTextTransformTestSupport.Map(chunk =>
                chunk is TextStartPart start
                    ? [new TextStartPart(start.Id, start.ProviderMetadata)]
                    : [chunk]
            );

        var result = RetryClient()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = model,
                    Prompt = "test-input",
                    Output = OutputSpec.Object(RetrySchema),
                    StreamRetries = 1,
                    Include = new StreamTextInclude { RequestBody = true },
                    ExperimentalTransform = [reconstruct],
                    OnError = (_, _) => Task.CompletedTask,
                }
            );

        Assert.Equal(["{\"x\":", "{\"x\":\"ok\"}"], await TextOf(result));
        Assert.Equal("ok", (await result.Output)!.Value.GetProperty("x").GetString());
        var finalStep = await result.FinalStep;
        Assert.Equal("{\"x\":\"ok\"}", finalStep.Text);
        Assert.Equal("request-2", finalStep.Request.Body!.Value.GetString());
        Assert.Equal("recovered-id", finalStep.Response.Id);
        Assert.Equal("recovered-model", finalStep.Response.ModelId);
        Assert.Equal(DateTimeOffset.FromUnixTimeMilliseconds(2), finalStep.Response.Timestamp);
        Assert.Equal("2", finalStep.Response.Headers!["call"]);
        var message = Assert.IsType<AssistantModelMessage>(
            Assert.Single(finalStep.Response.Messages)
        );
        Assert.Equal(
            "{\"x\":\"ok\"}",
            Assert.IsType<AssistantTextPart>(Assert.Single(message.Parts)).Text
        );
        Assert.Equal(finalStep.Response.Messages, await result.ResponseMessages);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should reset failed-attempt state when the recovered stream ends without output",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_reset_failed_attempt_state_when_the_recovered_stream_ends_without_output()
    {
        var model = new StreamTextTransformTestSupport.CallsModel(
            (call, _) =>
                new StreamTextTransformTestSupport.CallScript(
                    call == 0
                        ?
                        [
                            new TextStartStreamPart("failed-text"),
                            new TextDeltaStreamPart("failed-text", "partial"),
                            ProviderError(),
                        ]
                        : []
                )
        );
        var errors = new List<Exception>();

        var result = RetryClient()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = model,
                    Prompt = "test-input",
                    StreamRetries = 1,
                    OnError = (error, _) =>
                    {
                        errors.Add(error);
                        return Task.CompletedTask;
                    },
                }
            );

        var parts = await StreamTextTransformTestSupport.PartsAsync(result);

        Assert.Equal(2, model.CallCount);
        Assert.Contains(parts, part =>
            part is TextDeltaPart { Id: "failed-text", Text: "partial" }
        );
        Assert.Contains(parts, part => part is ErrorPart { Error: NoOutputGeneratedException });
        await Assert.ThrowsAsync<NoOutputGeneratedException>(() => result.Steps);
    }

    [Fact]
    [UpstreamTest(Prefix + "should use request and response metadata from the recovered attempt")]
    public async Task Should_use_request_and_response_metadata_from_the_recovered_attempt()
    {
        var model = new StreamTextTransformTestSupport.CallsModel(
            (call, _) =>
                new StreamTextTransformTestSupport.CallScript(
                    call == 0
                        ?
                        [
                            new ResponseMetadataStreamPart(
                                "failed-id",
                                "failed-model",
                                DateTimeOffset.FromUnixTimeMilliseconds(1)
                            ),
                            new TextStartStreamPart("1"),
                            new TextDeltaStreamPart("1", "partial"),
                            ProviderError(),
                        ]
                        :
                        [
                            new ResponseMetadataStreamPart(
                                "recovered-id",
                                "recovered-model",
                                DateTimeOffset.FromUnixTimeMilliseconds(2)
                            ),
                            new TextStartStreamPart("2"),
                            new TextDeltaStreamPart("2", "recovered"),
                            new TextEndStreamPart("2"),
                            StreamTextTransformTestSupport.Finish(),
                        ],
                    $"request-{call + 1}",
                    new Dictionary<string, string> { ["call"] = $"{call + 1}" }
                )
        );

        var result = RetryClient()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = model,
                    Prompt = "test-input",
                    StreamRetries = 1,
                    Include = new StreamTextInclude { RequestBody = true },
                    OnError = (_, _) => Task.CompletedTask,
                }
            );

        await result.ConsumeStreamAsync();

        var finalStep = await result.FinalStep;
        Assert.Equal("request-2", finalStep.Request.Body!.Value.GetString());
        Assert.Equal("recovered-id", finalStep.Response.Id);
        Assert.Equal("recovered-model", finalStep.Response.ModelId);
        Assert.Equal(DateTimeOffset.FromUnixTimeMilliseconds(2), finalStep.Response.Timestamp);
        Assert.Equal("2", finalStep.Response.Headers!["call"]);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should retry the current step when onError requests a retry",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_retry_the_current_step_when_onError_requests_a_retry()
    {
        var onErrorCalls = 0;
        var model = new StreamTextTransformTestSupport.CallsModel(
            (call, _) =>
                new StreamTextTransformTestSupport.CallScript(
                    call == 0 ? [ProviderError()] : Recovered("1", "recovered")
                )
        );

        var result = RetryClient()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = model,
                    Prompt = "test-input",
                    StreamRetries = 0,
                    OnErrorRetry = (_, _) =>
                    {
                        onErrorCalls++;
                        return Task.FromResult<StreamTextOnErrorResult?>(
                            new StreamTextOnErrorResult { Retry = true }
                        );
                    },
                }
            );

        Assert.Equal(["recovered"], await TextOf(result));
        Assert.Equal(2, model.CallCount);
        Assert.Equal(1, onErrorCalls);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should allow at most one callback-directed retry per logical step",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_allow_at_most_one_callback_directed_retry_per_logical_step()
    {
        var onErrorCalls = 0;
        var model = new StreamTextTransformTestSupport.CallsModel(
            (call, _) =>
                new StreamTextTransformTestSupport.CallScript([
                    ProviderError($"provider error {call + 1}"),
                ])
        );

        var result = RetryClient()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = model,
                    Prompt = "test-input",
                    StreamRetries = 0,
                    OnErrorRetry = (_, _) =>
                    {
                        onErrorCalls++;
                        return Task.FromResult<StreamTextOnErrorResult?>(
                            model.CallCount <= 2
                                ? new StreamTextOnErrorResult { Retry = true }
                                : null
                        );
                    },
                }
            );

        var parts = await StreamTextTransformTestSupport.PartsAsync(result);

        Assert.Equal(2, model.CallCount);
        Assert.Equal(2, onErrorCalls);
        Assert.Contains(parts, part =>
            part is ErrorPart { Error: { } error } && error.Message == "provider error 2"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should not retry from an existing onError observer without streamRetries",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_not_retry_from_an_existing_onError_observer_without_streamRetries()
    {
        var onErrorCalls = 0;
        var model = new StreamTextTransformTestSupport.CallsModel(
            (call, _) =>
                new StreamTextTransformTestSupport.CallScript(
                    call == 0 ? [ProviderError()] : [StreamTextTransformTestSupport.Finish()]
                )
        );

        var result = RetryClient()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = model,
                    Prompt = "test-input",
                    OnErrorRetry = (_, _) =>
                    {
                        onErrorCalls++;
                        return Task.FromResult<StreamTextOnErrorResult?>(
                            new StreamTextOnErrorResult { Retry = true }
                        );
                    },
                }
            );

        await result.ConsumeStreamAsync();

        Assert.Equal(1, model.CallCount);
        Assert.Equal(1, onErrorCalls);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should use only recovered transformed content in the next step context",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_use_only_recovered_transformed_content_in_the_next_step_context()
    {
        var nextStepPrompts = new List<string>();
        var model = new StreamTextTransformTestSupport.CallsModel(
            (call, options) =>
            {
                switch (call)
                {
                    case 0:
                        return new StreamTextTransformTestSupport.CallScript([
                            new TextStartStreamPart("failed-text"),
                            new TextDeltaStreamPart("failed-text", "partial"),
                            ProviderError(),
                        ]);
                    case 1:
                        return new StreamTextTransformTestSupport.CallScript([
                            new TextStartStreamPart("recovered-text"),
                            new TextDeltaStreamPart("recovered-text", "recovered"),
                            new TextEndStreamPart("recovered-text"),
                            new ToolCallStreamPart("tool-call-1", "tool1", "{}"),
                            StreamTextTransformTestSupport.Finish(
                                FinishReason.ToolCalls,
                                "tool-calls"
                            ),
                        ]);
                    default:
                        nextStepPrompts.Add(
                            string.Concat(
                                options
                                    .Prompt.OfType<AssistantModelMessage>()
                                    .SelectMany(message => message.Parts)
                                    .OfType<AssistantTextPart>()
                                    .Select(part => part.Text)
                            )
                        );
                        return new StreamTextTransformTestSupport.CallScript(
                            Recovered("final-text", "done")
                        );
                }
            }
        );
        StreamTextTransform transform = _ =>
            StreamTextTransformTestSupport.Map(chunk =>
                chunk switch
                {
                    TextStartPart start => [new TextStartPart(start.Id, start.ProviderMetadata)],
                    TextDeltaPart delta =>
                    [
                        new TextDeltaPart(
                            delta.Id,
                            delta.Text.ToUpperInvariant(),
                            delta.ProviderMetadata
                        ),
                    ],
                    _ => [chunk],
                }
            );

        var result = RetryClient()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = model,
                    Prompt = "test-input",
                    Tools =
                    [
                        Tool.Function(
                            "tool1",
                            null,
                            "{\"type\":\"object\",\"properties\":{}}",
                            (_, _) => Task.FromResult("tool result")
                        ),
                    ],
                    StopWhen = StopWhen.IsStepCount(2),
                    StreamRetries = 1,
                    ExperimentalTransform = [transform],
                    OnError = (_, _) => Task.CompletedTask,
                }
            );

        await result.ConsumeStreamAsync();

        var prompt = Assert.Single(nextStepPrompts);
        Assert.Contains("RECOVERED", prompt);
        Assert.DoesNotContain("partial", prompt);
        var steps = await result.Steps;
        Assert.Equal("RECOVERED", steps[0].Text);
        Assert.Equal("DONE", steps[1].Text);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should preserve completed steps when retrying a later step",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_preserve_completed_steps_when_retrying_a_later_step()
    {
        var executions = 0;
        var prepareSteps = 0;
        var model = new StreamTextTransformTestSupport.CallsModel(
            (call, _) =>
                call switch
                {
                    0 => new StreamTextTransformTestSupport.CallScript([
                        new ToolCallStreamPart("tool-call-1", "tool1", "{}"),
                        StreamTextTransformTestSupport.Finish(FinishReason.ToolCalls, "tool-calls"),
                    ]),
                    1 => new StreamTextTransformTestSupport.CallScript([ProviderError()]),
                    _ => new StreamTextTransformTestSupport.CallScript(Recovered("1", "recovered")),
                }
        );

        var result = RetryClient()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = model,
                    Prompt = "test-input",
                    Tools =
                    [
                        Tool.Function(
                            "tool1",
                            null,
                            "{\"type\":\"object\",\"properties\":{}}",
                            (_, _) =>
                            {
                                executions++;
                                return Task.FromResult("tool result");
                            }
                        ),
                    ],
                    StopWhen = StopWhen.IsStepCount(2),
                    PrepareStep = _ =>
                    {
                        prepareSteps++;
                        return null;
                    },
                    StreamRetries = 1,
                    OnError = (_, _) => Task.CompletedTask,
                }
            );

        await result.ConsumeStreamAsync();

        Assert.Equal(3, model.CallCount);
        Assert.Equal(1, executions);
        Assert.Equal(2, prepareSteps);
        var steps = await result.Steps;
        Assert.Equal(2, steps.Count);
        Assert.Single(steps[0].ToolResults);
        Assert.Equal("recovered", steps[1].Text);
    }

    [Fact]
    [UpstreamTest(Prefix + "should discard tool calls from a failed attempt")]
    public async Task Should_discard_tool_calls_from_a_failed_attempt()
    {
        var executions = 0;
        var model = new StreamTextTransformTestSupport.CallsModel(
            (call, _) =>
                new StreamTextTransformTestSupport.CallScript(
                    call == 0
                        ?
                        [
                            new ToolCallStreamPart("failed-tool-call", "tool1", "{}"),
                            ProviderError(),
                        ]
                        : Recovered("1", "recovered")
                )
        );

        var result = RetryClient()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = model,
                    Prompt = "test-input",
                    Tools =
                    [
                        Tool.Function(
                            "tool1",
                            null,
                            "{\"type\":\"object\",\"properties\":{}}",
                            (_, _) =>
                            {
                                executions++;
                                return Task.FromResult("tool result");
                            }
                        ),
                    ],
                    StreamRetries = 1,
                    OnError = (_, _) => Task.CompletedTask,
                }
            );

        await result.ConsumeStreamAsync();

        Assert.Equal(2, model.CallCount);
        Assert.Equal(0, executions);
        var finalStep = await result.FinalStep;
        Assert.Empty(finalStep.ToolCalls);
        Assert.Empty(finalStep.ToolResults);
    }

    private static Tool EmptyTool(
        Func<JsonElement, CancellationToken, Task<string>>? execute = null
    ) => Tool.Function("tool1", null, "{\"type\":\"object\",\"properties\":{}}", execute);

    private static StreamTextOptions RecoveringOptions(
        StreamTextTransformTestSupport.CallsModel model,
        Tool? tool = null
    ) =>
        new()
        {
            Model = model,
            Prompt = "test-input",
            Tools = tool == null ? null : [tool],
            StreamRetries = 1,
            OnError = (_, _) => Task.CompletedTask,
        };

    // Object.freeze has no counterpart: the stream parts of the port are immutable already. The test keeps the recovery flow upstream checks.
    [Fact]
    [UpstreamTest(
        Prefix + "should recover when the first recovered provider part is frozen",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_recover_when_the_first_recovered_provider_part_is_frozen()
    {
        var recoveredTextStart = new TextStartStreamPart("recovered-text");
        var model = new StreamTextTransformTestSupport.CallsModel(
            (call, _) =>
                new StreamTextTransformTestSupport.CallScript(
                    call == 0
                        ? [ProviderError()]
                        :
                        [
                            recoveredTextStart,
                            new TextDeltaStreamPart("recovered-text", "recovered"),
                            new TextEndStreamPart("recovered-text"),
                            StreamTextTransformTestSupport.Finish(),
                        ]
                )
        );

        var result = RetryClient().StreamTextAsync(RecoveringOptions(model));

        await result.ConsumeStreamAsync();

        Assert.Equal(2, model.CallCount);
        Assert.Equal("recovered", await result.Text);
        Assert.Equal(FinishReason.Stop, await result.FinishReason);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should execute a repeated tool call id only from the recovered attempt",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_execute_a_repeated_tool_call_id_only_from_the_recovered_attempt()
    {
        var executions = 0;
        var model = new StreamTextTransformTestSupport.CallsModel(
            (call, _) =>
                new StreamTextTransformTestSupport.CallScript(
                    call == 0
                        ?
                        [
                            new ToolCallStreamPart("shared-tool-call", "tool1", "{}"),
                            ProviderError(),
                        ]
                        :
                        [
                            new ToolCallStreamPart("shared-tool-call", "tool1", "{}"),
                            new FinishStreamPart(
                                FinishReason.ToolCalls,
                                StreamTextTransformTestSupport.TestUsage,
                                "tool-calls"
                            ),
                        ]
                )
        );

        var result = RetryClient()
            .StreamTextAsync(
                RecoveringOptions(
                    model,
                    EmptyTool(
                        (_, _) =>
                        {
                            executions++;
                            return Task.FromResult("tool result");
                        }
                    )
                )
            );

        await result.ConsumeStreamAsync();

        Assert.Equal(2, model.CallCount);
        Assert.Equal(1, executions);
        Assert.Single((await result.FinalStep).ToolCalls);
        Assert.Single((await result.FinalStep).ToolResults);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should discard tool callbacks and approvals from a failed attempt",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_discard_tool_callbacks_and_approvals_from_a_failed_attempt()
    {
        var inputStarts = 0;
        var inputDeltas = 0;
        var inputAvailables = 0;
        var approvals = 0;
        var model = new StreamTextTransformTestSupport.CallsModel(
            (call, _) =>
                new StreamTextTransformTestSupport.CallScript(
                    call == 0
                        ?
                        [
                            new ToolInputStartStreamPart("failed-tool-call", "tool1"),
                            new ToolInputDeltaStreamPart("failed-tool-call", "{}"),
                            new ToolInputEndStreamPart("failed-tool-call"),
                            new ToolCallStreamPart("failed-tool-call", "tool1", "{}"),
                            ProviderError(),
                        ]
                        : Recovered("1", "recovered")
                )
        );
        var tool = EmptyTool();
        tool.OnInputStart = _ =>
        {
            inputStarts++;
            return Task.CompletedTask;
        };
        tool.OnInputDelta = _ =>
        {
            inputDeltas++;
            return Task.CompletedTask;
        };
        tool.OnInputAvailable = _ =>
        {
            inputAvailables++;
            return Task.CompletedTask;
        };
        var options = RecoveringOptions(model, tool);
        options.ToolApproval = new ToolApprovalConfiguration(_ =>
        {
            approvals++;
            return Task.FromResult<ToolApprovalStatus?>(ToolApprovalStatus.Approved);
        });

        var result = RetryClient().StreamTextAsync(options);

        await result.ConsumeStreamAsync();

        Assert.Equal(0, inputStarts);
        Assert.Equal(0, inputDeltas);
        Assert.Equal(0, inputAvailables);
        Assert.Equal(0, approvals);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should scope lifecycle callbacks to logical steps and completed model calls",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_scope_lifecycle_callbacks_to_logical_steps_and_completed_model_calls()
    {
        var stepStarts = 0;
        var callStarts = 0;
        var callEnds = 0;
        var model = new StreamTextTransformTestSupport.CallsModel(
            (call, _) =>
                new StreamTextTransformTestSupport.CallScript(
                    call == 0 ? [ProviderError()] : Recovered("1", "recovered")
                )
        );
        var options = RecoveringOptions(model);
        options.OnStepStart = (_, _) =>
        {
            Interlocked.Increment(ref stepStarts);
            return Task.CompletedTask;
        };
        options.OnLanguageModelCallStart = (_, _) =>
        {
            Interlocked.Increment(ref callStarts);
            return Task.CompletedTask;
        };
        options.OnLanguageModelCallEnd = (_, _) =>
        {
            Interlocked.Increment(ref callEnds);
            return Task.CompletedTask;
        };

        var result = RetryClient().StreamTextAsync(options);

        await result.ConsumeStreamAsync();

        Assert.Equal(1, stepStarts);
        Assert.Equal(2, callStarts);
        Assert.Equal(1, callEnds);
        Assert.Single(await result.Steps);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should close partial text and reasoning before recovered UI output",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_close_partial_text_and_reasoning_before_recovered_UI_output()
    {
        var model = new StreamTextTransformTestSupport.CallsModel(
            (call, _) =>
                new StreamTextTransformTestSupport.CallScript(
                    call == 0
                        ?
                        [
                            new TextStartStreamPart("failed-text"),
                            new TextDeltaStreamPart("failed-text", "partial text"),
                            new ReasoningStartStreamPart("failed-reasoning"),
                            new ReasoningDeltaStreamPart("failed-reasoning", "partial reasoning"),
                            ProviderError(),
                        ]
                        :
                        [
                            new TextStartStreamPart("recovered-text"),
                            new TextDeltaStreamPart("recovered-text", "recovered text"),
                            new TextEndStreamPart("recovered-text"),
                            new ReasoningStartStreamPart("recovered-reasoning"),
                            new ReasoningDeltaStreamPart(
                                "recovered-reasoning",
                                "recovered reasoning"
                            ),
                            new ReasoningEndStreamPart("recovered-reasoning"),
                            StreamTextTransformTestSupport.Finish(),
                        ]
                )
        );

        var result = RetryClient().StreamTextAsync(RecoveringOptions(model));

        UIMessage? last = null;
        await foreach (
            var message in UIMessageStreamConverter.ReadUIMessageStream(
                new ReadUIMessageStreamOptions(result.ToUIMessageStream())
            )
        )
        {
            last = message;
        }

        var parts = last!.Parts;
        Assert.Equal(5, parts.Count);
        Assert.IsType<StepStartUIPart>(parts[0]);
        var failedText = Assert.IsType<TextUIPart>(parts[1]);
        Assert.Equal("partial text", failedText.Text);
        Assert.Equal("done", failedText.State);
        var failedReasoning = Assert.IsType<ReasoningUIPart>(parts[2]);
        Assert.Equal("failed-reasoning", failedReasoning.Id);
        Assert.Equal("partial reasoning", failedReasoning.Text);
        Assert.Equal("done", failedReasoning.State);
        var recoveredText = Assert.IsType<TextUIPart>(parts[3]);
        Assert.Equal("recovered text", recoveredText.Text);
        Assert.Equal("done", recoveredText.State);
        var recoveredReasoning = Assert.IsType<ReasoningUIPart>(parts[4]);
        Assert.Equal("recovered-reasoning", recoveredReasoning.Id);
        Assert.Equal("recovered reasoning", recoveredReasoning.Text);
        Assert.Equal("done", recoveredReasoning.State);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should stream tool parts incrementally when recovery is not configured",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_stream_tool_parts_incrementally_when_recovery_is_not_configured()
    {
        await AssertToolPartsStreamIncrementallyAsync(onError: false);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should stream tool parts incrementally for an existing onError observer",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_stream_tool_parts_incrementally_for_an_existing_onError_observer()
    {
        await AssertToolPartsStreamIncrementallyAsync(onError: true);
    }

    private static async Task AssertToolPartsStreamIncrementallyAsync(bool onError)
    {
        var provider = Channel.CreateUnbounded<LanguageModelStreamPart>();
        var model = new MockLanguageModel(
            (_, cancellationToken) =>
                Task.FromResult(
                    new LanguageModelStreamResult(
                        provider.Reader.ReadAllAsync(cancellationToken),
                        null,
                        null
                    )
                )
        );
        var options = new StreamTextOptions
        {
            Model = model,
            Prompt = "test-input",
            Tools =
            [
                Tool.Function(
                    "tool1",
                    null,
                    "{\"type\":\"object\",\"properties\":{\"value\":{\"type\":\"string\"}},\"required\":[\"value\"]}",
                    null
                ),
            ],
        };
        if (onError)
        {
            options.OnError = (_, _) => Task.CompletedTask;
        }

        var result = RetryClient().StreamTextAsync(options);
        await using var reader = result.Stream().GetAsyncEnumerator();

        async Task<TextStreamPart> ReadUntilAsync(string type)
        {
            while (true)
            {
                var next = reader.MoveNextAsync().AsTask();
                if (await Task.WhenAny(next, Task.Delay(5000)) != next)
                {
                    throw new TimeoutException($"Timed out waiting for {type}");
                }

                if (!await next || reader.Current.Type == type)
                {
                    return reader.Current;
                }
            }
        }

        await provider.Writer.WriteAsync(new ToolInputStartStreamPart("tool-call-1", "tool1"));
        var start = Assert.IsType<ToolInputStartPart>(await ReadUntilAsync("tool-input-start"));
        Assert.Equal("tool-call-1", start.Id);
        Assert.Equal("tool1", start.ToolName);
        Assert.False(start.Dynamic);

        await provider.Writer.WriteAsync(
            new ToolCallStreamPart("tool-call-1", "tool1", "{\"value\":\"test\"}")
        );
        var call = Assert.IsType<ToolCallPart>(await ReadUntilAsync("tool-call"));
        Assert.Equal("tool-call-1", call.ToolCall.ToolCallId);
        Assert.Equal("tool1", call.ToolCall.ToolName);
        using var input = JsonDocument.Parse(call.ToolCall.ArgumentsJson);
        Assert.Equal("test", input.RootElement.GetProperty("value").GetString());

        await provider.Writer.WriteAsync(
            new FinishStreamPart(
                FinishReason.ToolCalls,
                StreamTextTransformTestSupport.TestUsage,
                "tool-calls"
            )
        );
        provider.Writer.Complete();

        while (await reader.MoveNextAsync()) { }
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should preserve onChunk before onError ordering when retries are disabled",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_preserve_onChunk_before_onError_ordering_when_retries_are_disabled()
    {
        var order = new List<string>();
        var model = new StreamTextTransformTestSupport.CallsModel(
            (_, _) => new StreamTextTransformTestSupport.CallScript([ProviderError()])
        );

        var result = RetryClient()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = model,
                    Prompt = "test-input",
                    OnChunk = (chunk, _) =>
                    {
                        if (chunk.Chunk is ErrorPart)
                        {
                            order.Add("onChunk");
                        }

                        return Task.CompletedTask;
                    },
                    OnError = (_, _) =>
                    {
                        order.Add("onError");
                        return Task.CompletedTask;
                    },
                }
            );

        await result.ConsumeStreamAsync();

        Assert.Equal(["onChunk", "onError"], order);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should emit the final error after stream retries are exhausted",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_emit_the_final_error_after_stream_retries_are_exhausted()
    {
        var errors = 0;
        var model = new StreamTextTransformTestSupport.CallsModel(
            (call, _) =>
                new StreamTextTransformTestSupport.CallScript([
                    ProviderError($"provider error {call + 1}"),
                ])
        );
        var options = RecoveringOptions(model);
        options.OnError = (_, _) =>
        {
            errors++;
            return Task.CompletedTask;
        };

        var result = RetryClient().StreamTextAsync(options);

        var parts = new List<TextStreamPart>();
        await foreach (var part in result.Stream())
        {
            parts.Add(part);
        }

        Assert.Equal(2, model.CallCount);
        Assert.Equal(2, errors);
        Assert.Contains(parts.OfType<ErrorPart>(), part =>
            part.Error?.Message == "provider error 2"
        );
        Assert.Equal(FinishReason.Error, await result.FinishReason);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should emit a normal terminal error when a recovery call fails to start",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_emit_a_normal_terminal_error_when_a_recovery_call_fails_to_start()
    {
        var calls = 0;
        var errors = new List<Exception>();
        GenerateTextEndEvent? finished = null;
        var model = new MockLanguageModel(
            (_, cancellationToken) =>
            {
                if (Interlocked.Increment(ref calls) == 1)
                {
                    return Task.FromResult(
                        new LanguageModelStreamResult(
                            SteeringTestModel.ToAsync(
                                [
                                    new TextStartStreamPart("failed-text"),
                                    new TextDeltaStreamPart("failed-text", "partial"),
                                    new ToolCallStreamPart("failed-tool-call", "tool1", "{}"),
                                    ProviderError(),
                                ],
                                cancellationToken
                            ),
                            null,
                            null
                        )
                    );
                }

                throw new InvalidOperationException("recovery startup error");
            }
        );

        var result = RetryClient()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = model,
                    Prompt = "test-input",
                    Tools = [EmptyTool((_, _) => Task.FromResult(string.Empty))],
                    MaxRetries = 0,
                    StreamRetries = 1,
                    OnError = (error, _) =>
                    {
                        errors.Add(error);
                        return Task.CompletedTask;
                    },
                    OnEnd = (finish, _) =>
                    {
                        finished = finish;
                        return Task.CompletedTask;
                    },
                }
            );

        var parts = new List<TextStreamPart>();
        await foreach (var part in result.Stream())
        {
            parts.Add(part);
        }

        Assert.Equal(2, calls);
        Assert.Contains(parts.OfType<ErrorPart>(), part =>
            part.Error?.Message == "recovery startup error"
        );
        Assert.DoesNotContain(parts.OfType<ToolCallPart>(), part =>
            part.ToolCall.ToolCallId == "failed-tool-call"
        );
        Assert.Equal(2, errors.Count);
        Assert.Equal("provider error", errors[0].Message);
        Assert.Equal("recovery startup error", errors[1].Message);
        Assert.NotNull(finished);
        Assert.Equal(FinishReason.Error, finished!.FinishReason);
        Assert.Equal("partial", finished.Text);
        Assert.Empty(finished.ToolCalls);
        Assert.Empty(finished.ToolResults);
        Assert.Equal(FinishReason.Error, await result.FinishReason);
        Assert.Equal("partial", await result.Text);
        Assert.Empty((await result.FinalStep).ToolCalls);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should reject invalid streamRetries values",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_reject_invalid_streamRetries_values()
    {
        var error = Assert.Throws<InvalidArgumentException>(() =>
            RetryClient()
                .StreamTextAsync(
                    new StreamTextOptions
                    {
                        Model = StreamTextTransformTestSupport.CreateTestModel(),
                        Prompt = "test-input",
                        StreamRetries = -1,
                    }
                )
        );

        Assert.Contains("streamRetries must be >= 0", error.Message);
    }

    private sealed class MockLanguageModel(
        Func<LanguageModelCallOptions, CancellationToken, Task<LanguageModelStreamResult>> doStream
    ) : ILanguageModel
    {
        public IReadOnlyDictionary<string, string> SupportedUrls =>
            Vercel.AI.ProviderUtils.UrlSupport.None;

        public string SpecificationVersion => "V4";

        public string Provider => "test";

        public string ModelId => "mock-model-id";

        public Task<LanguageModelGenerateResult> DoGenerateAsync(
            LanguageModelCallOptions options,
            CancellationToken cancellationToken
        )
        {
            throw new NotSupportedException();
        }

        public Task<LanguageModelStreamResult> DoStreamAsync(
            LanguageModelCallOptions options,
            CancellationToken cancellationToken
        )
        {
            return doStream(options, cancellationToken);
        }
    }
}
