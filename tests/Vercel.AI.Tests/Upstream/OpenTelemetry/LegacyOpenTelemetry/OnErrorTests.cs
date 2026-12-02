// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.Upstream.OpenTelemetry.LegacyOpenTelemetry.LegacyOpenTelemetrySupport;

namespace Vercel.AI.Tests.Upstream.OpenTelemetry.LegacyOpenTelemetry;

/// <summary>Port of <c>legacy-open-telemetry.test.ts</c> &gt; <c>LegacyOpenTelemetry</c> &gt; <c>onError</c>.</summary>
public sealed class OnErrorTests
{
    private const string Test =
        "packages/otel/src/legacy-open-telemetry.test.ts::LegacyOpenTelemetry > onError::";

    [Fact]
    [UpstreamTest(
        Test + "records error on root span and ends it",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Records_error_on_root_span_and_ends_it()
    {
        using var tracer = new MockTracer();
        var integration = Create(tracer);
        var callId = NextCallId();

        await integration.OnStart!(MakeOnStartEvent(callId), default);
        await integration.OnStepStart!(MakeStepStartEvent(callId), default);

        await integration.OnError!(
            new TelemetryErrorEvent(callId, new Exception("something went wrong")),
            default
        );

        var rootSpan = tracer.Spans[0];
        var exception = Assert.Single(rootSpan.Activity.Events, e => e.Name == "exception");
        // name: 'Error' of the JavaScript error is the exception type of the .NET one.
        Assert.Equal(
            "System.Exception",
            exception.Tags.Single(tag => tag.Key == "exception.type").Value
        );
        Assert.Equal(
            "something went wrong",
            exception.Tags.Single(tag => tag.Key == "exception.message").Value
        );
        Assert.Equal(ActivityStatusCode.Error, rootSpan.Activity.Status);
        Assert.Equal("something went wrong", rootSpan.Activity.StatusDescription);
        Assert.True(rootSpan.Ended);
    }

    [Fact]
    [UpstreamTest(
        Test + "records error on step span and ends it when active",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Records_error_on_step_span_and_ends_it_when_active()
    {
        using var tracer = new MockTracer();
        var integration = Create(tracer);
        var callId = NextCallId();

        await integration.OnStart!(MakeOnStartEvent(callId), default);
        await integration.OnStepStart!(MakeStepStartEvent(callId), default);

        await integration.OnError!(
            new TelemetryErrorEvent(callId, new Exception("step error")),
            default
        );

        var stepSpan = tracer.Spans[1];
        Assert.Equal(1, stepSpan.ExceptionCount);
        Assert.True(stepSpan.Ended);
    }

    [Fact]
    [UpstreamTest(
        Test + "handles non-Error objects",
        Coverage = UpstreamCoverage.Partial,
        Note = "TelemetryErrorEvent.Error is an Exception, so a plain string error cannot be passed; the test passes an exception with the same message."
    )]
    public async Task Handles_non_Error_objects()
    {
        using var tracer = new MockTracer();
        var integration = Create(tracer);
        var callId = NextCallId();

        await integration.OnStart!(MakeOnStartEvent(callId), default);

        await integration.OnError!(
            new TelemetryErrorEvent(callId, new Exception("string error")),
            default
        );

        var rootSpan = tracer.Spans[0];
        Assert.Equal(ActivityStatusCode.Error, rootSpan.Activity.Status);
        Assert.True(rootSpan.Ended);
    }

    [Fact]
    [UpstreamTest(Test + "does nothing without callId", Coverage = UpstreamCoverage.Covered)]
    public async Task Does_nothing_without_callId()
    {
        using var tracer = new MockTracer();
        var integration = Create(tracer);
        var callId = NextCallId();

        await integration.OnStart!(MakeOnStartEvent(callId), default);

        await integration.OnError!(
            new TelemetryErrorEvent(null, new Exception("no callId")),
            default
        );

        var rootSpan = tracer.Spans[0];
        Assert.False(rootSpan.Ended);
    }

    [Fact]
    [UpstreamTest(Test + "does nothing for unknown callId", Coverage = UpstreamCoverage.Covered)]
    public async Task Does_nothing_for_unknown_callId()
    {
        using var tracer = new MockTracer();
        var integration = Create(tracer);
        var callId = NextCallId();

        await integration.OnStart!(MakeOnStartEvent(callId), default);

        await integration.OnError!(
            new TelemetryErrorEvent("unknown", new Exception("unknown")),
            default
        );

        var rootSpan = tracer.Spans[0];
        Assert.False(rootSpan.Ended);
    }

    [Fact]
    [UpstreamTest(Test + "cleans up call state after error", Coverage = UpstreamCoverage.Covered)]
    public async Task Cleans_up_call_state_after_error()
    {
        using var tracer = new MockTracer();
        var integration = Create(tracer);
        var callId = NextCallId();

        await integration.OnStart!(MakeOnStartEvent(callId), default);
        await integration.OnError!(new TelemetryErrorEvent(callId, new Exception("fail")), default);

        await integration.OnStepStart!(MakeStepStartEvent(callId), default);
        Assert.Single(tracer.Spans);
    }
}
