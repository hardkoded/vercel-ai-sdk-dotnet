// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using static Vercel.AI.Tests.Upstream.OpenAICompatible.ConvertToOpenAICompatibleChatMessages.ConvertMessagesSupport;

namespace Vercel.AI.Tests.Upstream.OpenAICompatible.ConvertToOpenAICompatibleChatMessages;

/// <summary>Port of <c>convert-to-openai-compatible-chat-messages.test.ts</c> &gt; <c>user messages</c>.</summary>
public sealed class UserMessagesTests
{
    private const string Suite = Prefix + "user messages::";

    [Fact]
    [UpstreamTest(
        Suite + "should convert messages with only a text part to a string content",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_messages_with_only_a_text_part_to_a_string_content()
    {
        var result = Convert(new ModelMessage[] { User(new TextContentPart("Hello")) });

        Equal(result, """[{"role":"user","content":"Hello"}]""");
    }

    [Fact]
    [UpstreamTest(
        Suite + "should convert messages with image parts",
        Coverage = UpstreamCoverage.Covered,
        Note = "File data is bytes in the port, so the base64 string input becomes the same bytes."
    )]
    public void Should_convert_messages_with_image_parts()
    {
        var result = Convert(
            new ModelMessage[] { User(new TextContentPart("Hello"), DataFile("image/png")) }
        );

        Equal(
            result,
            """[{"role":"user","content":[{"type":"text","text":"Hello"},{"type":"image_url","image_url":{"url":"data:image/png;base64,AAECAw=="}}]}]"""
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should convert messages with image parts from Uint8Array",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_messages_with_image_parts_from_Uint8Array()
    {
        var result = Convert(
            new ModelMessage[] { User(new TextContentPart("Hi"), DataFile("image/png")) }
        );

        Equal(
            result,
            """[{"role":"user","content":[{"type":"text","text":"Hi"},{"type":"image_url","image_url":{"url":"data:image/png;base64,AAECAw=="}}]}]"""
        );
    }

    [Fact]
    [UpstreamTest(Suite + "should handle URL-based images", Coverage = UpstreamCoverage.Covered)]
    public void Should_handle_URL_based_images()
    {
        var result = Convert(
            new ModelMessage[] { User(UrlFile("image/*", "https://example.com/image.jpg")) }
        );

        Equal(
            result,
            """[{"role":"user","content":[{"type":"image_url","image_url":{"url":"https://example.com/image.jpg"}}]}]"""
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should convert video data parts to video_url data URLs",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_video_data_parts_to_video_url_data_URLs()
    {
        var result = Convert(
            new ModelMessage[]
            {
                User(
                    new TextContentPart("Describe this video"),
                    DataFile(
                        "video/mp4",
                        providerOptions: Options("""{"openaiCompatible":{"fps":1}}""")
                    )
                ),
            }
        );

        Equal(
            result,
            """[{"role":"user","content":[{"type":"text","text":"Describe this video"},{"type":"video_url","video_url":{"url":"data:video/mp4;base64,AAECAw=="},"fps":1}]}]"""
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should convert base64-encoded video data parts",
        Coverage = UpstreamCoverage.Covered,
        Note = "File data is bytes in the port, so the base64 string input becomes the same bytes."
    )]
    public void Should_convert_base64_encoded_video_data_parts()
    {
        var result = Convert(new ModelMessage[] { User(DataFile("video/webm")) });

        Equal(
            result,
            """[{"role":"user","content":[{"type":"video_url","video_url":{"url":"data:video/webm;base64,AAECAw=="}}]}]"""
        );
    }

    [Fact]
    [UpstreamTest(Suite + "should pass through video URLs", Coverage = UpstreamCoverage.Covered)]
    public void Should_pass_through_video_URLs()
    {
        var result = Convert(
            new ModelMessage[] { User(UrlFile("video/*", "https://example.com/video.mp4")) }
        );

        Equal(
            result,
            """[{"role":"user","content":[{"type":"video_url","video_url":{"url":"https://example.com/video.mp4"}}]}]"""
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should convert messages with audio/wav parts",
        Coverage = UpstreamCoverage.Covered,
        Note = "File data is bytes in the port, so the base64 string input becomes the same bytes."
    )]
    public void Should_convert_messages_with_audio_wav_parts()
    {
        var result = Convert(
            new ModelMessage[]
            {
                User(new TextContentPart("Transcribe this audio"), DataFile("audio/wav")),
            }
        );

        Equal(
            result,
            """[{"role":"user","content":[{"type":"text","text":"Transcribe this audio"},{"type":"input_audio","input_audio":{"data":"AAECAw==","format":"wav"}}]}]"""
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should convert messages with audio/mp3 parts",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_messages_with_audio_mp3_parts()
    {
        var result = Convert(new ModelMessage[] { User(DataFile("audio/mp3")) });

        Equal(
            result,
            """[{"role":"user","content":[{"type":"input_audio","input_audio":{"data":"AAECAw==","format":"mp3"}}]}]"""
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should convert messages with audio/mpeg parts to mp3 format",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_messages_with_audio_mpeg_parts_to_mp3_format()
    {
        var result = Convert(new ModelMessage[] { User(DataFile("audio/mpeg")) });

        Equal(
            result,
            """[{"role":"user","content":[{"type":"input_audio","input_audio":{"data":"AAECAw==","format":"mp3"}}]}]"""
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should throw error for audio parts with URLs",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_throw_error_for_audio_parts_with_URLs()
    {
        var error = Assert.Throws<AiSdkException>(() =>
            Convert(
                new ModelMessage[] { User(UrlFile("audio/wav", "https://example.com/audio.wav")) }
            )
        );

        Assert.Contains("'audio file parts with URLs' functionality not supported", error.Message);
    }

    [Fact]
    [UpstreamTest(
        Suite + "should throw error for unsupported audio format",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_throw_error_for_unsupported_audio_format()
    {
        var error = Assert.Throws<AiSdkException>(() =>
            Convert(new ModelMessage[] { User(DataFile("audio/ogg")) })
        );

        Assert.Contains("'audio media type audio/ogg' functionality not supported", error.Message);
    }

    [Fact]
    [UpstreamTest(
        Suite + "should convert messages with PDF parts",
        Coverage = UpstreamCoverage.Covered,
        Note = "File data is bytes in the port, so the base64 string input becomes the same bytes."
    )]
    public void Should_convert_messages_with_PDF_parts()
    {
        var result = Convert(
            new ModelMessage[]
            {
                User(new TextContentPart("Summarize this PDF"), DataFile("application/pdf")),
            }
        );

        Equal(
            result,
            """[{"role":"user","content":[{"type":"text","text":"Summarize this PDF"},{"type":"file","file":{"filename":"document.pdf","file_data":"data:application/pdf;base64,AAECAw=="}}]}]"""
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should convert messages with PDF parts using provided filename",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_messages_with_PDF_parts_using_provided_filename()
    {
        var result = Convert(
            new ModelMessage[] { User(DataFile("application/pdf", fileName: "report.pdf")) }
        );

        Equal(
            result,
            """[{"role":"user","content":[{"type":"file","file":{"filename":"report.pdf","file_data":"data:application/pdf;base64,AAECAw=="}}]}]"""
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should throw error for PDF parts with URLs",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_throw_error_for_PDF_parts_with_URLs()
    {
        var error = Assert.Throws<AiSdkException>(() =>
            Convert(
                new ModelMessage[]
                {
                    User(UrlFile("application/pdf", "https://example.com/document.pdf")),
                }
            )
        );

        Assert.Contains("'PDF file parts with URLs' functionality not supported", error.Message);
    }

    [Fact]
    [UpstreamTest(
        Suite + "should convert messages with base64-encoded text/markdown parts",
        Coverage = UpstreamCoverage.Covered,
        Note = "File data is bytes in the port, so the base64 string input becomes the decoded bytes."
    )]
    public void Should_convert_messages_with_base64_encoded_text_markdown_parts()
    {
        const string markdownText = "# Hello World\n\nThis is **markdown** content.";

        var result = Convert(
            new ModelMessage[]
            {
                User(
                    new TextContentPart("Summarize this document"),
                    DataFile("text/markdown", Encoding.UTF8.GetBytes(markdownText))
                ),
            }
        );

        Equal(
            result,
            """[{"role":"user","content":[{"type":"text","text":"Summarize this document"},{"type":"text","text":"# Hello World\n\nThis is **markdown** content."}]}]"""
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should convert inline text file parts",
        Coverage = UpstreamCoverage.Covered,
        Commit = "5f19ea5c61310c2a929cbbeb1e565c5344392209"
    )]
    public void Should_convert_inline_text_file_parts()
    {
        var result = Convert(
            new ModelMessage[]
            {
                User(
                    FileContentPart.FromText(
                        "text/plain",
                        "Résumé: café, 日本語",
                        null,
                        Options("""{"openaiCompatible":{"cache_control":{"type":"ephemeral"}}}""")
                    )
                ),
            }
        );

        Equal(
            result,
            """[{"role":"user","content":[{"type":"text","text":"Résumé: café, 日本語","cache_control":{"type":"ephemeral"}}]}]"""
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should convert messages with text/plain parts from Uint8Array",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_messages_with_text_plain_parts_from_Uint8Array()
    {
        var result = Convert(
            new ModelMessage[]
            {
                User(DataFile("text/plain", Encoding.UTF8.GetBytes("Plain text content"))),
            }
        );

        Equal(
            result,
            """[{"role":"user","content":[{"type":"text","text":"Plain text content"}]}]"""
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should decode base64 string data for text/* file parts",
        Coverage = UpstreamCoverage.Covered,
        Note = "File data is bytes in the port, so the base64 string input becomes the decoded bytes."
    )]
    public void Should_decode_base64_string_data_for_text_file_parts()
    {
        var result = Convert(
            new ModelMessage[]
            {
                User(DataFile("text/plain", Encoding.UTF8.GetBytes("Plain text content"))),
            }
        );

        Equal(
            result,
            """[{"role":"user","content":[{"type":"text","text":"Plain text content"}]}]"""
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should convert text file URL to string",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_text_file_URL_to_string()
    {
        var result = Convert(
            new ModelMessage[] { User(UrlFile("text/markdown", "https://example.com/readme.md")) }
        );

        Equal(
            result,
            """[{"role":"user","content":[{"type":"text","text":"https://example.com/readme.md"}]}]"""
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should throw error for unsupported file types",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_throw_error_for_unsupported_file_types()
    {
        var error = Assert.Throws<AiSdkException>(() =>
            Convert(new ModelMessage[] { User(DataFile("application/zip")) })
        );

        Assert.Contains(
            "'file part media type application/zip' functionality not supported",
            error.Message
        );
    }

    [Theory]
    [InlineData("application/pdf")]
    [InlineData("image/png")]
    [UpstreamTest(
        Suite + "should convert %s provider references to file IDs",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_provider_references_to_file_IDs(string mediaType)
    {
        var reference = new Dictionary<string, string>
        {
            ["custom-provider"] = "file-123",
            ["openai"] = "file-other",
        };

        var result = Convert(
            new ModelMessage[]
            {
                User(
                    FileContentPart.FromProviderReference(
                        mediaType,
                        reference,
                        "document.pdf",
                        Options("""{"openaiCompatible":{"customOption":"value"}}""")
                    )
                ),
            },
            provider: "custom-provider"
        );

        Equal(
            result,
            """[{"role":"user","content":[{"type":"file","file":{"file_id":"file-123"},"customOption":"value"}]}]"""
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should reject a reference without an ID for the configured provider",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_reject_a_reference_without_an_ID_for_the_configured_provider()
    {
        var reference = new Dictionary<string, string> { ["openai"] = "file-other" };

        var error = Assert.Throws<NoSuchProviderReferenceError>(() =>
            Convert(
                new ModelMessage[]
                {
                    User(FileContentPart.FromProviderReference("application/pdf", reference)),
                },
                provider: "custom-provider"
            )
        );

        Assert.Equal(
            new NoSuchProviderReferenceError("custom-provider", reference).Message,
            error.Message
        );
    }
}
