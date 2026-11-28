// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;
using static Vercel.AI.Tests.Upstream.OpenAICompatible.ConvertToOpenAICompatibleChatMessages.ConvertMessagesSupport;

namespace Vercel.AI.Tests.Upstream.OpenAICompatible.ConvertToOpenAICompatibleChatMessages;

/// <summary>Port of <c>convert-to-openai-compatible-chat-messages.test.ts</c> &gt; <c>provider-specific metadata merging</c>.</summary>
public sealed class ProviderSpecificMetadataMergingTests
{
    private const string Suite = Prefix + "provider-specific metadata merging::";

    private const string Ephemeral =
        """{"openaiCompatible":{"cacheControl":{"type":"ephemeral"}}}""";

    [Fact]
    [UpstreamTest(
        Suite + "should merge system message metadata",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_merge_system_message_metadata()
    {
        var result = Convert(
            new ModelMessage[]
            {
                new SystemModelMessage("You are a helpful assistant.", Options(Ephemeral)),
            }
        );

        Equal(
            result,
            """[{"role":"system","content":"You are a helpful assistant.","cacheControl":{"type":"ephemeral"}}]"""
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should merge user message content metadata",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_merge_user_message_content_metadata()
    {
        var result = Convert(
            new ModelMessage[]
            {
                User(new TextContentPart("Hello") { ProviderOptions = Options(Ephemeral) }),
            }
        );

        Equal(
            result,
            """[{"role":"user","content":"Hello","cacheControl":{"type":"ephemeral"}}]"""
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should prioritize content-level metadata when merging",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_prioritize_content_level_metadata_when_merging()
    {
        var result = Convert(
            new ModelMessage[]
            {
                new UserModelMessage(
                    new UserContentPart[]
                    {
                        new TextContentPart("Hello")
                        {
                            ProviderOptions = Options(
                                """{"openaiCompatible":{"contentLevel":true}}"""
                            ),
                        },
                    }
                )
                {
                    ProviderOptions = Options("""{"openaiCompatible":{"messageLevel":true}}"""),
                },
            }
        );

        Equal(result, """[{"role":"user","content":"Hello","contentLevel":true}]""");
    }

    [Fact]
    [UpstreamTest(
        Suite + "should handle tool calls with metadata",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_handle_tool_calls_with_metadata()
    {
        var result = Convert(
            new ModelMessage[]
            {
                Assistant(ToolCall("call1", "calculator", """{"x":1,"y":2}""", Options(Ephemeral))),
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
                    "id":"call1",
                    "type":"function",
                    "function":{"name":"calculator","arguments":"{\"x\":1,\"y\":2}"},
                    "cacheControl":{"type":"ephemeral"}
                  }
                ]
              }
            ]
            """
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should handle image content with metadata",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_handle_image_content_with_metadata()
    {
        var result = Convert(
            new ModelMessage[]
            {
                User(UrlFile("image/*", "https://example.com/image.jpg", Options(Ephemeral))),
            }
        );

        Equal(
            result,
            """[{"role":"user","content":[{"type":"image_url","image_url":{"url":"https://example.com/image.jpg"},"cacheControl":{"type":"ephemeral"}}]}]"""
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should omit non-openaiCompatible metadata",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_omit_non_openaiCompatible_metadata()
    {
        var result = Convert(
            new ModelMessage[]
            {
                new SystemModelMessage(
                    "Hello",
                    Options("""{"someOtherProvider":{"shouldBeIgnored":true}}""")
                ),
            }
        );

        Equal(result, """[{"role":"system","content":"Hello"}]""");
    }

    [Fact]
    [UpstreamTest(
        Suite + "should handle a user message with multiple content parts (text + image)",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_handle_a_user_message_with_multiple_content_parts_text_and_image()
    {
        var result = Convert(
            new ModelMessage[]
            {
                new UserModelMessage(
                    new UserContentPart[]
                    {
                        new TextContentPart("Hello from part 1")
                        {
                            ProviderOptions = Options(
                                """{"openaiCompatible":{"sentiment":"positive"},"leftoverKey":{"foo":"some leftover data"}}"""
                            ),
                        },
                        DataFile(
                            "image/png",
                            providerOptions: Options(
                                """{"openaiCompatible":{"alt_text":"A sample image"}}"""
                            )
                        ),
                    }
                )
                {
                    ProviderOptions = Options("""{"openaiCompatible":{"priority":"high"}}"""),
                },
            }
        );

        Equal(
            result,
            """
            [
              {
                "role":"user",
                "priority":"high",
                "content":[
                  {"type":"text","text":"Hello from part 1","sentiment":"positive"},
                  {"type":"image_url","image_url":{"url":"data:image/png;base64,AAECAw=="},"alt_text":"A sample image"}
                ]
              }
            ]
            """
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should handle a user message with multiple text parts (flattening disabled)",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_handle_a_user_message_with_multiple_text_parts_flattening_disabled()
    {
        var result = Convert(
            new ModelMessage[]
            {
                User(new TextContentPart("Part 1"), new TextContentPart("Part 2")),
            }
        );

        Equal(
            result,
            """[{"role":"user","content":[{"type":"text","text":"Part 1"},{"type":"text","text":"Part 2"}]}]"""
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should handle an assistant message with text plus multiple tool calls",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_handle_an_assistant_message_with_text_plus_multiple_tool_calls()
    {
        var result = Convert(
            new ModelMessage[]
            {
                Assistant(
                    new AssistantTextPart("Checking that now..."),
                    ToolCall(
                        "call1",
                        "searchTool",
                        """{"query":"Weather"}""",
                        Options("""{"openaiCompatible":{"function_call_reason":"user request"}}""")
                    ),
                    new AssistantTextPart("Almost there..."),
                    ToolCall("call2", "mapsTool", """{"location":"Paris"}""")
                ),
            }
        );

        Equal(
            result,
            """
            [
              {
                "role":"assistant",
                "content":"Checking that now...Almost there...",
                "tool_calls":[
                  {
                    "id":"call1",
                    "type":"function",
                    "function":{"name":"searchTool","arguments":"{\"query\":\"Weather\"}"},
                    "function_call_reason":"user request"
                  },
                  {
                    "id":"call2",
                    "type":"function",
                    "function":{"name":"mapsTool","arguments":"{\"location\":\"Paris\"}"}
                  }
                ]
              }
            ]
            """
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should handle a single tool role message with multiple tool-result parts",
        Coverage = UpstreamCoverage.Covered,
        Note = "The message-level providerOptions sit on the grouped tool message."
    )]
    public void Should_handle_a_single_tool_role_message_with_multiple_tool_result_parts()
    {
        var result = Convert(
            new ModelMessage[]
            {
                new ToolModelMessage(
                    new[]
                    {
                        JsonResult("call123", "calculator", """{"stepOne":"data chunk 1"}"""),
                        JsonResult(
                            "call123",
                            "calculator",
                            """{"stepTwo":"data chunk 2"}""",
                            Options("""{"openaiCompatible":{"partial":true}}""")
                        ),
                    }
                )
                {
                    // this just gets omitted as we prioritize content-level metadata
                    MessageProviderOptions = Options(
                        """{"openaiCompatible":{"responseTier":"detailed"}}"""
                    ),
                },
            }
        );

        Equal(
            result,
            """
            [
              {"role":"tool","tool_call_id":"call123","content":"{\"stepOne\":\"data chunk 1\"}"},
              {"role":"tool","tool_call_id":"call123","content":"{\"stepTwo\":\"data chunk 2\"}","partial":true}
            ]
            """
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should handle multiple content parts with multiple metadata layers",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_handle_multiple_content_parts_with_multiple_metadata_layers()
    {
        var result = Convert(
            new ModelMessage[]
            {
                new UserModelMessage(
                    new UserContentPart[]
                    {
                        new TextContentPart("Part A")
                        {
                            ProviderOptions = Options(
                                """{"openaiCompatible":{"textPartLevel":"localized"},"leftoverForText":{"info":"text leftover"}}"""
                            ),
                        },
                        DataFile(
                            "image/png",
                            new byte[] { 9, 8, 7, 6 },
                            providerOptions: Options(
                                """{"openaiCompatible":{"imagePartLevel":"image-data"}}"""
                            )
                        ),
                    }
                )
                {
                    ProviderOptions = Options(
                        """{"openaiCompatible":{"messageLevel":"global-metadata"},"leftoverForMessage":{"x":123}}"""
                    ),
                },
            }
        );

        Equal(
            result,
            """
            [
              {
                "role":"user",
                "messageLevel":"global-metadata",
                "content":[
                  {"type":"text","text":"Part A","textPartLevel":"localized"},
                  {"type":"image_url","image_url":{"url":"data:image/png;base64,CQgHBg=="},"imagePartLevel":"image-data"}
                ]
              }
            ]
            """
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should handle different tool metadata vs. message-level metadata",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_handle_different_tool_metadata_vs_message_level_metadata()
    {
        var result = Convert(
            new ModelMessage[]
            {
                Assistant(
                    Options("""{"openaiCompatible":{"globalPriority":"high"}}"""),
                    new AssistantTextPart("Initiating tool calls..."),
                    ToolCall(
                        "callXYZ",
                        "awesomeTool",
                        """{"param":"someValue"}""",
                        Options("""{"openaiCompatible":{"toolPriority":"critical"}}""")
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
                "globalPriority":"high",
                "content":"Initiating tool calls...",
                "tool_calls":[
                  {
                    "id":"callXYZ",
                    "type":"function",
                    "function":{"name":"awesomeTool","arguments":"{\"param\":\"someValue\"}"},
                    "toolPriority":"critical"
                  }
                ]
              }
            ]
            """
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should handle metadata collisions and overwrites in tool calls",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_handle_metadata_collisions_and_overwrites_in_tool_calls()
    {
        var result = Convert(
            new ModelMessage[]
            {
                Assistant(
                    Options(
                        """{"openaiCompatible":{"cacheControl":{"type":"default"},"sharedKey":"assistantLevel"}}"""
                    ),
                    ToolCall(
                        "collisionToolCall",
                        "collider",
                        """{"num":42}""",
                        // overwrites top-level
                        Options(
                            """{"openaiCompatible":{"cacheControl":{"type":"ephemeral"},"sharedKey":"toolLevel"}}"""
                        )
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
                "cacheControl":{"type":"default"},
                "sharedKey":"assistantLevel",
                "content":null,
                "tool_calls":[
                  {
                    "id":"collisionToolCall",
                    "type":"function",
                    "function":{"name":"collider","arguments":"{\"num\":42}"},
                    "cacheControl":{"type":"ephemeral"},
                    "sharedKey":"toolLevel"
                  }
                ]
              }
            ]
            """
        );
    }
}
