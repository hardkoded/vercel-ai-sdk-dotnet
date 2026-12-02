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

/// <summary>Port of <c>legacy-open-telemetry.test.ts</c> &gt; <c>LegacyOpenTelemetry</c> &gt; <c>full lifecycle</c>.</summary>
public sealed class FullLifecycleTests
{
    private const string Test =
        "packages/otel/src/legacy-open-telemetry.test.ts::LegacyOpenTelemetry > full lifecycle::";

    [Fact]
    [UpstreamTest(
        Test + "creates correct span hierarchy for generateText with tool call",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Creates_correct_span_hierarchy_for_generateText_with_tool_call()
    {
        using var tracer = new MockTracer();
        var integration = Create(tracer);
        var callId = NextCallId();

        await integration.OnStart!(MakeOnStartEvent(callId), default);
        await integration.OnStepStart!(MakeStepStartEvent(callId), default);
        await integration.OnToolExecutionStart!(MakeToolCallStartEvent(callId), default);
        await integration.OnToolExecutionEnd!(MakeToolCallFinishEvent(callId, true), default);
        await integration.OnStepFinish!(MakeStepFinishEvent(callId), default);
        await integration.OnEnd!(MakeFinishEvent(callId), default);

        Assert.Equal(3, tracer.Spans.Count);
        Assert.Equal("ai.generateText", tracer.Spans[0].Name);
        Assert.Equal("ai.generateText.doGenerate", tracer.Spans[1].Name);
        Assert.Equal("ai.toolCall", tracer.Spans[2].Name);

        Assert.True(tracer.Spans[0].Ended);
        Assert.True(tracer.Spans[1].Ended);
        Assert.True(tracer.Spans[2].Ended);
    }

    [Fact]
    [UpstreamTest(
        Test + "creates correct span hierarchy for multi-step generation",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Creates_correct_span_hierarchy_for_multi_step_generation()
    {
        using var tracer = new MockTracer();
        var integration = Create(tracer);
        var callId = NextCallId();

        await integration.OnStart!(MakeOnStartEvent(callId), default);

        await integration.OnStepStart!(MakeStepStartEvent(callId), default);
        await integration.OnToolExecutionStart!(MakeToolCallStartEvent(callId), default);
        await integration.OnToolExecutionEnd!(MakeToolCallFinishEvent(callId, true), default);
        await integration.OnStepFinish!(MakeStepFinishEvent(callId, stepNumber: 0), default);

        await integration.OnStepStart!(MakeStepStartEvent(callId), default);
        await integration.OnStepFinish!(MakeStepFinishEvent(callId, stepNumber: 1), default);

        await integration.OnEnd!(MakeFinishEvent(callId), default);

        Assert.Equal(4, tracer.Spans.Count);
        Assert.Equal("ai.generateText", tracer.Spans[0].Name);
        Assert.Equal("ai.generateText.doGenerate", tracer.Spans[1].Name);
        Assert.Equal("ai.toolCall", tracer.Spans[2].Name);
        Assert.Equal("ai.generateText.doGenerate", tracer.Spans[3].Name);

        foreach (var span in tracer.Spans)
        {
            Assert.True(span.Ended);
        }
    }

    [Fact]
    [UpstreamTest(
        Test + "handles concurrent calls with different callIds",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Handles_concurrent_calls_with_different_callIds()
    {
        using var tracer = new MockTracer();
        var integration = Create(tracer);
        var callId1 = "call-1";
        var callId2 = "call-2";

        await integration.OnStart!(MakeOnStartEvent(callId1), default);
        await integration.OnStart!(MakeOnStartEvent(callId2), default);

        Assert.Equal(2, tracer.Spans.Count);

        await integration.OnStepStart!(MakeStepStartEvent(callId1), default);
        await integration.OnStepStart!(MakeStepStartEvent(callId2), default);

        Assert.Equal(4, tracer.Spans.Count);

        await integration.OnStepFinish!(MakeStepFinishEvent(callId1), default);
        await integration.OnEnd!(MakeFinishEvent(callId1), default);

        Assert.True(tracer.Spans[0].Ended);
        Assert.True(tracer.Spans[2].Ended);

        Assert.False(tracer.Spans[1].Ended);
        Assert.False(tracer.Spans[3].Ended);

        await integration.OnStepFinish!(MakeStepFinishEvent(callId2), default);
        await integration.OnEnd!(MakeFinishEvent(callId2), default);

        foreach (var span in tracer.Spans)
        {
            Assert.True(span.Ended);
        }
    }

    [Fact]
    [UpstreamTest(
        Test + "creates correct span hierarchy for streamText",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Creates_correct_span_hierarchy_for_streamText()
    {
        using var tracer = new MockTracer();
        var integration = Create(tracer);
        var callId = NextCallId();

        await integration.OnStart!(MakeOnStartEvent(callId, operationId: "ai.streamText"), default);
        await integration.OnStepStart!(MakeStepStartEvent(callId), default);
        await integration.OnStepFinish!(
            MakeStepFinishEvent(
                callId,
                performance: new StepPerformance
                {
                    EffectiveOutputTokensPerSecond = 20,
                    OutputTokensPerSecond = 20.2020202020202,
                    InputTokensPerSecond = 1000,
                    EffectiveTotalTokensPerSecond = 30,
                    StepTimeMs = 1000,
                    ResponseTimeMs = 1000,
                    TimeToFirstOutputMs = 10,
                }
            ),
            default
        );
        await integration.OnEnd!(MakeFinishEvent(callId), default);

        Assert.Equal(2, tracer.Spans.Count);
        Assert.Equal("ai.streamText", tracer.Spans[0].Name);
        Assert.Equal("ai.streamText.doStream", tracer.Spans[1].Name);

        var stepSpan = tracer.Spans[1];
        Assert.Equal(2, stepSpan.Activity.Events.Count());
        Assert.Equal("ai.stream.firstChunk", stepSpan.Activity.Events.ElementAt(0).Name);
        Assert.Equal("ai.stream.finish", stepSpan.Activity.Events.ElementAt(1).Name);

        foreach (var span in tracer.Spans)
        {
            Assert.True(span.Ended);
        }
    }
}
