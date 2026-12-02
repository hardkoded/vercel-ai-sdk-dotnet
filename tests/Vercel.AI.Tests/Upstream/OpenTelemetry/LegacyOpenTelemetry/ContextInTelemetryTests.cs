// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.Upstream.OpenTelemetry.LegacyOpenTelemetry.LegacyOpenTelemetrySupport;

namespace Vercel.AI.Tests.Upstream.OpenTelemetry.LegacyOpenTelemetry;

/// <summary>Port of <c>legacy-open-telemetry.test.ts</c> &gt; <c>LegacyOpenTelemetry</c> &gt; <c>context in telemetry</c>.</summary>
public sealed class ContextInTelemetryTests
{
    private const string Test =
        "packages/otel/src/legacy-open-telemetry.test.ts::LegacyOpenTelemetry > context in telemetry::";

    [Fact]
    [UpstreamTest(
        Test + "includes context as telemetry attributes",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Includes_context_as_telemetry_attributes()
    {
        using var tracer = new MockTracer();
        var integration = Create(tracer);
        var callId = NextCallId();

        await integration.OnStart!(
            MakeOnStartEvent(
                callId,
                runtimeContext: new Dictionary<string, object?>
                {
                    ["userId"] = "user-123",
                    ["sessionId"] = "sess-456",
                }
            ),
            default
        );

        var attrs = GetStartSpanAttributes(tracer, 0);
        Assert.Equal("user-123", attrs["ai.settings.context.userId"]);
        Assert.Equal("sess-456", attrs["ai.settings.context.sessionId"]);
    }
}
