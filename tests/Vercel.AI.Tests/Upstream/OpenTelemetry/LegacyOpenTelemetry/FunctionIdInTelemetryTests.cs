// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.Upstream.OpenTelemetry.LegacyOpenTelemetry.LegacyOpenTelemetrySupport;

namespace Vercel.AI.Tests.Upstream.OpenTelemetry.LegacyOpenTelemetry;

/// <summary>Port of <c>legacy-open-telemetry.test.ts</c> &gt; <c>LegacyOpenTelemetry</c> &gt; <c>functionId in telemetry</c>.</summary>
public sealed class FunctionIdInTelemetryTests
{
    private const string Test =
        "packages/otel/src/legacy-open-telemetry.test.ts::LegacyOpenTelemetry > functionId in telemetry::";

    [Fact]
    [UpstreamTest(
        Test + "includes functionId in operation name",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Includes_functionId_in_operation_name()
    {
        using var tracer = new MockTracer();
        var integration = Create(tracer);
        var callId = NextCallId();

        await integration.OnStart!(MakeOnStartEvent(callId, functionId: "my-chat"), default);

        var attrs = GetStartSpanAttributes(tracer, 0);
        Assert.Equal("ai.generateText my-chat", attrs["operation.name"]);
        Assert.Equal("my-chat", attrs["resource.name"]);
        Assert.Equal("my-chat", attrs["ai.telemetry.functionId"]);
    }
}
