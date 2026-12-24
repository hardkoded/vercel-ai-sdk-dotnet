// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;
using static Vercel.AI.Tests.ConvertToOpenAIResponsesInput.ConvertToOpenAIResponsesInputSupport;

namespace Vercel.AI.Tests.ConvertToOpenAIResponsesInput;

/// <summary>Port of <c>convert-to-openai-responses-input.test.ts</c> &gt; <c>convertToOpenAIResponsesInput &gt; provider-defined tools</c>.</summary>
public sealed class ProviderDefinedToolsTests
{
    private const string P =
        "packages/openai/src/responses/convert-to-openai-responses-input.test.ts::convertToOpenAIResponsesInput > provider-defined tools::";

    private const string HostedToolSearchInput =
        """{"arguments":{"paths":["get_weather"]},"call_id":null}""";

    private static AssistantToolResultPart JsonResult(
        string toolCallId,
        string toolName,
        string valueJson,
        string? openaiOptionsJson = null
    ) =>
        new(
            toolCallId,
            toolName,
            new ToolModelMessage(toolCallId, toolName, valueJson, false, "json"),
            openaiOptionsJson == null ? null : Options("openai", openaiOptionsJson)
        );

    [Fact]
    [UpstreamTest(
        P
            + "should convert single provider-executed tool call and result into item reference with store: true",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_single_provider_executed_tool_call_and_result_into_item_reference_with_store_true()
    {
        const string id = "ci_68c2e2cf522c81908f3e2c1bccd1493b0b24aae9c6c01e4f";
        var result = ConvertInput(
            new ModelMessage[]
            {
                Assistant(
                    ToolCall(
                        id,
                        "code_interpreter",
                        """{"code":"example code","containerId":"container_123"}""",
                        providerExecuted: true
                    ),
                    JsonResult(
                        id,
                        "code_interpreter",
                        """{"outputs":[{"type":"logs","logs":"example logs"}]}"""
                    )
                ),
            },
            store: true
        );

        AssertInput("[{ \"id\": \"" + id + "\", \"type\": \"item_reference\" }]", result.Input);
    }

    [Theory]
    [InlineData("""[{"type":"logs","logs":"391"}]""")]
    [InlineData("""[{"type":"image","url":"data:image/png;base64,AA=="}]""")]
    [InlineData("null")]
    [UpstreamTest(
        P + "should replay Code Interpreter $name at the call position with store: false",
        Coverage = UpstreamCoverage.Covered,
        Commit = "8a979bad6164a4bc20866b82854e23be445228b6"
    )]
    public void Should_replay_code_interpreter_name_at_the_call_position_with_store_false(
        string outputs
    )
    {
        var result = ConvertInput(
            new ModelMessage[]
            {
                Assistant(
                    ToolCall(
                        "ci_1",
                        "code_interpreter",
                        """{"code":"print(17 * 23)","containerId":"cntr_1"}""",
                        providerExecuted: true
                    ),
                    ToolCall("call_1", "checkpoint", "{}"),
                    JsonResult("ci_1", "code_interpreter", "{\"outputs\":" + outputs + "}")
                ),
            },
            store: false
        );

        AssertInput(
            """
            [
              {
                "type": "code_interpreter_call",
                "id": "ci_1",
                "status": "completed",
                "code": "print(17 * 23)",
                "container_id": "cntr_1",
                "outputs":
            """
                + outputs
                + """
                  },
                  { "type": "function_call", "call_id": "call_1", "name": "checkpoint", "arguments": "{}" }
                ]
                """,
            result.Input
        );
        Assert.Empty(result.Warnings);
    }

    [Theory]
    [InlineData("ci_2", """{"containerId":"cntr_1"}""", "[]")]
    [InlineData("ci_1", "{", "[]")]
    [InlineData("ci_1", """{"containerId":"cntr_1"}""", """[{"type":"unknown"}]""")]
    [UpstreamTest(
        P + "should warn on a Code Interpreter $name with store: false",
        Coverage = UpstreamCoverage.Covered,
        Commit = "8a979bad6164a4bc20866b82854e23be445228b6"
    )]
    public void Should_warn_on_a_code_interpreter_name_with_store_false(
        string id,
        string input,
        string outputs
    )
    {
        var result = ConvertInput(
            new ModelMessage[]
            {
                Assistant(
                    ToolCall(id, "code_interpreter", input, providerExecuted: true),
                    JsonResult("ci_1", "code_interpreter", "{\"outputs\":" + outputs + "}")
                ),
            },
            store: false
        );

        Assert.Empty(result.Input);
        var warning = Assert.Single(result.Warnings);
        Assert.Equal("other", warning.Type);
        Assert.Equal(
            "Results for OpenAI tool code_interpreter are not sent to the API when store is false",
            warning.Message
        );
    }

    [Fact]
    [UpstreamTest(
        P + "should reconstruct hosted tool search call and output with store: false",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_reconstruct_hosted_tool_search_call_and_output_with_store_false()
    {
        var result = ConvertInput(
            new ModelMessage[]
            {
                Assistant(
                    ToolCall(
                        "tsc_hosted_123",
                        "tool_search",
                        HostedToolSearchInput,
                        """{"itemId":"tsc_hosted_123"}""",
                        providerExecuted: true
                    ),
                    JsonResult(
                        "tsc_hosted_123",
                        "tool_search",
                        """{"tools":[{"type":"function","name":"get_weather","defer_loading":true}]}""",
                        """{"itemId":"tso_hosted_456"}"""
                    )
                ),
            },
            store: false
        );

        AssertInput(
            """
            [
              {
                "type": "tool_search_call",
                "id": "tsc_hosted_123",
                "execution": "server",
                "call_id": null,
                "status": "completed",
                "arguments": { "paths": ["get_weather"] }
              },
              {
                "type": "tool_search_output",
                "id": "tso_hosted_456",
                "execution": "server",
                "call_id": null,
                "status": "completed",
                "tools": [{ "type": "function", "name": "get_weather", "defer_loading": true }]
              }
            ]
            """,
            result.Input
        );
        Assert.Empty(result.Warnings);
    }

    [Fact]
    [UpstreamTest(
        P
            + "should use distinct item references for hosted tool search call and output with store: true",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_use_distinct_item_references_for_hosted_tool_search_call_and_output_with_store_true()
    {
        var result = ConvertInput(
            new ModelMessage[]
            {
                Assistant(
                    ToolCall(
                        "tsc_hosted_123",
                        "tool_search",
                        HostedToolSearchInput,
                        """{"itemId":"tsc_hosted_123"}""",
                        providerExecuted: true
                    ),
                    JsonResult(
                        "tsc_hosted_123",
                        "tool_search",
                        """{"tools":[{"type":"function","name":"get_weather"}]}""",
                        """{"itemId":"tso_hosted_456"}"""
                    )
                ),
            },
            store: true
        );

        AssertInput(
            """
            [
              { "type": "item_reference", "id": "tsc_hosted_123" },
              { "type": "item_reference", "id": "tso_hosted_456" }
            ]
            """,
            result.Input
        );
        Assert.Empty(result.Warnings);
    }

    [Fact]
    [UpstreamTest(
        P + "should serialize client tool search output with call_id from tool role",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_serialize_client_tool_search_output_with_call_id_from_tool_role()
    {
        var result = ConvertInput(
            new ModelMessage[]
            {
                Assistant(
                    ToolCall(
                        "call_abc123",
                        "tool_search",
                        """{"arguments":{"goal":"Find weather tools"},"call_id":"call_abc123"}""",
                        """{"itemId":"tsc_client_1"}"""
                    )
                ),
                new ToolModelMessage(
                    "call_abc123",
                    "tool_search",
                    """
                    {"tools":[{"type":"function","name":"get_weather","description":"Get weather","defer_loading":true,"parameters":{"type":"object","properties":{"location":{"type":"string"}},"required":["location"]}}]}
                    """,
                    false,
                    "json"
                ),
            },
            store: false
        );

        AssertInput(
            """
            [
              {
                "type": "tool_search_call",
                "id": "tsc_client_1",
                "execution": "client",
                "call_id": "call_abc123",
                "status": "completed",
                "arguments": { "goal": "Find weather tools" }
              },
              {
                "type": "tool_search_output",
                "execution": "client",
                "call_id": "call_abc123",
                "status": "completed",
                "tools": [{
                  "type": "function",
                  "name": "get_weather",
                  "description": "Get weather",
                  "defer_loading": true,
                  "parameters": {
                    "type": "object",
                    "properties": { "location": { "type": "string" } },
                    "required": ["location"]
                  }
                }]
              }
            ]
            """,
            result.Input
        );
        Assert.Empty(result.Warnings);
    }

    [Fact]
    [UpstreamTest(
        P + "should use call_id (not item id) for client tool search call serialization",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_use_call_id_not_item_id_for_client_tool_search_call_serialization()
    {
        var result = ConvertInput(
            new ModelMessage[]
            {
                Assistant(
                    ToolCall(
                        "call_xyz789",
                        "tool_search",
                        """{"arguments":{"goal":"Find tools"},"call_id":"call_xyz789"}""",
                        """{"itemId":"tsc_item_id"}"""
                    )
                ),
            },
            store: false
        );

        var toolSearchCall = Assert.IsType<System.Text.Json.Nodes.JsonObject>(
            result.Input.First(item => item?["type"]?.GetValue<string>() == "tool_search_call")
        );
        Assert.Equal("call_xyz789", toolSearchCall["call_id"]!.GetValue<string>());
        Assert.Equal("tsc_item_id", toolSearchCall["id"]!.GetValue<string>());
        Assert.Equal("client", toolSearchCall["execution"]!.GetValue<string>());
    }

    [Fact]
    [UpstreamTest(
        P + "should reconstruct provider-executed web search results with store: false",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_reconstruct_provider_executed_web_search_results_with_store_false()
    {
        var result = ConvertInput(
            new ModelMessage[]
            {
                Assistant(
                    new AssistantTextPart("Let me search for recent news from San Francisco."),
                    ToolCall(
                        "ws_67cf2b3051e88190b006770db6fdb13d",
                        "web_search",
                        """{"query":"San Francisco major news events June 22 2025"}""",
                        providerExecuted: true
                    ),
                    JsonResult(
                        "ws_67cf2b3051e88190b006770db6fdb13d",
                        "web_search",
                        """
                        {"action":{"type":"search","query":"San Francisco major news events June 22 2025"},"sources":[{"type":"url","url":"https://patch.com/california/san-francisco/calendar"}]}
                        """
                    ),
                    new AssistantTextPart(
                        "Based on the search results, several significant events took place in San Francisco yesterday (June 22, 2025)."
                    )
                ),
            },
            store: false
        );

        AssertInput(
            """
            [
              { "content": "Let me search for recent news from San Francisco.", "role": "assistant" },
              {
                "action": {
                  "query": "San Francisco major news events June 22 2025",
                  "sources": [{ "type": "url", "url": "https://patch.com/california/san-francisco/calendar" }],
                  "type": "search"
                },
                "id": "ws_67cf2b3051e88190b006770db6fdb13d",
                "status": "completed",
                "type": "web_search_call"
              },
              {
                "content": "Based on the search results, several significant events took place in San Francisco yesterday (June 22, 2025).",
                "role": "assistant"
              }
            ]
            """,
            result.Input
        );
        Assert.Empty(result.Warnings);
    }

    [Fact]
    [UpstreamTest(
        P + "should reconstruct web search preview and page actions with store: false",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_reconstruct_web_search_preview_and_page_actions_with_store_false()
    {
        var result = ConvertInput(
            new ModelMessage[]
            {
                Assistant(
                    JsonResult(
                        "ws_preview",
                        "web_search_preview",
                        """{"action":{"type":"search","query":"AI SDK"},"sources":[{"type":"url","url":"https://ai-sdk.dev"}]}"""
                    ),
                    JsonResult(
                        "ws_open_page",
                        "web_search",
                        """{"action":{"type":"openPage","url":"https://ai-sdk.dev/docs"}}"""
                    ),
                    JsonResult(
                        "ws_find_in_page",
                        "web_search",
                        """{"action":{"type":"findInPage","url":"https://ai-sdk.dev/docs","pattern":"streamText"}}"""
                    )
                ),
            },
            store: false
        );

        AssertInput(
            """
            [
              {
                "type": "web_search_call",
                "id": "ws_preview",
                "status": "completed",
                "action": {
                  "type": "search",
                  "query": "AI SDK",
                  "sources": [{ "type": "url", "url": "https://ai-sdk.dev" }]
                }
              },
              {
                "type": "web_search_call",
                "id": "ws_open_page",
                "status": "completed",
                "action": { "type": "open_page", "url": "https://ai-sdk.dev/docs" }
              },
              {
                "type": "web_search_call",
                "id": "ws_find_in_page",
                "status": "completed",
                "action": {
                  "type": "find_in_page",
                  "url": "https://ai-sdk.dev/docs",
                  "pattern": "streamText"
                }
              }
            ]
            """,
            result.Input
        );
        Assert.Empty(result.Warnings);
    }

    [Fact]
    [UpstreamTest(
        P + "should keep warning for web search results without an action",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_keep_warning_for_web_search_results_without_an_action()
    {
        var result = ConvertInput(
            new ModelMessage[] { Assistant(JsonResult("ws_missing_action", "web_search", "{}")) },
            store: false
        );

        Assert.Empty(result.Input);
        var warning = Assert.Single(result.Warnings);
        Assert.Equal("other", warning.Type);
        Assert.Equal(
            "Results for OpenAI tool web_search are not sent to the API when store is false",
            warning.Message
        );
    }

    [Fact]
    [UpstreamTest(
        P + "should skip provider-executed execution-denied tool results in assistant messages",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_skip_provider_executed_execution_denied_tool_results_in_assistant_messages()
    {
        var result = ConvertInput(
            new ModelMessage[]
            {
                Assistant(
                    new AssistantTextPart("I need approval before running that tool."),
                    new AssistantToolResultPart(
                        "ws_denied_123",
                        "web_search",
                        new ToolModelMessage(
                            "ws_denied_123",
                            "web_search",
                            "User denied the tool execution",
                            false,
                            "execution-denied"
                        )
                    ),
                    new AssistantTextPart("The tool was not run.")
                ),
            },
            store: false
        );

        AssertInput(
            """
            [
              { "role": "assistant", "content": "I need approval before running that tool." },
              { "role": "assistant", "content": "The tool was not run." }
            ]
            """,
            result.Input
        );
        Assert.Empty(result.Warnings);
    }

    [Fact]
    [UpstreamTest(
        P + "should skip json-wrapped execution-denied tool results in assistant messages",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_skip_json_wrapped_execution_denied_tool_results_in_assistant_messages()
    {
        var result = ConvertInput(
            new ModelMessage[]
            {
                Assistant(
                    new AssistantTextPart("I need approval before running that tool."),
                    JsonResult(
                        "ws_denied_json_123",
                        "web_search",
                        """{"type":"execution-denied","reason":"User denied the tool execution"}"""
                    ),
                    new AssistantTextPart("The tool was not run.")
                ),
            },
            store: false
        );

        AssertInput(
            """
            [
              { "role": "assistant", "content": "I need approval before running that tool." },
              { "role": "assistant", "content": "The tool was not run." }
            ]
            """,
            result.Input
        );
        Assert.Empty(result.Warnings);
    }

    [Fact]
    [UpstreamTest(
        P + "should reconstruct web search image and text results with store: false",
        Coverage = UpstreamCoverage.Covered,
        Commit = "a4646a769b08918b3e7c2da695894482584dc1a1"
    )]
    public void Should_reconstruct_web_search_image_and_text_results_with_store_false()
    {
        var result = ConvertInput(
            new ModelMessage[]
            {
                Assistant(
                    JsonResult(
                        "ws_image_results",
                        "web_search",
                        """
                        {"action":{"type":"search","query":"Golden Gate Bridge sunset","queries":["Golden Gate Bridge sunset"]},"results":[{"type":"imageResult","imageUrl":"https://cdn.example/golden-gate.jpg","sourceWebsiteUrl":"https://example.com/golden-gate","thumbnailUrl":"https://cdn.example/golden-gate-thumb.jpg","caption":"Golden Gate Bridge at sunset","imageWidth":2400,"imageHeight":1600,"thumbnailWidth":640,"thumbnailHeight":427},{"type":"textResult","url":"https://example.com/article","title":"Golden Gate Bridge","snippet":"Scenic sunset viewpoints."}]}
                        """
                    )
                ),
            },
            store: false
        );

        AssertInput(
            """
            [
              {
                "type": "web_search_call",
                "id": "ws_image_results",
                "status": "completed",
                "action": {
                  "type": "search",
                  "query": "Golden Gate Bridge sunset",
                  "queries": ["Golden Gate Bridge sunset"]
                },
                "results": [
                  {
                    "type": "image_result",
                    "image_url": "https://cdn.example/golden-gate.jpg",
                    "source_website_url": "https://example.com/golden-gate",
                    "thumbnail_url": "https://cdn.example/golden-gate-thumb.jpg",
                    "caption": "Golden Gate Bridge at sunset",
                    "image_width": 2400,
                    "image_height": 1600,
                    "thumbnail_width": 640,
                    "thumbnail_height": 427
                  },
                  {
                    "type": "text_result",
                    "url": "https://example.com/article",
                    "title": "Golden Gate Bridge",
                    "snippet": "Scenic sunset viewpoints."
                  }
                ]
              }
            ]
            """,
            result.Input
        );
        Assert.Empty(result.Warnings);
    }

    [Fact]
    [UpstreamTest(
        P + "should reconstruct action-less web search image results with store: false",
        Coverage = UpstreamCoverage.Covered,
        Commit = "a4646a769b08918b3e7c2da695894482584dc1a1"
    )]
    public void Should_reconstruct_action_less_web_search_image_results_with_store_false()
    {
        var result = ConvertInput(
            new ModelMessage[]
            {
                Assistant(
                    JsonResult(
                        "ws_results_only",
                        "web_search",
                        """
                        {"results":[{"type":"imageResult","imageUrl":"https://cdn.example/eiffel.jpg","sourceWebsiteUrl":"https://example.com/eiffel","caption":"Eiffel Tower at sunset"}]}
                        """
                    )
                ),
            },
            store: false
        );

        AssertInput(
            """
            [
              {
                "type": "web_search_call",
                "id": "ws_results_only",
                "status": "completed",
                "results": [
                  {
                    "type": "image_result",
                    "image_url": "https://cdn.example/eiffel.jpg",
                    "source_website_url": "https://example.com/eiffel",
                    "caption": "Eiffel Tower at sunset"
                  }
                ]
              }
            ]
            """,
            result.Input
        );
        Assert.Empty(result.Warnings);
    }
}
