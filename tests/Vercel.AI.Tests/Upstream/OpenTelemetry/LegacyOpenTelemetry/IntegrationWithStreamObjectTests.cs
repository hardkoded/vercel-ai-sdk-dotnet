// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Serialization;
using Vercel.AI.GenerateObject;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream.GenerateObject.GenerateObject;
using Vercel.AI.Tests.Upstream.GenerateObject.StreamObject;
using Vercel.AI.Tests.Upstream.Telemetry;
using StreamSupport = Vercel.AI.Tests.Upstream.GenerateObject.StreamObject.StreamObjectTestSupport;

namespace Vercel.AI.Tests.Upstream.OpenTelemetry.LegacyOpenTelemetry;

/// <summary>Port of <c>legacy-open-telemetry.test.ts</c> &gt; <c>LegacyOpenTelemetry integration with streamObject</c>.</summary>
public sealed class IntegrationWithStreamObjectTests
{
    private const string Test =
        "packages/otel/src/legacy-open-telemetry.test.ts::LegacyOpenTelemetry integration with streamObject::";

    // The object of the schema. The span has the JSON of the typed object, so its property is named like the schema.
    private sealed class ContentObject
    {
        [JsonPropertyName("content")]
        public string Content { get; set; } = string.Empty;
    }

    private static StreamObjectOptions<ContentObject> ObjectOptions(ILanguageModel model) =>
        new()
        {
            Model = model,
            Schema = StreamSupport.ContentSchema,
            Prompt = "prompt",
            SerializerOptions = StreamSupport.Json,
        };

    // The text of the object, streamed in the upstream chunks.
    private static List<LanguageModelStreamPart> ObjectStream(JsonElement? providerMetadata) =>
        [
            StreamSupport.ResponseMetadata(),
            new TextStartStreamPart("1"),
            StreamSupport.Delta("{ "),
            StreamSupport.Delta("\"content\": "),
            StreamSupport.Delta("\"Hello, "),
            StreamSupport.Delta("world"),
            StreamSupport.Delta("!\""),
            StreamSupport.Delta(" }"),
            new TextEndStreamPart("1"),
            StreamSupport.Finish(providerMetadata),
        ];

