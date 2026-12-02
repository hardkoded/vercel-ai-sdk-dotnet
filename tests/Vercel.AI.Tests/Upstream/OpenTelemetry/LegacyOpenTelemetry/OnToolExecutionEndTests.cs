// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.Upstream.OpenTelemetry.LegacyOpenTelemetry.LegacyOpenTelemetrySupport;

namespace Vercel.AI.Tests.Upstream.OpenTelemetry.LegacyOpenTelemetry;

/// <summary>Port of <c>legacy-open-telemetry.test.ts</c> &gt; <c>LegacyOpenTelemetry</c> &gt; <c>onToolExecutionEnd</c>.</summary>
public sealed class OnToolExecutionEndTests
{
    private const string Test =
        "packages/otel/src/legacy-open-telemetry.test.ts::LegacyOpenTelemetry > onToolExecutionEnd::";

    [Fact]
    [UpstreamTest(Test + "ends the tool span on success", Coverage = UpstreamCoverage.Covered)]
    public async Task Ends_the_tool_span_on_success()
    {
        using var tracer = new MockTracer();
        var integration = Create(tracer);
        var callId = NextCallId();

        await integration.OnStart!(MakeOnStartEvent(callId), default);
        await integration.OnStepStart!(MakeStepStartEvent(callId), default);
        await integration.OnToolExecutionStart!(MakeToolCallStartEvent(callId), default);
        await integration.OnToolExecutionEnd!(MakeToolCallFinishEvent(callId, true), default);

        var toolSpan = tracer.Spans[2];
        Assert.True(toolSpan.Ended);
    }

    [Fact]
    [UpstreamTest(
        Test + "sets result attribute on successful tool call",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Sets_result_attribute_on_successful_tool_call()
    {
        using var tracer = new MockTracer();
        var integration = Create(tracer);
        var callId = NextCallId();

        await integration.OnStart!(MakeOnStartEvent(callId), default);
        await integration.OnStepStart!(MakeStepStartEvent(callId), default);
        await integration.OnToolExecutionStart!(MakeToolCallStartEvent(callId), default);
        await integration.OnToolExecutionEnd!(MakeToolCallFinishEvent(callId, true), default);

        // setAttributes toHaveBeenCalled: the span has attributes it did not start with.
        var toolSpan = tracer.Spans[2];
        Assert.NotEmpty(toolSpan.RuntimeAttributes);
    }

    [Fact]
    [UpstreamTest(Test + "records error on failed tool call", Coverage = UpstreamCoverage.Covered)]
    public async Task Records_error_on_failed_tool_call()
    {
        using var tracer = new MockTracer();
        var integration = Create(tracer);
        var callId = NextCallId();

        await integration.OnStart!(MakeOnStartEvent(callId), default);
        await integration.OnStepStart!(MakeStepStartEvent(callId), default);
        await integration.OnToolExecutionStart!(MakeToolCallStartEvent(callId), default);
        await integration.OnToolExecutionEnd!(MakeToolCallFinishEvent(callId, false), default);

        var toolSpan = tracer.Spans[2];
        Assert.True(toolSpan.Ended);
        Assert.Equal(1, toolSpan.ExceptionCount);
        Assert.Equal(ActivityStatusCode.Error, toolSpan.Activity.Status);
    }

    [Fact]
    [UpstreamTest(
        Test + "does nothing for unknown tool call id",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Does_nothing_for_unknown_tool_call_id()
    {
        using var tracer = new MockTracer();
        var integration = Create(tracer);
        var callId = NextCallId();

        await integration.OnStart!(MakeOnStartEvent(callId), default);
        await integration.OnStepStart!(MakeStepStartEvent(callId), default);
        await integration.OnToolExecutionStart!(MakeToolCallStartEvent(callId), default);

        await integration.OnToolExecutionEnd!(
            MakeToolCallFinishEvent(callId, true, toolCallId: "unknown-tool"),
            default
        );

        var toolSpan = tracer.Spans[2];
        Assert.False(toolSpan.Ended);
    }

    [Fact]
    [UpstreamTest(
        Test + "removes tool span from state after finishing",
        Coverage = UpstreamCoverage.Partial,
        Note = "An Activity ignores a second Stop, so the number of end calls (toHaveBeenCalledTimes(1)) is not observable; the test checks that the tool span finished once."
    )]
    public async Task Removes_tool_span_from_state_after_finishing()
    {
        using var tracer = new MockTracer();
        var integration = Create(tracer);
        var callId = NextCallId();

        await integration.OnStart!(MakeOnStartEvent(callId), default);
        await integration.OnStepStart!(MakeStepStartEvent(callId), default);
        await integration.OnToolExecutionStart!(MakeToolCallStartEvent(callId), default);
        await integration.OnToolExecutionEnd!(MakeToolCallFinishEvent(callId, true), default);

        await integration.OnToolExecutionEnd!(MakeToolCallFinishEvent(callId, true), default);

        Assert.Single(tracer.FinishedSpans, span => span.Name == "ai.toolCall");
    }
}
