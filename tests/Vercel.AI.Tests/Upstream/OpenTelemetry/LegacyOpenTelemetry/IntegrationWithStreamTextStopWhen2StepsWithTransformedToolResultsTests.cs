// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Tests.Upstream.GenerateTextSteering;
using static Vercel.AI.Tests.Upstream.OpenTelemetry.LegacyOpenTelemetry.StreamTextTelemetrySupport;
using static Vercel.AI.Tests.Upstream.StreamText.StreamTextTransformTestSupport;

namespace Vercel.AI.Tests.Upstream.OpenTelemetry.LegacyOpenTelemetry;

/// <summary>Port of <c>legacy-open-telemetry.test.ts</c> &gt; <c>LegacyOpenTelemetry integration with streamText stopWhen (2 steps with transformed tool results)</c>.</summary>
public sealed class IntegrationWithStreamTextStopWhen2StepsWithTransformedToolResultsTests
{
    private const string Test =
        "packages/otel/src/legacy-open-telemetry.test.ts::LegacyOpenTelemetry integration with streamText stopWhen (2 steps with transformed tool results)::";

    // Maps to upperCaseToolResultTransform.
    private static StreamTextTransform UpperCaseToolResultTransform =>
        _ =>
            Map(chunk =>
                chunk is ToolResultPart { Result.Dynamic: false } result
                && result.Result.Preliminary != true
                    ?
                    [
                        new ToolResultPart(
                            new ExecutedTool(
                                result.Result.ToolCallId,
                                result.Result.ToolName,
                                result.Result.OutputJson.ToUpperInvariant(),
                                false
                            )
                            {
                                InputJson = JsonSerializer.Serialize(
                                    new
                                    {
                                        value = JsonDocument
                                            .Parse(result.Result.InputJson!)
                                            .RootElement.GetProperty("value")
                                            .GetString()!
                                            .ToUpperInvariant(),
                                    }
                                ),
                            }
                        ),
                    ]
                    : [chunk]
            );

