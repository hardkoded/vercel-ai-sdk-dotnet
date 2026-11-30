// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.OpenAI;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Tests.Upstream;
using static Vercel.AI.Tests.ConvertToOpenAIChatMessages.ConvertToOpenAIChatMessagesSupport;

namespace Vercel.AI.Tests.ConvertToOpenAIChatMessages;

/// <summary>Port of <c>convert-to-openai-chat-messages.test.ts</c> &gt; <c>user messages &gt; file parts</c>.</summary>
public sealed class UserMessagesFilePartsTests
{
    private const string Prefix =
        "packages/openai/src/chat/convert-to-openai-chat-messages.test.ts::";

    [Fact]
    [UpstreamTest(
        Prefix + "user messages > file parts::should throw for unsupported mime types",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_throw_for_unsupported_mime_types()
    {
        var error = Assert.ThrowsAny<Exception>(() =>
            Convert(User(Data("application/something", "AAECAw==")))
        );

        Assert.Contains("file part media type application/something", error.Message);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "user messages > file parts::should throw for URL data",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_throw_for_URL_data()
    {
        var error = Assert.ThrowsAny<Exception>(() =>
            Convert(
                User(new FileContentPart("audio/wav", "https://example.com/foo.wav", null, null))
            )
        );

        Assert.Contains("audio file parts with URLs", error.Message);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "user messages > file parts::should add audio content for audio/wav file parts",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_add_audio_content_for_audio_wav_file_parts()
    {
        var result = Convert(User(Data("audio/wav", "AAECAw==")));

        OpenAITestSupport.Equal(
            result.Messages,
            "[{\"role\":\"user\",\"content\":[{\"type\":\"input_audio\",\"input_audio\":{\"data\":\"AAECAw==\",\"format\":\"wav\"}}]}]"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "user messages > file parts::should add audio content for audio/mpeg file parts",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_add_audio_content_for_audio_mpeg_file_parts()
    {
        var result = Convert(User(Data("audio/mpeg", "AAECAw==")));

        OpenAITestSupport.Equal(
            result.Messages,
            "[{\"role\":\"user\",\"content\":[{\"type\":\"input_audio\",\"input_audio\":{\"data\":\"AAECAw==\",\"format\":\"mp3\"}}]}]"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "user messages > file parts::should add audio content for audio/mp3 file parts",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_add_audio_content_for_audio_mp3_file_parts()
    {
        var result = Convert(User(Data("audio/mp3", "AAECAw==")));

        OpenAITestSupport.Equal(
            result.Messages,
            "[{\"role\":\"user\",\"content\":[{\"type\":\"input_audio\",\"input_audio\":{\"data\":\"AAECAw==\",\"format\":\"mp3\"}}]}]"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "user messages > file parts::should convert messages with PDF file parts",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_messages_with_PDF_file_parts()
    {
        var base64Data = "AQIDBAU="; // Base64 encoding of pdfData

        var result = Convert(User(Data("application/pdf", base64Data, "document.pdf")), "system");

        OpenAITestSupport.Equal(
            result.Messages,
            "[{\"role\":\"user\",\"content\":[{\"type\":\"file\",\"file\":{\"filename\":\"document.pdf\",\"file_data\":\"data:application/pdf;base64,AQIDBAU=\"}}]}]"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "user messages > file parts::should convert messages with binary PDF file parts",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_messages_with_binary_PDF_file_parts()
    {
        var data = new byte[] { 1, 2, 3, 4, 5 };

        var result = Convert(
            User(new FileContentPart("application/pdf", null, data, "document.pdf")),
            "system"
        );

        OpenAITestSupport.Equal(
            result.Messages,
            "[{\"role\":\"user\",\"content\":[{\"type\":\"file\",\"file\":{\"filename\":\"document.pdf\",\"file_data\":\"data:application/pdf;base64,AQIDBAU=\"}}]}]"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "user messages > file parts::should convert messages with PDF file parts using provider reference",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_messages_with_PDF_file_parts_using_provider_reference()
    {
        var result = Convert(
            User(
                FileContentPart.FromProviderReference(
                    "application/pdf",
                    new Dictionary<string, string> { ["openai"] = "file-pdf-12345" }
                )
            )
        );

        OpenAITestSupport.Equal(
            result.Messages,
            "[{\"role\":\"user\",\"content\":[{\"type\":\"file\",\"file\":{\"file_id\":\"file-pdf-12345\"}}]}]"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "user messages > file parts::should convert messages with image parts using provider reference",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_messages_with_image_parts_using_provider_reference()
    {
        var result = Convert(
            User(
                FileContentPart.FromProviderReference(
                    "image/png",
                    new Dictionary<string, string> { ["openai"] = "file-img-12345" }
                )
            )
        );

        OpenAITestSupport.Equal(
            result.Messages,
            "[{\"role\":\"user\",\"content\":[{\"type\":\"file\",\"file\":{\"file_id\":\"file-img-12345\"}}]}]"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "user messages > file parts::should throw when provider reference does not contain openai",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_throw_when_provider_reference_does_not_contain_openai()
    {
        var error = Assert.Throws<NoSuchProviderReferenceError>(() =>
            Convert(
                User(
                    FileContentPart.FromProviderReference(
                        "application/pdf",
                        new Dictionary<string, string> { ["anthropic"] = "file-xyz" }
                    )
                )
            )
        );

        Assert.Contains(
            "No provider reference found for provider 'openai'. Available providers: anthropic",
            error.Message
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "user messages > file parts::should use default filename for PDF file parts when not provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_use_default_filename_for_PDF_file_parts_when_not_provided()
    {
        var base64Data = "AQIDBAU=";

        var result = Convert(User(Data("application/pdf", base64Data)), "system");

        OpenAITestSupport.Equal(
            result.Messages,
            "[{\"role\":\"user\",\"content\":[{\"type\":\"file\",\"file\":{\"filename\":\"part-0.pdf\",\"file_data\":\"data:application/pdf;base64,AQIDBAU=\"}}]}]"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "user messages > file parts::should throw error for unsupported file types",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_throw_error_for_unsupported_file_types()
    {
        var base64Data = "AQIDBAU=";

        var error = Assert.ThrowsAny<Exception>(() =>
            Convert(User(Data("text/plain", base64Data)), "system")
        );

        Assert.Contains("file part media type text/plain", error.Message);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "user messages > file parts::should throw error for file URLs",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_throw_error_for_file_URLs()
    {
        var error = Assert.ThrowsAny<Exception>(() =>
            Convert(
                User(
                    new FileContentPart(
                        "application/pdf",
                        "https://example.com/document.pdf",
                        null,
                        null
                    )
                ),
                "system"
            )
        );

        Assert.Contains("PDF file parts with URLs", error.Message);
    }
}
