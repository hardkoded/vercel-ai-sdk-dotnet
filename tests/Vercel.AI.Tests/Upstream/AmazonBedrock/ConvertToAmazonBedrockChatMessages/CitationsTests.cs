// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text;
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

    [Theory]
    [InlineData("inline text")]
    [InlineData("base64 data")]
    [InlineData("binary data")]
    [UpstreamTest(
        Suite + "should send a plain text document as text when citations are enabled ($name)",
        Coverage = UpstreamCoverage.Covered,
        Commit = "dff6a1a3204443f94535621a690cdb46caf00782"
    )]
    public void Should_send_a_plain_text_document_as_text_when_citations_are_enabled(string name)
    {
        var options = Options("""{"bedrock":{"citations":{"enabled":true}}}""");
        var bytes = Encoding.UTF8.GetBytes("Größe: 30");
        // The port holds base64 data as decoded bytes, so "base64 data" decodes it the way a caller does.
        var file = name switch
        {
            "inline text" => FileContentPart.FromText(
                "text/plain",
                "Größe: 30",
                "policy.txt",
                options
            ),
            "base64 data" => new FileContentPart(
                "text/plain",
                null,
                Convert.FromBase64String(Convert.ToBase64String(bytes)),
                "policy.txt"
            )
            {
                ProviderOptions = options,
            },
            _ => new FileContentPart("text/plain", null, bytes, "policy.txt")
            {
                ProviderOptions = options,
            },
        };

        var messages = ConvertUser(file);

        Assert.True(
            JsonNode.DeepEquals(
                Json(
                    """{"document":{"format":"txt","name":"policy","source":{"text":"Größe: 30"},"citations":{"enabled":true}}}"""
                ),
                messages[0]!["content"]![0]
            )
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should send a plain text document as bytes when citations are not enabled",
        Coverage = UpstreamCoverage.Covered,
        Commit = "dff6a1a3204443f94535621a690cdb46caf00782"
    )]
    public void Should_send_a_plain_text_document_as_bytes_when_citations_are_not_enabled()
    {
        var messages = ConvertUser(FileContentPart.FromText("text/plain", "policy", "policy.txt"));

        Assert.True(
            JsonNode.DeepEquals(
                Json(
                    """{"document":{"format":"txt","name":"policy","source":{"bytes":"cG9saWN5"}}}"""
                ),
                messages[0]!["content"]![0]
            )
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should send a plain text tool result document as text when citations are enabled",
        Coverage = UpstreamCoverage.Covered,
        Commit = "dff6a1a3204443f94535621a690cdb46caf00782"
    )]
    public void Should_send_a_plain_text_tool_result_document_as_text_when_citations_are_enabled()
    {
        var file = new FileContentPart(
            "text/plain",
            null,
            Encoding.UTF8.GetBytes("policy"),
            "policy.txt"
        )
        {
            ProviderOptions = Options("""{"bedrock":{"citations":{"enabled":true}}}"""),
        };
        AmazonBedrockMessages.Convert(
            ModelId,
            new ModelMessage[]
            {
                new ToolModelMessage("call-1", "lookup", new UserContentPart[] { file }),
            },
            out _,
            out var messages
        );

        Assert.True(
            JsonNode.DeepEquals(
                Json(
                    """{"toolResult":{"toolUseId":"call-1","content":[{"document":{"format":"txt","name":"policy","source":{"text":"policy"},"citations":{"enabled":true}}}]}}"""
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
