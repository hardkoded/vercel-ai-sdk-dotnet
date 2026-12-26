// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.AmazonBedrock;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.Upstream.AmazonBedrock.BedrockStreamSupport;

namespace Vercel.AI.Tests.Upstream.AmazonBedrock.ConvertToAmazonBedrockChatMessages;

public sealed class UserMessagesTests
{
    private const string Suite =
        "packages/amazon-bedrock/src/convert-to-amazon-bedrock-chat-messages.test.ts::user messages::";

    [Fact]
    [UpstreamTest(
        Suite
            + "should convert text part to guardContent when guardContent provider option is true",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_text_part_to_guardContent_when_guardContent_provider_option_is_true()
    {
        AssertText(
            "Grounding text",
            """{"amazonBedrock":{"guardContent":true}}""",
            """{"guardContent":{"text":{"text":"Grounding text"}}}"""
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should convert text part to guardContent with qualifiers",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_text_part_to_guardContent_with_qualifiers()
    {
        AssertText(
            "Grounding text",
            """{"amazonBedrock":{"guardContent":true,"guardContentQualifiers":["grounding_source"]}}""",
            """{"guardContent":{"text":{"text":"Grounding text","qualifiers":["grounding_source"]}}}"""
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should convert text part to guardContent with multiple qualifiers",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_text_part_to_guardContent_with_multiple_qualifiers()
    {
        AssertText(
            "Query text",
            """{"amazonBedrock":{"guardContent":true,"guardContentQualifiers":["grounding_source","query"]}}""",
            """{"guardContent":{"text":{"text":"Query text","qualifiers":["grounding_source","query"]}}}"""
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should convert text part as normal text when guardContent is false",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_text_part_as_normal_text_when_guardContent_is_false()
    {
        AssertText(
            "Normal text",
            """{"amazonBedrock":{"guardContent":false}}""",
            """{"text":"Normal text"}"""
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should convert text part as normal text when no provider options",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_text_part_as_normal_text_when_no_provider_options()
    {
        AssertText("Normal text", null, """{"text":"Normal text"}""");
    }

    [Fact]
    [UpstreamTest(
        Suite
            + "should convert image part to guardContent when guardContent provider option is true",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_image_part_to_guardContent_when_guardContent_provider_option_is_true()
    {
        AssertImage(
            """{"amazonBedrock":{"guardContent":true}}""",
            """{"guardContent":{"image":{"format":"png","source":{"bytes":"AAECAw=="}}}}"""
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should convert image part as normal image when guardContent is false",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_image_part_as_normal_image_when_guardContent_is_false()
    {
        AssertImage(
            """{"amazonBedrock":{"guardContent":false}}""",
            """{"image":{"format":"png","source":{"bytes":"AAECAw=="}}}"""
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should convert image part as normal image when no provider options",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_image_part_as_normal_image_when_no_provider_options()
    {
        AssertImage(null, """{"image":{"format":"png","source":{"bytes":"AAECAw=="}}}""");
    }

    [Fact]
    [UpstreamTest(
        Suite + "should add cache point to user message content when specified",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_add_cache_point_to_user_message_content_when_specified()
    {
        AmazonBedrockMessages.Convert(
            ModelId,
            new ModelMessage[]
            {
                new UserModelMessage(new UserContentPart[] { new TextContentPart("Hello") })
                {
                    ProviderOptions = Options("""{"bedrock":{"cachePoint":{"type":"default"}}}"""),
                },
            },
            out _,
            out var messages
        );

        Assert.True(
            JsonNode.DeepEquals(
                JsonNode.Parse(
                    """[{"role":"user","content":[{"text":"Hello"},{"cachePoint":{"type":"default"}}]}]"""
                ),
                messages
            )
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should add cache point with 5m TTL to user message",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_add_cache_point_with_5m_TTL_to_user_message()
    {
        AmazonBedrockMessages.Convert(
            ModelId,
            new ModelMessage[]
            {
                new UserModelMessage(new UserContentPart[] { new TextContentPart("Hello") })
                {
                    ProviderOptions = Options(
                        """{"bedrock":{"cachePoint":{"type":"default","ttl":"5m"}}}"""
                    ),
                },
            },
            out _,
            out var messages
        );

        Assert.True(
            JsonNode.DeepEquals(
                JsonNode.Parse(
                    """[{"role":"user","content":[{"text":"Hello"},{"cachePoint":{"type":"default","ttl":"5m"}}]}]"""
                ),
                messages
            )
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should add cache point with 1h TTL to user message",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_add_cache_point_with_1h_TTL_to_user_message()
    {
        AmazonBedrockMessages.Convert(
            ModelId,
            new ModelMessage[]
            {
                new UserModelMessage(new UserContentPart[] { new TextContentPart("Hello") })
                {
                    ProviderOptions = Options(
                        """{"bedrock":{"cachePoint":{"type":"default","ttl":"1h"}}}"""
                    ),
                },
            },
            out _,
            out var messages
        );

        Assert.True(
            JsonNode.DeepEquals(
                JsonNode.Parse(
                    """[{"role":"user","content":[{"text":"Hello"},{"cachePoint":{"type":"default","ttl":"1h"}}]}]"""
                ),
                messages
            )
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should add cache point to user content part when specified",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_add_cache_point_to_user_content_part_when_specified()
    {
        AmazonBedrockMessages.Convert(
            ModelId,
            new ModelMessage[]
            {
                new UserModelMessage(
                    new UserContentPart[]
                    {
                        new TextContentPart("Hello"),
                        new TextContentPart("cached")
                        {
                            ProviderOptions = Options(
                                """{"bedrock":{"cachePoint":{"type":"default","ttl":"5m"}}}"""
                            ),
                        },
                        new TextContentPart("World"),
                    }
                ),
            },
            out _,
            out var messages
        );

        Assert.True(
            JsonNode.DeepEquals(
                JsonNode.Parse(
                    """[{"role":"user","content":[{"text":"Hello"},{"text":"cached"},{"cachePoint":{"type":"default","ttl":"5m"}},{"text":"World"}]}]"""
                ),
                messages
            )
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should make duplicate document names unique",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_make_duplicate_document_names_unique()
    {
        string?[] filenames =
        {
            "invoice.pdf",
            "invoice.pdf",
            "rates.v1.pdf",
            "rates.v2.pdf",
            "/workspace/.eve/attachments/ab12/a.pdf",
            "invoice (2).pdf",
            "document-1.pdf",
            null,
            new string('a', 201) + ".pdf",
            new string('a', 201) + ".pdf",
        };
        var parts = filenames
            .Select(name =>
                (UserContentPart)
                    new FileContentPart("application/pdf", null, new byte[] { 1 }, name)
            )
            .ToArray();

        AmazonBedrockMessages.Convert(
            ModelId,
            new ModelMessage[] { new UserModelMessage(parts) },
            out _,
            out var messages
        );

        var names = ((JsonArray)messages[0]!["content"]!)
            .Select(c => (string?)c!["document"]!["name"])
            .ToArray();
        Assert.Equal(
            new[]
            {
                "invoice",
                "invoice (2)",
                "rates",
                "rates (2)",
                "workspace",
                "invoice (2) (2)",
                "document-1",
                "document-1 (2)",
                new string('a', 200),
                new string('a', 196) + " (2)",
            },
            names
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should make document names unique across messages and tool results",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_make_document_names_unique_across_messages_and_tool_results()
    {
        UserContentPart Pdf() =>
            new FileContentPart("application/pdf", null, new byte[] { 1 }, "invoice.pdf");
        AmazonBedrockMessages.Convert(
            ModelId,
            new ModelMessage[]
            {
                new UserModelMessage(new[] { Pdf() }),
                new AssistantModelMessage(
                    new AssistantContentPart[]
                    {
                        new AssistantToolCallPart(
                            new GeneratedToolCall("call-123", "read-file", "{}")
                        ),
                    }
                ),
                new ToolModelMessage("call-123", "read-file", new[] { Pdf() }),
                new UserModelMessage(new[] { Pdf() }),
            },
            out _,
            out var messages
        );

        Assert.Equal("invoice", (string?)messages[0]!["content"]![0]!["document"]!["name"]);
        Assert.Equal(
            "invoice (2)",
            (string?)
                messages[2]!["content"]![0]!["toolResult"]!["content"]![0]!["document"]!["name"]
        );
        Assert.Equal("invoice (3)", (string?)messages[2]!["content"]![1]!["document"]!["name"]);
    }

    private static JsonArray ConvertUser(params UserContentPart[] parts)
    {
        AmazonBedrockMessages.Convert(
            ModelId,
            new ModelMessage[] { new UserModelMessage(parts) },
            out _,
            out var messages
        );
        return messages;
    }

    private static FileContentPart Pdf(string? fileName) =>
        new("application/pdf", null, System.Text.Encoding.UTF8.GetBytes("base64data"), fileName);

    private static string?[] DocumentNames(JsonArray messages) =>
        messages[0]!["content"]!
            .AsArray()
            .Select(content => content!["document"]?["name"]?.GetValue<string>())
            .ToArray();

    [Fact]
    [UpstreamTest(
        Suite + "should convert messages with video parts",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_messages_with_video_parts()
    {
        var messages = ConvertUser(
            new TextContentPart("Describe the video"),
            new FileContentPart("video/mp4", null, new byte[] { 0, 1, 2, 3 }, null)
        );

        Assert.True(
            JsonNode.DeepEquals(
                JsonNode.Parse(
                    """[{"role":"user","content":[{"text":"Describe the video"},{"video":{"format":"mp4","source":{"bytes":"AAECAw=="}}}]}]"""
                ),
                messages
            )
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should convert video parts with S3 URLs",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_video_parts_with_S3_URLs()
    {
        var messages = ConvertUser(
            new TextContentPart("Describe the video"),
            new FileContentPart("video/mp4", "s3://my-test-bucket/path/to/video.mp4", null, null)
        );

        Assert.True(
            JsonNode.DeepEquals(
                JsonNode.Parse(
                    """[{"role":"user","content":[{"text":"Describe the video"},{"video":{"format":"mp4","source":{"s3Location":{"uri":"s3://my-test-bucket/path/to/video.mp4"}}}}]}]"""
                ),
                messages
            )
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should throw for unsupported video mime types",
        Coverage = UpstreamCoverage.Covered,
        Note = "The exception is an AiSdkException with the upstream message, not the AI_UnsupportedFunctionalityError type."
    )]
    public void Should_throw_for_unsupported_video_mime_types()
    {
        var exception = Assert.ThrowsAny<AiSdkException>(() =>
            ConvertUser(
                new FileContentPart(
                    "video/unsupported",
                    null,
                    System.Text.Encoding.UTF8.GetBytes("base64data"),
                    null
                )
            )
        );

        Assert.Equal(
            "Unsupported video mime type: video/unsupported, expected one of: video/x-matroska, video/quicktime, video/mp4, video/webm, video/x-flv, video/mpeg, video/mpg, video/wmv, video/x-ms-wmv, video/3gpp",
            exception.Message
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should convert messages with document parts",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_messages_with_document_parts()
    {
        var messages = ConvertUser(
            new TextContentPart("Hello"),
            new FileContentPart("application/pdf", null, new byte[] { 0, 1, 2, 3 }, null)
        );

        Assert.True(
            JsonNode.DeepEquals(
                JsonNode.Parse(
                    """[{"role":"user","content":[{"text":"Hello"},{"document":{"format":"pdf","name":"document-1","source":{"bytes":"AAECAw=="}}}]}]"""
                ),
                messages
            )
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should strip file extension when filename is provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_strip_file_extension_when_filename_is_provided()
    {
        var messages = ConvertUser(
            new TextContentPart("Hello"),
            new FileContentPart(
                "application/pdf",
                null,
                new byte[] { 0, 1, 2, 3 },
                "custom-filename.pdf"
            )
        );

        Assert.True(
            JsonNode.DeepEquals(
                JsonNode.Parse(
                    """[{"role":"user","content":[{"text":"Hello"},{"document":{"format":"pdf","name":"custom-filename","source":{"bytes":"AAECAw=="}}}]}]"""
                ),
                messages
            )
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should preserve filename without extension when provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_preserve_filename_without_extension_when_provided()
    {
        var messages = ConvertUser(
            new FileContentPart(
                "application/pdf",
                null,
                new byte[] { 0, 1, 2, 3 },
                "custom-filename"
            )
        );

        Assert.True(
            JsonNode.DeepEquals(
                JsonNode.Parse(
                    """[{"role":"user","content":[{"document":{"format":"pdf","name":"custom-filename","source":{"bytes":"AAECAw=="}}}]}]"""
                ),
                messages
            )
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should sanitize document filenames to Bedrock-compatible names",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_sanitize_document_filenames_to_Bedrock_compatible_names()
    {
        var filenames = new[]
        {
            "John's report.txt",
            "invoice #123.txt",
            "a&b.txt",
            "report,2026.txt",
            "résumé.txt",
            "분기보고서.txt",
            "Report -  Final.txt",
            "a\tb.txt",
            new string('a', 201) + ".txt",
            ".txt",
            "report (final) [v2]_draft.txt",
        };

        var messages = ConvertUser(filenames.Select(name => (UserContentPart)Pdf(name)).ToArray());

        Assert.Equal(
            new[]
            {
                "Johns report",
                "invoice 123",
                "ab",
                "report2026",
                "rsum",
                "document-1",
                "Report - Final",
                "a b",
                new string('a', 200),
                "document-2",
                "report (final) [v2]draft",
            },
            DocumentNames(messages)
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "keeps both tool results before a text attachment in the merged Converse message",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Keeps_both_tool_results_before_a_text_attachment_in_the_merged_Converse_message()
    {
        var ids = new[] { "tooluse_A", "tooluse_B" };
        AmazonBedrockMessages.Convert(
            ModelId,
            new ModelMessage[]
            {
                new AssistantModelMessage(
                    ids.Select(id =>
                            (AssistantContentPart)
                                new AssistantToolCallPart(new GeneratedToolCall(id, "lookup", "{}"))
                        )
                        .ToArray()
                ),
                new ToolModelMessage("tooluse_A", "lookup", "{\"ok\":true}", false, "json"),
                new ToolModelMessage("tooluse_B", "lookup", "{\"ok\":true}", false, "json"),
                new UserModelMessage(
                    new UserContentPart[]
                    {
                        new TextContentPart("Add a quote step"),
                        FileContentPart.FromText("text/plain", "Quote", "template.html"),
                    }
                ),
            },
            out _,
            out var messages
        );

        Assert.Equal(2, messages.Count);
        Assert.Equal("assistant", (string?)messages[0]!["role"]);
        var content = messages[1]!["content"]!.AsArray();
        Assert.Equal("user", (string?)messages[1]!["role"]);
        Assert.Equal("tooluse_A", (string?)content[0]!["toolResult"]!["toolUseId"]);
        Assert.Equal("tooluse_B", (string?)content[1]!["toolResult"]!["toolUseId"]);
        Assert.Equal("Add a quote step", (string?)content[2]!["text"]);
        Assert.Equal("txt", (string?)content[3]!["document"]!["format"]);
        Assert.Equal("template", (string?)content[3]!["document"]!["name"]);
        Assert.Equal("UXVvdGU=", (string?)content[3]!["document"]!["source"]!["bytes"]);
    }

    [Fact]
    [UpstreamTest(
        Suite + "should sanitize filenames for text document data",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_sanitize_filenames_for_text_document_data()
    {
        var messages = ConvertUser(
            FileContentPart.FromText("text/plain", "Hello", "John's  report.txt")
        );

        Assert.True(
            JsonNode.DeepEquals(
                JsonNode.Parse(
                    "[{\"role\":\"user\",\"content\":[{\"document\":{\"format\":\"txt\",\"name\":\"Johns report\",\"source\":{\"bytes\":\"SGVsbG8=\"}}}]}]"
                ),
                messages
            )
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should use consistent document names for prompt cache effectiveness",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_use_consistent_document_names_for_prompt_cache_effectiveness()
    {
        AmazonBedrockMessages.Convert(
            ModelId,
            new ModelMessage[]
            {
                new UserModelMessage(
                    new UserContentPart[]
                    {
                        new FileContentPart(
                            "application/pdf",
                            null,
                            new byte[] { 0, 1, 2, 3 },
                            null
                        ),
                        new FileContentPart(
                            "application/pdf",
                            null,
                            new byte[] { 4, 5, 6, 7 },
                            null
                        ),
                    }
                ),
                new AssistantModelMessage(
                    new AssistantContentPart[] { new AssistantTextPart("OK") }
                ),
                new UserModelMessage(
                    new UserContentPart[]
                    {
                        new FileContentPart(
                            "application/pdf",
                            null,
                            new byte[] { 0, 1, 2, 3 },
                            null
                        ),
                    }
                ),
            },
            out _,
            out var messages
        );

        Assert.True(
            JsonNode.DeepEquals(
                JsonNode.Parse(
                    """[{"role":"user","content":[{"document":{"format":"pdf","name":"document-1","source":{"bytes":"AAECAw=="}}},{"document":{"format":"pdf","name":"document-2","source":{"bytes":"BAUGBw=="}}}]},{"role":"assistant","content":[{"text":"OK"}]},{"role":"user","content":[{"document":{"format":"pdf","name":"document-3","source":{"bytes":"AAECAw=="}}}]}]"""
                ),
                messages
            )
        );
    }

    [Fact]
    [UpstreamTest(Suite + "should extract the system message", Coverage = UpstreamCoverage.Covered)]
    public void Should_extract_the_system_message()
    {
        AmazonBedrockMessages.Convert(
            ModelId,
            new ModelMessage[] { new SystemModelMessage("Hello") },
            out var system,
            out _
        );

        Assert.True(JsonNode.DeepEquals(JsonNode.Parse("""[{"text":"Hello"}]"""), system));
    }

    [Fact]
    [UpstreamTest(
        Suite + "should throw for file parts with provider references",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_throw_for_file_parts_with_provider_references()
    {
        var exception = Assert.Throws<UnsupportedFunctionalityException>(() =>
            AssertUserContent(
                FileContentPart.FromProviderReference(
                    "image/png",
                    new Dictionary<string, string> { ["bedrock"] = "file-ref-123" }
                ),
                "{}"
            )
        );

        Assert.Equal(
            "'file parts with provider references' functionality not supported.",
            exception.Message
        );
    }

    private static void AssertText(string text, string? providerOptions, string expectedBlock)
    {
        var part = new TextContentPart(text)
        {
            ProviderOptions = providerOptions is null ? null : Options(providerOptions),
        };
        AssertUserContent(part, expectedBlock);
    }

    private static void AssertImage(string? providerOptions, string expectedBlock)
    {
        var part = new FileContentPart("image/png", null, new byte[] { 0, 1, 2, 3 }, null)
        {
            ProviderOptions = providerOptions is null ? null : Options(providerOptions),
        };
        AssertUserContent(part, expectedBlock);
    }

    private static void AssertUserContent(UserContentPart part, string expectedBlock)
    {
        AmazonBedrockMessages.Convert(
            ModelId,
            new ModelMessage[] { new UserModelMessage(new[] { part }) },
            out _,
            out var messages
        );

        Assert.True(
            JsonNode.DeepEquals(
                JsonNode.Parse("[{\"role\":\"user\",\"content\":[" + expectedBlock + "]}]"),
                messages
            )
        );
    }
}
