// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.Upstream.OpenTelemetry.LegacyOpenTelemetry.LegacyOpenTelemetrySupport;

namespace Vercel.AI.Tests.Upstream.OpenTelemetry.LegacyOpenTelemetry;

#pragma warning disable CS0618 // OnStepFinish is the deprecated hook the legacy integration uses.

/// <summary>Port of <c>legacy-open-telemetry.test.ts</c> &gt; <c>LegacyOpenTelemetry</c> &gt; <c>onEnd</c>.</summary>
public sealed class OnEndTests
{
    private const string Test =
        "packages/otel/src/legacy-open-telemetry.test.ts::LegacyOpenTelemetry > onEnd::";

    [Fact]
    [UpstreamTest(Test + "ends the root span", Coverage = UpstreamCoverage.Covered)]
    public async Task Ends_the_root_span()
    {
        using var tracer = new MockTracer();
        var integration = Create(tracer);
        var callId = NextCallId();

        await integration.OnStart!(MakeOnStartEvent(callId), default);
        await integration.OnStepStart!(MakeStepStartEvent(callId), default);
        await integration.OnStepFinish!(MakeStepFinishEvent(callId), default);
        await integration.OnEnd!(MakeFinishEvent(callId), default);

        var rootSpan = tracer.Spans[0];
        Assert.True(rootSpan.Ended);
    }

    [Fact]
    [UpstreamTest(
        Test + "sets aggregated usage attributes on root span",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Sets_aggregated_usage_attributes_on_root_span()
    {
        using var tracer = new MockTracer();
        var integration = Create(tracer);
        var callId = NextCallId();

        await integration.OnStart!(MakeOnStartEvent(callId), default);
        await integration.OnStepStart!(MakeStepStartEvent(callId), default);
        await integration.OnStepFinish!(MakeStepFinishEvent(callId), default);
        await integration.OnEnd!(
            MakeFinishEvent(callId, usage: new LanguageModelUsage(50, 100, 150)),
            default
        );

        var rootSpan = tracer.Spans[0];
        var setAttrsCall = SetAttributesArg(rootSpan);
        Assert.Equal(50, Convert.ToInt32(setAttrsCall["ai.usage.inputTokens"]));
        Assert.Equal(100, Convert.ToInt32(setAttrsCall["ai.usage.outputTokens"]));
        Assert.Equal(150, Convert.ToInt32(setAttrsCall["ai.usage.totalTokens"]));
    }

    [Fact]
    [UpstreamTest(Test + "sets finish reason on root span", Coverage = UpstreamCoverage.Covered)]
    public async Task Sets_finish_reason_on_root_span()
    {
        using var tracer = new MockTracer();
        var integration = Create(tracer);
        var callId = NextCallId();

        await integration.OnStart!(MakeOnStartEvent(callId), default);
        await integration.OnStepStart!(MakeStepStartEvent(callId), default);
        await integration.OnStepFinish!(MakeStepFinishEvent(callId), default);
        await integration.OnEnd!(MakeFinishEvent(callId), default);

        var rootSpan = tracer.Spans[0];
        var setAttrsCall = SetAttributesArg(rootSpan);
        Assert.Equal("stop", setAttrsCall["ai.response.finishReason"]);
    }

    [Fact]
    [UpstreamTest(
        Test + "includes files in root span when present",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Includes_files_in_root_span_when_present()
    {
        using var tracer = new MockTracer();
        var integration = Create(tracer);
        var callId = NextCallId();

        await integration.OnStart!(MakeOnStartEvent(callId), default);
        await integration.OnStepStart!(MakeStepStartEvent(callId), default);
        await integration.OnStepFinish!(MakeStepFinishEvent(callId), default);
        await integration.OnEnd!(
            MakeFinishEvent(
                callId,
                files: [new GeneratedFile(Convert.FromBase64String("iVBORw0KGgo="), "image/png")]
            ),
            default
        );

        var rootSpan = tracer.Spans[0];
        var setAttrsCall = SetAttributesArg(rootSpan);
        Assert.NotNull(setAttrsCall["ai.response.files"]);
        var parsed = JsonNode.Parse((string)setAttrsCall["ai.response.files"]!)!;
        Assert.True(
            JsonNode.DeepEquals(
                JsonNode.Parse(
                    """[{"type":"file","mediaType":"image/png","data":"iVBORw0KGgo="}]"""
                ),
                parsed
            )
        );
    }

    [Fact]
    [UpstreamTest(
        Test + "cleans up call state after finishing",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Cleans_up_call_state_after_finishing()
    {
        using var tracer = new MockTracer();
        var integration = Create(tracer);
        var callId = NextCallId();

        await integration.OnStart!(MakeOnStartEvent(callId), default);
        await integration.OnStepStart!(MakeStepStartEvent(callId), default);
        await integration.OnStepFinish!(MakeStepFinishEvent(callId), default);
        await integration.OnEnd!(MakeFinishEvent(callId), default);

        await integration.OnStepStart!(MakeStepStartEvent(callId), default);
        Assert.Equal(2, tracer.Spans.Count);
    }

    [Fact]
    [UpstreamTest(Test + "does nothing without prior onStart", Coverage = UpstreamCoverage.Covered)]
    public async Task Does_nothing_without_prior_onStart()
    {
        using var tracer = new MockTracer();
        var integration = Create(tracer);
        var callId = NextCallId();

        await integration.OnEnd!(MakeFinishEvent(callId), default);

        Assert.Empty(tracer.Spans);
    }
}
