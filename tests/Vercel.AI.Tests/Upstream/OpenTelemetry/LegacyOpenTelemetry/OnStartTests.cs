// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.Upstream.OpenTelemetry.LegacyOpenTelemetry.LegacyOpenTelemetrySupport;

namespace Vercel.AI.Tests.Upstream.OpenTelemetry.LegacyOpenTelemetry;

/// <summary>Port of <c>legacy-open-telemetry.test.ts</c> &gt; <c>LegacyOpenTelemetry</c> &gt; <c>onStart</c>.</summary>
public sealed class OnStartTests
{
    private const string Test =
        "packages/otel/src/legacy-open-telemetry.test.ts::LegacyOpenTelemetry > onStart::";

    [Fact]
    [UpstreamTest(Test + "creates a root span", Coverage = UpstreamCoverage.Covered)]
    public async Task Creates_a_root_span()
    {
        using var tracer = new MockTracer();
        var integration = Create(tracer);
        var callId = NextCallId();

        await integration.OnStart!(MakeOnStartEvent(callId), default);

        Assert.Single(tracer.Spans);
        Assert.Equal("ai.generateText", tracer.Spans[0].Name);
    }

    [Fact]
    [UpstreamTest(
        Test + "sets model attributes on the root span",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Sets_model_attributes_on_the_root_span()
    {
        using var tracer = new MockTracer();
        var integration = Create(tracer);
        var callId = NextCallId();

        await integration.OnStart!(MakeOnStartEvent(callId), default);

        var attrs = GetStartSpanAttributes(tracer, 0);
        Assert.Equal("test-provider", attrs["ai.model.provider"]);
        Assert.Equal("test-model", attrs["ai.model.id"]);
    }

    [Fact]
    [UpstreamTest(Test + "sets prompt as input attribute", Coverage = UpstreamCoverage.Covered)]
    public async Task Sets_prompt_as_input_attribute()
    {
        using var tracer = new MockTracer();
        var integration = Create(tracer);
        var callId = NextCallId();

        await integration.OnStart!(MakeOnStartEvent(callId), default);

        var attrs = GetStartSpanAttributes(tracer, 0);
        Assert.Contains("Hello", (string)attrs["ai.prompt"]!);
    }

    [Fact]
    [UpstreamTest(Test + "sets operation name attributes", Coverage = UpstreamCoverage.Covered)]
    public async Task Sets_operation_name_attributes()
    {
        using var tracer = new MockTracer();
        var integration = Create(tracer);
        var callId = NextCallId();

        await integration.OnStart!(MakeOnStartEvent(callId), default);

        var attrs = GetStartSpanAttributes(tracer, 0);
        Assert.Equal("ai.generateText", attrs["ai.operationId"]);
        Assert.Equal("ai.generateText", attrs["operation.name"]);
    }

    [Fact]
    [UpstreamTest(
        Test + "uses a tracer configured for the call id",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Uses_a_tracer_configured_for_the_call_id()
    {
        using var tracer = new MockTracer();
        var integration = Create(tracer);
        var callId = NextCallId();

        using var configuredTracer = new MockTracer();
        var configuredIntegration = Create(configuredTracer);

        await configuredIntegration.OnStart!(MakeOnStartEvent(callId), default);

        Assert.Single(configuredTracer.Spans);
    }
}
