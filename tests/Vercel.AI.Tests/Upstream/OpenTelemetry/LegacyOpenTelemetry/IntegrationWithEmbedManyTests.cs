// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.Operations;

namespace Vercel.AI.Tests.Upstream.OpenTelemetry.LegacyOpenTelemetry;

/// <summary>Port of <c>legacy-open-telemetry.test.ts</c> &gt; <c>LegacyOpenTelemetry integration with embedMany</c>.</summary>
public sealed class IntegrationWithEmbedManyTests
{
    private const string Test =
        "packages/otel/src/legacy-open-telemetry.test.ts::LegacyOpenTelemetry integration with embedMany::";

    private static readonly double[][] DummyEmbeddings =
    [
        [0.1, 0.2, 0.3],
        [0.4, 0.5, 0.6],
        [0.7, 0.8, 0.9],
    ];

    private static readonly string[] TestValues =
    [
        "sunny day at the beach",
        "rainy afternoon in the city",
        "snowy night in the mountains",
    ];

    /// <summary>Port of <c>mockEmbedMany</c>.</summary>
    private static IntegrationEmbeddingModel MockEmbedMany(
        IReadOnlyList<string> expectedValues,
        EmbeddingModelResponse response,
        int? maxEmbeddingsPerCall
    ) =>
        new(call =>
        {
            Assert.Equal(expectedValues, call.Values);
            return Task.FromResult(response);
        })
        {
            MaxEmbeddingsPerCall = maxEmbeddingsPerCall,
        };

