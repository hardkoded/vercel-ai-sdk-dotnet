// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.AmazonBedrock;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.Upstream.AmazonBedrock.BedrockStreamSupport;

namespace Vercel.AI.Tests.Upstream.AmazonBedrock.ConvertToAmazonBedrockChatMessages;

public sealed class ToolMessagesTests
{
    private const string Suite =
        "packages/amazon-bedrock/src/convert-to-amazon-bedrock-chat-messages.test.ts::tool messages::";

    [Fact]
    [UpstreamTest(
        Suite + "should convert tool result with content array containing text",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_tool_result_with_content_array_containing_text()
    {
        var messages = Convert(new UserContentPart[] { new TextContentPart("The result is 42") });

        Assert.True(
            JsonNode.DeepEquals(
                JsonNode.Parse(
                    """
                    {"role":"user","content":[{"toolResult":{"toolUseId":"call-123","content":[{"text":"The result is 42"}]}}]}
                    """
                ),
                messages[0]
            )
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should convert tool result with content array containing image",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_tool_result_with_content_array_containing_image()
    {
        var messages = Convert(
            new UserContentPart[]
            {
                new FileContentPart("image/jpeg", null, new byte[] { 0, 1, 2, 3 }, null),
            }
        );

        Assert.True(
            JsonNode.DeepEquals(
                JsonNode.Parse(
                    """
                    {"role":"user","content":[{"toolResult":{"toolUseId":"call-123","content":[{"image":{"format":"jpeg","source":{"bytes":"AAECAw=="}}}]}}]}
                    """
                ),
                messages[0]
            )
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should convert tool result images with S3 URLs",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_tool_result_images_with_s3_urls()
    {
        var messages = Convert(
            new UserContentPart[]
            {
                new FileContentPart(
                    "image/png",
                    "s3://my-test-bucket/path/to/image.png",
                    null,
                    null
                ),
            }
        );

        Assert.True(
            JsonNode.DeepEquals(
                JsonNode.Parse(
                    """
                    {"role":"user","content":[{"toolResult":{"toolUseId":"call-123","content":[{"image":{"format":"png","source":{"s3Location":{"uri":"s3://my-test-bucket/path/to/image.png"}}}}]}}]}
                    """
                ),
                messages[0]
            )
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should convert tool result with content array containing video",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_tool_result_with_content_array_containing_video()
    {
        var messages = Convert(
            new UserContentPart[]
            {
                new FileContentPart("video/mp4", null, new byte[] { 0, 1, 2, 3 }, null),
            }
        );

        Assert.True(
            JsonNode.DeepEquals(
                JsonNode.Parse(
                    """
                    {"role":"user","content":[{"toolResult":{"toolUseId":"call-123","content":[{"video":{"format":"mp4","source":{"bytes":"AAECAw=="}}}]}}]}
                    """
                ),
                messages[0]
            )
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should convert tool result videos with S3 URLs",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_tool_result_videos_with_s3_urls()
    {
        var messages = Convert(
            new UserContentPart[]
            {
                new FileContentPart(
                    "video/mp4",
                    "s3://my-test-bucket/path/to/video.mp4",
                    null,
                    null
                ),
            }
        );

        Assert.True(
            JsonNode.DeepEquals(
                JsonNode.Parse(
                    """
                    {"role":"user","content":[{"toolResult":{"toolUseId":"call-123","content":[{"video":{"format":"mp4","source":{"s3Location":{"uri":"s3://my-test-bucket/path/to/video.mp4"}}}}]}}]}
                    """
                ),
                messages[0]
            )
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should convert tool result with content array containing PDF",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_tool_result_with_content_array_containing_pdf()
    {
        var messages = Convert(
            new UserContentPart[]
            {
                new FileContentPart(
                    "application/pdf",
                    null,
                    new byte[] { 0, 1, 2, 3 },
                    "tool's  result.pdf"
                ),
            }
        );

        Assert.True(
            JsonNode.DeepEquals(
                JsonNode.Parse(
                    """
                    {"role":"user","content":[{"toolResult":{"toolUseId":"call-123","content":[{"document":{"format":"pdf","name":"tools result","source":{"bytes":"AAECAw=="}}}]}}]}
                    """
                ),
                messages[0]
            )
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should throw error for unsupported image format in tool result content",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_throw_error_for_unsupported_image_format_in_tool_result_content()
    {
        var error = Assert.Throws<UnsupportedFunctionalityException>(() =>
            Convert(
                new UserContentPart[]
                {
                    new FileContentPart("image/avif", null, new byte[] { 0, 1, 2, 3 }, null),
                }
            )
        );

        Assert.Equal(
            "Unsupported image mime type: image/avif, expected one of: image/jpeg, image/png, image/gif, image/webp",
            error.Message
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should throw error for unsupported mime type in tool result file content",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_throw_error_for_unsupported_mime_type_in_tool_result_file_content()
    {
        var error = Assert.Throws<UnsupportedFunctionalityException>(() =>
            Convert(
                new UserContentPart[]
                {
                    new FileContentPart(
                        "unsupported/mime-type",
                        null,
                        new byte[] { 0, 1, 2, 3 },
                        null
                    ),
                }
            )
        );

        Assert.Equal(
            "Unsupported file mime type: unsupported/mime-type, expected one of: application/pdf, text/csv, application/msword, application/vnd.openxmlformats-officedocument.wordprocessingml.document, application/vnd.ms-excel, application/vnd.openxmlformats-officedocument.spreadsheetml.sheet, text/html, text/plain, text/markdown",
            error.Message
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should fallback to stringified result when content is undefined",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_fallback_to_stringified_result_when_content_is_undefined()
    {
        AmazonBedrockMessages.Convert(
            ModelId,
            new ModelMessage[]
            {
                new ToolModelMessage("call-123", "calculator", "{\"value\":42}", false, "json"),
            },
            out _,
            out var messages
        );

        Assert.True(
            JsonNode.DeepEquals(
                JsonNode.Parse(
                    """
                    {"role":"user","content":[{"toolResult":{"toolUseId":"call-123","content":[{"text":"{\"value\":42}"}]}}]}
                    """
                ),
                messages[0]
            )
        );
    }

    private static JsonArray Convert(IReadOnlyList<UserContentPart> content)
    {
        AmazonBedrockMessages.Convert(
            ModelId,
            new ModelMessage[] { new ToolModelMessage("call-123", "tool", content) },
            out _,
            out var messages
        );
        return messages;
    }
}