    [Fact]
    [UpstreamTest(
        Test + "should record telemetry data for each step",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_record_telemetry_data_for_each_step()
    {
        using var tracer = new MockTracer();
        var result = SteeringTestSupport
            .Client()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = TwoStepModel(),
                    Tools =
                    [
                        Tool.Function("tool1", null, ValueSchema, (_, _) =>
                            Task.FromResult("result1")
                        ),
                    ],
                    ExperimentalTransform = [UpperCaseToolResultTransform],
                    Prompt = "test-input",
                    Telemetry = new TelemetryOptions
                    {
                        IsEnabled = true,
                        Integrations = [LegacyOpenTelemetrySupport.Create(tracer)],
                    },
                    StopWhen = StopWhen.IsStepCount(3),
                    NowMs = MockTwoStepNow(),
                    GenerateId = MockId(),
                    GenerateCallId = () => "test-telemetry-call-id",
                }
            );

        await result.ConsumeStreamAsync();

        // A tool returns its output as text in the port, and the span records the text. Upstream records JSON.stringify of the string, so the
        // snapshot has "result1" with quotes where this test expects result1.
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
                  "ai.response.text": "Hello, world!",
                  "ai.response.toolCalls": "[{\"toolCallId\":\"call-1\",\"toolName\":\"tool1\",\"input\":{\"value\":\"value\"}}]",
                  "ai.settings.maxRetries": 2,
                  "ai.usage.cachedInputTokens": 0,
                  "ai.usage.inputTokenDetails.cacheReadTokens": 0,
                  "ai.usage.inputTokenDetails.cacheWriteTokens": 0,
                  "ai.usage.inputTokenDetails.noCacheTokens": 6,
                  "ai.usage.inputTokens": 6,
                  "ai.usage.outputTokenDetails.reasoningTokens": 10,
                  "ai.usage.outputTokenDetails.textTokens": 20,
                  "ai.usage.outputTokens": 20,
                  "ai.usage.reasoningTokens": 10,
                  "ai.usage.totalTokens": 26,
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
                  "ai.response.finishReason": "tool-calls",
                  "ai.response.id": "id-0",
                  "ai.response.model": "mock-model-id",
                  "ai.response.msToFinish": 500,
                  "ai.response.msToFirstChunk": 100,
                  "ai.response.reasoning": "thinking",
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
                    "tool-calls"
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
                  "ai.toolCall.result": "result1",
                  "operation.name": "ai.toolCall"
                },
                "events": [],
                "name": "ai.toolCall"
              },
              {
                "attributes": {
                  "ai.model.id": "mock-model-id",
                  "ai.model.provider": "mock-provider",
                  "ai.operationId": "ai.streamText.doStream",
                  "ai.prompt.messages": "[{\"role\":\"user\",\"content\":[{\"type\":\"text\",\"text\":\"test-input\"}]},{\"role\":\"assistant\",\"content\":[{\"type\":\"reasoning\",\"text\":\"thinking\"},{\"type\":\"tool-call\",\"toolCallId\":\"call-1\",\"toolName\":\"tool1\",\"input\":{\"value\":\"value\"}}]},{\"role\":\"tool\",\"content\":[{\"type\":\"tool-result\",\"toolCallId\":\"call-1\",\"toolName\":\"tool1\",\"output\":{\"type\":\"text\",\"value\":\"RESULT1\"}}]}]",
                  "ai.prompt.toolChoice": "{\"type\":\"auto\"}",
                  "ai.prompt.tools": [
                    "{\"type\":\"function\",\"name\":\"tool1\",\"inputSchema\":{\"$schema\":\"http://json-schema.org/draft-07/schema#\",\"type\":\"object\",\"properties\":{\"value\":{\"type\":\"string\"}},\"required\":[\"value\"],\"additionalProperties\":false}}"
                  ],
                  "ai.response.avgOutputTokensPerSecond": 25,
                  "ai.response.finishReason": "stop",
                  "ai.response.id": "id-1",
                  "ai.response.model": "mock-model-id",
                  "ai.response.msToFinish": 400,
                  "ai.response.msToFirstChunk": 0,
                  "ai.response.text": "Hello, world!",
                  "ai.response.timestamp": "1970-01-01T00:00:01.000Z",
                  "ai.settings.maxRetries": 2,
                  "ai.usage.cachedInputTokens": 0,
                  "ai.usage.inputTokenDetails.cacheReadTokens": 0,
                  "ai.usage.inputTokenDetails.cacheWriteTokens": 0,
                  "ai.usage.inputTokenDetails.noCacheTokens": 3,
                  "ai.usage.inputTokens": 3,
                  "ai.usage.outputTokenDetails.reasoningTokens": 10,
                  "ai.usage.outputTokenDetails.textTokens": 10,
                  "ai.usage.outputTokens": 10,
                  "ai.usage.reasoningTokens": 10,
                  "ai.usage.totalTokens": 13,
                  "gen_ai.request.model": "mock-model-id",
                  "gen_ai.response.finish_reasons": [
                    "stop"
                  ],
                  "gen_ai.response.id": "id-1",
                  "gen_ai.response.model": "mock-model-id",
                  "gen_ai.system": "mock-provider",
                  "gen_ai.usage.input_tokens": 3,
                  "gen_ai.usage.output_tokens": 10,
                  "operation.name": "ai.streamText.doStream"
                },
                "events": [
                  {
                    "attributes": {
                      "ai.response.msToFirstChunk": 0
                    },
                    "name": "ai.stream.firstChunk"
                  },
                  {
                    "attributes": {
                      "ai.response.avgOutputTokensPerSecond": 25,
                      "ai.response.msToFinish": 400
                    },
                    "name": "ai.stream.finish"
                  }
                ],
                "name": "ai.streamText.doStream"
              }
            ]
            """,
            LegacyOpenTelemetrySupport.JsonSpans(tracer)
        );
    }
}
