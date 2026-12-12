// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.GenerateText;
using Vercel.AI.OpenTelemetry;
using Vercel.AI.Prompt;
using Vercel.AI.Provider;
using Formatter = Vercel.AI.OpenTelemetry.GenAiFormatMessages;

namespace Vercel.AI.Tests.Upstream.OpenTelemetry.GenAiFormatMessages;

/// <summary>Port of <c>gen-ai-format-messages.test.ts</c> &gt; <c>formatInputMessages</c>.</summary>
public sealed class FormatInputMessagesTests
{
    [Fact]
    [UpstreamTest(
        "packages/otel/src/gen-ai-format-messages.test.ts::formatInputMessages::should convert user text messages",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_user_text_messages()
    {
        ModelMessage[] prompt = [new UserModelMessage("What is the weather?")];
        OtelJson.Equal(
            """
            [{"parts":[{"content":"What is the weather?","type":"text"}],"role":"user"}]
            """,
            Formatter.FormatInputMessages(prompt)
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/otel/src/gen-ai-format-messages.test.ts::formatInputMessages::should preserve system messages in prompt order",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_preserve_system_messages_in_prompt_order()
    {
        ModelMessage[] prompt =
        [
            new UserModelMessage("First"),
            new SystemModelMessage("Be helpful"),
            new UserModelMessage("Second"),
        ];
        OtelJson.Equal(
            """
            [{"parts":[{"content":"First","type":"text"}],"role":"user"},{"parts":[{"content":"Be helpful","type":"text"}],"role":"system"},{"parts":[{"content":"Second","type":"text"}],"role":"user"}]
            """,
            Formatter.FormatInputMessages(prompt)
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/otel/src/gen-ai-format-messages.test.ts::formatInputMessages::should convert assistant messages with tool calls",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_assistant_messages_with_tool_calls()
    {
        ModelMessage[] prompt =
        [
            new AssistantModelMessage([
                new AssistantToolCallPart(
                    new GeneratedToolCall("call_123", "get_weather", "{\"city\":\"Paris\"}")
                ),
            ]),
        ];
        OtelJson.Equal(
            """
            [{"parts":[{"arguments":{"city":"Paris"},"id":"call_123","name":"get_weather","type":"tool_call"}],"role":"assistant"}]
            """,
            Formatter.FormatInputMessages(prompt)
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/otel/src/gen-ai-format-messages.test.ts::formatInputMessages::should convert tool result messages",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_tool_result_messages()
    {
        ModelMessage[] prompt =
        [
            new ToolModelMessage("call_123", "get_weather", "Sunny, 72°F", false, "text"),
        ];
        OtelJson.Equal(
            """
            [{"parts":[{"id":"call_123","response":"Sunny, 72°F","type":"tool_call_response"}],"role":"tool"}]
            """,
            Formatter.FormatInputMessages(prompt)
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/otel/src/gen-ai-format-messages.test.ts::formatInputMessages::should convert file parts to blob parts",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_file_parts_to_blob_parts()
    {
        ModelMessage[] prompt =
        [
            new UserModelMessage([new FileDataContentPart("base64data", "image/png")]),
        ];
        OtelJson.Equal(
            """
            [{"parts":[{"content":"base64data","mime_type":"image/png","modality":"image","type":"blob"}],"role":"user"}]
            """,
            Formatter.FormatInputMessages(prompt)
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/otel/src/gen-ai-format-messages.test.ts::formatInputMessages::should convert URL file parts to uri parts",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_URL_file_parts_to_uri_parts()
    {
        ModelMessage[] prompt =
        [
            new UserModelMessage([
                new FileUrlContentPart("https://example.com/image.png", "image/png"),
            ]),
        ];
        OtelJson.Equal(
            """
            [{"parts":[{"mime_type":"image/png","modality":"image","type":"uri","uri":"https://example.com/image.png"}],"role":"user"}]
            """,
            Formatter.FormatInputMessages(prompt)
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/otel/src/gen-ai-format-messages.test.ts::formatInputMessages::should convert reasoning parts",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_reasoning_parts()
    {
        ModelMessage[] prompt =
        [
            new AssistantModelMessage([new AssistantReasoningPart("Let me think about this...")]),
        ];
        OtelJson.Equal(
            """
            [{"parts":[{"content":"Let me think about this...","type":"reasoning"}],"role":"assistant"}]
            """,
            Formatter.FormatInputMessages(prompt)
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/otel/src/gen-ai-format-messages.test.ts::formatInputMessages::should base64-encode binary file data in content tool result outputs",
        Coverage = UpstreamCoverage.Covered,
        Commit = "d367b8cf407a93857f003cd4ec048e6720c71233"
    )]
    public void Should_base64_encode_binary_file_data_in_content_tool_result_outputs()
    {
        byte[] bytes = [0x89, 0x50, 0x4e, 0x47, 0xff, 0xff];
        ModelMessage[] prompt =
        [
            new ToolModelMessage(
                "call_file",
                "viewImage",
                [
                    new TextContentPart("Captured image:"),
                    new FileContentPart("image/png", null, bytes, "capture.png"),
                ]
            ),
        ];

        OtelJson.Equal(
            """
            [{"parts":[{"id":"call_file","response":{"type":"content","value":[{"type":"text","text":"Captured image:"},{"type":"file","mediaType":"image/png","data":{"type":"data","data":"iVBOR///"},"filename":"capture.png"}]},"type":"tool_call_response"}],"role":"tool"}]
            """,
            Formatter.FormatInputMessages(prompt)
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/otel/src/gen-ai-format-messages.test.ts::formatInputMessages::should mark Anthropic compaction text parts in assistant messages only",
        Coverage = UpstreamCoverage.Covered,
        Commit = "bf24f7692b6b458e84ff295cf9dfd8940411e91c"
    )]
    public void Should_mark_Anthropic_compaction_text_parts_in_assistant_messages_only()
    {
        ModelMessage[] prompt =
        [
            new UserModelMessage(
                [
                    new TextContentPart("Context summary")
                    {
                        ProviderOptions = CompactionOptions(),
                    },
                ]
            ),
            new AssistantModelMessage(
                [
                    new AssistantTextPart(
                        "Summary of the earlier conversation.",
                        CompactionOptions("compaction-signature")
                    ),
                    new AssistantTextPart(
                        "Ordinary reply",
                        new Dictionary<string, JsonElement>
                        {
                            ["anthropic"] = JsonSerializer.SerializeToElement(
                                new { cacheControl = new { type = "ephemeral" } }
                            ),
                        }
                    ),
                ]
            ),
        ];

        OtelJson.Equal(
            """
            [{"role":"user","parts":[{"type":"text","content":"Context summary"}]},{"role":"assistant","parts":[{"type":"text","content":"Summary of the earlier conversation.","providerMetadata":{"anthropic":{"type":"compaction"}}},{"type":"text","content":"Ordinary reply"}]}]
            """,
            Formatter.FormatInputMessages(prompt)
        );
    }

    private static Dictionary<string, JsonElement> CompactionOptions(string? signature = null) =>
        new()
        {
            ["anthropic"] = signature is null
                ? JsonSerializer.SerializeToElement(new { type = "compaction" })
                : JsonSerializer.SerializeToElement(new { type = "compaction", signature }),
        };
}
