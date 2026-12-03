// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.AmazonBedrock;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.Upstream.AmazonBedrock.BedrockStreamSupport;

namespace Vercel.AI.Tests.Upstream.AmazonBedrock.ConvertToAmazonBedrockChatMessages;

public sealed class CitationsTests
{
    private const string Suite =
        "packages/amazon-bedrock/src/convert-to-amazon-bedrock-chat-messages.test.ts::citations::";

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
        Suite + "should handle citations enabled for PDF",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_handle_citations_enabled_for_PDF()
    {
        var messages = ConvertUser(
            new FileContentPart("application/pdf", null, new byte[] { 0, 1, 2, 3 }, null)
            {
                ProviderOptions = Options("""{"bedrock":{"citations":{"enabled":true}}}"""),
            }
        );

        Assert.True(
            JsonNode.DeepEquals(
                Json(
                    """{"document":{"format":"pdf","name":"document-1","source":{"bytes":"AAECAw=="},"citations":{"enabled":true}}}"""
                ),
                messages[0]!["content"]![0]
            )
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should handle citations disabled for PDF",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_handle_citations_disabled_for_PDF()
    {
        var messages = ConvertUser(
            new FileContentPart("application/pdf", null, new byte[] { 0, 1, 2, 3 }, null)
            {
                ProviderOptions = Options("""{"bedrock":{"citations":{"enabled":false}}}"""),
            }
        );

        Assert.True(
            JsonNode.DeepEquals(
                Json(
                    """{"document":{"format":"pdf","name":"document-1","source":{"bytes":"AAECAw=="}}}"""
                ),
                messages[0]!["content"]![0]
            )
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should handle no citations specified for PDF (default)",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_handle_no_citations_specified_for_PDF_default()
    {
        var messages = ConvertUser(Data("application/pdf", new byte[] { 0, 1, 2, 3 }));

        Assert.True(
            JsonNode.DeepEquals(
                Json(
                    """{"document":{"format":"pdf","name":"document-1","source":{"bytes":"AAECAw=="}}}"""
                ),
                messages[0]!["content"]![0]
            )
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should handle multiple PDFs with different citation settings",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_handle_multiple_PDFs_with_different_citation_settings()
    {
        var messages = ConvertUser(
            new FileContentPart("application/pdf", null, new byte[] { 0, 1, 2, 3 }, null)
            {
                ProviderOptions = Options("""{"bedrock":{"citations":{"enabled":true}}}"""),
            },
            new FileContentPart("application/pdf", null, new byte[] { 4, 5, 6, 7 }, null)
            {
                ProviderOptions = Options("""{"bedrock":{"citations":{"enabled":false}}}"""),
            }
        );

        Assert.True(
            JsonNode.DeepEquals(
                Json(
                    """[{"document":{"format":"pdf","name":"document-1","source":{"bytes":"AAECAw=="},"citations":{"enabled":true}}},{"document":{"format":"pdf","name":"document-2","source":{"bytes":"BAUGBw=="}}}]"""
                ),
                messages[0]!["content"]
            )
        );
    }
}
