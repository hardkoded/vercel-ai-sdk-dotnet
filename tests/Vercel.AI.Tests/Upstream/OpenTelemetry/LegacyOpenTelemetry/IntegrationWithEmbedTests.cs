// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.Operations;

namespace Vercel.AI.Tests.Upstream.OpenTelemetry.LegacyOpenTelemetry;

/// <summary>Port of <c>legacy-open-telemetry.test.ts</c> &gt; <c>LegacyOpenTelemetry integration with embed</c>.</summary>
public sealed class IntegrationWithEmbedTests
{
    private const string Test =
        "packages/otel/src/legacy-open-telemetry.test.ts::LegacyOpenTelemetry integration with embed::";

    private const string TestValue = "sunny day at the beach";

    private static readonly double[][] Embeddings =
    [
        [0.1, 0.2, 0.3],
    ];

    /// <summary>Port of <c>mockEmbedSingle</c>.</summary>
    private static IntegrationEmbeddingModel MockEmbedSingle(
        IReadOnlyList<string> expectedValues,
        EmbeddingModelResponse response
    ) =>
        new(call =>
        {
            Assert.Equal(expectedValues, call.Values);
            return Task.FromResult(response);
        });

    [Fact]
    [UpstreamTest(
        Test + "should omit usage attributes when the provider does not return usage",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_omit_usage_attributes_when_the_provider_does_not_return_usage()
    {
        using var tracer = new MockTracer();

        var result = await Embed.EmbedAsync(
            new EmbedRequest
            {
                Model = MockEmbedSingle([TestValue], new EmbeddingModelResponse(Embeddings)),
                Value = TestValue,
                Telemetry = new TelemetryOptions
                {
                    Integrations = [LegacyOpenTelemetrySupport.Create(tracer)],
                },
            }
        );

        Assert.True(double.IsNaN(result.Usage.Tokens!.Value));
        foreach (var span in LegacyOpenTelemetrySupport.JsonSpans(tracer))
        {
            Assert.False(span!["attributes"]!.AsObject().ContainsKey("ai.usage.tokens"));
        }

        OtelJson.Equal(
            """
            [
              {
                "attributes": {
                  "ai.embedding": "[0.1,0.2,0.3]",
                  "ai.model.id": "mock-model-id",
                  "ai.model.provider": "mock-provider",
                  "ai.operationId": "ai.embed",
                  "ai.request.headers.user-agent": "ai/0.0.0-test",
                  "ai.settings.maxRetries": 2,
                  "ai.value": "\"sunny day at the beach\"",
                  "operation.name": "ai.embed"
                },
                "events": [],
                "name": "ai.embed"
              },
              {
                "attributes": {
                  "ai.embeddings": [
                    "[0.1,0.2,0.3]"
                  ],
                  "ai.model.id": "mock-model-id",
                  "ai.model.provider": "mock-provider",
                  "ai.operationId": "ai.embed.doEmbed",
                  "ai.request.headers.user-agent": "ai/0.0.0-test",
                  "ai.settings.maxRetries": 2,
                  "ai.values": [
                    "\"sunny day at the beach\""
                  ],
                  "operation.name": "ai.embed.doEmbed"
                },
                "events": [],
                "name": "ai.embed.doEmbed"
              }
            ]
            """,
            NormalizeUserAgent(LegacyOpenTelemetrySupport.JsonSpans(tracer))
        );
    }

    [Fact]
    [UpstreamTest(
        Test + "should record telemetry data when enabled",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_record_telemetry_data_when_enabled()
    {
        using var tracer = new MockTracer();

        await Embed.EmbedAsync(
            new EmbedRequest
            {
                Model = MockEmbedSingle(
                    [TestValue],
                    new EmbeddingModelResponse(Embeddings, tokens: 10)
                ),
                Value = TestValue,
                Telemetry = new TelemetryOptions
                {
                    IsEnabled = true,
                    FunctionId = "test-function-id",
                    Integrations = [LegacyOpenTelemetrySupport.Create(tracer)],
                },
            }
        );

        OtelJson.Equal(
            """
            [
              {
                "attributes": {
                  "ai.embedding": "[0.1,0.2,0.3]",
                  "ai.model.id": "mock-model-id",
                  "ai.model.provider": "mock-provider",
                  "ai.operationId": "ai.embed",
                  "ai.request.headers.user-agent": "ai/0.0.0-test",
                  "ai.settings.maxRetries": 2,
                  "ai.telemetry.functionId": "test-function-id",
                  "ai.usage.tokens": 10,
                  "ai.value": "\"sunny day at the beach\"",
                  "operation.name": "ai.embed test-function-id",
                  "resource.name": "test-function-id"
                },
                "events": [],
                "name": "ai.embed"
              },
              {
                "attributes": {
                  "ai.embeddings": [
                    "[0.1,0.2,0.3]"
                  ],
                  "ai.model.id": "mock-model-id",
                  "ai.model.provider": "mock-provider",
                  "ai.operationId": "ai.embed.doEmbed",
                  "ai.request.headers.user-agent": "ai/0.0.0-test",
                  "ai.settings.maxRetries": 2,
                  "ai.telemetry.functionId": "test-function-id",
                  "ai.usage.tokens": 10,
                  "ai.values": [
                    "\"sunny day at the beach\""
                  ],
                  "operation.name": "ai.embed.doEmbed test-function-id",
                  "resource.name": "test-function-id"
                },
                "events": [],
                "name": "ai.embed.doEmbed"
              }
            ]
            """,
            NormalizeUserAgent(LegacyOpenTelemetrySupport.JsonSpans(tracer))
        );
    }

    [Fact]
    [UpstreamTest(
        Test + "should not record telemetry inputs / outputs when disabled",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_not_record_telemetry_inputs_outputs_when_disabled()
    {
        using var tracer = new MockTracer();

        await Embed.EmbedAsync(
            new EmbedRequest
            {
                Model = MockEmbedSingle(
                    [TestValue],
                    new EmbeddingModelResponse(Embeddings, tokens: 10)
                ),
                Value = TestValue,
                Telemetry = new TelemetryOptions
                {
                    IsEnabled = true,
                    RecordInputs = false,
                    RecordOutputs = false,
                    Integrations = [LegacyOpenTelemetrySupport.Create(tracer)],
                },
            }
        );

        OtelJson.Equal(
            """
            [
              {
                "attributes": {
                  "ai.model.id": "mock-model-id",
                  "ai.model.provider": "mock-provider",
                  "ai.operationId": "ai.embed",
                  "ai.request.headers.user-agent": "ai/0.0.0-test",
                  "ai.settings.maxRetries": 2,
                  "ai.usage.tokens": 10,
                  "operation.name": "ai.embed"
                },
                "events": [],
                "name": "ai.embed"
              },
              {
                "attributes": {
                  "ai.model.id": "mock-model-id",
                  "ai.model.provider": "mock-provider",
                  "ai.operationId": "ai.embed.doEmbed",
                  "ai.request.headers.user-agent": "ai/0.0.0-test",
                  "ai.settings.maxRetries": 2,
                  "ai.usage.tokens": 10,
                  "operation.name": "ai.embed.doEmbed"
                },
                "events": [],
                "name": "ai.embed.doEmbed"
              }
            ]
            """,
            NormalizeUserAgent(LegacyOpenTelemetrySupport.JsonSpans(tracer))
        );
    }

    /// <summary>The user-agent suffix carries the .NET SDK version. The snapshots pin <c>ai/0.0.0-test</c>.</summary>
    private static JsonArray NormalizeUserAgent(JsonArray spans)
    {
        foreach (var span in spans)
        {
            var attributes = span!["attributes"]!.AsObject();
            if (attributes.ContainsKey("ai.request.headers.user-agent"))
            {
                attributes["ai.request.headers.user-agent"] = "ai/0.0.0-test";
            }
        }

        return spans;
    }
}
