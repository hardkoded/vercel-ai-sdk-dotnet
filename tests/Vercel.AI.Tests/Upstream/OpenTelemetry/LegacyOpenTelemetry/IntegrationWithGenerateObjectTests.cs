// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using Vercel.AI.GenerateObject;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream.GenerateObject.GenerateObject;

namespace Vercel.AI.Tests.Upstream.OpenTelemetry.LegacyOpenTelemetry;

/// <summary>Port of <c>legacy-open-telemetry.test.ts</c> &gt; <c>LegacyOpenTelemetry integration with generateObject</c>.</summary>
public sealed class IntegrationWithGenerateObjectTests
{
    private const string Test =
        "packages/otel/src/legacy-open-telemetry.test.ts::LegacyOpenTelemetry integration with generateObject::";

    // The object of the schema. The span has the JSON of the typed object, so its property is named like the schema.
    private sealed class ContentObject
    {
        [JsonPropertyName("content")]
        public string Content { get; set; } = string.Empty;
    }

    private static GenerateObjectOptions<ContentObject> ObjectOptions(ILanguageModel model) =>
        new()
        {
            Model = model,
            Schema = GenerateObjectTestSupport.ContentSchema,
            Prompt = "prompt",
            SerializerOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true },
        };

    // The snapshot has the user agent header of the upstream test setup (ai/0.0.0-test). The port sends the version of the library.
    private static JsonArray Normalize(JsonArray spans)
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

    [Fact]
    [UpstreamTest(
        Test + "should record telemetry data when isEnabled is not explicitly set",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_record_telemetry_data_when_isEnabled_is_not_explicitly_set()
    {
        using var tracer = new MockTracer();
        var model = new GenerateObjectTestModel
        {
            Generate = _ => GenerateObjectTestSupport.Result("{ \"content\": \"Hello, world!\" }"),
        };
        var options = ObjectOptions(model);
        options.Telemetry = new TelemetryOptions
        {
            Integrations = [LegacyOpenTelemetrySupport.Create(tracer)],
        };

        await GenerateObjectTestSupport.Client().GenerateObjectAsync(options);

        OtelJson.Equal(
            """
            [
              {
                "attributes": {
                  "ai.model.id": "mock-model-id",
                  "ai.model.provider": "mock-provider",
                  "ai.operationId": "ai.generateObject",
                  "ai.prompt": "{\"prompt\":\"prompt\"}",
                  "ai.request.headers.user-agent": "ai/0.0.0-test",
                  "ai.response.finishReason": "stop",
                  "ai.response.object": "{\"content\":\"Hello, world!\"}",
                  "ai.schema": "{\"$schema\":\"http://json-schema.org/draft-07/schema#\",\"type\":\"object\",\"properties\":{\"content\":{\"type\":\"string\"}},\"required\":[\"content\"],\"additionalProperties\":false}",
                  "ai.settings.maxRetries": 2,
                  "ai.settings.output": "object",
                  "ai.usage.inputTokens": 10,
                  "ai.usage.outputTokens": 20,
                  "ai.usage.totalTokens": 30,
                  "operation.name": "ai.generateObject"
                },
                "events": [],
                "name": "ai.generateObject"
              },
              {
                "attributes": {
                  "ai.model.id": "mock-model-id",
                  "ai.model.provider": "mock-provider",
                  "ai.operationId": "ai.generateObject.doGenerate",
                  "ai.prompt.messages": "[{\"role\":\"user\",\"content\":[{\"type\":\"text\",\"text\":\"prompt\"}]}]",
                  "ai.request.headers.user-agent": "ai/0.0.0-test",
                  "ai.response.finishReason": "stop",
                  "ai.response.id": "id-1",
                  "ai.response.model": "m-1",
                  "ai.response.object": "{\"content\":\"Hello, world!\"}",
                  "ai.response.timestamp": "1970-01-01T00:00:00.123Z",
                  "ai.settings.maxRetries": 2,
                  "ai.usage.inputTokens": 10,
                  "ai.usage.outputTokens": 20,
                  "ai.usage.totalTokens": 30,
                  "gen_ai.request.model": "mock-model-id",
                  "gen_ai.response.finish_reasons": [
                    "stop"
                  ],
                  "gen_ai.response.id": "id-1",
                  "gen_ai.response.model": "m-1",
                  "gen_ai.system": "mock-provider",
                  "gen_ai.usage.input_tokens": 10,
                  "gen_ai.usage.output_tokens": 20,
                  "operation.name": "ai.generateObject.doGenerate"
                },
                "events": [],
                "name": "ai.generateObject.doGenerate"
              }
            ]
            """,
            Normalize(LegacyOpenTelemetrySupport.JsonSpans(tracer))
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
        var model = new GenerateObjectTestModel
        {
            Generate = _ => new LanguageModelGenerateResult(
                [new GeneratedText("{ \"content\": \"Hello, world!\" }")],
                FinishReason.Stop,
                new LanguageModelUsage(10, 20, 30),
                "stop",
                responseId: "test-id-from-model",
                responseModelId: "test-response-model-id",
                responseTimestamp: DateTimeOffset.FromUnixTimeMilliseconds(10000),
                providerMetadata: JsonSerializer.SerializeToElement(
                    new { testProvider = new { testKey = "testValue" } }
                )
            ),
        };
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

        await GenerateObjectTestSupport.Client().GenerateObjectAsync(options);

        OtelJson.Equal(
            """
            [
              {
                "attributes": {
                  "ai.model.id": "mock-model-id",
                  "ai.model.provider": "mock-provider",
                  "ai.operationId": "ai.generateObject",
                  "ai.prompt": "{\"prompt\":\"prompt\"}",
                  "ai.request.headers.header1": "value1",
                  "ai.request.headers.header2": "value2",
                  "ai.request.headers.user-agent": "ai/0.0.0-test",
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
                  "ai.usage.inputTokens": 10,
                  "ai.usage.outputTokens": 20,
                  "ai.usage.totalTokens": 30,
                  "operation.name": "ai.generateObject test-function-id",
                  "resource.name": "test-function-id"
                },
                "events": [],
                "name": "ai.generateObject"
              },
              {
                "attributes": {
                  "ai.model.id": "mock-model-id",
                  "ai.model.provider": "mock-provider",
                  "ai.operationId": "ai.generateObject.doGenerate",
                  "ai.prompt.messages": "[{\"role\":\"user\",\"content\":[{\"type\":\"text\",\"text\":\"prompt\"}]}]",
                  "ai.request.headers.header1": "value1",
                  "ai.request.headers.header2": "value2",
                  "ai.request.headers.user-agent": "ai/0.0.0-test",
                  "ai.response.finishReason": "stop",
                  "ai.response.id": "test-id-from-model",
                  "ai.response.model": "test-response-model-id",
                  "ai.response.object": "{\"content\":\"Hello, world!\"}",
                  "ai.response.providerMetadata": "{\"testProvider\":{\"testKey\":\"testValue\"}}",
                  "ai.response.timestamp": "1970-01-01T00:00:10.000Z",
                  "ai.settings.frequencyPenalty": 0.3,
                  "ai.settings.maxRetries": 2,
                  "ai.settings.presencePenalty": 0.4,
                  "ai.settings.temperature": 0.5,
                  "ai.settings.topK": 1,
                  "ai.settings.topP": 0.2,
                  "ai.telemetry.functionId": "test-function-id",
                  "ai.usage.inputTokens": 10,
                  "ai.usage.outputTokens": 20,
                  "ai.usage.totalTokens": 30,
                  "gen_ai.request.frequency_penalty": 0.3,
                  "gen_ai.request.model": "mock-model-id",
                  "gen_ai.request.presence_penalty": 0.4,
                  "gen_ai.request.temperature": 0.5,
                  "gen_ai.request.top_k": 1,
                  "gen_ai.request.top_p": 0.2,
                  "gen_ai.response.finish_reasons": [
                    "stop"
                  ],
                  "gen_ai.response.id": "test-id-from-model",
                  "gen_ai.response.model": "test-response-model-id",
                  "gen_ai.system": "mock-provider",
                  "gen_ai.usage.input_tokens": 10,
                  "gen_ai.usage.output_tokens": 20,
                  "operation.name": "ai.generateObject.doGenerate test-function-id",
                  "resource.name": "test-function-id"
                },
                "events": [],
                "name": "ai.generateObject.doGenerate"
              }
            ]
            """,
            Normalize(LegacyOpenTelemetrySupport.JsonSpans(tracer))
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
        var model = new GenerateObjectTestModel
        {
            Generate = _ => new LanguageModelGenerateResult(
                [new GeneratedText("{ \"content\": \"Hello, world!\" }")],
                FinishReason.Stop,
                new LanguageModelUsage(10, 20, 30),
                "stop",
                responseId: "test-id-from-model",
                responseModelId: "test-response-model-id",
                responseTimestamp: DateTimeOffset.FromUnixTimeMilliseconds(10000)
            ),
        };
        var options = ObjectOptions(model);
        options.Telemetry = new TelemetryOptions
        {
            IsEnabled = true,
            RecordInputs = false,
            RecordOutputs = false,
            Integrations = [LegacyOpenTelemetrySupport.Create(tracer)],
        };

        await GenerateObjectTestSupport.Client().GenerateObjectAsync(options);

        OtelJson.Equal(
            """
            [
              {
                "attributes": {
                  "ai.model.id": "mock-model-id",
                  "ai.model.provider": "mock-provider",
                  "ai.operationId": "ai.generateObject",
                  "ai.request.headers.user-agent": "ai/0.0.0-test",
                  "ai.response.finishReason": "stop",
                  "ai.settings.maxRetries": 2,
                  "ai.settings.output": "object",
                  "ai.usage.inputTokens": 10,
                  "ai.usage.outputTokens": 20,
                  "ai.usage.totalTokens": 30,
                  "operation.name": "ai.generateObject"
                },
                "events": [],
                "name": "ai.generateObject"
              },
              {
                "attributes": {
                  "ai.model.id": "mock-model-id",
                  "ai.model.provider": "mock-provider",
                  "ai.operationId": "ai.generateObject.doGenerate",
                  "ai.request.headers.user-agent": "ai/0.0.0-test",
                  "ai.response.finishReason": "stop",
                  "ai.response.id": "test-id-from-model",
                  "ai.response.model": "test-response-model-id",
                  "ai.response.timestamp": "1970-01-01T00:00:10.000Z",
                  "ai.settings.maxRetries": 2,
                  "ai.usage.inputTokens": 10,
                  "ai.usage.outputTokens": 20,
                  "ai.usage.totalTokens": 30,
                  "gen_ai.request.model": "mock-model-id",
                  "gen_ai.response.finish_reasons": [
                    "stop"
                  ],
                  "gen_ai.response.id": "test-id-from-model",
                  "gen_ai.response.model": "test-response-model-id",
                  "gen_ai.system": "mock-provider",
                  "gen_ai.usage.input_tokens": 10,
                  "gen_ai.usage.output_tokens": 20,
                  "operation.name": "ai.generateObject.doGenerate"
                },
                "events": [],
                "name": "ai.generateObject.doGenerate"
              }
            ]
            """,
            Normalize(LegacyOpenTelemetrySupport.JsonSpans(tracer))
        );
    }
}
