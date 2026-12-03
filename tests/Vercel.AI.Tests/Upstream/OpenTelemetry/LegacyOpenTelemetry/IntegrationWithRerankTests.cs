// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Operations;

namespace Vercel.AI.Tests.Upstream.OpenTelemetry.LegacyOpenTelemetry;

/// <summary>Port of <c>legacy-open-telemetry.test.ts</c> &gt; <c>LegacyOpenTelemetry integration with rerank</c>.</summary>
public sealed class IntegrationWithRerankTests
{
    private const string Test =
        "packages/otel/src/legacy-open-telemetry.test.ts::LegacyOpenTelemetry integration with rerank::";

    private static readonly RerankFake RerankModel = new();

    [Fact]
    [UpstreamTest(
        Test + "should record telemetry data when isEnabled is not explicitly set",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_record_telemetry_data_when_isEnabled_is_not_explicitly_set()
    {
        using var tracer = new MockTracer();

        await Rerank.RerankAsync(
            new RerankRequest
            {
                Model = RerankModel,
                Documents =
                [
                    "sunny day at the beach",
                    "rainy day in the city",
                    "cloudy day in the mountains",
                ],
                Query = "rainy day",
                TopN = 3,
                Telemetry = new TelemetryOptions
                {
                    Integrations = [LegacyOpenTelemetrySupport.Create(tracer)],
                },
            }
        );

        OtelJson.Equal(
            """
            [
              {
                "attributes": {
                  "ai.documents": [
                    "\"sunny day at the beach\"",
                    "\"rainy day in the city\"",
                    "\"cloudy day in the mountains\""
                  ],
                  "ai.model.id": "mock-model-id",
                  "ai.model.provider": "mock-provider",
                  "ai.operationId": "ai.rerank",
                  "ai.settings.maxRetries": 2,
                  "operation.name": "ai.rerank"
                },
                "events": [],
                "name": "ai.rerank"
              },
              {
                "attributes": {
                  "ai.documents": [
                    "\"sunny day at the beach\"",
                    "\"rainy day in the city\"",
                    "\"cloudy day in the mountains\""
                  ],
                  "ai.model.id": "mock-model-id",
                  "ai.model.provider": "mock-provider",
                  "ai.operationId": "ai.rerank.doRerank",
                  "ai.ranking": [
                    "{\"index\":2,\"relevanceScore\":0.9}",
                    "{\"index\":0,\"relevanceScore\":0.8}",
                    "{\"index\":1,\"relevanceScore\":0.7}"
                  ],
                  "ai.ranking.type": "text",
                  "ai.settings.maxRetries": 2,
                  "operation.name": "ai.rerank.doRerank"
                },
                "events": [],
                "name": "ai.rerank.doRerank"
              }
            ]
            """,
            LegacyOpenTelemetrySupport.JsonSpans(tracer)
        );
    }

    [Fact]
    [UpstreamTest(
        Test + "should record telemetry data when enabled (single call path)",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_record_telemetry_data_when_enabled_single_call_path()
    {
        using var tracer = new MockTracer();

        await Rerank.RerankAsync(
            new RerankRequest
            {
                Model = RerankModel,
                Documents =
                [
                    "sunny day at the beach",
                    "rainy day in the city",
                    "cloudy day in the mountains",
                ],
                Query = "rainy day",
                TopN = 3,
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
                  "ai.documents": [
                    "\"sunny day at the beach\"",
                    "\"rainy day in the city\"",
                    "\"cloudy day in the mountains\""
                  ],
                  "ai.model.id": "mock-model-id",
                  "ai.model.provider": "mock-provider",
                  "ai.operationId": "ai.rerank",
                  "ai.settings.maxRetries": 2,
                  "ai.telemetry.functionId": "test-function-id",
                  "operation.name": "ai.rerank test-function-id",
                  "resource.name": "test-function-id"
                },
                "events": [],
                "name": "ai.rerank"
              },
              {
                "attributes": {
                  "ai.documents": [
                    "\"sunny day at the beach\"",
                    "\"rainy day in the city\"",
                    "\"cloudy day in the mountains\""
                  ],
                  "ai.model.id": "mock-model-id",
                  "ai.model.provider": "mock-provider",
                  "ai.operationId": "ai.rerank.doRerank",
                  "ai.ranking": [
                    "{\"index\":2,\"relevanceScore\":0.9}",
                    "{\"index\":0,\"relevanceScore\":0.8}",
                    "{\"index\":1,\"relevanceScore\":0.7}"
                  ],
                  "ai.ranking.type": "text",
                  "ai.settings.maxRetries": 2,
                  "ai.telemetry.functionId": "test-function-id",
                  "operation.name": "ai.rerank.doRerank test-function-id",
                  "resource.name": "test-function-id"
                },
                "events": [],
                "name": "ai.rerank.doRerank"
              }
            ]
            """,
            LegacyOpenTelemetrySupport.JsonSpans(tracer)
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

        await Rerank.RerankAsync(
            new RerankRequest
            {
                Model = RerankModel,
                Documents =
                [
                    "sunny day at the beach",
                    "rainy day in the city",
                    "cloudy day in the mountains",
                ],
                Query = "rainy day",
                TopN = 3,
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
                  "ai.operationId": "ai.rerank",
                  "ai.settings.maxRetries": 2,
                  "operation.name": "ai.rerank"
                },
                "events": [],
                "name": "ai.rerank"
              },
              {
                "attributes": {
                  "ai.model.id": "mock-model-id",
                  "ai.model.provider": "mock-provider",
                  "ai.operationId": "ai.rerank.doRerank",
                  "ai.ranking.type": "text",
                  "ai.settings.maxRetries": 2,
                  "operation.name": "ai.rerank.doRerank"
                },
                "events": [],
                "name": "ai.rerank.doRerank"
              }
            ]
            """,
            LegacyOpenTelemetrySupport.JsonSpans(tracer)
        );
    }

    private sealed class RerankFake : IRerankCaller
    {
        public string Provider => "mock-provider";

        public string ModelId => "mock-model-id";

        public Task<RerankModelResponse> DoRerankAsync(
            RerankModelCall call,
            CancellationToken cancellationToken
        ) =>
            Task.FromResult(
                new RerankModelResponse(
                    [
                        new RerankModelRank(2, 0.9),
                        new RerankModelRank(0, 0.8),
                        new RerankModelRank(1, 0.7),
                    ],
                    providerMetadata: OperationJson.Parse(
                        "{\"aProvider\":{\"someResponseKey\":\"someResponseValue\"}}"
                    ),
                    response: new ProviderResponse(
                        new Dictionary<string, string> { ["content-type"] = "application/json" },
                        OperationJson.Parse("{\"id\":\"123\"}")
                    )
                )
            );
    }
}
