// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.OpenAI;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.ConvertToOpenAIResponsesInput.ConvertToOpenAIResponsesInputSupport;

namespace Vercel.AI.Tests.ConvertToOpenAIResponsesInput;

/// <summary>Port of <c>convert-to-openai-responses-input.test.ts</c> &gt; <c>convertToOpenAIResponsesInput &gt; assistant messages</c>.</summary>
public sealed class AssistantMessagesTests
{
    [Fact]
    [UpstreamTest(
        "packages/openai/src/responses/convert-to-openai-responses-input.test.ts::convertToOpenAIResponsesInput > assistant messages::should round-trip async mode on custom tool calls",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_round_trip_async_mode_on_custom_tool_calls()
    {
        using var options = JsonDocument.Parse("{\"itemId\":\"ctc_async\",\"async\":true}");
        var call = new GeneratedToolCall("call_custom_async", "write_sql", "\"SELECT 1\"");
        var message = new AssistantModelMessage(
            new AssistantContentPart[]
            {
                new AssistantToolCallPart(
                    call,
                    new Dictionary<string, JsonElement> { ["openai"] = options.RootElement.Clone() }
                ),
            }
        );

        var result = OpenAIResponsesLanguageModel.ConvertInput(
            new ModelMessage[] { message },
            "system",
            false,
            null,
            "openai",
            false,
            false,
            customToolNames: new HashSet<string> { "write_sql" }
        );

        var expected = new JsonArray(
            new JsonObject
            {
                ["type"] = "custom_tool_call",
                ["call_id"] = "call_custom_async",
                ["name"] = "write_sql",
                ["input"] = "SELECT 1",
                ["async"] = true,
                ["id"] = "ctc_async",
            }
        );
        Assert.True(JsonNode.DeepEquals(expected, result.Input), result.Input.ToJsonString());
    }

    private const string P =
        "packages/openai/src/responses/convert-to-openai-responses-input.test.ts::convertToOpenAIResponsesInput > assistant messages::";

    [Fact]
    [UpstreamTest(
        P + "should convert messages with only a text part to a string content",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_messages_with_only_a_text_part_to_a_string_content()
    {
        var result = ConvertInput(
            new ModelMessage[] { Assistant(new AssistantTextPart("Hello")) },
            store: true
        );

        AssertInput("""[{ "role": "assistant", "content": "Hello" }]""", result.Input);
    }

    [Fact]
    [UpstreamTest(
        P + "should include phase from providerOptions on assistant text messages",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_include_phase_from_providerOptions_on_assistant_text_messages()
    {
        var result = ConvertInput(
            new ModelMessage[]
            {
                Assistant(
                    new AssistantTextPart(
                        "I will search for that",
                        Options("openai", """{"itemId":"msg_001","phase":"commentary"}""")
                    )
                ),
            },
            store: false
        );

        AssertInput(
            """[{ "role": "assistant", "content": "I will search for that", "phase": "commentary" }]""",
            result.Input
        );
    }

    [Fact]
    [UpstreamTest(
        P + "should include final_answer phase from providerOptions on assistant text messages",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_include_final_answer_phase_from_providerOptions_on_assistant_text_messages()
    {
        var result = ConvertInput(
            new ModelMessage[]
            {
                Assistant(
                    new AssistantTextPart(
                        "The capital of France is Paris.",
                        Options("openai", """{"itemId":"msg_002","phase":"final_answer"}""")
                    )
                ),
            },
            store: false
        );

        AssertInput(
            """[{ "role": "assistant", "content": "The capital of France is Paris.", "phase": "final_answer" }]""",
            result.Input
        );
    }

    [Fact]
    [UpstreamTest(
        P + "should not include phase when not set in providerOptions",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_not_include_phase_when_not_set_in_providerOptions()
    {
        var result = ConvertInput(
            new ModelMessage[]
            {
                Assistant(
                    new AssistantTextPart("Hello", Options("openai", """{"itemId":"msg_003"}"""))
                ),
            },
            store: false
        );

        AssertInput("""[{ "role": "assistant", "content": "Hello" }]""", result.Input);
    }

    [Fact]
    [UpstreamTest(
        P + "should convert messages with tool call parts",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_messages_with_tool_call_parts()
    {
        var result = ConvertInput(
            new ModelMessage[]
            {
                Assistant(
                    new AssistantTextPart("I will search for that information."),
                    ToolCall("call_123", "search", """{"query":"weather in San Francisco"}""")
                ),
            },
            store: true
        );

        AssertInput(
            """
            [
              { "role": "assistant", "content": "I will search for that information." },
              {
                "type": "function_call",
                "call_id": "call_123",
                "name": "search",
                "arguments": "{\"query\":\"weather in San Francisco\"}"
              }
            ]
            """,
            result.Input
        );
    }

    [Fact]
    [UpstreamTest(
        P + "should default missing tool call input to an empty object",
        Coverage = UpstreamCoverage.Covered,
        Note = "The port's tool call input is JSON text, and a missing input is null."
    )]
    public void Should_default_missing_tool_call_input_to_an_empty_object()
    {
        var result = ConvertInput(
            new ModelMessage[]
            {
                Assistant(
                    new AssistantToolCallPart(new GeneratedToolCall("call_123", "search", null!))
                ),
            },
            store: true
        );

        AssertInput(
            """[{ "arguments": "{}", "call_id": "call_123", "name": "search", "type": "function_call" }]""",
            result.Input
        );
    }

    [Fact]
    [UpstreamTest(
        P
            + "should convert text parts with ids to item_reference but not client-executed tool calls",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_text_parts_with_ids_to_item_reference_but_not_client_executed_tool_calls()
    {
        var result = ConvertInput(
            new ModelMessage[]
            {
                Assistant(
                    new AssistantTextPart(
                        "I will search for that information.",
                        Options("openai", """{"itemId":"id_123"}""")
                    ),
                    ToolCall(
                        "call_123",
                        "search",
                        """{"query":"weather in San Francisco"}""",
                        """{"itemId":"id_456"}"""
                    )
                ),
            },
            store: true
        );

        AssertInput(
            """
            [
              { "id": "id_123", "type": "item_reference" },
              {
                "arguments": "{\"query\":\"weather in San Francisco\"}",
                "call_id": "call_123",
                "name": "search",
                "type": "function_call"
              }
            ]
            """,
            result.Input
        );
    }

    [Fact]
    [UpstreamTest(
        P + "should emit one item reference for text parts from the same stored message",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_emit_one_item_reference_for_text_parts_from_the_same_stored_message()
    {
        var result = ConvertInput(
            new ModelMessage[]
            {
                new UserModelMessage("Hello"),
                Assistant(
                    new AssistantTextPart("First. ", Options("openai", """{"itemId":"msg_123"}""")),
                    new AssistantTextPart("Second.", Options("openai", """{"itemId":"msg_123"}"""))
                ),
                new UserModelMessage("Continue"),
            },
            store: true
        );

        AssertInput(
            """
            [
              { "role": "user", "content": [{ "type": "input_text", "text": "Hello" }] },
              { "type": "item_reference", "id": "msg_123" },
              { "role": "user", "content": [{ "type": "input_text", "text": "Continue" }] }
            ]
            """,
            result.Input
        );
    }

    [Fact]
    [UpstreamTest(
        P + "should convert multiple tool call parts in a single message",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_multiple_tool_call_parts_in_a_single_message()
    {
        var result = ConvertInput(
            new ModelMessage[]
            {
                Assistant(
                    ToolCall("call_123", "search", """{"query":"weather in San Francisco"}"""),
                    ToolCall("call_456", "calculator", """{"expression":"2 + 2"}""")
                ),
            },
            store: true
        );

        AssertInput(
            """
            [
              {
                "type": "function_call",
                "call_id": "call_123",
                "name": "search",
                "arguments": "{\"query\":\"weather in San Francisco\"}"
              },
              {
                "type": "function_call",
                "call_id": "call_456",
                "name": "calculator",
                "arguments": "{\"expression\":\"2 + 2\"}"
              }
            ]
            """,
            result.Input
        );
    }

    private static ModelMessage[] ClientExecutedToolCallsPrompt() =>
        new ModelMessage[]
        {
            Assistant(
                ToolCall("call_a", "search", """{"query":"first"}""", """{"itemId":"fc_a"}"""),
                ToolCall("call_b", "search", """{"query":"second"}""", """{"itemId":"fc_b"}""")
            ),
            new ToolModelMessage(
                new[]
                {
                    new ToolModelMessage("call_a", "search", """{"results":[]}""", false),
                    new ToolModelMessage("call_b", "search", """{"results":["x"]}""", false),
                }
            ),
        };

    private const string ClientExecutedToolCallsInput = """
        [
          { "type": "function_call", "call_id": "call_a", "name": "search", "arguments": "{\"query\":\"first\"}" },
          { "type": "function_call", "call_id": "call_b", "name": "search", "arguments": "{\"query\":\"second\"}" },
          { "type": "function_call_output", "call_id": "call_a", "output": "{\"results\":[]}" },
          { "type": "function_call_output", "call_id": "call_b", "output": "{\"results\":[\"x\"]}" }
        ]
        """;

    [Fact]
    [UpstreamTest(
        P
            + "should send client-executed tool calls as function_call items without item id (store: false)",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_send_client_executed_tool_calls_as_function_call_items_without_item_id_store_false()
    {
        var result = ConvertInput(ClientExecutedToolCallsPrompt(), store: false);

        AssertInput(ClientExecutedToolCallsInput, result.Input);
    }

    [Fact]
    [UpstreamTest(
        P + "should not use item_reference for client-executed tool calls (store: true)",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_not_use_item_reference_for_client_executed_tool_calls_store_true()
    {
        var result = ConvertInput(ClientExecutedToolCallsPrompt(), store: true);

        AssertInput(ClientExecutedToolCallsInput, result.Input);
    }

    [Fact]
    [UpstreamTest(
        P + "should round-trip namespace on tool call parts dispatched by tool_search",
        Coverage = UpstreamCoverage.Covered,
        Note = "The port keeps the call's provider metadata as the part's provider options, so the metadata goes on the GeneratedToolCall."
    )]
    public void Should_round_trip_namespace_on_tool_call_parts_dispatched_by_tool_search()
    {
        var result = ConvertInput(
            new ModelMessage[]
            {
                Assistant(
                    new AssistantToolCallPart(
                        new GeneratedToolCall(
                            "call_123",
                            "get_weather",
                            """{"location":"Tokyo"}""",
                            OpenAITestSupport.Json(
                                """{"openai":{"itemId":"fc_abc","namespace":"weather_tools"}}"""
                            )
                        )
                    )
                ),
            },
            store: false
        );

        AssertInput(
            """
            [{
              "type": "function_call",
              "call_id": "call_123",
              "name": "get_weather",
              "arguments": "{\"location\":\"Tokyo\"}",
              "namespace": "weather_tools"
            }]
            """,
            result.Input
        );
    }

    [Fact]
    [UpstreamTest(
        P + "should round-trip namespace from providerOptions on tool call parts",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_round_trip_namespace_from_providerOptions_on_tool_call_parts()
    {
        var result = ConvertInput(
            new ModelMessage[]
            {
                Assistant(
                    ToolCall(
                        "call_123",
                        "get_weather",
                        """{"location":"Tokyo"}""",
                        """{"itemId":"fc_abc","namespace":"weather_tools"}"""
                    )
                ),
            },
            store: false
        );

        AssertInput(
            """
            [{
              "type": "function_call",
              "call_id": "call_123",
              "name": "get_weather",
              "arguments": "{\"location\":\"Tokyo\"}",
              "namespace": "weather_tools"
            }]
            """,
            result.Input
        );
    }

    [Fact]
    [UpstreamTest(
        P + "should round-trip async mode on function tool calls",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_round_trip_async_mode_on_function_tool_calls()
    {
        var result = ConvertInput(
            new ModelMessage[]
            {
                Assistant(
                    ToolCall(
                        "call_async",
                        "get_weather",
                        """{"location":"Berlin"}""",
                        """{"itemId":"fc_async","async":true}"""
                    )
                ),
            },
            store: false
        );

        AssertInput(
            """
            [{
              "type": "function_call",
              "call_id": "call_async",
              "name": "get_weather",
              "arguments": "{\"location\":\"Berlin\"}",
              "async": true
            }]
            """,
            result.Input
        );
    }
}
