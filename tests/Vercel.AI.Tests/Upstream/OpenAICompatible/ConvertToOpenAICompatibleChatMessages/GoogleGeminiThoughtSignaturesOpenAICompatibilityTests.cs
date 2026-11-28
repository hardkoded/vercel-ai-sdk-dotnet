// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.Upstream.OpenAICompatible.ConvertToOpenAICompatibleChatMessages.ConvertMessagesSupport;

namespace Vercel.AI.Tests.Upstream.OpenAICompatible.ConvertToOpenAICompatibleChatMessages;

/// <summary>Port of <c>convert-to-openai-compatible-chat-messages.test.ts</c> &gt; <c>Google Gemini thought signatures (OpenAI compatibility)</c>.</summary>
public sealed class GoogleGeminiThoughtSignaturesOpenAICompatibilityTests
{
    private const string Suite =
        Prefix + "Google Gemini thought signatures (OpenAI compatibility)::";

    private static JsonNode ExtraContent(JsonArray result)
    {
        var toolCalls = result[0]!["tool_calls"]!.AsArray();
        Assert.Single(toolCalls);
        return toolCalls[0]!["extra_content"]!;
    }

    [Fact]
    [UpstreamTest(
        Suite + "should serialize thought signature from a custom provider namespace",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_serialize_thought_signature_from_a_custom_provider_namespace()
    {
        var result = Convert(
            new ModelMessage[]
            {
                Assistant(
                    ToolCall(
                        "function-call-1",
                        "check_flight",
                        """{"flight":"AA100"}""",
                        Options("""{"myGateway":{"thoughtSignature":"<Custom Signature>"}}""")
                    )
                ),
            },
            providerOptionsKey: "myGateway"
        );

        Equal(ExtraContent(result), """{"google":{"thought_signature":"<Custom Signature>"}}""");
    }

    [Fact]
    [UpstreamTest(
        Suite + "should fall back to the google namespace",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_fall_back_to_the_google_namespace()
    {
        var result = Convert(
            new ModelMessage[]
            {
                Assistant(
                    ToolCall(
                        "function-call-1",
                        "check_flight",
                        """{"flight":"AA100"}""",
                        Options("""{"google":{"thoughtSignature":"<Google Signature>"}}""")
                    )
                ),
            },
            providerOptionsKey: "myGateway"
        );

        Equal(ExtraContent(result), """{"google":{"thought_signature":"<Google Signature>"}}""");
    }

    [Fact]
    [UpstreamTest(
        Suite + "should prefer the custom provider namespace over google",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_prefer_the_custom_provider_namespace_over_google()
    {
        var result = Convert(
            new ModelMessage[]
            {
                Assistant(
                    ToolCall(
                        "function-call-1",
                        "check_flight",
                        """{"flight":"AA100"}""",
                        Options(
                            """{"myGateway":{"thoughtSignature":"<Custom Signature>"},"google":{"thoughtSignature":"<Google Signature>"}}"""
                        )
                    )
                ),
            },
            providerOptionsKey: "myGateway"
        );

        Equal(ExtraContent(result), """{"google":{"thought_signature":"<Custom Signature>"}}""");
    }

    [Fact]
    [UpstreamTest(
        Suite + "should serialize thought signature to extra_content for single tool call",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_serialize_thought_signature_to_extra_content_for_single_tool_call()
    {
        var result = Convert(
            new ModelMessage[]
            {
                Assistant(
                    ToolCall(
                        "function-call-1",
                        "check_flight",
                        """{"flight":"AA100"}""",
                        Options("""{"google":{"thoughtSignature":"<Signature A>"}}""")
                    )
                ),
            }
        );

        Equal(
            result,
            """
            [
              {
                "role":"assistant",
                "content":null,
                "tool_calls":[
                  {
                    "id":"function-call-1",
                    "type":"function",
                    "function":{"name":"check_flight","arguments":"{\"flight\":\"AA100\"}"},
                    "extra_content":{"google":{"thought_signature":"<Signature A>"}}
                  }
                ]
              }
            ]
            """
        );
    }

    [Fact]
    [UpstreamTest(
        Suite
            + "should handle sequential tool calls with separate signatures (Turn 1 Step 3 scenario)",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_handle_sequential_tool_calls_with_separate_signatures_Turn_1_Step_3_scenario()
    {
        var result = Convert(
            new ModelMessage[]
            {
                User(
                    new TextContentPart(
                        "Check flight status for AA100 and book a taxi 2 hours before if delayed."
                    )
                ),
                Assistant(
                    ToolCall(
                        "function-call-1",
                        "check_flight",
                        """{"flight":"AA100"}""",
                        Options("""{"google":{"thoughtSignature":"<Signature A>"}}""")
                    )
                ),
                JsonResult(
                    "function-call-1",
                    "check_flight",
                    """{"status":"delayed","departure_time":"12 PM"}"""
                ),
                Assistant(
                    ToolCall(
                        "function-call-2",
                        "book_taxi",
                        """{"time":"10 AM"}""",
                        Options("""{"google":{"thoughtSignature":"<Signature B>"}}""")
                    )
                ),
                JsonResult("function-call-2", "book_taxi", """{"booking_status":"success"}"""),
            }
        );

        // Verify both signatures are preserved
        Equal(
            result[1],
            """
            {
              "role":"assistant",
              "content":null,
              "tool_calls":[
                {
                  "id":"function-call-1",
                  "type":"function",
                  "function":{"name":"check_flight","arguments":"{\"flight\":\"AA100\"}"},
                  "extra_content":{"google":{"thought_signature":"<Signature A>"}}
                }
              ]
            }
            """
        );
        Equal(
            result[3],
            """
            {
              "role":"assistant",
              "content":null,
              "tool_calls":[
                {
                  "id":"function-call-2",
                  "type":"function",
                  "function":{"name":"book_taxi","arguments":"{\"time\":\"10 AM\"}"},
                  "extra_content":{"google":{"thought_signature":"<Signature B>"}}
                }
              ]
            }
            """
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should handle parallel tool calls with signature only on first call",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_handle_parallel_tool_calls_with_signature_only_on_first_call()
    {
        var result = Convert(
            new ModelMessage[]
            {
                Assistant(
                    ToolCall(
                        "function-call-paris",
                        "get_current_temperature",
                        """{"location":"Paris"}""",
                        Options("""{"google":{"thoughtSignature":"<Signature A>"}}""")
                    ),
                    // No signature on parallel function call
                    ToolCall(
                        "function-call-london",
                        "get_current_temperature",
                        """{"location":"London"}"""
                    )
                ),
            }
        );

        Equal(
            result,
            """
            [
              {
                "role":"assistant",
                "content":null,
                "tool_calls":[
                  {
                    "id":"function-call-paris",
                    "type":"function",
                    "function":{"name":"get_current_temperature","arguments":"{\"location\":\"Paris\"}"},
                    "extra_content":{"google":{"thought_signature":"<Signature A>"}}
                  },
                  {
                    "id":"function-call-london",
                    "type":"function",
                    "function":{"name":"get_current_temperature","arguments":"{\"location\":\"London\"}"}
                  }
                ]
              }
            ]
            """
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should not include extra_content when no thought signature is present",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_not_include_extra_content_when_no_thought_signature_is_present()
    {
        var result = Convert(
            new ModelMessage[]
            {
                Assistant(ToolCall("call-1", "some_tool", """{"param":"value"}""")),
            }
        );

        Equal(
            result,
            """
            [
              {
                "role":"assistant",
                "content":null,
                "tool_calls":[
                  {
                    "id":"call-1",
                    "type":"function",
                    "function":{"name":"some_tool","arguments":"{\"param\":\"value\"}"}
                  }
                ]
              }
            ]
            """
        );
    }
}
