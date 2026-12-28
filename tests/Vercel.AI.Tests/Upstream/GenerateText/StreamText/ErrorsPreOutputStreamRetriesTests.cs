// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Prompt;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream.GenerateTextSteering;
using Vercel.AI.Util;
using static Vercel.AI.Tests.Upstream.StreamText.StreamTextTransformTestSupport;

namespace Vercel.AI.Tests.Upstream.GenerateText.StreamText;

/// <summary>
/// Port of <c>stream-text.test.ts</c> &gt; <c>streamText &gt; errors &gt; pre-output stream retries</c>.
/// </summary>
[Collection(FakeClock.Collection)]
public sealed class ErrorsPreOutputStreamRetriesTests
{
    private const string Prefix =
        "packages/ai/src/generate-text/stream-text.test.ts::streamText > errors > pre-output stream retries::";

    private const string Commit = "8f41d40f2be8e3c7ed0471dd7b712d4cc676d419";

    private static readonly Dictionary<string, string> ZeroRetryAfter = new()
    {
        ["retry-after-ms"] = "0",
    };

    public static TheoryData<string> OutputPartNames =>
        new()
        {
            "text-start",
            "text-delta",
            "reasoning-delta",
            "tool-input-start",
            "source",
            "file",
            "custom",
        };