    [Fact]
    [UpstreamTest(
        Test + "should record telemetry data when isEnabled is not explicitly set",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_record_telemetry_data_when_isEnabled_is_not_explicitly_set()
    {
        using var tracer = new MockTracer();
        var options = ObjectOptions(StreamSupport.Model(ObjectStream(null)));
        options.Telemetry = new TelemetryOptions
        {
            Integrations = [LegacyOpenTelemetrySupport.Create(tracer)],
        };
        options.NowMs = () => 0;

        var result = GenerateObjectTestSupport.Client().StreamObjectAsync(options);
        await StreamSupport.Collect(result.PartialObjectStream());

        OtelJson.Equal(
            """
            [
              {
                "attributes": {
                  "ai.model.id": "mock-model-id",
                  "ai.model.provider": "mock-provider",
                  "ai.operationId": "ai.streamObject",
                  "ai.prompt": "{\"prompt\":\"prompt\"}",
                  "ai.response.finishReason": "stop",
                  "ai.response.object": "{\"content\":\"Hello, world!\"}",
                  "ai.schema": "{\"$schema\":\"http://json-schema.org/draft-07/schema#\",\"type\":\"object\",\"properties\":{\"content\":{\"type\":\"string\"}},\"required\":[\"content\"],\"additionalProperties\":false}",
                  "ai.settings.maxRetries": 2,
                  "ai.settings.output": "object",
                  "ai.usage.inputTokens": 3,
                  "ai.usage.outputTokens": 10,
                  "ai.usage.totalTokens": 13,
                  "operation.name": "ai.streamObject"
                },
                "events": [],
                "name": "ai.streamObject"
              },
              {
                "attributes": {
                  "ai.model.id": "mock-model-id",
                  "ai.model.provider": "mock-provider",
                  "ai.operationId": "ai.streamObject.doStream",
                  "ai.prompt.messages": "[{\"role\":\"user\",\"content\":[{\"type\":\"text\",\"text\":\"prompt\"}]}]",
                  "ai.response.finishReason": "stop",
                  "ai.response.id": "id-0",
                  "ai.response.model": "mock-model-id",
                  "ai.response.object": "{\"content\":\"Hello, world!\"}",
                  "ai.response.timestamp": "1970-01-01T00:00:00.000Z",
                  "ai.settings.maxRetries": 2,
                  "ai.stream.msToFirstChunk": 0,
                  "ai.usage.inputTokens": 3,
                  "ai.usage.outputTokens": 10,
                  "ai.usage.totalTokens": 13,
                  "gen_ai.request.model": "mock-model-id",
                  "gen_ai.response.finish_reasons": [
                    "stop"
                  ],
                  "gen_ai.response.id": "id-0",
                  "gen_ai.response.model": "mock-model-id",
                  "gen_ai.system": "mock-provider",
                  "gen_ai.usage.input_tokens": 3,
                  "gen_ai.usage.output_tokens": 10,
                  "operation.name": "ai.streamObject.doStream"
                },
                "events": [
                  {
                    "attributes": {
                      "ai.stream.msToFirstChunk": 0
                    },
                    "name": "ai.stream.firstChunk"
                  }
                ],
                "name": "ai.streamObject.doStream"
              }
            ]
            """,
            LegacyOpenTelemetrySupport.JsonSpans(tracer)
        );
    }

    [Fact]
    [UpstreamTest(
        Test + "should record telemetry data when enabled",
        Coverage = UpstreamCoverage.Partial,
        Note = "Upstream passes topK 0.1. TopK is an int in the port, so the test passes 1 and the expected topK values are 1."
    )]
    public async Task Should_record_telemetry_data_when_enabled()
    {
        using var tracer = new MockTracer();
        var model = StreamSupport.CreateTestModel(
            ObjectStream(
                JsonSerializer.SerializeToElement(
                    new { testProvider = new { testKey = "testValue" } }
                )
            )
        );
        var options = ObjectOptions(model);
        options.SchemaName = "test-name";
        options.SchemaDescription = "test description";
        options.TopK = 1;
        options.TopP = 0.2;
        options.FrequencyPenalty = 0.3;
        options.PresencePenalty = 0.4;
        options.Temperature = 0.5;
        options.Headers = new Dictionary<string, string?>
        {
            ["header1"] = "value1",
            ["header2"] = "value2",
        };
        options.Telemetry = new TelemetryOptions
        {
            IsEnabled = true,
            FunctionId = "test-function-id",
            Integrations = [LegacyOpenTelemetrySupport.Create(tracer)],
        };
        options.NowMs = () => 0;

        var result = GenerateObjectTestSupport.Client().StreamObjectAsync(options);
        await StreamSupport.Collect(result.PartialObjectStream());

        OtelJson.Equal(
            """
            [
              {
                "attributes": {
                  "ai.model.id": "mock-model-id",
                  "ai.model.provider": "mock-provider",
                  "ai.operationId": "ai.streamObject",
                  "ai.prompt": "{\"prompt\":\"prompt\"}",
                  "ai.request.headers.header1": "value1",
                  "ai.request.headers.header2": "value2",
                  "ai.response.finishReason": "stop",
                  "ai.response.object": "{\"content\":\"Hello, world!\"}",
                  "ai.response.providerMetadata": "{\"testProvider\":{\"testKey\":\"testValue\"}}",
                  "ai.schema": "{\"$schema\":\"http://json-schema.org/draft-07/schema#\",\"type\":\"object\",\"properties\":{\"content\":{\"type\":\"string\"}},\"required\":[\"content\"],\"additionalProperties\":false}",
                  "ai.schema.description": "test description",
                  "ai.schema.name": "test-name",
                  "ai.settings.frequencyPenalty": 0.3,
                  "ai.settings.maxRetries": 2,
                  "ai.settings.output": "object",
                  "ai.settings.presencePenalty": 0.4,
                  "ai.settings.temperature": 0.5,
                  "ai.settings.topK": 1,
                  "ai.settings.topP": 0.2,
                  "ai.telemetry.functionId": "test-function-id",
                  "ai.usage.inputTokens": 3,
                  "ai.usage.outputTokens": 10,
                  "ai.usage.totalTokens": 13,
                  "operation.name": "ai.streamObject test-function-id",
                  "resource.name": "test-function-id"
                },
                "events": [],
                "name": "ai.streamObject"
              },
              {
                "attributes": {
                  "ai.model.id": "mock-model-id",
                  "ai.model.provider": "mock-provider",
                  "ai.operationId": "ai.streamObject.doStream",
                  "ai.prompt.messages": "[{\"role\":\"user\",\"content\":[{\"type\":\"text\",\"text\":\"prompt\"}]}]",
                  "ai.request.headers.header1": "value1",
                  "ai.request.headers.header2": "value2",
                  "ai.response.finishReason": "stop",
                  "ai.response.id": "id-0",
                  "ai.response.model": "mock-model-id",
                  "ai.response.object": "{\"content\":\"Hello, world!\"}",
                  "ai.response.providerMetadata": "{\"testProvider\":{\"testKey\":\"testValue\"}}",
                  "ai.response.timestamp": "1970-01-01T00:00:00.000Z",
                  "ai.settings.frequencyPenalty": 0.3,
                  "ai.settings.maxRetries": 2,
                  "ai.settings.presencePenalty": 0.4,
                  "ai.settings.temperature": 0.5,
                  "ai.settings.topK": 1,
                  "ai.settings.topP": 0.2,
                  "ai.stream.msToFirstChunk": 0,
                  "ai.telemetry.functionId": "test-function-id",
                  "ai.usage.inputTokens": 3,
                  "ai.usage.outputTokens": 10,
                  "ai.usage.totalTokens": 13,
                  "gen_ai.request.frequency_penalty": 0.3,
                  "gen_ai.request.model": "mock-model-id",
                  "gen_ai.request.presence_penalty": 0.4,
                  "gen_ai.request.temperature": 0.5,
                  "gen_ai.request.top_k": 1,
                  "gen_ai.request.top_p": 0.2,
                  "gen_ai.response.finish_reasons": [
                    "stop"
                  ],
                  "gen_ai.response.id": "id-0",
                  "gen_ai.response.model": "mock-model-id",
                  "gen_ai.system": "mock-provider",
                  "gen_ai.usage.input_tokens": 3,
                  "gen_ai.usage.output_tokens": 10,
                  "operation.name": "ai.streamObject.doStream test-function-id",
                  "resource.name": "test-function-id"
                },
                "events": [
                  {
                    "attributes": {
                      "ai.stream.msToFirstChunk": 0
                    },
                    "name": "ai.stream.firstChunk"
                  }
                ],
                "name": "ai.streamObject.doStream"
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
        var options = ObjectOptions(StreamSupport.Model(ObjectStream(null)));
        options.Telemetry = new TelemetryOptions
        {
            IsEnabled = true,
            RecordInputs = false,
            RecordOutputs = false,
            Integrations = [LegacyOpenTelemetrySupport.Create(tracer)],
        };
        options.NowMs = () => 0;

        var result = GenerateObjectTestSupport.Client().StreamObjectAsync(options);
        await StreamSupport.Collect(result.PartialObjectStream());

        OtelJson.Equal(
            """
            [
              {
                "attributes": {
                  "ai.model.id": "mock-model-id",
                  "ai.model.provider": "mock-provider",
                  "ai.operationId": "ai.streamObject",
                  "ai.response.finishReason": "stop",
                  "ai.settings.maxRetries": 2,
                  "ai.settings.output": "object",
                  "ai.usage.inputTokens": 3,
                  "ai.usage.outputTokens": 10,
                  "ai.usage.totalTokens": 13,
                  "operation.name": "ai.streamObject"
                },
                "events": [],
                "name": "ai.streamObject"
              },
              {
                "attributes": {
                  "ai.model.id": "mock-model-id",
                  "ai.model.provider": "mock-provider",
                  "ai.operationId": "ai.streamObject.doStream",
                  "ai.response.finishReason": "stop",
                  "ai.response.id": "id-0",
                  "ai.response.model": "mock-model-id",
                  "ai.response.timestamp": "1970-01-01T00:00:00.000Z",
                  "ai.settings.maxRetries": 2,
                  "ai.stream.msToFirstChunk": 0,
                  "ai.usage.inputTokens": 3,
                  "ai.usage.outputTokens": 10,
                  "ai.usage.totalTokens": 13,
                  "gen_ai.request.model": "mock-model-id",
                  "gen_ai.response.finish_reasons": [
                    "stop"
                  ],
                  "gen_ai.response.id": "id-0",
                  "gen_ai.response.model": "mock-model-id",
                  "gen_ai.system": "mock-provider",
                  "gen_ai.usage.input_tokens": 3,
                  "gen_ai.usage.output_tokens": 10,
                  "operation.name": "ai.streamObject.doStream"
                },
                "events": [
                  {
                    "attributes": {
                      "ai.stream.msToFirstChunk": 0
                    },
                    "name": "ai.stream.firstChunk"
                  }
                ],
                "name": "ai.streamObject.doStream"
              }
            ]
            """,
            LegacyOpenTelemetrySupport.JsonSpans(tracer)
        );
    }

    [Fact]
    [UpstreamTest(
        Test + "should pass correct callId to onError when doStream throws",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_pass_correct_callId_to_onError_when_doStream_throws()
    {
        var onErrorCalls = new List<TelemetryErrorEvent>();
        var options = ObjectOptions(StreamSupport.ThrowingModel(new Exception("doStream failure")));
        options.Telemetry = new TelemetryOptions
        {
            IsEnabled = true,
            Integrations =
            [
                new TestTelemetry
                {
                    OnStart = (_, _) => Task.CompletedTask,
                    OnError = (e, _) =>
                    {
                        onErrorCalls.Add(e);
                        return Task.CompletedTask;
                    },
                },
            ],
        };
        options.OnError = (_, _) => Task.CompletedTask;

        var result = GenerateObjectTestSupport.Client().StreamObjectAsync(options);
        await StreamSupport.Collect(result.PartialObjectStream());

        var call = Assert.Single(onErrorCalls);
        Assert.NotEqual("", call.CallId);
        Assert.IsAssignableFrom<Exception>(call.Error);
        Assert.Equal("doStream failure", ((Exception)call.Error).Message);
    }
}
