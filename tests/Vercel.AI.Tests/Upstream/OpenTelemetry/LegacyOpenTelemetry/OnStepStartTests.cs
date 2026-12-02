// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.Upstream.OpenTelemetry.LegacyOpenTelemetry.LegacyOpenTelemetrySupport;

namespace Vercel.AI.Tests.Upstream.OpenTelemetry.LegacyOpenTelemetry;

/// <summary>Port of <c>legacy-open-telemetry.test.ts</c> &gt; <c>LegacyOpenTelemetry</c> &gt; <c>onStepStart</c>.</summary>
public sealed class OnStepStartTests
{
    private const string Test =
        "packages/otel/src/legacy-open-telemetry.test.ts::LegacyOpenTelemetry > onStepStart::";

    [Fact]
    [UpstreamTest(
        Test + "creates a step span as child of root span",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Creates_a_step_span_as_child_of_root_span()
    {
        using var tracer = new MockTracer();
        var integration = Create(tracer);
        var callId = NextCallId();

        await integration.OnStart!(MakeOnStartEvent(callId), default);
        await integration.OnStepStart!(MakeStepStartEvent(callId), default);

        Assert.Equal(2, tracer.Spans.Count);
        Assert.Equal("ai.generateText.doGenerate", tracer.Spans[1].Name);
    }

    [Fact]
    [UpstreamTest(
        Test + "uses ai.streamText.doStream for streamText operations",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Uses_ai_streamText_doStream_for_streamText_operations()
    {
        using var tracer = new MockTracer();
        var integration = Create(tracer);
        var callId = NextCallId();

        await integration.OnStart!(MakeOnStartEvent(callId, operationId: "ai.streamText"), default);
        await integration.OnStepStart!(MakeStepStartEvent(callId), default);

        Assert.Equal("ai.streamText.doStream", tracer.Spans[1].Name);
    }

    [Fact]
    [UpstreamTest(
        Test + "sets gen_ai attributes on step span",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Sets_gen_ai_attributes_on_step_span()
    {
        using var tracer = new MockTracer();
        var integration = Create(tracer);
        var callId = NextCallId();

        await integration.OnStart!(MakeOnStartEvent(callId), default);
        await integration.OnStepStart!(MakeStepStartEvent(callId), default);

        var attrs = GetStartSpanAttributes(tracer, 1);
        Assert.Equal("test-provider", attrs["gen_ai.system"]);
        Assert.Equal("test-model", attrs["gen_ai.request.model"]);
    }

    [Fact]
    [UpstreamTest(
        Test + "does not create step span without prior onStart",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Does_not_create_step_span_without_prior_onStart()
    {
        using var tracer = new MockTracer();
        var integration = Create(tracer);
        var callId = NextCallId();

        await integration.OnStepStart!(MakeStepStartEvent(callId), default);

        Assert.Empty(tracer.Spans);
    }

    [Fact]
    [UpstreamTest(
        Test + "does not create step span for unknown callId",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Does_not_create_step_span_for_unknown_callId()
    {
        using var tracer = new MockTracer();
        var integration = Create(tracer);
        var callId = NextCallId();

        await integration.OnStart!(MakeOnStartEvent(callId), default);
        await integration.OnStepStart!(MakeStepStartEvent("unknown-id"), default);

        Assert.Single(tracer.Spans);
    }

    [Fact]
    [UpstreamTest(
        Test + "includes prompt messages when provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Includes_prompt_messages_when_provided()
    {
        using var tracer = new MockTracer();
        var integration = Create(tracer);
        var callId = NextCallId();

        await integration.OnStart!(MakeOnStartEvent(callId), default);
        await integration.OnStepStart!(
            MakeStepStartEvent(
                callId,
                promptMessages: [new UserModelMessage([new TextContentPart("Hi")])]
            ),
            default
        );

        var attrs = GetStartSpanAttributes(tracer, 1);
        Assert.NotNull(attrs.GetValueOrDefault("ai.prompt.messages"));
    }

    [Fact]
    [UpstreamTest(
        Test + "includes tool choice and tools when provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Includes_tool_choice_and_tools_when_provided()
    {
        using var tracer = new MockTracer();
        var integration = Create(tracer);
        var callId = NextCallId();

        await integration.OnStart!(MakeOnStartEvent(callId), default);
        await integration.OnStepStart!(
            MakeStepStartEvent(
                callId,
                stepTools:
                [
                    new LanguageModelTool(
                        "myTool",
                        null,
                        JsonDocument.Parse("""{"type":"object"}""").RootElement.Clone()
                    ),
                ],
                stepToolChoice: ToolChoice.Auto
            ),
            default
        );

        var attrs = GetStartSpanAttributes(tracer, 1);
        Assert.NotNull(attrs.GetValueOrDefault("ai.prompt.tools"));
        Assert.NotNull(attrs.GetValueOrDefault("ai.prompt.toolChoice"));
    }
}
