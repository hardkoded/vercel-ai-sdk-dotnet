// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Diagnostics;
using Vercel.AI.OpenTelemetry;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Tests.Upstream.OpenTelemetry.RecordSpan;

/// <summary>Port of <c>record-span.test.ts</c> &gt; <c>recordErrorOnSpan</c>.</summary>
public sealed class RecordErrorOnSpanTests
{
    [Fact]
    [UpstreamTest(
        "packages/otel/src/record-span.test.ts::recordErrorOnSpan::should record exception for Error instances",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Record_error_records_an_exception_event_for_an_error()
    {
        using var probe = new Probe();
        var error = new InvalidOperationException("Test error");

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            TelemetrySpan.RecordAsync<string>(
                "test-span",
                activity =>
                {
                    TelemetrySpan.RecordError(activity!, error);
                    throw error;
                },
                activitySource: probe.Source
            )
        );

        Assert.Equal(ActivityStatusCode.Error, probe.Stopped!.Status);
        Assert.Equal("Test error", probe.Stopped.StatusDescription);
        Assert.Equal(2, probe.Stopped.Events.Count());
        Assert.All(probe.Stopped.Events, item => Assert.Equal("exception", item.Name));
    }

    [Fact]
    [UpstreamTest(
        "packages/otel/src/record-span.test.ts::recordErrorOnSpan::should set error status for non-Error exceptions",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Record_error_sets_status_without_a_message_for_a_non_exception()
    {
        using var probe = new Probe();
        var activity = probe.Source.StartActivity("test-span");
        Assert.NotNull(activity);

        TelemetrySpan.RecordError(activity!, "string error");

        Assert.Equal(ActivityStatusCode.Error, activity.Status);
        Assert.True(string.IsNullOrEmpty(activity.StatusDescription));
        Assert.Empty(activity.Events);
    }

    [Fact]
    [UpstreamTest(
        "packages/otel/src/record-span.test.ts::recordErrorOnSpan::should record the HTTP status code from an API call error",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Record_error_sets_the_http_status_from_an_api_exception()
    {
        using var probe = new Probe();
        var activity = probe.Source.StartActivity("test-span");
        Assert.NotNull(activity);

        TelemetrySpan.RecordError(activity!, new BadRequestException("Bad request", null));

        Assert.Equal(400, activity.GetTagItem("http.response.status_code"));
        Assert.Equal(ActivityStatusCode.Error, activity.Status);
        Assert.Equal("Bad request", activity.StatusDescription);
    }

    [Fact]
    [UpstreamTest(
        "packages/otel/src/record-span.test.ts::recordErrorOnSpan::should record the HTTP status code from the last retry error",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Record_error_sets_the_http_status_from_the_last_retry_error()
    {
        using var probe = new Probe();
        var activity = probe.Source.StartActivity("test-span");
        Assert.NotNull(activity);

        TelemetrySpan.RecordError(
            activity!,
            new RetryException(
                "Retries exhausted",
                RetryErrorReason.MaxRetriesExceeded,
                [new ApiException("Too many requests", 429, null)]
            )
        );

        Assert.Equal(429, activity.GetTagItem("http.response.status_code"));
    }

    private sealed class Probe : IDisposable
    {
        private readonly ActivityListener _listener;
        private readonly string _name = "Vercel.AI.Tests.Probe." + Guid.NewGuid().ToString("N");

        public Probe()
        {
            Source = new ActivitySource(_name);
            _listener = new ActivityListener
            {
                ShouldListenTo = source => source.Name == _name,
                Sample = (ref ActivityCreationOptions<ActivityContext> _) =>
                    ActivitySamplingResult.AllDataAndRecorded,
                SampleUsingParentId = (ref ActivityCreationOptions<string> _) =>
                    ActivitySamplingResult.AllDataAndRecorded,
                ActivityStopped = activity => Stopped = activity,
            };
            ActivitySource.AddActivityListener(_listener);
        }

        public ActivitySource Source { get; }

        public Activity? Stopped { get; private set; }

        public void Dispose()
        {
            _listener.Dispose();
            Source.Dispose();
        }
    }
}
