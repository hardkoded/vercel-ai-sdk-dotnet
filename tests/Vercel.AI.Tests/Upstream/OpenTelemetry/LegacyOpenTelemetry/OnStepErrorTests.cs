// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.Upstream.OpenTelemetry.LegacyOpenTelemetry.LegacyOpenTelemetrySupport;

namespace Vercel.AI.Tests.Upstream.OpenTelemetry.LegacyOpenTelemetry;

/// <summary>Port of <c>legacy-open-telemetry.test.ts</c> &gt; <c>LegacyOpenTelemetry</c> &gt; <c>onStepError</c>.</summary>
public sealed class OnStepErrorTests
{
    private const string Test =
        "packages/otel/src/legacy-open-telemetry.test.ts::LegacyOpenTelemetry > onStepError::";

    [Fact]
    [UpstreamTest(
        Test + "records error on the step span and keeps the root span open",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Records_error_on_the_step_span_and_keeps_the_root_span_open()
    {
        using var tracer = new MockTracer();
        var integration = Create(tracer);
        var callId = NextCallId();

        await integration.OnStart!(MakeOnStartEvent(callId), default);
        await integration.OnStepStart!(MakeStepStartEvent(callId), default);

        var error = new Exception("step failed");
        await integration.OnStepError!(
            new GenerateTextStepErrorEvent(MakeStepStartEvent(callId), error),
            default
        );

        var rootSpan = tracer.Spans[0];
        var stepSpan = tracer.Spans[1];
        var exception = Assert.Single(stepSpan.Activity.Events, e => e.Name == "exception");
        Assert.Equal(
            "step failed",
            exception.Tags.Single(tag => tag.Key == "exception.message").Value
        );
        Assert.True(stepSpan.Ended);
        Assert.False(rootSpan.Ended);
    }
}
