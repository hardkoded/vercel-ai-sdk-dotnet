// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.Upstream.OpenTelemetry.LegacyOpenTelemetry.LegacyOpenTelemetrySupport;

namespace Vercel.AI.Tests.Upstream.OpenTelemetry.LegacyOpenTelemetry;

/// <summary>Port of <c>legacy-open-telemetry.test.ts</c> &gt; <c>LegacyOpenTelemetry</c> &gt; <c>executeLanguageModelCall</c>.</summary>
public sealed class ExecuteLanguageModelCallTests
{
    private const string Test =
        "packages/otel/src/legacy-open-telemetry.test.ts::LegacyOpenTelemetry > executeLanguageModelCall::";

    [Fact]
    [UpstreamTest(
        Test + "runs the model call inside the active step span context",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Runs_the_model_call_inside_the_active_step_span_context()
    {
        using var tracer = new MockTracer();
        var integration = Create(tracer);
        var callId = NextCallId();
        Activity? activeSpan = null;

        await integration.OnStart!(MakeOnStartEvent(callId), default);
        await integration.OnStepStart!(MakeStepStartEvent(callId), default);

        var result = await integration.ExecuteLanguageModelCall!.ExecuteAsync(
            new ExecuteLanguageModelCallOptions<string>(
                new LanguageModelCallStartEvent { CallId = callId },
                () =>
                {
                    activeSpan = Activity.Current;
                    return Task.FromResult("result");
                }
            ),
            default
        );

        Assert.Equal("result", result);
        var activeSpanRecord = tracer.Spans.FirstOrDefault(span =>
            ReferenceEquals(span.Activity, activeSpan)
        );
        Assert.Equal("ai.generateText.doGenerate", activeSpanRecord?.Name);
    }
}
