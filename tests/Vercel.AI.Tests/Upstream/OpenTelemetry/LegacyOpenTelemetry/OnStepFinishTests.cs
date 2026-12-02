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

/// <summary>Port of <c>legacy-open-telemetry.test.ts</c> &gt; <c>LegacyOpenTelemetry</c> &gt; <c>onStepFinish</c>.</summary>
public sealed class OnStepFinishTests
{
    private const string Test =
        "packages/otel/src/legacy-open-telemetry.test.ts::LegacyOpenTelemetry > onStepFinish::";

    [Fact]
    [UpstreamTest(Test + "ends the step span", Coverage = UpstreamCoverage.Covered)]
    public async Task Ends_the_step_span()
    {
        using var tracer = new MockTracer();
        var integration = Create(tracer);
        var callId = NextCallId();

        await integration.OnStart!(MakeOnStartEvent(callId), default);
        await integration.OnStepStart!(MakeStepStartEvent(callId), default);
        await integration.OnStepFinish!(MakeStepFinishEvent(callId), default);

        var stepSpan = tracer.Spans[1];
        Assert.True(stepSpan.Ended);
    }

    [Fact]
    [UpstreamTest(
        Test + "sets response attributes on step span",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Sets_response_attributes_on_step_span()
    {
        using var tracer = new MockTracer();
        var integration = Create(tracer);
        var callId = NextCallId();

        await integration.OnStart!(MakeOnStartEvent(callId), default);
        await integration.OnStepStart!(MakeStepStartEvent(callId), default);
        await integration.OnStepFinish!(MakeStepFinishEvent(callId), default);

        var stepSpan = tracer.Spans[1];
        Assert.NotEmpty(stepSpan.RuntimeAttributes);

        var setAttrsCall = SetAttributesArg(stepSpan);
        Assert.Equal("stop", setAttrsCall["ai.response.finishReason"]);
        Assert.Equal(10, Convert.ToInt32(setAttrsCall["ai.usage.inputTokens"]));
        Assert.Equal(20, Convert.ToInt32(setAttrsCall["ai.usage.outputTokens"]));
        Assert.Equal("resp-1", setAttrsCall["ai.response.id"]);
        Assert.Equal("test-model", setAttrsCall["ai.response.model"]);
    }

    [Fact]
    [UpstreamTest(Test + "sets gen_ai response attributes", Coverage = UpstreamCoverage.Covered)]
    public async Task Sets_gen_ai_response_attributes()
    {
        using var tracer = new MockTracer();
        var integration = Create(tracer);
        var callId = NextCallId();

        await integration.OnStart!(MakeOnStartEvent(callId), default);
        await integration.OnStepStart!(MakeStepStartEvent(callId), default);
        await integration.OnStepFinish!(MakeStepFinishEvent(callId), default);

        var stepSpan = tracer.Spans[1];
        var setAttrsCall = SetAttributesArg(stepSpan);
        Assert.Equal<object?>(["stop"], (object?[])setAttrsCall["gen_ai.response.finish_reasons"]!);
        Assert.Equal("resp-1", setAttrsCall["gen_ai.response.id"]);
        Assert.Equal("test-model", setAttrsCall["gen_ai.response.model"]);
        Assert.Equal(10, Convert.ToInt32(setAttrsCall["gen_ai.usage.input_tokens"]));
        Assert.Equal(20, Convert.ToInt32(setAttrsCall["gen_ai.usage.output_tokens"]));
    }

    [Fact]
    [UpstreamTest(
        Test + "omits malformed gen_ai finish reason arrays",
        Coverage = UpstreamCoverage.Partial,
        Note = "An undefined finishReason is an undefined enum value in .NET."
    )]
    public async Task Omits_malformed_gen_ai_finish_reason_arrays()
    {
        using var tracer = new MockTracer();
        var integration = Create(tracer);
        var callId = NextCallId();

        await integration.OnStart!(MakeOnStartEvent(callId), default);
        await integration.OnStepStart!(MakeStepStartEvent(callId), default);
        await integration.OnStepFinish!(
            MakeStepFinishEvent(callId, finishReason: (FinishReason)(-1)),
            default
        );

        var stepSpan = tracer.Spans[1];
        var setAttrsCall = SetAttributesArg(stepSpan);
        Assert.False(setAttrsCall.ContainsKey("gen_ai.response.finish_reasons"));
    }

    [Fact]
    [UpstreamTest(Test + "includes text in output attributes", Coverage = UpstreamCoverage.Covered)]
    public async Task Includes_text_in_output_attributes()
    {
        using var tracer = new MockTracer();
        var integration = Create(tracer);
        var callId = NextCallId();

        await integration.OnStart!(MakeOnStartEvent(callId), default);
        await integration.OnStepStart!(MakeStepStartEvent(callId), default);
        await integration.OnStepFinish!(
            MakeStepFinishEvent(callId, text: "Generated text"),
            default
        );

        var stepSpan = tracer.Spans[1];
        var setAttrsCall = SetAttributesArg(stepSpan);
        Assert.Equal("Generated text", setAttrsCall["ai.response.text"]);
    }

    [Fact]
    [UpstreamTest(Test + "includes reasoning when present", Coverage = UpstreamCoverage.Covered)]
    public async Task Includes_reasoning_when_present()
    {
        using var tracer = new MockTracer();
        var integration = Create(tracer);
        var callId = NextCallId();

        await integration.OnStart!(MakeOnStartEvent(callId), default);
        await integration.OnStepStart!(MakeStepStartEvent(callId), default);
        await integration.OnStepFinish!(
            MakeStepFinishEvent(
                callId,
                content: [new GeneratedReasoning("Step 1"), new GeneratedReasoning("Step 2")]
            ),
            default
        );

        var stepSpan = tracer.Spans[1];
        var setAttrsCall = SetAttributesArg(stepSpan);
        Assert.Equal("Step 1\nStep 2", setAttrsCall["ai.response.reasoning"]);
    }

    [Fact]
    [UpstreamTest(Test + "includes tool calls when present", Coverage = UpstreamCoverage.Covered)]
    public async Task Includes_tool_calls_when_present()
    {
        using var tracer = new MockTracer();
        var integration = Create(tracer);
        var callId = NextCallId();

        await integration.OnStart!(MakeOnStartEvent(callId), default);
        await integration.OnStepStart!(MakeStepStartEvent(callId), default);
        await integration.OnStepFinish!(
            MakeStepFinishEvent(
                callId,
                toolCalls: [new GeneratedToolCall("tc-1", "myTool", """{"q":"test"}""")]
            ),
            default
        );

        var stepSpan = tracer.Spans[1];
        var setAttrsCall = SetAttributesArg(stepSpan);
        Assert.NotNull(setAttrsCall["ai.response.toolCalls"]);
        var parsed = JsonNode.Parse((string)setAttrsCall["ai.response.toolCalls"]!)!;
        Assert.Equal("myTool", (string?)parsed[0]!["toolName"]);
    }

    [Fact]
    [UpstreamTest(Test + "includes files when present", Coverage = UpstreamCoverage.Covered)]
    public async Task Includes_files_when_present()
    {
        using var tracer = new MockTracer();
        var integration = Create(tracer);
        var callId = NextCallId();

        await integration.OnStart!(MakeOnStartEvent(callId), default);
        await integration.OnStepStart!(MakeStepStartEvent(callId), default);
        await integration.OnStepFinish!(
            MakeStepFinishEvent(
                callId,
                files: [new GeneratedFile(Convert.FromBase64String("iVBORw0KGgo="), "image/png")]
            ),
            default
        );

        var stepSpan = tracer.Spans[1];
        var setAttrsCall = SetAttributesArg(stepSpan);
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
    [UpstreamTest(Test + "does not include files when empty", Coverage = UpstreamCoverage.Covered)]
    public async Task Does_not_include_files_when_empty()
    {
        using var tracer = new MockTracer();
        var integration = Create(tracer);
        var callId = NextCallId();

        await integration.OnStart!(MakeOnStartEvent(callId), default);
        await integration.OnStepStart!(MakeStepStartEvent(callId), default);
        await integration.OnStepFinish!(MakeStepFinishEvent(callId, files: []), default);

        var stepSpan = tracer.Spans[1];
        var setAttrsCall = SetAttributesArg(stepSpan);
        Assert.Null(setAttrsCall.GetValueOrDefault("ai.response.files"));
    }

    [Fact]
    [UpstreamTest(
        Test + "does nothing without prior step span",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Does_nothing_without_prior_step_span()
    {
        using var tracer = new MockTracer();
        var integration = Create(tracer);
        var callId = NextCallId();

        await integration.OnStart!(MakeOnStartEvent(callId), default);
        await integration.OnStepFinish!(MakeStepFinishEvent(callId), default);

        Assert.Single(tracer.Spans);
    }

    [Fact]
    [UpstreamTest(
        Test + "allows a new step span after finishing a step",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Allows_a_new_step_span_after_finishing_a_step()
    {
        using var tracer = new MockTracer();
        var integration = Create(tracer);
        var callId = NextCallId();

        await integration.OnStart!(MakeOnStartEvent(callId), default);

        await integration.OnStepStart!(MakeStepStartEvent(callId), default);
        await integration.OnStepFinish!(MakeStepFinishEvent(callId, stepNumber: 0), default);

        await integration.OnStepStart!(MakeStepStartEvent(callId), default);
        await integration.OnStepFinish!(MakeStepFinishEvent(callId, stepNumber: 1), default);

        Assert.Equal(3, tracer.Spans.Count);
        Assert.True(tracer.Spans[1].Ended);
        Assert.True(tracer.Spans[2].Ended);
    }
}
