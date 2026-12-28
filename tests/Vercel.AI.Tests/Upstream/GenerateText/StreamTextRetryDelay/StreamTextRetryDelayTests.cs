// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream.GenerateText;
using Vercel.AI.Util;
using static Vercel.AI.Tests.Upstream.GenerateText.OptionsTimeoutSupport;

namespace Vercel.AI.Tests.StreamTextRetryDelay;

/// <summary>
/// Port of <c>stream-text-retry-delay.test.ts</c> &gt; <c>streamText retry delay</c>.
/// The tests use a fake clock, like upstream's fake timers, set to 2026-01-01T00:00:00Z.
/// </summary>
[Collection(FakeClock.Collection)]
public sealed class StreamTextRetryDelayTests
{
    private const string Prefix =
        "packages/ai/src/generate-text/stream-text-retry-delay.test.ts::streamText retry delay::";

    private static readonly DateTimeOffset StartTime = new(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);

    private static LanguageModelStreamPart[] SuccessParts()
    {
        return
        [
            new TextStartStreamPart("text"),
            new TextDeltaStreamPart("text", "hello"),
            new TextEndStreamPart("text"),
            new FinishStreamPart(FinishReason.Stop, new LanguageModelUsage(1, 1, 2), "stop"),
        ];
    }

    // Maps to createRecoveringModel: the first calls fail with an error part, the next call streams "hello".
    private static (DelegateModel Model, List<long> Calls) CreateRecoveringModel(
        FakeClock clock,
        int failures = 1,
        IReadOnlyDictionary<string, string>? headers = null,
        Exception? error = null
    )
    {
        var calls = new List<long>();
        var model = new DelegateModel
        {
            Stream = (_, _) =>
            {
                calls.Add(clock.Now);
                LanguageModelStreamPart[] parts =
                    calls.Count <= failures
                        ?
                        [
                            error == null
                                ? new ErrorStreamPart("temporarily overloaded")
                                : new ErrorStreamPart(error),
                        ]
                        : SuccessParts();
                return Task.FromResult(
                    new LanguageModelStreamResult(
                        Yield(parts),
                        null,
                        new LanguageModelStreamResponse(headers)
                    )
                );
            },
        };
        return (model, calls);
    }

