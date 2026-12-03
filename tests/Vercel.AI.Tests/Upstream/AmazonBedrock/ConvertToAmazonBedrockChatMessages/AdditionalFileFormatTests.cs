// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.AmazonBedrock;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.Upstream.AmazonBedrock.BedrockStreamSupport;

namespace Vercel.AI.Tests.Upstream.AmazonBedrock.ConvertToAmazonBedrockChatMessages;

public sealed class AdditionalFileFormatTests
{
    private const string Suite =
        "packages/amazon-bedrock/src/convert-to-amazon-bedrock-chat-messages.test.ts::additional file format tests::";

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
        Suite + "should throw an error for unsupported file mime type in user message content",
        Coverage = UpstreamCoverage.Covered,
        Note = "The exception is an AiSdkException with the upstream message, not the AI_UnsupportedFunctionalityError snapshot."
    )]
    public void Should_throw_an_error_for_unsupported_file_mime_type_in_user_message_content()
    {
        var exception = Assert.ThrowsAny<AiSdkException>(() =>
            ConvertUser(Data("application/rtf", System.Text.Encoding.UTF8.GetBytes("base64data")))
        );

        Assert.Equal(
            "Unsupported file mime type: application/rtf, expected one of: application/pdf, text/csv, application/msword, application/vnd.openxmlformats-officedocument.wordprocessingml.document, application/vnd.ms-excel, application/vnd.openxmlformats-officedocument.spreadsheetml.sheet, text/html, text/plain, text/markdown",
            exception.Message
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should handle xlsx files correctly",
        Coverage = UpstreamCoverage.Covered,
        Note = "Upstream passes the base64 string base64data as data. The port takes bytes, so the test encodes the same text."
    )]
    public void Should_handle_xlsx_files_correctly()
    {
        var messages = ConvertUser(
            Data(
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                System.Text.Encoding.UTF8.GetBytes("base64data")
            )
        );

        Assert.True(
            JsonNode.DeepEquals(
                Json(
                    """[{"role":"user","content":[{"document":{"format":"xlsx","name":"document-1","source":{"bytes":"YmFzZTY0ZGF0YQ=="}}}]}]"""
                ),
                messages
            )
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should handle docx files correctly",
        Coverage = UpstreamCoverage.Covered,
        Note = "Upstream passes the base64 string base64data as data. The port takes bytes, so the test encodes the same text."
    )]
    public void Should_handle_docx_files_correctly()
    {
        var messages = ConvertUser(
            Data(
                "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                System.Text.Encoding.UTF8.GetBytes("base64data")
            )
        );

        Assert.True(
            JsonNode.DeepEquals(
                Json(
                    """[{"role":"user","content":[{"document":{"format":"docx","name":"document-1","source":{"bytes":"YmFzZTY0ZGF0YQ=="}}}]}]"""
                ),
                messages
            )
        );
    }
}
