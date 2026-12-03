// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream.Telemetry;
using static Vercel.AI.Tests.Upstream.OpenTelemetry.LegacyOpenTelemetry.IntegrationTestSupport;

namespace Vercel.AI.Tests.Upstream.OpenTelemetry.LegacyOpenTelemetry;

/// <summary>Port of <c>legacy-open-telemetry.test.ts</c> &gt; <c>LegacyOpenTelemetry integration with streamText</c>.</summary>
public sealed class IntegrationWithStreamTextTests
{
    private const string Test =
        "packages/otel/src/legacy-open-telemetry.test.ts::LegacyOpenTelemetry integration with streamText::";

    [Fact]
    [UpstreamTest(
        Test + "should record telemetry data when isEnabled is not explicitly set",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_record_telemetry_data_when_isEnabled_is_not_explicitly_set()
    {
        using var tracer = new MockTracer();

        var result = Client()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = CreateStreamTestModel(),
                    Prompt = "test-input",
                    Telemetry = new TelemetryOptions
                    {
                        Integrations = [LegacyOpenTelemetrySupport.Create(tracer)],
                    },
                    NowMs = MockTokenStreamTextTelemetryNow(),
                }
            );

        await result.ConsumeStreamAsync();

        OtelJson.Equal(
            """
            [
              {
                "attributes": {
                  "ai.model.id": "mock-model-id",
                  "ai.model.provider": "mock-provider",
                  "ai.operationId": "ai.streamText",
                  "ai.prompt": "{\"messages\":[{\"role\":\"user\",\"content\":\"test-input\"}]}",
                  "ai.response.finishReason": "stop",
                  "ai.response.providerMetadata": "{\"testProvider\":{\"testKey\":\"testValue\"}}",
                  "ai.response.text": "Hello, world!",
                  "ai.settings.maxRetries": 2,
                  "ai.usage.inputTokenDetails.noCacheTokens": 3,
                  "ai.usage.inputTokens": 3,
                  "ai.usage.outputTokenDetails.textTokens": 10,
                  "ai.usage.outputTokens": 10,
                  "ai.usage.totalTokens": 13,
                  "operation.name": "ai.streamText"
                },
                "events": [],
                "name": "ai.streamText"
              },
              {
                "attributes": {
                  "ai.model.id": "mock-model-id",
                  "ai.model.provider": "mock-provider",
                  "ai.operationId": "ai.streamText.doStream",
                  "ai.prompt.messages": "[{\"role\":\"user\",\"content\":[{\"type\":\"text\",\"text\":\"test-input\"}]}]",
                  "ai.prompt.toolChoice": "{\"type\":\"auto\"}",
                  "ai.response.avgOutputTokensPerSecond": 20,
                  "ai.response.finishReason": "stop",
                  "ai.response.id": "id-0",
                  "ai.response.model": "mock-model-id",
                  "ai.response.msToFinish": 500,
                  "ai.response.msToFirstChunk": 100,
                  "ai.response.providerMetadata": "{\"testProvider\":{\"testKey\":\"testValue\"}}",
                  "ai.response.text": "Hello, world!",
                  "ai.response.timestamp": "1970-01-01T00:00:00.000Z",
                  "ai.settings.maxRetries": 2,
                  "ai.usage.inputTokenDetails.noCacheTokens": 3,
                  "ai.usage.inputTokens": 3,
                  "ai.usage.outputTokenDetails.textTokens": 10,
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
                  "operation.name": "ai.streamText.doStream"
                },
                "events": [
                  {
                    "attributes": {
                      "ai.response.msToFirstChunk": 100
                    },
                    "name": "ai.stream.firstChunk"
                  },
                  {
                    "attributes": {
                      "ai.response.avgOutputTokensPerSecond": 20,
                      "ai.response.msToFinish": 500
                    },
                    "name": "ai.stream.finish"
                  }
                ],
                "name": "ai.streamText.doStream"
              }
            ]
            """,
            JsonSpans(tracer)
        );
    }

