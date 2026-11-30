// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.OpenAI;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream;

namespace Vercel.AI.Tests.OpenAIResponsesLanguageModelTests;

/// <summary>Port of <c>openai-responses-language-model.test.ts</c> &gt; <c>OpenAIResponsesLanguageModel &gt; doStream &gt; shell tool with execution controls</c>.</summary>
public sealed class DoStreamShellToolWithExecutionControlsTests
{
    private const string Id =
        "packages/openai/src/responses/openai-responses-language-model.test.ts::OpenAIResponsesLanguageModel > doStream > shell tool with execution controls::";

    // prepareShellCallChunks of the upstream test file.
    private static string PrepareShellCallChunks(string action, string? shellCallOutput = null)
    {
        var shellCall = JsonNode.Parse(
            $$"""{"id":"sh_1","type":"shell_call","status":"completed","call_id":"call_1","action":{{action}}}"""
        )!;
        var output = new List<JsonNode> { shellCall };
        if (shellCallOutput != null)
        {
            output.Add(JsonNode.Parse(shellCallOutput)!);
        }

        var events = new List<JsonNode>
        {
            new JsonObject
            {
                ["type"] = "response.created",
                ["sequence_number"] = 0,
                ["response"] = new JsonObject
                {
                    ["id"] = "resp_shell_controls",
                    ["object"] = "response",
                    ["created_at"] = 1764713372,
                    ["status"] = "in_progress",
                    ["model"] = "gpt-5.1",
                    ["output"] = new JsonArray(),
                },
            },
        };
        for (var index = 0; index < output.Count; index++)
        {
            events.Add(
                new JsonObject
                {
                    ["type"] = "response.output_item.done",
                    ["sequence_number"] = index + 1,
                    ["output_index"] = index,
                    ["item"] = output[index].DeepClone(),
                }
            );
        }

        events.Add(
            new JsonObject
            {
                ["type"] = "response.completed",
                ["sequence_number"] = output.Count + 1,
                ["response"] = new JsonObject
                {
                    ["id"] = "resp_shell_controls",
                    ["object"] = "response",
                    ["created_at"] = 1764713372,
                    ["status"] = "completed",
                    ["model"] = "gpt-5.1",
                    ["output"] = new JsonArray(output.Select(item => item.DeepClone()).ToArray()),
                    ["usage"] = JsonNode.Parse(
                        """{"input_tokens":10,"input_tokens_details":{"cached_tokens":0},"output_tokens":5,"output_tokens_details":{"reasoning_tokens":0},"total_tokens":15}"""
                    ),
                },
            }
        );
        return OpenAIResponsesStreamSupport.Sse(events);
    }

    private static Task<StreamRun> Run(string sse, string environment = "{}") =>
        OpenAIResponsesStreamSupport.Run(
            sse,
            "gpt-5.1",
            OpenAIResponsesStreamSupport.Options(
                new[]
                {
                    OpenAIResponsesStreamSupport.ProviderTool("openai.shell", "shell", environment),
                }
            )
        );

    [Fact]
    [UpstreamTest(
        Id + "should forward timeout_ms and max_output_length to the streamed tool call input",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_forward_timeout_ms_and_max_output_length_to_the_streamed_tool_call_input()
    {
        var run = await Run(
            PrepareShellCallChunks(
                """{"commands":["echo hi"],"timeout_ms":1000,"max_output_length":10000}"""
            )
        );

        OpenAIResponsesSupport.AssertStreamSnapshot(
            run.Parts.OfType<ToolCallStreamPart>().Cast<LanguageModelStreamPart>().ToList(),
            "openai-responses-do-stream.shell-timeout"
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "should omit null timeout_ms and max_output_length from the streamed tool call input",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_omit_null_timeout_ms_and_max_output_length_from_the_streamed_tool_call_input()
    {
        var run = await Run(
            PrepareShellCallChunks(
                """{"commands":["echo hi"],"timeout_ms":null,"max_output_length":null}"""
            )
        );

        OpenAIResponsesSupport.AssertStreamSnapshot(
            run.Parts.OfType<ToolCallStreamPart>().Cast<LanguageModelStreamPart>().ToList(),
            "openai-responses-do-stream.shell-null"
        );
    }

    [Fact]
    [UpstreamTest(
        Id
            + "should forward max_output_length from a streamed provider-executed shell_call_output to the tool result",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_forward_max_output_length_from_a_streamed_provider_executed_shell_call_output_to_the_tool_result()
    {
        var run = await Run(
            PrepareShellCallChunks(
                """{"commands":["echo hi"],"timeout_ms":null,"max_output_length":10000}""",
                """{"id":"sho_1","type":"shell_call_output","status":"completed","call_id":"call_1","max_output_length":10000,"output":[{"stdout":"hi","stderr":"","outcome":{"type":"exit","exit_code":0}}]}"""
            ),
            """{"environment":{"type":"containerAuto"}}"""
        );

        OpenAIResponsesSupport.AssertStreamSnapshot(
            run.Parts.Where(part => part is ToolCallStreamPart or ToolResultStreamPart).ToList(),
            "openai-responses-do-stream.shell-output"
        );
    }
}
