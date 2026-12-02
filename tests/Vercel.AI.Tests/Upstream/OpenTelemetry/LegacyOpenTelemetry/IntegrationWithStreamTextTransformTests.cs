// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream.GenerateTextSteering;
using static Vercel.AI.Tests.Upstream.OpenTelemetry.LegacyOpenTelemetry.StreamTextTelemetrySupport;
using static Vercel.AI.Tests.Upstream.StreamText.StreamTextTransformTestSupport;

namespace Vercel.AI.Tests.Upstream.OpenTelemetry.LegacyOpenTelemetry;

/// <summary>Port of <c>legacy-open-telemetry.test.ts</c> &gt; <c>LegacyOpenTelemetry integration with streamText transform</c>.</summary>
public sealed class IntegrationWithStreamTextTransformTests
{
    private const string Test =
        "packages/otel/src/legacy-open-telemetry.test.ts::LegacyOpenTelemetry integration with streamText transform::";

    // Maps to upperCaseTransform.
    private static StreamTextTransform UpperCaseTransform =>
        _ =>
            Map(chunk =>
                chunk switch
                {
                    TextDeltaPart delta =>
                    [
                        new TextDeltaPart(
                            delta.Id,
                            delta.Text.ToUpperInvariant(),
                            delta.ProviderMetadata
                        ),
                    ],
                    ReasoningDeltaPart delta =>
                    [
                        new ReasoningDeltaPart(
                            delta.Id,
                            delta.Text.ToUpperInvariant(),
                            delta.ProviderMetadata
                        ),
                    ],
                    ToolInputDeltaPart delta =>
                    [
                        new ToolInputDeltaPart(
                            delta.Id,
                            delta.Delta.ToUpperInvariant(),
                            delta.ProviderMetadata
                        ),
                    ],
                    ToolCallPart { ToolCall.Dynamic: false } call =>
                    [
                        new ToolCallPart(
                            new GeneratedToolCall(
                                call.ToolCall.ToolCallId,
                                call.ToolCall.ToolName,
                                UpperValue(call.ToolCall.ArgumentsJson),
                                call.ToolCall.ProviderMetadata
                            )
                        ),
                    ],
                    ToolResultPart { Result.Dynamic: false } result
                        when result.Result.Preliminary != true =>
                    [
                        new ToolResultPart(
                            new ExecutedTool(
                                result.Result.ToolCallId,
                                result.Result.ToolName,
                                result.Result.OutputJson.ToUpperInvariant(),
                                false
                            )
                            {
                                InputJson = result.Result.InputJson,
                            }
                        ),
                    ],
                    _ => [chunk],
                }
            );

    private static string UpperValue(string json)
    {
        var value = JsonDocument.Parse(json).RootElement.GetProperty("value").GetString()!;
        return JsonSerializer.Serialize(new { value = value.ToUpperInvariant() });
    }

    [Fact]
    [UpstreamTest(
        Test + "telemetry should record transformed data when enabled",
        Coverage = UpstreamCoverage.Partial,
        Note = "Upstream mutates the tool-call chunk in place, so the tool runs with the upper-cased input: the ai.toolCall span has args {\"value\":\"VALUE\"} and result \"VALUE-result\". The port builds new parts, so the tool runs with the original input and the test expects {\"value\":\"value\"} and value-result. The rest of the snapshot is the same."
    )]
    public async Task Telemetry_should_record_transformed_data_when_enabled()
    {
        using var tracer = new MockTracer();
        var model = CallsModel.Single([
            new ResponseMetadataStreamPart("id-0", "mock-model-id", DateTimeOffset.UnixEpoch),
            new TextStartStreamPart("1"),
            new TextDeltaStreamPart("1", "Hello"),
            new TextDeltaStreamPart("1", ", "),
            new ToolCallStreamPart("call-1", "tool1", "{ \"value\": \"value\" }"),
            new TextDeltaStreamPart("1", "world!"),
            new TextEndStreamPart("1"),
            new FinishStreamPart(
                FinishReason.Stop,
                TestUsage,
                "stop",
                JsonSerializer.SerializeToElement(
                    new { testProvider = new { testKey = "testValue" } }
                )
            ),
        ]);

        var result = SteeringTestSupport
            .Client()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = model,
                    Tools =
                    [
                        Tool.Function("tool1", null, ValueSchema, (input, _) =>
                            Task.FromResult(input.GetProperty("value").GetString()! + "-result")
                        ),
                    ],
                    Prompt = "test-input",
                    ExperimentalTransform = [UpperCaseTransform],
                    Telemetry = new TelemetryOptions
                    {
                        IsEnabled = true,
                        Integrations = [LegacyOpenTelemetrySupport.Create(tracer)],
                    },
                    NowMs = MockValues(0, 0, 100, 500, 500),
                }
            );

        await result.ConsumeStreamAsync();

        // The tool returns its output as text in the port, so the result of the span is value-result without the quotes of JSON.stringify.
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
                  "ai.response.text": "HELLO, WORLD!",
                  "ai.response.toolCalls": "[{\"toolCallId\":\"call-1\",\"toolName\":\"tool1\",\"input\":{\"value\":\"VALUE\"}}]",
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
                  "ai.response.msToFirstChunk": 100,
                  "ai.response.providerMetadata": "{\"testProvider\":{\"testKey\":\"testValue\"}}",
                  "ai.response.text": "HELLO, WORLD!",
                  "ai.response.timestamp": "1970-01-01T00:00:00.000Z",
                  "ai.response.toolCalls": "[{\"toolCallId\":\"call-1\",\"toolName\":\"tool1\",\"input\":{\"value\":\"VALUE\"}}]",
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
              },
              {
                "attributes": {
                  "ai.operationId": "ai.toolCall",
                  "ai.toolCall.args": "{\"value\":\"value\"}",
                  "ai.toolCall.id": "call-1",
                  "ai.toolCall.name": "tool1",
                  "ai.toolCall.result": "value-result",
                  "operation.name": "ai.toolCall"
                },
                "events": [],
                "name": "ai.toolCall"
              }
            ]
            """,
            LegacyOpenTelemetrySupport.JsonSpans(tracer)
        );
    }
}