    [Fact]
    [UpstreamTest(
        Test + "should record telemetry data when enabled",
        Coverage = UpstreamCoverage.Partial,
        Note = "topK is 1 instead of 0.1, because TopK of StreamTextOptions is an int. The snapshot has 1 for ai.settings.topK and gen_ai.request.top_k."
    )]
    public async Task Should_record_telemetry_data_when_enabled()
    {
        using var tracer = new MockTracer();

        var result = Client()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = CreateStreamTestModel(),
                    Prompt = "test-input",
                    TopK = 1,
                    TopP = 0.2,
                    FrequencyPenalty = 0.3,
                    PresencePenalty = 0.4,
                    Temperature = 0.5,
                    StopSequences = ["stop"],
                    RuntimeContext = new Dictionary<string, object?>
                    {
                        ["test1"] = "value1",
                        ["test2"] = false,
                    },
                    Headers = new Dictionary<string, string?>
                    {
                        ["header1"] = "value1",
                        ["header2"] = "value2",
                    },
                    Telemetry = new TelemetryOptions
                    {
                        IsEnabled = true,
                        FunctionId = "test-function-id",
                        IncludeRuntimeContext = new Dictionary<string, bool>
                        {
                            ["test1"] = true,
                            ["test2"] = true,
                        },
                        Integrations = [LegacyOpenTelemetrySupport.Create(tracer)],
                    },
                    NowMs = MockTokenStreamTextTelemetryNow(),
                }
            );

        await result.ConsumeStreamAsync();

        OtelJson.Equal(
            """
            [
              {
                "attributes": {
                  "ai.model.id": "mock-model-id",
                  "ai.model.provider": "mock-provider",
                  "ai.operationId": "ai.streamText",
                  "ai.prompt": "{\"messages\":[{\"role\":\"user\",\"content\":\"test-input\"}]}",
                  "ai.request.headers.header1": "value1",
                  "ai.request.headers.header2": "value2",
                  "ai.response.finishReason": "stop",
                  "ai.response.providerMetadata": "{\"testProvider\":{\"testKey\":\"testValue\"}}",
                  "ai.response.text": "Hello, world!",
                  "ai.settings.context.test1": "value1",
                  "ai.settings.context.test2": false,
                  "ai.settings.frequencyPenalty": 0.3,
                  "ai.settings.maxRetries": 2,
                  "ai.settings.presencePenalty": 0.4,
                  "ai.settings.stopSequences": [
                    "stop"
                  ],
                  "ai.settings.temperature": 0.5,
                  "ai.settings.topK": 1,
                  "ai.settings.topP": 0.2,
                  "ai.telemetry.functionId": "test-function-id",
                  "ai.usage.inputTokenDetails.noCacheTokens": 3,
                  "ai.usage.inputTokens": 3,
                  "ai.usage.outputTokenDetails.textTokens": 10,
                  "ai.usage.outputTokens": 10,
                  "ai.usage.totalTokens": 13,
                  "operation.name": "ai.streamText test-function-id",
                  "resource.name": "test-function-id"
                },
                "events": [],
                "name": "ai.streamText"
              },
              {
                "attributes": {
                  "ai.model.id": "mock-model-id",
                  "ai.model.provider": "mock-provider",
                  "ai.operationId": "ai.streamText.doStream",
                  "ai.prompt.messages": "[{\"role\":\"user\",\"content\":[{\"type\":\"text\",\"text\":\"test-input\"}]}]",
                  "ai.prompt.toolChoice": "{\"type\":\"auto\"}",
                  "ai.request.headers.header1": "value1",
                  "ai.request.headers.header2": "value2",
                  "ai.response.avgOutputTokensPerSecond": 20,
                  "ai.response.finishReason": "stop",
                  "ai.response.id": "id-0",
                  "ai.response.model": "mock-model-id",
                  "ai.response.msToFinish": 500,
                  "ai.response.msToFirstChunk": 100,
                  "ai.response.providerMetadata": "{\"testProvider\":{\"testKey\":\"testValue\"}}",
                  "ai.response.text": "Hello, world!",
                  "ai.response.timestamp": "1970-01-01T00:00:00.000Z",
                  "ai.settings.context.test1": "value1",
                  "ai.settings.context.test2": false,
                  "ai.settings.frequencyPenalty": 0.3,
                  "ai.settings.maxRetries": 2,
                  "ai.settings.presencePenalty": 0.4,
                  "ai.settings.stopSequences": [
                    "stop"
                  ],
                  "ai.settings.temperature": 0.5,
                  "ai.settings.topK": 1,
                  "ai.settings.topP": 0.2,
                  "ai.telemetry.functionId": "test-function-id",
                  "ai.usage.inputTokenDetails.noCacheTokens": 3,
                  "ai.usage.inputTokens": 3,
                  "ai.usage.outputTokenDetails.textTokens": 10,
                  "ai.usage.outputTokens": 10,
                  "ai.usage.totalTokens": 13,
                  "gen_ai.request.frequency_penalty": 0.3,
                  "gen_ai.request.model": "mock-model-id",
                  "gen_ai.request.presence_penalty": 0.4,
                  "gen_ai.request.stop_sequences": [
                    "stop"
                  ],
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
                  "operation.name": "ai.streamText.doStream test-function-id",
                  "resource.name": "test-function-id"
                },
                "events": [
                  {
                    "attributes": {
                      "ai.response.msToFirstChunk": 100
                    },
                    "name": "ai.stream.firstChunk"
                  },
                  {
                    "attributes": {
                      "ai.response.avgOutputTokensPerSecond": 20,
                      "ai.response.msToFinish": 500
                    },
                    "name": "ai.stream.finish"
                  }
                ],
                "name": "ai.streamText.doStream"
              }
            ]
            """,
            JsonSpans(tracer)
        );
    }

    [Fact]
    [UpstreamTest(Test + "should record successful tool call", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_record_successful_tool_call()
    {
        using var tracer = new MockTracer();

        var result = Client()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = CreateStreamTestModel(ToolCallStream()),
                    Tools =
                    [
                        Tool.Function("tool1", null, ValueSchema, (input, _) =>
                            Task.FromResult(
                                JsonSerializer.Serialize(
                                    input.GetProperty("value").GetString() + "-result"
                                )
                            )
                        ),
                    ],
                    Prompt = "test-input",
                    Telemetry = new TelemetryOptions
                    {
                        IsEnabled = true,
                        Integrations = [LegacyOpenTelemetrySupport.Create(tracer)],
                    },
                    NowMs = MockToolOnlyStreamTextTelemetryNow(),
                }
            );

        await result.ConsumeStreamAsync();

        OtelJson.Equal(
            """
            [
              {
                "attributes": {
                  "ai.model.id": "mock-model-id",
                  "ai.model.provider": "mock-provider",
                  "ai.operationId": "ai.streamText",
                  "ai.prompt": "{\"messages\":[{\"role\":\"user\",\"content\":\"test-input\"}]}",
                  "ai.response.finishReason": "stop",
                  "ai.response.text": "",
                  "ai.response.toolCalls": "[{\"toolCallId\":\"call-1\",\"toolName\":\"tool1\",\"input\":{\"value\":\"value\"}}]",
                  "ai.settings.maxRetries": 2,
                  "ai.usage.inputTokenDetails.noCacheTokens": 3,
                  "ai.usage.inputTokens": 3,
                  "ai.usage.outputTokenDetails.textTokens": 10,
                  "ai.usage.outputTokens": 10,
                  "ai.usage.totalTokens": 13,
                  "operation.name": "ai.streamText"
                },
                "events": [],
                "name": "ai.streamText"
              },
              {
                "attributes": {
                  "ai.model.id": "mock-model-id",
                  "ai.model.provider": "mock-provider",
                  "ai.operationId": "ai.streamText.doStream",
                  "ai.prompt.messages": "[{\"role\":\"user\",\"content\":[{\"type\":\"text\",\"text\":\"test-input\"}]}]",
                  "ai.prompt.toolChoice": "{\"type\":\"auto\"}",
                  "ai.prompt.tools": [
                    "{\"type\":\"function\",\"name\":\"tool1\",\"inputSchema\":{\"$schema\":\"http://json-schema.org/draft-07/schema#\",\"type\":\"object\",\"properties\":{\"value\":{\"type\":\"string\"}},\"required\":[\"value\"],\"additionalProperties\":false}}"
                  ],
                  "ai.response.avgOutputTokensPerSecond": 20,
                  "ai.response.finishReason": "stop",
                  "ai.response.id": "id-0",
                  "ai.response.model": "mock-model-id",
                  "ai.response.msToFinish": 500,
                  "ai.response.msToFirstChunk": 500,
                  "ai.response.text": "",
                  "ai.response.timestamp": "1970-01-01T00:00:00.000Z",
                  "ai.response.toolCalls": "[{\"toolCallId\":\"call-1\",\"toolName\":\"tool1\",\"input\":{\"value\":\"value\"}}]",
                  "ai.settings.maxRetries": 2,
                  "ai.usage.inputTokenDetails.noCacheTokens": 3,
                  "ai.usage.inputTokens": 3,
                  "ai.usage.outputTokenDetails.textTokens": 10,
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
                  "operation.name": "ai.streamText.doStream"
                },
                "events": [
                  {
                    "attributes": {
                      "ai.response.msToFirstChunk": 500
                    },
                    "name": "ai.stream.firstChunk"
                  },
                  {
                    "attributes": {
                      "ai.response.avgOutputTokensPerSecond": 20,
                      "ai.response.msToFinish": 500
                    },
                    "name": "ai.stream.finish"
                  }
                ],
                "name": "ai.streamText.doStream"
              },
              {
                "attributes": {
                  "ai.operationId": "ai.toolCall",
                  "ai.toolCall.args": "{\"value\":\"value\"}",
                  "ai.toolCall.id": "call-1",
                  "ai.toolCall.name": "tool1",
                  "ai.toolCall.result": "\"value-result\"",
                  "operation.name": "ai.toolCall"
                },
                "events": [],
                "name": "ai.toolCall"
              }
            ]
            """,
            JsonSpans(tracer)
        );
    }

    [Fact]
    [UpstreamTest(Test + "should record error on tool call", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_record_error_on_tool_call()
    {
        using var tracer = new MockTracer();

        var result = Client()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = CreateStreamTestModel(ToolCallStream()),
                    Tools =
                    [
                        Tool.Function("tool1", null, ValueSchema, (_, _) =>
                            throw new JsError("Tool execution failed")
                        ),
                    ],
                    Prompt = "test-input",
                    Telemetry = new TelemetryOptions
                    {
                        IsEnabled = true,
                        Integrations = [LegacyOpenTelemetrySupport.Create(tracer)],
                    },
                    NowMs = MockToolOnlyStreamTextTelemetryNow(),
                }
            );

        await result.ConsumeStreamAsync();

        var spans = JsonSpans(tracer);
        Assert.Equal(3, spans.Count);

        Assert.Equal("ai.streamText", (string?)spans[0]!["name"]);
        Assert.Equal("ai.streamText.doStream", (string?)spans[1]!["name"]);
        Assert.Equal("ai.toolCall", (string?)spans[2]!["name"]);

        var toolCallSpan = spans[2]!;
        OtelJson.Equal("""{"code":2,"message":"Tool execution failed"}""", toolCallSpan["status"]);

        var events = toolCallSpan["events"]!.AsArray();
        Assert.Single(events);
        var exceptionEvent = events[0]!;
        Assert.Equal("exception", (string?)exceptionEvent["name"]);
        var attributes = exceptionEvent["attributes"]!;
        Assert.Equal("Tool execution failed", (string?)attributes["exception.message"]);
        // The exception event of .NET names the error type in `exception.type` and the stack in `exception.stacktrace`, instead of
        // `exception.name` and `exception.stack`. The event has no mocked time (`time` is `[0, 0]` upstream).
        Assert.Equal(typeof(JsError).FullName, (string?)attributes["exception.type"]);
        Assert.NotNull(attributes["exception.stacktrace"]);
    }

    [Fact]
    [UpstreamTest(
        Test + "should not record telemetry inputs / outputs when disabled",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_not_record_telemetry_inputs_outputs_when_disabled()
    {
        using var tracer = new MockTracer();

        var result = Client()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = CreateStreamTestModel(ToolCallStream()),
                    Tools =
                    [
                        Tool.Function("tool1", null, ValueSchema, (input, _) =>
                            Task.FromResult(
                                JsonSerializer.Serialize(
                                    input.GetProperty("value").GetString() + "-result"
                                )
                            )
                        ),
                    ],
                    Prompt = "test-input",
                    Telemetry = new TelemetryOptions
                    {
                        IsEnabled = true,
                        RecordInputs = false,
                        RecordOutputs = false,
                        Integrations = [LegacyOpenTelemetrySupport.Create(tracer)],
                    },
                    NowMs = MockToolOnlyStreamTextTelemetryNow(),
                }
            );

        await result.ConsumeStreamAsync();

        OtelJson.Equal(
            """
            [
              {
                "attributes": {
                  "ai.model.id": "mock-model-id",
                  "ai.model.provider": "mock-provider",
                  "ai.operationId": "ai.streamText",
                  "ai.response.finishReason": "stop",
                  "ai.settings.maxRetries": 2,
                  "ai.usage.inputTokenDetails.noCacheTokens": 3,
                  "ai.usage.inputTokens": 3,
                  "ai.usage.outputTokenDetails.textTokens": 10,
                  "ai.usage.outputTokens": 10,
                  "ai.usage.totalTokens": 13,
                  "operation.name": "ai.streamText"
                },
                "events": [],
                "name": "ai.streamText"
              },
              {
                "attributes": {
                  "ai.model.id": "mock-model-id",
                  "ai.model.provider": "mock-provider",
                  "ai.operationId": "ai.streamText.doStream",
                  "ai.response.avgOutputTokensPerSecond": 20,
                  "ai.response.finishReason": "stop",
                  "ai.response.id": "id-0",
                  "ai.response.model": "mock-model-id",
                  "ai.response.msToFinish": 500,
                  "ai.response.msToFirstChunk": 500,
                  "ai.response.timestamp": "1970-01-01T00:00:00.000Z",
                  "ai.settings.maxRetries": 2,
                  "ai.usage.inputTokenDetails.noCacheTokens": 3,
                  "ai.usage.inputTokens": 3,
                  "ai.usage.outputTokenDetails.textTokens": 10,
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
                  "operation.name": "ai.streamText.doStream"
                },
                "events": [
                  {
                    "attributes": {
                      "ai.response.msToFirstChunk": 500
                    },
                    "name": "ai.stream.firstChunk"
                  },
                  {
                    "attributes": {
                      "ai.response.avgOutputTokensPerSecond": 20,
                      "ai.response.msToFinish": 500
                    },
                    "name": "ai.stream.finish"
                  }
                ],
                "name": "ai.streamText.doStream"
              },
              {
                "attributes": {
                  "ai.operationId": "ai.toolCall",
                  "ai.toolCall.id": "call-1",
                  "ai.toolCall.name": "tool1",
                  "operation.name": "ai.toolCall"
                },
                "events": [],
                "name": "ai.toolCall"
              }
            ]
            """,
            JsonSpans(tracer)
        );
    }

    [Fact]
    [UpstreamTest(
        Test + "should record reasoning in telemetry when present",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_record_reasoning_in_telemetry_when_present()
    {
        using var tracer = new MockTracer();

        var result = Client()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = CreateStreamTestModel(() =>
                        Stream(
                            new ResponseMetadataStreamPart(
                                "id-0",
                                "mock-model-id",
                                DateTimeOffset.FromUnixTimeMilliseconds(0)
                            ),
                            new ReasoningStartStreamPart("1"),
                            new ReasoningDeltaStreamPart("1", "This is my reasoning "),
                            new ReasoningDeltaStreamPart("1", "about the problem."),
                            new ReasoningEndStreamPart("1"),
                            new TextStartStreamPart("2"),
                            new TextDeltaStreamPart("2", "Hello, world!"),
                            new TextEndStreamPart("2"),
                            new FinishStreamPart(FinishReason.Stop, IntegrationTestUsage, "stop")
                        )
                    ),
                    Prompt = "test-input",
                    Telemetry = new TelemetryOptions
                    {
                        IsEnabled = true,
                        Integrations = [LegacyOpenTelemetrySupport.Create(tracer)],
                    },
                    NowMs = MockTokenStreamTextTelemetryNow(),
                }
            );

        await result.ConsumeStreamAsync();

        var jsonSpans = JsonSpans(tracer);
        var rootSpan = jsonSpans.First(span => (string?)span!["name"] == "ai.streamText");
        var doStreamSpan = jsonSpans.First(span =>
            (string?)span!["name"] == "ai.streamText.doStream"
        );

        Assert.Equal(
            "This is my reasoning about the problem.",
            (string?)rootSpan!["attributes"]!["ai.response.reasoning"]
        );
        Assert.Equal(
            "This is my reasoning about the problem.",
            (string?)doStreamSpan!["attributes"]!["ai.response.reasoning"]
        );
    }

    [Fact]
    [UpstreamTest(
        Test + "should execute subagent streamText inside executeToolCall context",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_execute_subagent_streamText_inside_executeToolCall_context()
    {
        using var tracer = new MockTracer();
        var contextProbe = new ContextProbe();
        var otelIntegration = LegacyOpenTelemetrySupport.Create(tracer);

        var result = Client()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = CreateStreamTestModel(() =>
                        Stream(
                            new ResponseMetadataStreamPart(
                                "id-0",
                                "mock-model-id",
                                DateTimeOffset.FromUnixTimeMilliseconds(0)
                            ),
                            new ToolCallStreamPart(
                                "call-1",
                                "researchTool",
                                "{ \"city\": \"Tokyo\" }"
                            ),
                            new FinishStreamPart(FinishReason.Stop, IntegrationTestUsage, "stop")
                        )
                    ),
                    Tools =
                    [
                        Tool.Function(
                            "researchTool",
                            null,
                            """{"$schema":"http://json-schema.org/draft-07/schema#","type":"object","properties":{"city":{"type":"string"}},"required":["city"],"additionalProperties":false}""",
                            async (input, ct) =>
                            {
                                var city = input.GetProperty("city").GetString()!;
                                contextProbe.Captured = contextProbe.Active;

                                var innerResult = Client()
                                    .StreamTextAsync(
                                        new StreamTextOptions
                                        {
                                            Model = CreateStreamTestModel(() =>
                                                Stream(
                                                    new ResponseMetadataStreamPart(
                                                        "inner-id-0",
                                                        "mock-model-id",
                                                        DateTimeOffset.FromUnixTimeMilliseconds(0)
                                                    ),
                                                    new TextStartStreamPart("1"),
                                                    new TextDeltaStreamPart(
                                                        "1",
                                                        $"Weather in {city}: sunny"
                                                    ),
                                                    new TextEndStreamPart("1"),
                                                    new FinishStreamPart(
                                                        FinishReason.Stop,
                                                        IntegrationTestUsage,
                                                        "stop"
                                                    )
                                                )
                                            ),
                                            Prompt = $"Weather for {city}",
                                            Telemetry = new TelemetryOptions
                                            {
                                                IsEnabled = true,
                                                FunctionId = $"sub-agent-{city.ToLowerInvariant()}",
                                                Integrations = [otelIntegration],
                                            },
                                            NowMs = MockTokenStreamTextTelemetryNow(),
                                            OnError = (_, _) => Task.CompletedTask,
                                        },
                                        ct
                                    );

                                return JsonSerializer.Serialize(await innerResult.Text);
                            }
                        ),
                    ],
                    Prompt = "test-input",
                    Telemetry = new TelemetryOptions
                    {
                        IsEnabled = true,
                        FunctionId = "weather-agent",
                        Integrations =
                        [
                            otelIntegration,
                            new TestTelemetry { ExecuteTool = contextProbe },
                        ],
                    },
                    NowMs = MockToolOnlyStreamTextTelemetryNow(),
                    GenerateCallId = () => "outer-test-call-id",
                    OnError = (_, _) => Task.CompletedTask,
                }
            );

        await result.ConsumeStreamAsync();

        Assert.Equal("outer-test-call-id:call-1", contextProbe.Captured);

        Assert.Equal(
            [
                "ai.streamText",
                "ai.streamText.doStream",
                "ai.toolCall",
                "ai.streamText",
                "ai.streamText.doStream",
            ],
            tracer.Spans.Select(s => s.Name)
        );

        var toolCallSpan = tracer.Spans[2];
        Assert.Equal("researchTool", toolCallSpan.Attributes["ai.toolCall.name"]);

        var innerRootSpan = tracer.Spans[3];
        Assert.Equal("sub-agent-tokyo", innerRootSpan.Attributes["ai.telemetry.functionId"]);

        var innerStepSpan = tracer.Spans[4];
        Assert.Equal("Weather in Tokyo: sunny", innerStepSpan.Attributes["ai.response.text"]);
    }

    /// <summary>Port of <c>createStreamTestModel</c>. The default stream is the one of the upstream helper.</summary>
    private static IntegrationMockModel CreateStreamTestModel(
        Func<IAsyncEnumerable<LanguageModelStreamPart>>? stream = null
    ) =>
        new(
            doStream: stream
                ?? (
                    () =>
                        Stream(
                            new StreamStartStreamPart([]),
                            new ResponseMetadataStreamPart(
                                "id-0",
                                "mock-model-id",
                                DateTimeOffset.FromUnixTimeMilliseconds(0)
                            ),
                            new TextStartStreamPart("1"),
                            new TextDeltaStreamPart("1", "Hello"),
                            new TextDeltaStreamPart("1", ", "),
                            new TextDeltaStreamPart("1", "world!"),
                            new TextEndStreamPart("1"),
                            new FinishStreamPart(
                                FinishReason.Stop,
                                IntegrationTestUsage,
                                "stop",
                                Json("""{"testProvider":{"testKey":"testValue"}}""")
                            )
                        )
                )
        );

    /// <summary>The stream of the tests that make the call <c>{ "value": "value" }</c> of <c>tool1</c>.</summary>
    private static Func<IAsyncEnumerable<LanguageModelStreamPart>> ToolCallStream() =>
        () =>
            Stream(
                new ResponseMetadataStreamPart(
                    "id-0",
                    "mock-model-id",
                    DateTimeOffset.FromUnixTimeMilliseconds(0)
                ),
                new ToolCallStreamPart("call-1", "tool1", "{ \"value\": \"value\" }"),
                new FinishStreamPart(FinishReason.Stop, IntegrationTestUsage, "stop")
            );

    /// <summary>Port of <c>convertArrayToReadableStream</c>.</summary>
    private static async IAsyncEnumerable<LanguageModelStreamPart> Stream(
        params LanguageModelStreamPart[] parts
    )
    {
        foreach (var part in parts)
        {
            yield return part;
        }

        await Task.CompletedTask;
    }

    /// <summary>Port of <c>mockValues</c>: each call returns the next value, and the last value repeats.</summary>
    private static Func<double> MockValues(params double[] values)
    {
        var index = 0;
        return () => values[Math.Min(Interlocked.Increment(ref index) - 1, values.Length - 1)];
    }

    private static Func<double> MockTokenStreamTextTelemetryNow() =>
        MockValues(0, 0, 100, 500, 500);

    private static Func<double> MockToolOnlyStreamTextTelemetryNow() => MockValues(0, 0, 500, 500);

    /// <summary>Stands in for the <c>executeTool</c> object literal integration that records the active context.</summary>
    private sealed class ContextProbe : IExecuteTool
    {
        public string? Active { get; private set; }

        public string? Captured { get; set; }

        public async Task<T> ExecuteAsync<T>(
            ExecuteToolOptions<T> options,
            CancellationToken cancellationToken
        )
        {
            Active = $"{options.CallId}:{options.ToolCallId}";
            try
            {
                return await options.Execute().ConfigureAwait(false);
            }
            finally
            {
                Active = null;
            }
        }
    }
}
