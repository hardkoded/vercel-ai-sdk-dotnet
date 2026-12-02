// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.Upstream.OpenTelemetry.LegacyOpenTelemetry.LegacyOpenTelemetrySupport;

namespace Vercel.AI.Tests.Upstream.OpenTelemetry.LegacyOpenTelemetry;

/// <summary>Port of <c>legacy-open-telemetry.test.ts</c> &gt; <c>LegacyOpenTelemetry</c> &gt; <c>onToolExecutionStart</c>.</summary>
public sealed class OnToolExecutionStartTests
{
    private const string Test =
        "packages/otel/src/legacy-open-telemetry.test.ts::LegacyOpenTelemetry > onToolExecutionStart::";

    [Fact]
    [UpstreamTest(
        Test + "creates a tool span as child of step span",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Creates_a_tool_span_as_child_of_step_span()
    {
        using var tracer = new MockTracer();
        var integration = Create(tracer);
        var callId = NextCallId();

        await integration.OnStart!(MakeOnStartEvent(callId), default);
        await integration.OnStepStart!(MakeStepStartEvent(callId), default);
        await integration.OnToolExecutionStart!(MakeToolCallStartEvent(callId), default);

        Assert.Equal(3, tracer.Spans.Count);
        Assert.Equal("ai.toolCall", tracer.Spans[2].Name);
    }

    [Fact]
    [UpstreamTest(Test + "sets tool call attributes", Coverage = UpstreamCoverage.Covered)]
    public async Task Sets_tool_call_attributes()
    {
        using var tracer = new MockTracer();
        var integration = Create(tracer);
        var callId = NextCallId();

        await integration.OnStart!(MakeOnStartEvent(callId), default);
        await integration.OnStepStart!(MakeStepStartEvent(callId), default);
        await integration.OnToolExecutionStart!(MakeToolCallStartEvent(callId), default);

        var attrs = GetStartSpanAttributes(tracer, 2);
        Assert.Equal("myTool", attrs["ai.toolCall.name"]);
        Assert.Equal("tool-call-1", attrs["ai.toolCall.id"]);
    }

    [Fact]
    [UpstreamTest(
        Test + "sets tool call args as output attribute",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Sets_tool_call_args_as_output_attribute()
    {
        using var tracer = new MockTracer();
        var integration = Create(tracer);
        var callId = NextCallId();

        await integration.OnStart!(MakeOnStartEvent(callId), default);
        await integration.OnStepStart!(MakeStepStartEvent(callId), default);
        await integration.OnToolExecutionStart!(MakeToolCallStartEvent(callId), default);

        var attrs = GetStartSpanAttributes(tracer, 2);
        Assert.Equal("""{"query":"test"}""", attrs["ai.toolCall.args"]);
    }

    [Fact]
    [UpstreamTest(
        Test + "does not create tool span without prior step span",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Does_not_create_tool_span_without_prior_step_span()
    {
        using var tracer = new MockTracer();
        var integration = Create(tracer);
        var callId = NextCallId();

        await integration.OnStart!(MakeOnStartEvent(callId), default);
        await integration.OnToolExecutionStart!(MakeToolCallStartEvent(callId), default);

        Assert.Single(tracer.Spans);
    }

    [Fact]
    [UpstreamTest(
        Test + "creates multiple tool spans for concurrent tool calls",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Creates_multiple_tool_spans_for_concurrent_tool_calls()
    {
        using var tracer = new MockTracer();
        var integration = Create(tracer);
        var callId = NextCallId();

        await integration.OnStart!(MakeOnStartEvent(callId), default);
        await integration.OnStepStart!(MakeStepStartEvent(callId), default);

        await integration.OnToolExecutionStart!(
            MakeToolCallStartEvent(callId, "tool-1", "toolA", "{}"),
            default
        );
        await integration.OnToolExecutionStart!(
            MakeToolCallStartEvent(callId, "tool-2", "toolB", "{}"),
            default
        );

        Assert.Equal(4, tracer.Spans.Count);
        Assert.Equal("ai.toolCall", tracer.Spans[2].Name);
        Assert.Equal("ai.toolCall", tracer.Spans[3].Name);
    }
}
