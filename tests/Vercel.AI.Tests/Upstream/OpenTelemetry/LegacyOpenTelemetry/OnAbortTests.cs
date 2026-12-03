// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Diagnostics;
using System.Text.Json.Nodes;
using Vercel.AI.Gateway;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.Upstream.OpenTelemetry.LegacyOpenTelemetry.LegacyOpenTelemetrySupport;

namespace Vercel.AI.Tests.Upstream.OpenTelemetry.LegacyOpenTelemetry;

/// <summary>Port of <c>legacy-open-telemetry.test.ts</c> &gt; <c>LegacyOpenTelemetry</c> &gt; <c>onAbort</c>.</summary>
public sealed class OnAbortTests
{
    [Fact]
    [UpstreamTest(
        "packages/otel/src/legacy-open-telemetry.test.ts::LegacyOpenTelemetry > onAbort::closes streamText spans when AbortController aborts the stream",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Closes_streamText_spans_when_AbortController_aborts_the_stream()
    {
        using var tracer = new MockTracer();
        var integration = Create(tracer);
        using var cancellation = new CancellationTokenSource();

        async IAsyncEnumerable<LanguageModelStreamPart> Parts(
            [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken token
        )
        {
            yield return new StreamStartStreamPart([]);
            yield return new TextStartStreamPart("1");
            yield return new TextDeltaStreamPart("1", "Hello");
            await cancellation.CancelAsync();
            throw new OperationCanceledException("The user aborted a request.", token);
        }

        var result = new AiClient(
            GatewayProvider.Create(new GatewayOptions { ApiKey = "test" })
        ).StreamTextAsync(
            new StreamTextOptions
            {
                Model = new OpenAiChatMockModel(doStream: Parts),
                Prompt = "test-input",
                Telemetry = new TelemetryOptions { Integrations = [integration] },
            },
            cancellation.Token
        );

        try
        {
            await result.ConsumeStreamAsync();
        }
        catch (OperationCanceledException) { }

        // A span without a status has no "status" in the snapshot, like an undefined one.
        var spans = new JsonArray();
        foreach (var span in tracer.Spans)
        {
            var node = new JsonObject { ["ended"] = span.Ended, ["name"] = span.Name };
            if (span.Activity.Status != ActivityStatusCode.Unset)
            {
                node["status"] = span.Activity.Status.ToString();
            }

            spans.Add(node);
        }

        OtelJson.Equal(
            """
            [
              { "ended": true, "name": "ai.streamText" },
              { "ended": true, "name": "ai.streamText.doStream" }
            ]
            """,
            spans
        );
    }
}
