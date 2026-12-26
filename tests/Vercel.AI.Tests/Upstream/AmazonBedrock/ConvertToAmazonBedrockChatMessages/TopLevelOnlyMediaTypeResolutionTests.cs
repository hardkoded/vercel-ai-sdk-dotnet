// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.AmazonBedrock;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.Upstream.AmazonBedrock.BedrockStreamSupport;

namespace Vercel.AI.Tests.Upstream.AmazonBedrock.ConvertToAmazonBedrockChatMessages;

public sealed class TopLevelOnlyMediaTypeResolutionTests
{
    private const string Suite =
        "packages/amazon-bedrock/src/convert-to-amazon-bedrock-chat-messages.test.ts::top-level-only mediaType resolution::";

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

    private static JsonNode Json(string json) => JsonNode.Parse(json)!;

    private static FileContentPart Data(string mediaType, byte[] bytes, string? fileName = null) =>
        new(mediaType, null, bytes, fileName);

    [Fact]
    [UpstreamTest(
        Suite + "should pass through a full image mediaType unchanged",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_pass_through_a_full_image_mediaType_unchanged()
    {
        var messages = ConvertUser(
            Data("image/png", new byte[] { 0x89, 0x50, 0x4e, 0x47, 0x0d, 0x0a, 0x1a, 0x0a })
        );

        Assert.True(
            JsonNode.DeepEquals(
                Json(
                    """[{"role":"user","content":[{"image":{"format":"png","source":{"bytes":"iVBORw0KGgo="}}}]}]"""
                ),
                messages
            )
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should detect subtype from inline bytes when mediaType is top-level-only (image)",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_detect_subtype_from_inline_bytes_when_mediaType_is_top_level_only_image()
    {
        var messages = ConvertUser(
            Data("image", new byte[] { 0x89, 0x50, 0x4e, 0x47, 0x0d, 0x0a, 0x1a, 0x0a })
        );

        Assert.True(
            JsonNode.DeepEquals(
                Json(
                    """{"role":"user","content":[{"image":{"format":"png","source":{"bytes":"iVBORw0KGgo="}}}]}"""
                ),
                messages[0]
            )
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should detect subtype from inline bytes when mediaType is top-level-only (video)",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_detect_subtype_from_inline_bytes_when_mediaType_is_top_level_only_video()
    {
        var messages = ConvertUser(
            Data("video", new byte[] { 0x00, 0x00, 0x00, 0x18, 0x66, 0x74, 0x79, 0x70 })
        );

        Assert.True(
            JsonNode.DeepEquals(
                Json(
                    """{"role":"user","content":[{"video":{"format":"mp4","source":{"bytes":"AAAAGGZ0eXA="}}}]}"""
                ),
                messages[0]
            )
        );
    }

    [Fact]
    [UpstreamTest(
        Suite
            + "should detect subtype from inline bytes when mediaType is top-level-only (application/pdf)",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_detect_subtype_from_inline_bytes_when_mediaType_is_top_level_only_application_pdf()
    {
        var messages = ConvertUser(
            Data("application", new byte[] { 0x25, 0x50, 0x44, 0x46, 0x2d, 0x31, 0x2e, 0x34 })
        );

        Assert.True(
            JsonNode.DeepEquals(
                Json(
                    """{"role":"user","content":[{"document":{"format":"pdf","name":"document-1","source":{"bytes":"JVBERi0xLjQ="}}}]}"""
                ),
                messages[0]
            )
        );
    }

    [Fact]
    [UpstreamTest(
        Suite
            + "should route to document slot for non-image top-level type via getTopLevelMediaType",
        Coverage = UpstreamCoverage.Covered,
        Note = "Upstream passes the base64 string base64data as data. The port takes bytes, so the test encodes the same text."
    )]
    public void Should_route_to_document_slot_for_non_image_top_level_type_via_getTopLevelMediaType()
    {
        var messages = ConvertUser(
            Data("text/plain", System.Text.Encoding.UTF8.GetBytes("base64data"))
        );

        Assert.True(
            JsonNode.DeepEquals(
                Json(
                    """{"role":"user","content":[{"document":{"format":"txt","name":"document-1","source":{"bytes":"YmFzZTY0ZGF0YQ=="}}}]}"""
                ),
                messages[0]
            )
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should throw UnsupportedFunctionalityError for URL data (File URL)",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_throw_UnsupportedFunctionalityError_for_URL_data_File_URL()
    {
        var exception = Assert.Throws<UnsupportedFunctionalityException>(() =>
            ConvertUser(new FileContentPart("image", "https://example.com/image.png", null, null))
        );

        Assert.Equal("'File URL data' functionality not supported.", exception.Message);
    }

    [Fact]
    [UpstreamTest(
        Suite + "should throw UnsupportedFunctionalityError for unsupported full image mediaType",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_throw_UnsupportedFunctionalityError_for_unsupported_full_image_mediaType()
    {
        var exception = Assert.Throws<UnsupportedFunctionalityException>(() =>
            ConvertUser(Data("image/avif", System.Text.Encoding.UTF8.GetBytes("base64data")))
        );

        Assert.Equal(
            "Unsupported image mime type: image/avif, expected one of: image/jpeg, image/png, image/gif, image/webp",
            exception.Message
        );
    }

    [Fact]
    [UpstreamTest(
        Suite
            + "should throw UnsupportedFunctionalityError when top-level-only bytes cannot be detected",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_throw_UnsupportedFunctionalityError_when_top_level_only_bytes_cannot_be_detected()
    {
        var exception = Assert.Throws<UnsupportedFunctionalityException>(() =>
            ConvertUser(Data("image", new byte[] { 0x00, 0x01, 0x02 }))
        );

        Assert.Matches("media type \"image\".*could not be auto-detected", exception.Message);
    }
}