    [Theory]
    [MemberData(nameof(OutputPartNames))]
    [UpstreamTest(
        Prefix + "should not replace an attempt that already forwarded a %s part",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Should_not_replace_an_attempt_that_already_forwarded_a_part(string name)
    {
        LanguageModelStreamPart part = name switch
        {
            "text-start" => new TextStartStreamPart("part-1"),
            "text-delta" => new TextDeltaStreamPart("part-1", "partial"),
            "reasoning-delta" => new ReasoningDeltaStreamPart("r1", "x"),
            "tool-input-start" => new ToolInputStartStreamPart("call-1", "tool1"),
            "source" => new SourceStreamPart("source-1", "https://example.com", null),
            "file" => new FileStreamPart([1], "image/png"),
            "custom" => new CustomStreamPart("test.kind"),
            _ => throw new ArgumentOutOfRangeException(nameof(name)),
        };
        var errors = new List<Exception>();
        var model = new CallsModel(
            (call, _) =>
                call == 0
                    ? new CallScript([part, RetryableStreamError()], Headers: ZeroRetryAfter)
                    : new CallScript(HealthyStream())
        );

        var result = Client(model, errors, maxRetries: 2);
        var parts = await ReadAsync(result);

        Assert.Equal(1, model.CallCount);
        Assert.Single(errors);
        Assert.Contains(parts, current => current.Type == "error");
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should replace an attempt that only forwarded pings",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Should_replace_an_attempt_that_only_forwarded_pings()
    {
        var model = new CallsModel(
            (call, _) =>
                call == 0
                    ? new CallScript(
                        [
                            new StreamStartStreamPart([]),
                            new PingStreamPart(),
                            RetryableStreamError(),
                        ],
                        Headers: ZeroRetryAfter
                    )
                    : new CallScript(HealthyStream())
        );

        var result = Client(model, maxRetries: 2);

        Assert.Equal("recovered", await result.Text);
        Assert.Equal(2, model.CallCount);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should replace an attempt that only forwarded raw chunks and keep the raw chunks of both attempts",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Should_replace_an_attempt_that_only_forwarded_raw_chunks_and_keep_the_raw_chunks_of_both_attempts()
    {
        var model = new CallsModel(
            (call, _) =>
                new CallScript(
                    call == 0
                        ?
                        [
                            new StreamStartStreamPart([]),
                            new RawStreamPart("""{"attempt":1}"""),
                            RetryableStreamError(),
                        ]
                        :
                        [
                            new StreamStartStreamPart([]),
                            new RawStreamPart("""{"attempt":2}"""),
                            .. HealthyStream(),
                        ],
                    Headers: ZeroRetryAfter
                )
        );

        var result = Client(model, maxRetries: 2, rawChunks: true);
        var parts = await ReadAsync(result);

        Assert.Equal(2, model.CallCount);
        Assert.Equal("recovered", await result.Text);
        // raw chunks are observations of the provider stream, one per attempt:
        Assert.Equal(
            ["""{"attempt":1}""", """{"attempt":2}"""],
            parts.OfType<RawPart>().Select(part => part.RawValue.GetRawText())
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should retry a retryable APICallError received in the stream",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Should_retry_a_retryable_APICallError_received_in_the_stream()
    {
        var model = new CallsModel(
            (call, _) =>
                call == 0
                    ? new CallScript(
                        [
                            new ErrorStreamPart(
                                new ApiException(
                                    "Overloaded",
                                    "https://api.test.com",
                                    new { },
                                    statusCode: 503,
                                    isRetryable: true
                                )
                            ),
                        ],
                        Headers: ZeroRetryAfter
                    )
                    : new CallScript(HealthyStream())
        );

        var result = Client(model, maxRetries: 2);

        Assert.Equal("recovered", await result.Text);
        Assert.Equal(2, model.CallCount);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should keep the consumer stream shape, response metadata, and callbacks of the recovered attempt",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Should_keep_the_consumer_stream_shape_response_metadata_and_callbacks_of_the_recovered_attempt()
    {
        var errors = new List<Exception>();
        var stepErrors = 0;
        var stepStarts = 0;
        var errorChunks = 0;
        var model = new CallsModel(
            (call, _) =>
                call == 0
                    ? new CallScript(
                        [
                            new StreamStartStreamPart([]),
                            new ResponseMetadataStreamPart(
                                "failed-id",
                                "failed-model",
                                DateTimeOffset.FromUnixTimeMilliseconds(1)
                            ),
                            RetryableStreamError(),
                        ],
                        Headers: ZeroRetryAfter
                    )
                    : new CallScript(
                        [
                            new StreamStartStreamPart([]),
                            new ResponseMetadataStreamPart(
                                "recovered-id",
                                "recovered-model",
                                DateTimeOffset.FromUnixTimeMilliseconds(2)
                            ),
                            .. HealthyStream(),
                        ],
                        Headers: ZeroRetryAfter
                    )
        );

        var result = SteeringTestSupport
            .Client()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = model,
                    Prompt = "test-input",
                    MaxRetries = 2,
                    OnChunk = (@event, _) =>
                    {
                        if (@event.Chunk.Type == "error")
                        {
                            errorChunks++;
                        }

                        return Task.CompletedTask;
                    },
                    OnError = (error, _) =>
                    {
                        errors.Add(error);
                        return Task.CompletedTask;
                    },
                    OnStepError = (_, _) =>
                    {
                        stepErrors++;
                        return Task.CompletedTask;
                    },
                    OnStepStart = (_, _) =>
                    {
                        stepStarts++;
                        return Task.CompletedTask;
                    },
                }
            );
        var parts = await ReadAsync(result);

        Assert.Equal(
            [
                "start",
                "start-step",
                "text-start",
                "text-delta",
                "text-end",
                "finish-step",
                "finish",
            ],
            parts.Select(part => part.Type)
        );
        Assert.Equal("recovered", await result.Text);
        Assert.Single(await result.Steps);

        var step = await result.FinalStep;
        Assert.Equal("recovered-id", step.Response.Id);
        Assert.Equal("recovered-model", step.Response.ModelId);
        Assert.Equal(DateTimeOffset.FromUnixTimeMilliseconds(2), step.Response.Timestamp);
        Assert.Equal(3, step.Usage.InputTokens);
        Assert.Equal(10, step.Usage.OutputTokens);
        Assert.Equal(13, step.Usage.TotalTokens);

        // the discarded attempt is not reported to any callback:
        Assert.Equal(1, stepStarts);
        Assert.Empty(errors);
        Assert.Equal(0, stepErrors);
        Assert.Equal(0, errorChunks);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should report the last error once when the pre-output retries are exhausted",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Should_report_the_last_error_once_when_the_pre_output_retries_are_exhausted()
    {
        var errors = new List<Exception>();
        var errorChunks = 0;
        var model = new CallsModel(
            (_, _) =>
                new CallScript(
                    [new StreamStartStreamPart([]), RetryableStreamError()],
                    Headers: ZeroRetryAfter
                )
        );

        var result = SteeringTestSupport
            .Client()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = model,
                    Prompt = "test-input",
                    MaxRetries = 1,
                    OnChunk = (@event, _) =>
                    {
                        if (@event.Chunk.Type == "error")
                        {
                            errorChunks++;
                        }

                        return Task.CompletedTask;
                    },
                    OnError = (error, _) =>
                    {
                        errors.Add(error);
                        return Task.CompletedTask;
                    },
                }
            );
        var parts = await ReadAsync(result);

        Assert.Equal(2, model.CallCount);
        Assert.Single(parts, part => part.Type == "error");
        var error = Assert.Single(errors);
        Assert.IsType<Vercel.AI.Util.StreamProviderError>(error);
        Assert.Equal(1, errorChunks);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should retry a pre-output stream error by default when maxRetries is not set",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Should_retry_a_pre_output_stream_error_by_default_when_maxRetries_is_not_set()
    {
        var model = new CallsModel(
            (call, _) =>
                call == 0
                    ? new CallScript(
                        [new StreamStartStreamPart([]), RetryableStreamError()],
                        Headers: ZeroRetryAfter
                    )
                    : new CallScript(HealthyStream())
        );

        var result = Client(model, maxRetries: null);

        Assert.Equal("recovered", await result.Text);
        Assert.Equal(2, model.CallCount);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should use the retry-after-ms header of the failing attempt for the retry delay",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Should_use_the_retry_after_ms_header_of_the_failing_attempt_for_the_retry_delay()
    {
        var clock = new FakeClock();
        var model = new CallsModel(
            (call, _) =>
                call == 0
                    ? new CallScript(
                        [new StreamStartStreamPart([]), RetryableStreamError()],
                        Headers: new() { ["retry-after-ms"] = "1500" }
                    )
                    : new CallScript(HealthyStream())
        );

        var result = Client(model, maxRetries: 2, clock: clock);
        var textTask = result.Text;

        // let the first call fail and start its retry wait before the clock moves
        while (model.CallCount < 1)
        {
            await Task.Delay(10);
        }

        await clock.AdvanceAsync(0);
        await clock.AdvanceAsync(1499);
        Assert.Equal(1, model.CallCount);

        await clock.AdvanceAsync(1);
        Assert.Equal(2, model.CallCount);
        Assert.Equal("recovered", await textTask.WaitAsync(TimeSpan.FromSeconds(10)));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should keep wrapping exhausted request retries in a RetryError",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Should_keep_wrapping_exhausted_request_retries_in_a_RetryError()
    {
        var errors = new List<Exception>();
        var model = new CallsModel(
            (_, _) => throw RequestError("transient request error", ZeroRetryAfter)
        );

        var result = Client(model, errors, maxRetries: 2);
        var parts = await ReadAsync(result);
        var errorPart = Assert.Single(parts.OfType<ErrorPart>());

        Assert.Equal(3, model.CallCount);
        var retryError = Assert.IsType<RetryError>(errorPart.Error);
        Assert.Equal(RetryErrorReason.MaxRetriesExceeded, retryError.Reason);
        Assert.NotEmpty(retryError.Errors);
        Assert.Single(errors);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should surface the last request failure unwrapped when pre-output retries used the whole budget",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Should_surface_the_last_request_failure_unwrapped_when_pre_output_retries_used_the_whole_budget()
    {
        var errors = new List<Exception>();
        var requestError = RequestError("transient request error");
        var model = new CallsModel(
            (call, _) =>
                call < 2
                    ? new CallScript(
                        [new StreamStartStreamPart([]), RetryableStreamError()],
                        Headers: ZeroRetryAfter
                    )
                    : throw requestError
        );

        var result = Client(model, errors, maxRetries: 2);
        var parts = await ReadAsync(result);
        var errorPart = Assert.Single(parts.OfType<ErrorPart>());

        // the step has no retries left, so the failing call reports its own
        // error, like a call made with `maxRetries: 0`:
        Assert.Equal(3, model.CallCount);
        Assert.Same(requestError, errorPart.Error);
        Assert.Single(errors);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should bound request-level and pre-output stream retries to maxRetries together",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Should_bound_request_level_and_pre_output_stream_retries_to_maxRetries_together()
    {
        var model = new CallsModel(
            (call, _) =>
                call == 0
                    ? throw RequestError("transient request error", ZeroRetryAfter)
                    : new CallScript(
                        [new StreamStartStreamPart([]), RetryableStreamError()],
                        Headers: ZeroRetryAfter
                    )
        );

        var result = Client(model, new List<Exception>(), maxRetries: 1);
        await result.ConsumeStreamAsync();

        Assert.Equal(2, model.CallCount);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should stop a pending retry delay when the call is aborted",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Should_stop_a_pending_retry_delay_when_the_call_is_aborted()
    {
        var abortController = new AbortController();
        var model = new CallsModel(
            (_, _) =>
                new CallScript(
                    [new StreamStartStreamPart([]), RetryableStreamError()],
                    // a long retry-after keeps the retry waiting until the abort
                    Headers: new() { ["retry-after-ms"] = "10000" }
                )
        );

        var result = SteeringTestSupport
            .Client()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = model,
                    Prompt = "test-input",
                    MaxRetries = 2,
                    AbortSignal = abortController.Signal,
                }
            );

        var partsTask = ReadAsync(result);
        _ = Task.Delay(50).ContinueWith(_ => abortController.Abort(), TaskScheduler.Default);
        var parts = await partsTask.WaitAsync(TimeSpan.FromSeconds(10));

        Assert.Equal(1, model.CallCount);
        // the abort ends the run while the retry is still waiting:
        Assert.Equal(["start", "abort"], parts.Select(part => part.Type));
    }

    private static ErrorStreamPart RetryableStreamError() =>
        new(
            new ProviderStreamError(
                "Overloaded",
                new { message = "Overloaded" },
                code: "server_is_overloaded",
                statusCode: 503,
                isRetryable: true
            )
        );

    private static ApiException RequestError(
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

    private static LanguageModelStreamPart[] HealthyStream() =>
        [
            new TextStartStreamPart("1"),
            new TextDeltaStreamPart("1", "recovered"),
            new TextEndStreamPart("1"),
            Finish(),
        ];

    private static StreamTextResult Client(
        CallsModel model,
        List<Exception>? errors = null,
        int? maxRetries = 2,
        bool rawChunks = false,
        FakeClock? clock = null
    ) =>
        SteeringTestSupport
            .Client()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = model,
                    Prompt = "test-input",
                    MaxRetries = maxRetries,
                    Include = rawChunks ? new StreamTextInclude { RawChunks = true } : null,
                    ScheduleTimeout = clock == null ? null : clock.Schedule,
                    OnError =
                        errors == null
                            ? null
                            : (error, _) =>
                            {
                                errors.Add(error);
                                return Task.CompletedTask;
                            },
                }
            );

    private static async Task<List<TextStreamPart>> ReadAsync(StreamTextResult result)
    {
        var parts = new List<TextStreamPart>();
        await foreach (var part in result.Stream())
        {
            parts.Add(part);
        }

        return parts;
    }
}