    private static StreamTextOptions Options(
        DelegateModel model,
        FakeClock clock,
        int streamRetries
    )
    {
        return new StreamTextOptions
        {
            Model = model,
            Prompt = "test",
            StreamRetries = streamRetries,
            ScheduleTimeout = clock.Schedule,
            CurrentDate = () => StartTime.AddMilliseconds(clock.Now),
            OnError = (_, _) => Task.CompletedTask,
        };
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should back off for 2s then 4s before recovering from an overload",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_back_off_for_2s_then_4s_before_recovering_from_an_overload()
    {
        var clock = new FakeClock();
        var (model, calls) = CreateRecoveringModel(clock, failures: 2);
        var result = Client().StreamTextAsync(Options(model, clock, 3));
        var consuming = result.ConsumeStreamAsync();

        await clock.AdvanceAsync(1999);
        Assert.Single(calls);
        await clock.AdvanceAsync(1);
        Assert.Equal(2, calls.Count);
        await clock.AdvanceAsync(3999);
        Assert.Equal(2, calls.Count);
        await clock.AdvanceAsync(1);
        await consuming.WaitAsync(SettleTimeout);

        Assert.Equal(new long[] { 0, 2000, 6000 }, calls.Select(time => time - calls[0]));
        Assert.Equal("hello", await result.Text);
    }

    public static TheoryData<Dictionary<string, string>, int> ResponseHeaders =>
        new()
        {
            {
                new() { ["retry-after"] = "1" },
                1000
            },
            {
                new() { ["retry-after-ms"] = "125" },
                125
            },
            {
                new() { ["Retry-After"] = "1" },
                1000
            },
            {
                new() { ["retry-after"] = "Thu, 01 Jan 2026 00:00:01 GMT" },
                1000
            },
            {
                new() { ["Retry-After-Ms"] = "125", ["retry-after"] = "1" },
                125
            },
            {
                new() { ["retry-after"] = "invalid" },
                2000
            },
            {
                new() { ["retry-after-ms"] = "-1" },
                2000
            },
            {
                new() { ["retry-after"] = "60" },
                2000
            },
        };

    [Theory]
    [MemberData(nameof(ResponseHeaders))]
    [UpstreamTest(
        Prefix + "should respect response headers $headers",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_respect_response_headers(
        Dictionary<string, string> headers,
        int expectedDelay
    )
    {
        var clock = new FakeClock();
        var (model, calls) = CreateRecoveringModel(clock, headers: headers);
        var result = Client().StreamTextAsync(Options(model, clock, 1));
        var consuming = result.ConsumeStreamAsync();

        await clock.AdvanceAsync(expectedDelay - 1);
        Assert.Single(calls);
        await clock.AdvanceAsync(1);
        await consuming.WaitAsync(SettleTimeout);

        Assert.Equal(expectedDelay, calls[1] - calls[0]);
        Assert.Equal("hello", await result.Text);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should prefer error response headers over stream response headers",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_prefer_error_response_headers_over_stream_response_headers()
    {
        var clock = new FakeClock();
        var (model, calls) = CreateRecoveringModel(
            clock,
            headers: new Dictionary<string, string> { ["retry-after"] = "1" },
            error: new ApiException(
                "overloaded",
                "https://example.com",
                new { },
                503,
                new Dictionary<string, string> { ["Retry-After-Ms"] = "100" }
            )
        );
        var result = Client().StreamTextAsync(Options(model, clock, 1));
        var consuming = result.ConsumeStreamAsync();

        await clock.AdvanceAsync(100);
        await consuming.WaitAsync(SettleTimeout);

        Assert.Equal(100, calls[1] - calls[0]);
        Assert.Equal("hello", await result.Text);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should wait until onError completes before delaying callback-directed retries",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_wait_until_onError_completes_before_delaying_callback_directed_retries()
    {
        var clock = new FakeClock();
        var (model, calls) = CreateRecoveringModel(clock);
        var options = Options(model, clock, 0);
        options.OnError = null;
        options.OnErrorRetry = async (_, token) =>
        {
            await clock.DelayAsync(500, token: token);
            return new StreamTextOnErrorResult { Retry = true };
        };
        var result = Client().StreamTextAsync(options);
        var consuming = result.ConsumeStreamAsync();

        await clock.AdvanceAsync(2499);
        Assert.Single(calls);
        await clock.AdvanceAsync(1);
        await consuming.WaitAsync(SettleTimeout);

        Assert.Equal(2500, calls[1] - calls[0]);
        Assert.Equal("hello", await result.Text);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should abort the retry wait without calling the provider again",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_abort_the_retry_wait_without_calling_the_provider_again()
    {
        var clock = new FakeClock();
        var (model, calls) = CreateRecoveringModel(clock);
        var abortController = new AbortController();
        var aborts = 0;
        var options = Options(model, clock, 1);
        options.AbortSignal = abortController.Signal;
        options.OnAbort = (_, _) =>
        {
            Interlocked.Increment(ref aborts);
            return Task.CompletedTask;
        };
        var result = Client().StreamTextAsync(options);
        var consuming = result.ConsumeStreamAsync();

        await clock.AdvanceAsync(100);
        abortController.Abort();
        await consuming.WaitAsync(SettleTimeout);
        await clock.AdvanceAsync(10000);

        Assert.Single(calls);
        Assert.Equal(1, aborts);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should cancel the retry wait when the consumer cancels the stream",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_cancel_the_retry_wait_when_the_consumer_cancels_the_stream()
    {
        var clock = new FakeClock();
        var (model, calls) = CreateRecoveringModel(clock);
        var result = Client().StreamTextLowMemoryAsync(Options(model, clock, 1));
        await using var reader = result.Stream().GetAsyncEnumerator();
        await reader.MoveNextAsync();

        await clock.AdvanceAsync(100);
        await reader.DisposeAsync();
        await clock.AdvanceAsync(10000);

        Assert.Single(calls);
    }
}