    [Fact]
    [UpstreamTest(
        Test + "should record telemetry data when isEnabled is not explicitly set",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_record_telemetry_data_when_isEnabled_is_not_explicitly_set()
    {
        using var tracer = new MockTracer();

        await EmbedMany.EmbedManyAsync(
            new EmbedManyRequest
            {
                Model = MockEmbedMany(
                    TestValues,
                    new EmbeddingModelResponse(DummyEmbeddings),
                    maxEmbeddingsPerCall: 5
                ),
                Values = TestValues,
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
                  "ai.embeddings": [
                    "[0.1,0.2,0.3]",
                    "[0.4,0.5,0.6]",
                    "[0.7,0.8,0.9]"
                  ],
                  "ai.model.id": "mock-model-id",
                  "ai.model.provider": "mock-provider",
                  "ai.operationId": "ai.embedMany",
                  "ai.request.headers.user-agent": "ai/0.0.0-test",
                  "ai.settings.maxRetries": 2,
                  "ai.values": [
                    "\"sunny day at the beach\"",
                    "\"rainy afternoon in the city\"",
                    "\"snowy night in the mountains\""
                  ],
                  "operation.name": "ai.embedMany"
                },
                "events": [],
                "name": "ai.embedMany"
              },
              {
                "attributes": {
                  "ai.embeddings": [
                    "[0.1,0.2,0.3]",
                    "[0.4,0.5,0.6]",
                    "[0.7,0.8,0.9]"
                  ],
                  "ai.model.id": "mock-model-id",
                  "ai.model.provider": "mock-provider",
                  "ai.operationId": "ai.embedMany.doEmbed",
                  "ai.request.headers.user-agent": "ai/0.0.0-test",
                  "ai.settings.maxRetries": 2,
                  "ai.values": [
                    "\"sunny day at the beach\"",
                    "\"rainy afternoon in the city\"",
                    "\"snowy night in the mountains\""
                  ],
                  "operation.name": "ai.embedMany.doEmbed"
                },
                "events": [],
                "name": "ai.embedMany.doEmbed"
              }
            ]
            """,
            NormalizeUserAgent(LegacyOpenTelemetrySupport.JsonSpans(tracer))
        );
    }

    [Fact]
    [UpstreamTest(
        Test + "should record telemetry data when enabled (multiple calls path)",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_record_telemetry_data_when_enabled_multiple_calls_path()
    {
        using var tracer = new MockTracer();
        var callCount = 0;

        await EmbedMany.EmbedManyAsync(
            new EmbedManyRequest
            {
                Model = new IntegrationEmbeddingModel(call =>
                {
                    switch (callCount++)
                    {
                        case 0:
                            Assert.Equal(TestValues.Take(2), call.Values);
                            return Task.FromResult(
                                new EmbeddingModelResponse(
                                    DummyEmbeddings.Take(2).ToArray(),
                                    tokens: 10
                                )
                            );
                        case 1:
                            Assert.Equal(TestValues.Skip(2), call.Values);
                            return Task.FromResult(
                                new EmbeddingModelResponse(
                                    DummyEmbeddings.Skip(2).ToArray(),
                                    tokens: 20
                                )
                            );
                        default:
                            throw new InvalidOperationException("Unexpected call");
                    }
                })
                {
                    MaxEmbeddingsPerCall = 2,
                },
                Values = TestValues,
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
                  "ai.embeddings": [
                    "[0.1,0.2,0.3]",
                    "[0.4,0.5,0.6]",
                    "[0.7,0.8,0.9]"
                  ],
                  "ai.model.id": "mock-model-id",
                  "ai.model.provider": "mock-provider",
                  "ai.operationId": "ai.embedMany",
                  "ai.request.headers.user-agent": "ai/0.0.0-test",
                  "ai.settings.maxRetries": 2,
                  "ai.telemetry.functionId": "test-function-id",
                  "ai.usage.tokens": 30,
                  "ai.values": [
                    "\"sunny day at the beach\"",
                    "\"rainy afternoon in the city\"",
                    "\"snowy night in the mountains\""
                  ],
                  "operation.name": "ai.embedMany test-function-id",
                  "resource.name": "test-function-id"
                },
                "events": [],
                "name": "ai.embedMany"
              },
              {
                "attributes": {
                  "ai.embeddings": [
                    "[0.1,0.2,0.3]",
                    "[0.4,0.5,0.6]"
                  ],
                  "ai.model.id": "mock-model-id",
                  "ai.model.provider": "mock-provider",
                  "ai.operationId": "ai.embedMany.doEmbed",
                  "ai.request.headers.user-agent": "ai/0.0.0-test",
                  "ai.settings.maxRetries": 2,
                  "ai.telemetry.functionId": "test-function-id",
                  "ai.usage.tokens": 10,
                  "ai.values": [
                    "\"sunny day at the beach\"",
                    "\"rainy afternoon in the city\""
                  ],
                  "operation.name": "ai.embedMany.doEmbed test-function-id",
                  "resource.name": "test-function-id"
                },
                "events": [],
                "name": "ai.embedMany.doEmbed"
              },
              {
                "attributes": {
                  "ai.embeddings": [
                    "[0.7,0.8,0.9]"
                  ],
                  "ai.model.id": "mock-model-id",
                  "ai.model.provider": "mock-provider",
                  "ai.operationId": "ai.embedMany.doEmbed",
                  "ai.request.headers.user-agent": "ai/0.0.0-test",
                  "ai.settings.maxRetries": 2,
                  "ai.telemetry.functionId": "test-function-id",
                  "ai.usage.tokens": 20,
                  "ai.values": [
                    "\"snowy night in the mountains\""
                  ],
                  "operation.name": "ai.embedMany.doEmbed test-function-id",
                  "resource.name": "test-function-id"
                },
                "events": [],
                "name": "ai.embedMany.doEmbed"
              }
            ]
            """,
            NormalizeUserAgent(LegacyOpenTelemetrySupport.JsonSpans(tracer))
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

        await EmbedMany.EmbedManyAsync(
            new EmbedManyRequest
            {
                Model = MockEmbedMany(
                    TestValues,
                    new EmbeddingModelResponse(DummyEmbeddings, tokens: 10),
                    maxEmbeddingsPerCall: null
                ),
                Values = TestValues,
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
                  "ai.embeddings": [
                    "[0.1,0.2,0.3]",
                    "[0.4,0.5,0.6]",
                    "[0.7,0.8,0.9]"
                  ],
                  "ai.model.id": "mock-model-id",
                  "ai.model.provider": "mock-provider",
                  "ai.operationId": "ai.embedMany",
                  "ai.request.headers.user-agent": "ai/0.0.0-test",
                  "ai.settings.maxRetries": 2,
                  "ai.telemetry.functionId": "test-function-id",
                  "ai.usage.tokens": 10,
                  "ai.values": [
                    "\"sunny day at the beach\"",
                    "\"rainy afternoon in the city\"",
                    "\"snowy night in the mountains\""
                  ],
                  "operation.name": "ai.embedMany test-function-id",
                  "resource.name": "test-function-id"
                },
                "events": [],
                "name": "ai.embedMany"
              },
              {
                "attributes": {
                  "ai.embeddings": [
                    "[0.1,0.2,0.3]",
                    "[0.4,0.5,0.6]",
                    "[0.7,0.8,0.9]"
                  ],
                  "ai.model.id": "mock-model-id",
                  "ai.model.provider": "mock-provider",
                  "ai.operationId": "ai.embedMany.doEmbed",
                  "ai.request.headers.user-agent": "ai/0.0.0-test",
                  "ai.settings.maxRetries": 2,
                  "ai.telemetry.functionId": "test-function-id",
                  "ai.usage.tokens": 10,
                  "ai.values": [
                    "\"sunny day at the beach\"",
                    "\"rainy afternoon in the city\"",
                    "\"snowy night in the mountains\""
                  ],
                  "operation.name": "ai.embedMany.doEmbed test-function-id",
                  "resource.name": "test-function-id"
                },
                "events": [],
                "name": "ai.embedMany.doEmbed"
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

        await EmbedMany.EmbedManyAsync(
            new EmbedManyRequest
            {
                Model = MockEmbedMany(
                    TestValues,
                    new EmbeddingModelResponse(DummyEmbeddings, tokens: 10),
                    maxEmbeddingsPerCall: null
                ),
                Values = TestValues,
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
                  "ai.operationId": "ai.embedMany",
                  "ai.request.headers.user-agent": "ai/0.0.0-test",
                  "ai.settings.maxRetries": 2,
                  "ai.usage.tokens": 10,
                  "operation.name": "ai.embedMany"
                },
                "events": [],
                "name": "ai.embedMany"
              },
              {
                "attributes": {
                  "ai.model.id": "mock-model-id",
                  "ai.model.provider": "mock-provider",
                  "ai.operationId": "ai.embedMany.doEmbed",
                  "ai.request.headers.user-agent": "ai/0.0.0-test",
                  "ai.settings.maxRetries": 2,
                  "ai.usage.tokens": 10,
                  "operation.name": "ai.embedMany.doEmbed"
                },
                "events": [],
                "name": "ai.embedMany.doEmbed"
              }
            ]
            """,
            NormalizeUserAgent(LegacyOpenTelemetrySupport.JsonSpans(tracer))
        );
    }

    [Fact]
    [UpstreamTest(
        Test + "should correctly track telemetry spans for parallel doEmbed calls",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_correctly_track_telemetry_spans_for_parallel_doEmbed_calls()
    {
        using var tracer = new MockTracer();
        var resolvables = new[]
        {
            new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously),
            new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously),
            new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously),
        };

        var callCount = -1;

        var embedManyTask = EmbedMany.EmbedManyAsync(
            new EmbedManyRequest
            {
                Model = new IntegrationEmbeddingModel(async _ =>
                {
                    var index = Interlocked.Increment(ref callCount);
                    await resolvables[index].Task;
                    return new EmbeddingModelResponse(
                        [DummyEmbeddings[index]],
                        tokens: (index + 1) * 10
                    );
                })
                {
                    SupportsParallelCalls = true,
                    MaxEmbeddingsPerCall = 1,
                },
                Values = TestValues,
                Telemetry = new TelemetryOptions
                {
                    IsEnabled = true,
                    Integrations = [LegacyOpenTelemetrySupport.Create(tracer)],
                },
            }
        );

        resolvables[0].SetResult();
        resolvables[1].SetResult();
        resolvables[2].SetResult();

        await embedManyTask;

        var doEmbedSpans = LegacyOpenTelemetrySupport
            .JsonSpans(tracer)
            .Where(s => (string?)s!["name"] == "ai.embedMany.doEmbed")
            .ToList();

        Assert.Equal(3, doEmbedSpans.Count);

        Assert.Equal(10, (int)doEmbedSpans[0]!["attributes"]!["ai.usage.tokens"]!);
        Assert.Equal(20, (int)doEmbedSpans[1]!["attributes"]!["ai.usage.tokens"]!);
        Assert.Equal(30, (int)doEmbedSpans[2]!["attributes"]!["ai.usage.tokens"]!);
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
