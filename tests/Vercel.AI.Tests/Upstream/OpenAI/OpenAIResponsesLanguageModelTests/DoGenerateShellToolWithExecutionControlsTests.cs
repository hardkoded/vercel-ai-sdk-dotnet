// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.OpenAIResponsesLanguageModelTests.OpenAIResponsesGenerateSupport;

namespace Vercel.AI.Tests.OpenAIResponsesLanguageModelTests;

/// <summary>Port of <c>openai-responses-language-model.test.ts</c> &gt; <c>OpenAIResponsesLanguageModel &gt; doGenerate &gt; shell tool with execution controls</c>.</summary>
public sealed class DoGenerateShellToolWithExecutionControlsTests
{
    private const string Id = DoGenerate + " > shell tool with execution controls::";

    // prepareShellCallResponse of the upstream test.
    private static string ShellCallResponse(string actionJson, string? shellCallOutputJson = null)
    {
        var output = new JsonArray(
            JsonNode.Parse(
                "{\"id\":\"sh_1\",\"type\":\"shell_call\",\"status\":\"completed\",\"call_id\":\"call_1\",\"action\":"
                    + actionJson
                    + "}"
            )
        );
        if (shellCallOutputJson != null)
        {
            output.Add(JsonNode.Parse(shellCallOutputJson));
        }

        return new JsonObject
        {
            ["id"] = "resp_shell_controls",
            ["object"] = "response",
            ["created_at"] = 1764712894,
            ["status"] = "completed",
            ["error"] = null,
            ["incomplete_details"] = null,
            ["instructions"] = null,
            ["max_output_tokens"] = null,
            ["model"] = "gpt-5.1",
            ["output"] = output,
            ["parallel_tool_calls"] = true,
            ["previous_response_id"] = null,
            ["reasoning"] = JsonNode.Parse("""{"effort":"none","summary":null}"""),
            ["store"] = true,
            ["temperature"] = 1,
            ["text"] = JsonNode.Parse("""{"format":{"type":"text"}}"""),
            ["tool_choice"] = "auto",
            ["tools"] = JsonNode.Parse("""[{"type":"shell"}]"""),
            ["top_p"] = 1,
            ["truncation"] = "disabled",
            ["usage"] = JsonNode.Parse(
                """{"input_tokens":10,"input_tokens_details":{"cached_tokens":0},"output_tokens":5,"output_tokens_details":{"reasoning_tokens":0},"total_tokens":15}"""
            ),
            ["user"] = null,
            ["metadata"] = new JsonObject(),
        }.ToJsonString();
    }

    [Fact]
    [UpstreamTest(
        Id + "should forward timeout_ms and max_output_length to the tool call input",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_forward_timeout_ms_and_max_output_length_to_the_tool_call_input()
    {
        var (result, _) = await Run(
            "gpt-5.1",
            ShellCallResponse(
                """{"commands":["echo hi"],"timeout_ms":1000,"max_output_length":10000}"""
            ),
            [ProviderTool("openai.shell", "shell", "{}")]
        );

        OpenAIResponsesSupport.AssertContent(
            result.Content,
            JsonNode
                .Parse(
                    """
                    [
                      {
                        "type": "tool-call",
                        "input": "{\"action\":{\"commands\":[\"echo hi\"],\"timeoutMs\":1000,\"maxOutputLength\":10000}}",
                        "providerMetadata": { "openai": { "itemId": "sh_1" } },
                        "toolCallId": "call_1",
                        "toolName": "shell"
                      }
                    ]
                    """
                )!
                .AsArray()
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "should omit null timeout_ms and max_output_length from the tool call input",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_omit_null_timeout_ms_and_max_output_length_from_the_tool_call_input()
    {
        var (result, _) = await Run(
            "gpt-5.1",
            ShellCallResponse(
                """{"commands":["echo hi"],"timeout_ms":null,"max_output_length":null}"""
            ),
            [ProviderTool("openai.shell", "shell", "{}")]
        );

        OpenAIResponsesSupport.AssertContent(
            result.Content,
            JsonNode
                .Parse(
                    """
                    [
                      {
                        "type": "tool-call",
                        "input": "{\"action\":{\"commands\":[\"echo hi\"]}}",
                        "providerMetadata": { "openai": { "itemId": "sh_1" } },
                        "toolCallId": "call_1",
                        "toolName": "shell"
                      }
                    ]
                    """
                )!
                .AsArray()
        );
    }

    [Fact]
    [UpstreamTest(
        Id
            + "should forward max_output_length from a provider-executed shell_call_output to the tool result",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_forward_max_output_length_from_a_provider_executed_shell_call_output_to_the_tool_result()
    {
        var (result, _) = await Run(
            "gpt-5.1",
            ShellCallResponse(
                """{"commands":["echo hi"],"timeout_ms":null,"max_output_length":10000}""",
                """
                {
                  "id": "sho_1",
                  "type": "shell_call_output",
                  "status": "completed",
                  "call_id": "call_1",
                  "max_output_length": 10000,
                  "output": [{ "stdout": "hi", "stderr": "", "outcome": { "type": "exit", "exit_code": 0 } }]
                }
                """
            ),
            [ProviderTool("openai.shell", "shell", """{"environment":{"type":"containerAuto"}}""")]
        );

        OpenAIResponsesSupport.AssertContent(
            result.Content,
            JsonNode
                .Parse(
                    """
                    [
                      {
                        "type": "tool-call",
                        "input": "{\"action\":{\"commands\":[\"echo hi\"],\"maxOutputLength\":10000}}",
                        "providerExecuted": true,
                        "providerMetadata": { "openai": { "itemId": "sh_1" } },
                        "toolCallId": "call_1",
                        "toolName": "shell"
                      },
                      {
                        "type": "tool-result",
                        "result": {
                          "maxOutputLength": 10000,
                          "output": [{ "outcome": { "exitCode": 0, "type": "exit" }, "stderr": "", "stdout": "hi" }]
                        },
                        "toolCallId": "call_1",
                        "toolName": "shell"
                      }
                    ]
                    """
                )!
                .AsArray()
        );
    }
}
