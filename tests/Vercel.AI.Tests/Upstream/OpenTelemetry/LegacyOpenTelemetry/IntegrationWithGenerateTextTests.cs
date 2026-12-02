// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream.Telemetry;
using static Vercel.AI.Tests.Upstream.OpenTelemetry.LegacyOpenTelemetry.IntegrationTestSupport;

namespace Vercel.AI.Tests.Upstream.OpenTelemetry.LegacyOpenTelemetry;

/// <summary>Port of <c>legacy-open-telemetry.test.ts</c> &gt; <c>LegacyOpenTelemetry integration with generateText</c>.</summary>
public sealed class IntegrationWithGenerateTextTests
{
    private const string Test =
        "packages/otel/src/legacy-open-telemetry.test.ts::LegacyOpenTelemetry integration with generateText::";

    private static readonly LanguageModelGenerateResult ToolCallResult = new(
        [new GeneratedToolCall("call-1", "tool1", "{ \"value\": \"value\" }")],
        FinishReason.Stop,
        IntegrationTestUsage,
        "stop"
    );

    [Fact]
    [UpstreamTest(
        Test + "should record telemetry data when isEnabled is not explicitly set",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_record_telemetry_data_when_isEnabled_is_not_explicitly_set()
    {
        using var tracer = new MockTracer();

        await Client()
            .GenerateTextAsync(
                new GenerateTextOptions
                {
                    Model = new IntegrationMockModel(doGenerate: () =>
                        new LanguageModelGenerateResult(
                            [new GeneratedText("Hello, world!")],
                            FinishReason.Stop,
                            IntegrationTestUsage,
                            "stop",
                            responseId: "test-id-default-enabled",
                            responseModelId: "mock-model-id",
                            responseTimestamp: DateTimeOffset.FromUnixTimeMilliseconds(10000)
                        )
                    ),
                    Prompt = "prompt",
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
                  "ai.model.id": "mock-model-id",
                  "ai.model.provider": "mock-provider",
                  "ai.operationId": "ai.generateText",
                  "ai.prompt": "{\"messages\":[{\"role\":\"user\",\"content\":\"prompt\"}]}",
                  "ai.request.headers.user-agent": "ai/0.0.0-test",
                  "ai.response.finishReason": "stop",
                  "ai.response.text": "Hello, world!",
                  "ai.settings.maxRetries": 2,
                  "ai.usage.inputTokenDetails.noCacheTokens": 3,
                  "ai.usage.inputTokens": 3,
                  "ai.usage.outputTokenDetails.textTokens": 10,
                  "ai.usage.outputTokens": 10,
                  "ai.usage.totalTokens": 13,
                  "operation.name": "ai.generateText"
                },
                "events": [],
                "name": "ai.generateText"
              },
              {
                "attributes": {
                  "ai.model.id": "mock-model-id",
                  "ai.model.provider": "mock-provider",
                  "ai.operationId": "ai.generateText.doGenerate",
                  "ai.prompt.messages": "[{\"role\":\"user\",\"content\":[{\"type\":\"text\",\"text\":\"prompt\"}]}]",
                  "ai.prompt.toolChoice": "{\"type\":\"auto\"}",
                  "ai.request.headers.user-agent": "ai/0.0.0-test",
                  "ai.response.finishReason": "stop",
                  "ai.response.id": "test-id-default-enabled",
                  "ai.response.model": "mock-model-id",
                  "ai.response.text": "Hello, world!",
                  "ai.response.timestamp": "1970-01-01T00:00:10.000Z",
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
                  "gen_ai.response.id": "test-id-default-enabled",
                  "gen_ai.response.model": "mock-model-id",
                  "gen_ai.system": "mock-provider",
                  "gen_ai.usage.input_tokens": 3,
                  "gen_ai.usage.output_tokens": 10,
                  "operation.name": "ai.generateText.doGenerate"
                },
                "events": [],
                "name": "ai.generateText.doGenerate"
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
        Note = "topK is 1 instead of 0.1, because TopK of GenerateTextOptions is an int. The snapshot has 1 for ai.settings.topK and gen_ai.request.top_k."
    )]
    public async Task Should_record_telemetry_data_when_enabled()
    {
        using var tracer = new MockTracer();

        await Client()
            .GenerateTextAsync(
                new GenerateTextOptions
                {
                    Model = new IntegrationMockModel(doGenerate: () =>
                        new LanguageModelGenerateResult(
                            [new GeneratedText("Hello, world!")],
                            FinishReason.Stop,
                            IntegrationTestUsage,
                            "stop",
                            responseId: "test-id-from-model",
                            responseModelId: "test-response-model-id",
                            responseTimestamp: DateTimeOffset.FromUnixTimeMilliseconds(10000),
                            providerMetadata: Json("""{"testProvider":{"testKey":"testValue"}}""")
                        )
                    ),
                    Prompt = "prompt",
                    TopK = 1,
                    TopP = 0.2,
                    FrequencyPenalty = 0.3,
                    PresencePenalty = 0.4,
                    Temperature = 0.5,
                    RuntimeContext = new Dictionary<string, object?>
                    {
                        ["test1"] = "value1",
                        ["test2"] = false,
                    },
                    StopSequences = ["stop"],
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
                }
            );

        OtelJson.Equal(
            """
            [
              {
                "attributes": {
                  "ai.model.id": "mock-model-id",
                  "ai.model.provider": "mock-provider",
                  "ai.operationId": "ai.generateText",
                  "ai.prompt": "{\"messages\":[{\"role\":\"user\",\"content\":\"prompt\"}]}",
                  "ai.request.headers.header1": "value1",
                  "ai.request.headers.header2": "value2",
                  "ai.request.headers.user-agent": "ai/0.0.0-test",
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
                  "operation.name": "ai.generateText test-function-id",
                  "resource.name": "test-function-id"
                },
                "events": [],
                "name": "ai.generateText"
              },
              {
                "attributes": {
                  "ai.model.id": "mock-model-id",
                  "ai.model.provider": "mock-provider",
                  "ai.operationId": "ai.generateText.doGenerate",
                  "ai.prompt.messages": "[{\"role\":\"user\",\"content\":[{\"type\":\"text\",\"text\":\"prompt\"}]}]",
                  "ai.prompt.toolChoice": "{\"type\":\"auto\"}",
                  "ai.request.headers.header1": "value1",
                  "ai.request.headers.header2": "value2",
                  "ai.request.headers.user-agent": "ai/0.0.0-test",
                  "ai.response.finishReason": "stop",
                  "ai.response.id": "test-id-from-model",
                  "ai.response.model": "test-response-model-id",
                  "ai.response.providerMetadata": "{\"testProvider\":{\"testKey\":\"testValue\"}}",
                  "ai.response.text": "Hello, world!",
                  "ai.response.timestamp": "1970-01-01T00:00:10.000Z",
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
                  "gen_ai.response.id": "test-id-from-model",
                  "gen_ai.response.model": "test-response-model-id",
                  "gen_ai.system": "mock-provider",
                  "gen_ai.usage.input_tokens": 3,
                  "gen_ai.usage.output_tokens": 10,
                  "operation.name": "ai.generateText.doGenerate test-function-id",
                  "resource.name": "test-function-id"
                },
                "events": [],
                "name": "ai.generateText.doGenerate"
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

        await Client()
            .GenerateTextAsync(
                new GenerateTextOptions
                {
                    Model = new IntegrationMockModel(doGenerate: () =>
                        new LanguageModelGenerateResult(
                            ToolCallResult.Content,
                            FinishReason.Stop,
                            IntegrationTestUsage,
                            "stop",
                            responseId: "test-id",
                            responseModelId: "mock-model-id",
                            responseTimestamp: DateTimeOffset.FromUnixTimeMilliseconds(0)
                        )
                    ),
                    Tools = [Value1Tool(() => "\"result1\"")],
                    Prompt = "test-input",
                    Telemetry = new TelemetryOptions
                    {
                        IsEnabled = true,
                        Integrations = [LegacyOpenTelemetrySupport.Create(tracer)],
                    },
                    GenerateCallId = () => "test-telemetry-call-id",
                }
            );

        OtelJson.Equal(
            """
            [
              {
                "attributes": {
                  "ai.model.id": "mock-model-id",
                  "ai.model.provider": "mock-provider",
                  "ai.operationId": "ai.generateText",
                  "ai.prompt": "{\"messages\":[{\"role\":\"user\",\"content\":\"test-input\"}]}",
                  "ai.request.headers.user-agent": "ai/0.0.0-test",
                  "ai.response.finishReason": "stop",
                  "ai.response.text": "",
                  "ai.response.toolCalls": "[{\"toolCallId\":\"call-1\",\"toolName\":\"tool1\",\"input\":{\"value\":\"value\"}}]",
                  "ai.settings.maxRetries": 2,
                  "ai.usage.inputTokenDetails.noCacheTokens": 3,
                  "ai.usage.inputTokens": 3,
                  "ai.usage.outputTokenDetails.textTokens": 10,
                  "ai.usage.outputTokens": 10,
                  "ai.usage.totalTokens": 13,
                  "operation.name": "ai.generateText"
                },
                "events": [],
                "name": "ai.generateText"
              },
              {
                "attributes": {
                  "ai.model.id": "mock-model-id",
                  "ai.model.provider": "mock-provider",
                  "ai.operationId": "ai.generateText.doGenerate",
                  "ai.prompt.messages": "[{\"role\":\"user\",\"content\":[{\"type\":\"text\",\"text\":\"test-input\"}]}]",
                  "ai.prompt.toolChoice": "{\"type\":\"auto\"}",
                  "ai.prompt.tools": [
                    "{\"type\":\"function\",\"name\":\"tool1\",\"inputSchema\":{\"$schema\":\"http://json-schema.org/draft-07/schema#\",\"type\":\"object\",\"properties\":{\"value\":{\"type\":\"string\"}},\"required\":[\"value\"],\"additionalProperties\":false}}"
                  ],
                  "ai.request.headers.user-agent": "ai/0.0.0-test",
                  "ai.response.finishReason": "stop",
                  "ai.response.id": "test-id",
                  "ai.response.model": "mock-model-id",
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
                  "gen_ai.response.id": "test-id",
                  "gen_ai.response.model": "mock-model-id",
                  "gen_ai.system": "mock-provider",
                  "gen_ai.usage.input_tokens": 3,
                  "gen_ai.usage.output_tokens": 10,
                  "operation.name": "ai.generateText.doGenerate"
                },
                "events": [],
                "name": "ai.generateText.doGenerate"
              },
              {
                "attributes": {
                  "ai.operationId": "ai.toolCall",
                  "ai.toolCall.args": "{\"value\":\"value\"}",
                  "ai.toolCall.id": "call-1",
                  "ai.toolCall.name": "tool1",
                  "ai.toolCall.result": "\"result1\"",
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
        Test + "should include configured runtime context on tool call spans",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_include_configured_runtime_context_on_tool_call_spans()
    {
        using var tracer = new MockTracer();

        await Client()
            .GenerateTextAsync(
                new GenerateTextOptions
                {
                    Model = new IntegrationMockModel(doGenerate: () => ToolCallResult),
                    Tools = [Value1Tool(() => "\"result1\"")],
                    Prompt = "test-input",
                    RuntimeContext = new Dictionary<string, object?>
                    {
                        ["requestId"] = "request-123",
                        ["privateValue"] = "excluded",
                    },
                    Telemetry = new TelemetryOptions
                    {
                        IsEnabled = true,
                        IncludeRuntimeContext = new Dictionary<string, bool>
                        {
                            ["requestId"] = true,
                        },
                        Integrations = [LegacyOpenTelemetrySupport.Create(tracer)],
                    },
                }
            );

        var toolCallSpan = tracer.Spans.First(span => span.Name == "ai.toolCall");

        Assert.Equal("request-123", toolCallSpan.Attributes["ai.settings.context.requestId"]);
        Assert.False(toolCallSpan.Attributes.ContainsKey("ai.settings.context.privateValue"));
    }

    [Fact]
    [UpstreamTest(Test + "should record error on tool call", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_record_error_on_tool_call()
    {
        using var tracer = new MockTracer();

        await Client()
            .GenerateTextAsync(
                new GenerateTextOptions
                {
                    Model = new IntegrationMockModel(doGenerate: () => ToolCallResult),
                    Tools = [Value1Tool(() => throw new JsError("Tool execution failed"))],
                    Prompt = "test-input",
                    Telemetry = new TelemetryOptions
                    {
                        IsEnabled = true,
                        Integrations = [LegacyOpenTelemetrySupport.Create(tracer)],
                    },
                    GenerateCallId = () => "test-telemetry-call-id",
                }
            );

        var spans = JsonSpans(tracer);
        Assert.Equal(3, spans.Count);

        Assert.Equal("ai.generateText", (string?)spans[0]!["name"]);
        Assert.Equal("ai.generateText.doGenerate", (string?)spans[1]!["name"]);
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

        await Client()
            .GenerateTextAsync(
                new GenerateTextOptions
                {
                    Model = new IntegrationMockModel(doGenerate: () =>
                        new LanguageModelGenerateResult(
                            ToolCallResult.Content,
                            FinishReason.Stop,
                            IntegrationTestUsage,
                            "stop",
                            responseId: "test-id",
                            responseModelId: "mock-model-id",
                            responseTimestamp: DateTimeOffset.FromUnixTimeMilliseconds(0)
                        )
                    ),
                    Tools = [Value1Tool(() => "\"result1\"")],
                    Prompt = "test-input",
                    Telemetry = new TelemetryOptions
                    {
                        IsEnabled = true,
                        RecordInputs = false,
                        RecordOutputs = false,
                        Integrations = [LegacyOpenTelemetrySupport.Create(tracer)],
                    },
                    GenerateCallId = () => "test-telemetry-call-id",
                }
            );

        OtelJson.Equal(
            """
            [
              {
                "attributes": {
                  "ai.model.id": "mock-model-id",
                  "ai.model.provider": "mock-provider",
                  "ai.operationId": "ai.generateText",
                  "ai.request.headers.user-agent": "ai/0.0.0-test",
                  "ai.response.finishReason": "stop",
                  "ai.settings.maxRetries": 2,
                  "ai.usage.inputTokenDetails.noCacheTokens": 3,
                  "ai.usage.inputTokens": 3,
                  "ai.usage.outputTokenDetails.textTokens": 10,
                  "ai.usage.outputTokens": 10,
                  "ai.usage.totalTokens": 13,
                  "operation.name": "ai.generateText"
                },
                "events": [],
                "name": "ai.generateText"
              },
              {
                "attributes": {
                  "ai.model.id": "mock-model-id",
                  "ai.model.provider": "mock-provider",
                  "ai.operationId": "ai.generateText.doGenerate",
                  "ai.request.headers.user-agent": "ai/0.0.0-test",
                  "ai.response.finishReason": "stop",
                  "ai.response.id": "test-id",
                  "ai.response.model": "mock-model-id",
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
                  "gen_ai.response.id": "test-id",
                  "gen_ai.response.model": "mock-model-id",
                  "gen_ai.system": "mock-provider",
                  "gen_ai.usage.input_tokens": 3,
                  "gen_ai.usage.output_tokens": 10,
                  "operation.name": "ai.generateText.doGenerate"
                },
                "events": [],
                "name": "ai.generateText.doGenerate"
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

        await Client()
            .GenerateTextAsync(
                new GenerateTextOptions
                {
                    Model = new IntegrationMockModel(doGenerate: () =>
                        new LanguageModelGenerateResult(
                            [
                                new GeneratedReasoning(
                                    "I will open the conversation with witty banter.",
                                    Json("""{"testProvider":{"signature":"signature"}}""")
                                ),
                                new GeneratedReasoning(
                                    "",
                                    Json(
                                        """{"testProvider":{"redactedData":"redacted-reasoning-data"}}"""
                                    )
                                ),
                                new GeneratedText("Hello, world!"),
                            ],
                            FinishReason.Stop,
                            IntegrationTestUsage,
                            "stop"
                        )
                    ),
                    Prompt = "test-input",
                    Telemetry = new TelemetryOptions
                    {
                        IsEnabled = true,
                        Integrations = [LegacyOpenTelemetrySupport.Create(tracer)],
                    },
                }
            );

        var jsonSpans = JsonSpans(tracer);
        var rootSpan = jsonSpans.First(span => (string?)span!["name"] == "ai.generateText");
        var doGenerateSpan = jsonSpans.First(span =>
            (string?)span!["name"] == "ai.generateText.doGenerate"
        );

        Assert.Equal(
            "I will open the conversation with witty banter.\n",
            (string?)rootSpan!["attributes"]!["ai.response.reasoning"]
        );
        Assert.Equal(
            "I will open the conversation with witty banter.\n",
            (string?)doGenerateSpan!["attributes"]!["ai.response.reasoning"]
        );
    }

    [Fact]
    [UpstreamTest(
        Test + "should record total usage across steps in root span",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_record_total_usage_across_steps_in_root_span()
    {
        using var tracer = new MockTracer();
        var responseCount = 0;

        await Client()
            .GenerateTextAsync(
                new GenerateTextOptions
                {
                    Model = new IntegrationMockModel(doGenerate: () =>
                        responseCount++ == 0
                            ? new LanguageModelGenerateResult(
                                [
                                    new GeneratedToolCall(
                                        "call-1",
                                        "tool1",
                                        "{ \"value\": \"value\" }"
                                    ),
                                ],
                                FinishReason.ToolCalls,
                                new LanguageModelUsage(
                                    5,
                                    20,
                                    25,
                                    noCacheInputTokens: 5,
                                    textTokens: 20
                                )
                            )
                            : new LanguageModelGenerateResult(
                                [new GeneratedText("Final answer.")],
                                FinishReason.Stop,
                                new LanguageModelUsage(
                                    10,
                                    15,
                                    25,
                                    noCacheInputTokens: 10,
                                    textTokens: 15
                                ),
                                "stop"
                            )
                    ),
                    Tools = [Value1Tool(() => "\"result1\"")],
                    StopWhen = StopWhen.IsStepCount(2),
                    Prompt = "test-input",
                    Telemetry = new TelemetryOptions
                    {
                        IsEnabled = true,
                        Integrations = [LegacyOpenTelemetrySupport.Create(tracer)],
                    },
                }
            );

        var rootSpan = JsonSpans(tracer).First(span => (string?)span!["name"] == "ai.generateText");

        Assert.Equal("15", rootSpan!["attributes"]!["ai.usage.inputTokens"]!.ToJsonString());
        Assert.Equal("35", rootSpan["attributes"]!["ai.usage.outputTokens"]!.ToJsonString());
        Assert.Equal("50", rootSpan["attributes"]!["ai.usage.totalTokens"]!.ToJsonString());
    }

    [Fact]
    [UpstreamTest(
        Test + "should execute subagent generateText inside executeToolCall context",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_execute_subagent_generateText_inside_executeToolCall_context()
    {
        using var tracer = new MockTracer();
        var contextProbe = new ContextProbe();
        var otelIntegration = LegacyOpenTelemetrySupport.Create(tracer);

        await Client()
            .GenerateTextAsync(
                new GenerateTextOptions
                {
                    Model = new IntegrationMockModel(doGenerate: () =>
                        new LanguageModelGenerateResult(
                            [
                                new GeneratedToolCall(
                                    "call-1",
                                    "researchTool",
                                    "{ \"city\": \"Tokyo\" }"
                                ),
                            ],
                            FinishReason.Stop,
                            IntegrationTestUsage,
                            "stop"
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

                                var subResult = await Client()
                                    .GenerateTextAsync(
                                        new GenerateTextOptions
                                        {
                                            Model = new IntegrationMockModel(doGenerate: () =>
                                                new LanguageModelGenerateResult(
                                                    [
                                                        new GeneratedText(
                                                            $"Weather in {city}: sunny"
                                                        ),
                                                    ],
                                                    FinishReason.Stop,
                                                    IntegrationTestUsage,
                                                    "stop"
                                                )
                                            ),
                                            Prompt = $"Weather for {city}",
                                            Telemetry = new TelemetryOptions
                                            {
                                                IsEnabled = true,
                                                FunctionId = $"sub-agent-{city.ToLowerInvariant()}",
                                                Integrations = [otelIntegration],
                                            },
                                        },
                                        ct
                                    );
                                return JsonSerializer.Serialize(subResult.Text);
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
                    GenerateCallId = () => "outer-test-call-id",
                }
            );

        Assert.Equal("outer-test-call-id:call-1", contextProbe.Captured);

        Assert.Equal(
            [
                "ai.generateText",
                "ai.generateText.doGenerate",
                "ai.toolCall",
                "ai.generateText",
                "ai.generateText.doGenerate",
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

    private static Tool Value1Tool(Func<string> execute) =>
        Tool.Function("tool1", null, ValueSchema, (_, _) => Task.FromResult(execute()));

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
