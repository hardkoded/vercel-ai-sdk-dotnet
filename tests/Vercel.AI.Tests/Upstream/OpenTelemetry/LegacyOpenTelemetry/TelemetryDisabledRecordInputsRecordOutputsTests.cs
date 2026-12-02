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

/// <summary>Port of <c>legacy-open-telemetry.test.ts</c> &gt; <c>LegacyOpenTelemetry</c> &gt; <c>telemetry disabled / recordInputs / recordOutputs</c>.</summary>
public sealed class TelemetryDisabledRecordInputsRecordOutputsTests
{
    private const string Test =
        "packages/otel/src/legacy-open-telemetry.test.ts::LegacyOpenTelemetry > telemetry disabled / recordInputs / recordOutputs::";

    [Fact]
    [UpstreamTest(
        Test + "does not record input attributes when recordInputs is false",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Does_not_record_input_attributes_when_recordInputs_is_false()
    {
        using var tracer = new MockTracer();
        var integration = Create(tracer);
        var callId = NextCallId();

        await integration.OnStart!(MakeOnStartEvent(callId, recordInputs: false), default);

        var attrs = GetStartSpanAttributes(tracer, 0);
        Assert.Null(attrs.GetValueOrDefault("ai.prompt"));
    }

    [Fact]
    [UpstreamTest(
        Test + "does not record output attributes when recordOutputs is false",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Does_not_record_output_attributes_when_recordOutputs_is_false()
    {
        using var tracer = new MockTracer();
        var integration = Create(tracer);
        var callId = NextCallId();

        await integration.OnStart!(MakeOnStartEvent(callId, recordOutputs: false), default);
        await integration.OnStepStart!(MakeStepStartEvent(callId), default);
        await integration.OnStepFinish!(
            MakeStepFinishEvent(callId, text: "secret output"),
            default
        );

        var stepSpan = tracer.Spans[1];
        var setAttrsCall = SetAttributesArg(stepSpan);
        Assert.Null(setAttrsCall.GetValueOrDefault("ai.response.text"));
    }

    [Fact]
    [UpstreamTest(
        Test + "records non-input/output attributes even when recordInputs is false",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Records_non_input_output_attributes_even_when_recordInputs_is_false()
    {
        using var tracer = new MockTracer();
        var integration = Create(tracer);
        var callId = NextCallId();

        await integration.OnStart!(MakeOnStartEvent(callId, recordInputs: false), default);

        var attrs = GetStartSpanAttributes(tracer, 0);
        Assert.Equal("test-provider", attrs["ai.model.provider"]);
        Assert.Equal("test-model", attrs["ai.model.id"]);
    }

    [Fact]
    [UpstreamTest(
        Test + "does not record tool call args when recordOutputs is false",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Does_not_record_tool_call_args_when_recordOutputs_is_false()
    {
        using var tracer = new MockTracer();
        var integration = Create(tracer);
        var callId = NextCallId();

        await integration.OnStart!(MakeOnStartEvent(callId, recordOutputs: false), default);
        await integration.OnStepStart!(MakeStepStartEvent(callId), default);
        await integration.OnToolExecutionStart!(MakeToolCallStartEvent(callId), default);

        var attrs = GetStartSpanAttributes(tracer, 2);
        Assert.Null(attrs.GetValueOrDefault("ai.toolCall.args"));
    }

    [Fact]
    [UpstreamTest(
        Test + "does not record tool call result when recordOutputs is false",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Does_not_record_tool_call_result_when_recordOutputs_is_false()
    {
        using var tracer = new MockTracer();
        var integration = Create(tracer);
        var callId = NextCallId();

        await integration.OnStart!(MakeOnStartEvent(callId, recordOutputs: false), default);
        await integration.OnStepStart!(MakeStepStartEvent(callId), default);
        await integration.OnToolExecutionStart!(MakeToolCallStartEvent(callId), default);
        await integration.OnToolExecutionEnd!(MakeToolCallFinishEvent(callId, true), default);

        var toolSpan = tracer.Spans[2];
        var setAttrsCall = SetAttributesArg(toolSpan);
        if (setAttrsCall.Count > 0)
        {
            Assert.Null(setAttrsCall.GetValueOrDefault("ai.toolCall.result"));
        }
    }
}
