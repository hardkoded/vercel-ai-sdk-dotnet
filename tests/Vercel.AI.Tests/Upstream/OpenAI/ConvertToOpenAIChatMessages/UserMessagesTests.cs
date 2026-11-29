// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.OpenAI;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream;
using static Vercel.AI.Tests.ConvertToOpenAIChatMessages.ConvertToOpenAIChatMessagesSupport;

namespace Vercel.AI.Tests.ConvertToOpenAIChatMessages;

/// <summary>Port of <c>convert-to-openai-chat-messages.test.ts</c> &gt; <c>user messages</c>.</summary>
public sealed class UserMessagesTests
{
    private const string Prefix =
        "packages/openai/src/chat/convert-to-openai-chat-messages.test.ts::";

    [Fact]
    [UpstreamTest(
        Prefix + "user messages::should convert messages with only a text part to a string content",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_messages_with_only_a_text_part_to_a_string_content()
    {
        var result = Convert(User(new TextContentPart("Hello")));

        OpenAITestSupport.Equal(result.Messages, "[{\"role\":\"user\",\"content\":\"Hello\"}]");
    }

    [Fact]
    [UpstreamTest(
        Prefix + "user messages::should add prompt cache breakpoints to supported content blocks",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_add_prompt_cache_breakpoints_to_supported_content_blocks()
    {
        var result = Convert(
            User(
                new TextContentPart("Hello") { ProviderOptions = Breakpoint() },
                new FileContentPart("image/png", "https://example.com/image.png", null, null)
                {
                    ProviderOptions = Breakpoint(),
                },
                new FileContentPart("audio/wav", null, new byte[] { 0, 1, 2, 3 }, null)
                {
                    ProviderOptions = Breakpoint(),
                },
                FileContentPart.FromProviderReference(
                    "application/pdf",
                    new Dictionary<string, string> { ["openai"] = "file-pdf-123" },
                    providerOptions: Breakpoint()
                )
            )
        );

        OpenAITestSupport.Equal(
            result.Messages,
            "[{\"role\":\"user\",\"content\":[{\"type\":\"text\",\"text\":\"Hello\",\"prompt_cache_breakpoint\":{\"mode\":\"explicit\"}},{\"type\":\"image_url\",\"image_url\":{\"url\":\"https://example.com/image.png\"},\"prompt_cache_breakpoint\":{\"mode\":\"explicit\"}},{\"type\":\"input_audio\",\"input_audio\":{\"data\":\"AAECAw==\",\"format\":\"wav\"},\"prompt_cache_breakpoint\":{\"mode\":\"explicit\"}},{\"type\":\"file\",\"file\":{\"file_id\":\"file-pdf-123\"},\"prompt_cache_breakpoint\":{\"mode\":\"explicit\"}}]}]"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "user messages::should convert messages with image parts",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_messages_with_image_parts()
    {
        var result = Convert(User(new TextContentPart("Hello"), Data("image/png", "AAECAw==")));

        OpenAITestSupport.Equal(
            result.Messages,
            "[{\"role\":\"user\",\"content\":[{\"type\":\"text\",\"text\":\"Hello\"},{\"type\":\"image_url\",\"image_url\":{\"url\":\"data:image/png;base64,AAECAw==\"}}]}]"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "user messages::should convert messages with Uint8Array image parts to data URLs",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_messages_with_Uint8Array_image_parts_to_data_URLs()
    {
        var result = Convert(
            User(
                new FileContentPart("image/jpeg", null, new byte[] { 0xff, 0xd8, 0xff, 0xe0 }, null)
            )
        );

        OpenAITestSupport.Equal(
            result.Messages,
            "[{\"role\":\"user\",\"content\":[{\"type\":\"image_url\",\"image_url\":{\"url\":\"data:image/jpeg;base64,/9j/4A==\"}}]}]"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "user messages::should add image detail when specified through extension",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_add_image_detail_when_specified_through_extension()
    {
        var result = Convert(
            User(
                new FileContentPart("image/png", null, new byte[] { 0, 1, 2, 3 }, null)
                {
                    ProviderOptions = OpenAIProviderOptions("{\"imageDetail\":\"low\"}"),
                }
            )
        );

        OpenAITestSupport.Equal(
            result.Messages,
            "[{\"role\":\"user\",\"content\":[{\"type\":\"image_url\",\"image_url\":{\"url\":\"data:image/png;base64,AAECAw==\",\"detail\":\"low\"}}]}]"
        );
    }
}
