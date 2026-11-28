// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;
using static Vercel.AI.Tests.Upstream.OpenAICompatible.ConvertToOpenAICompatibleChatMessages.ConvertMessagesSupport;

namespace Vercel.AI.Tests.Upstream.OpenAICompatible.ConvertToOpenAICompatibleChatMessages;

/// <summary>Port of <c>convert-to-openai-compatible-chat-messages.test.ts</c> &gt; <c>tool calls</c>.</summary>
public sealed class ToolCallsTests
{
    private const string Suite = Prefix + "tool calls::";

    [Fact]
    [UpstreamTest(
        Suite + "should stringify arguments to tool calls",
        Coverage = UpstreamCoverage.Covered,
        Note = "The port's tool call input and tool output are JSON text."
    )]
    public void Should_stringify_arguments_to_tool_calls()
    {
        var result = Convert(
            new ModelMessage[]
            {
                Assistant(ToolCall("quux", "thwomp", """{"foo":"bar123"}""")),
                JsonResult("quux", "thwomp", """{"oof":"321rab"}"""),
            }
        );

        Equal(
            result,
            """
            [
              {"role":"assistant","content":null,"tool_calls":[{"type":"function","id":"quux","function":{"name":"thwomp","arguments":"{\"foo\":\"bar123\"}"}}]},
              {"role":"tool","content":"{\"oof\":\"321rab\"}","tool_call_id":"quux"}
            ]
            """
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should send empty string content for assistant messages with no tool calls",
        Coverage = UpstreamCoverage.Covered,
        Note = "Upstream's inline snapshot has \"tool_calls\": undefined, which is no tool_calls key in JSON."
    )]
    public void Should_send_empty_string_content_for_assistant_messages_with_no_tool_calls()
    {
        var result = Convert(new ModelMessage[] { Assistant(new AssistantTextPart("")) });

        Equal(result, """[{"content":"","role":"assistant"}]""");
        Assert.False(result[0]!.AsObject().ContainsKey("tool_calls"));
    }

    [Fact]
    [UpstreamTest(
        Suite + "should handle text output type in tool results",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_handle_text_output_type_in_tool_results()
    {
        var result = Convert(
            new ModelMessage[]
            {
                Assistant(ToolCall("call-1", "getWeather", """{"query":"weather"}""")),
                new ToolModelMessage("call-1", "getWeather", "It is sunny today", false, "text"),
            }
        );

        Equal(
            result,
            """
            [
              {"role":"assistant","content":null,"tool_calls":[{"type":"function","id":"call-1","function":{"name":"getWeather","arguments":"{\"query\":\"weather\"}"}}]},
              {"role":"tool","content":"It is sunny today","tool_call_id":"call-1"}
            ]
            """
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should stringify multi-part tool content by default",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_stringify_multi_part_tool_content_by_default()
    {
        var result = Convert(
            new ModelMessage[]
            {
                new ToolModelMessage(
                    "call-1",
                    "useImage",
                    new UserContentPart[]
                    {
                        new TextContentPart("image result"),
                        new FileContentPart(
                            "image/png",
                            null,
                            System.Convert.FromBase64String("iVBORw0KGgo="),
                            null
                        ),
                    }
                ),
            }
        );

        Equal(
            result,
            """
            [
              {"role":"tool","tool_call_id":"call-1","content":"[{\"type\":\"text\",\"text\":\"image result\"},{\"type\":\"file\",\"data\":{\"type\":\"data\",\"data\":\"iVBORw0KGgo=\"},\"mediaType\":\"image/png\"}]"}
            ]
            """
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should convert multi-part tool content when supported",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_multi_part_tool_content_when_supported()
    {
        var reference = new Dictionary<string, string> { ["custom-provider"] = "file-123" };

        var result = Convert(
            new ModelMessage[]
            {
                new ToolModelMessage(
                    "call-1",
                    "useImage",
                    new UserContentPart[]
                    {
                        new TextContentPart("image result"),
                        FileContentPart.FromProviderReference("application/pdf", reference),
                        new FileContentPart(
                            "image/png",
                            null,
                            System.Convert.FromBase64String("iVBORw0KGgo="),
                            null
                        ),
                        UrlFile("image/png", "https://example.com/image.png"),
                    }
                ),
            },
            provider: "custom-provider",
            supportsMultiPartToolContent: true
        );

        Equal(
            result,
            """
            [
              {
                "role":"tool",
                "tool_call_id":"call-1",
                "content":[
                  {"type":"text","text":"image result"},
                  {"type":"file","file":{"file_id":"file-123"}},
                  {"type":"image_url","image_url":{"url":"data:image/png;base64,iVBORw0KGgo="}},
                  {"type":"image_url","image_url":{"url":"https://example.com/image.png"}}
                ]
              }
            ]
            """
        );
    }
}
