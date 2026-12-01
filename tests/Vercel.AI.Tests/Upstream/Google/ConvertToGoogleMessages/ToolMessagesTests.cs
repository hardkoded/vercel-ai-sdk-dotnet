// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Google;
using static Vercel.AI.Tests.ConvertToGoogleMessages.ConvertSupport;

namespace Vercel.AI.Tests.ConvertToGoogleMessages;

/// <summary>Port of <c>convert-to-google-messages.test.ts</c> &gt; <c>tool messages</c>.</summary>
public sealed class ToolMessagesTests
{
    private const string Suite = TestFile + "tool messages::";

    private static readonly IReadOnlyDictionary<
        string,
        IReadOnlyList<System.Text.RegularExpressions.Regex>
    > GcsUrls = new Dictionary<string, IReadOnlyList<System.Text.RegularExpressions.Regex>>
    {
        ["*"] = [new System.Text.RegularExpressions.Regex(@"^gs://.*$")],
    };

    [Theory]
    [InlineData("text", "deployed", null, "{\"content\":\"deployed\"}")]
    [InlineData("json", "{\"version\":\"1.0\"}", null, "{\"content\":{\"version\":\"1.0\"}}")]
    [InlineData("error-text", "migration failed", null, "{\"error\":\"migration failed\"}")]
    [InlineData(
        "error-json",
        "{\"code\":\"E_MIGRATION\"}",
        null,
        "{\"error\":{\"code\":\"E_MIGRATION\"}}"
    )]
    [InlineData(
        "error-json",
        "{\"$ref\":\"#/$defs/Error\"}",
        null,
        "{\"error\":\"{\\\"$ref\\\":\\\"#/$defs/Error\\\"}\"}"
    )]
    [InlineData("execution-denied", null, "User declined.", "{\"error\":\"User declined.\"}")]
    [InlineData("execution-denied", null, null, "{\"error\":\"Tool call execution denied.\"}")]
    [UpstreamTest(
        Suite + "should preserve the status of tool output $output",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_preserve_the_status_of_tool_output(
        string outputType,
        string? output,
        string? reason,
        string response
    )
    {
        var result = new GoogleToolResultPart("deploy")
        {
            ToolCallId = "call-deploy",
            OutputKind = outputType,
            Output = output,
            DenialReason = reason,
        };
        var prompt = Convert(new GoogleMessageOptions(), new GoogleToolTurn([result]));
        var body = System.Text.Json.Nodes.JsonNode.Parse(response)!.AsObject();
        body.Add("name", "deploy");
        var expected = new System.Text.Json.Nodes.JsonArray(
            new System.Text.Json.Nodes.JsonObject
            {
                ["role"] = "user",
                ["parts"] = new System.Text.Json.Nodes.JsonArray(
                    new System.Text.Json.Nodes.JsonObject
                    {
                        ["functionResponse"] = new System.Text.Json.Nodes.JsonObject
                        {
                            ["id"] = "call-deploy",
                            ["name"] = "deploy",
                            ["response"] = body,
                        },
                    }
                ),
            }
        );
        GoogleTestSupport.JsonEqual(prompt.Contents, expected.ToJsonString());
    }

    [Fact]
    [UpstreamTest(
        Suite + "should convert tool result messages to function responses",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_tool_result_messages_to_function_responses()
    {
        var prompt = Convert(
            new GoogleMessageOptions(),
            new GoogleToolTurn([
                new GoogleToolResultPart("testFunction")
                {
                    ToolCallId = "testCallId",
                    OutputKind = "json",
                    Output = "{\"someData\":\"test result\"}",
                },
            ])
        );

        Assert.Null(prompt.SystemInstruction);
        GoogleTestSupport.JsonEqual(
            prompt.Contents,
            "[{\"role\":\"user\",\"parts\":[{\"functionResponse\":{\"id\":\"testCallId\",\"name\":\"testFunction\",\"response\":{\"name\":\"testFunction\",\"content\":{\"someData\":\"test result\"}}}}]}]"
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should serialize JSON Schema references in function response content",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_serialize_JSON_Schema_references_in_function_response_content()
    {
        var toolResult =
            "{\"tools\":[{\"name\":\"find_records\",\"inputSchema\":{\"$defs\":{\"Node\":{\"type\":\"object\",\"properties\":{\"child\":{\"$ref\":\"#/$defs/Node\"}}}},\"$ref\":\"#/$defs/Node\"}}]}";
        var prompt = Convert(
            new GoogleMessageOptions(),
            new GoogleToolTurn([
                new GoogleToolResultPart("get_schema")
                {
                    ToolCallId = "testCallId",
                    OutputKind = "json",
                    Output = toolResult,
                },
            ])
        );

        Assert.Equal(
            toolResult,
            (string?)prompt.Contents[0]!["parts"]![0]!["functionResponse"]!["response"]!["content"]
        );
        Assert.Equal(
            "get_schema",
            (string?)prompt.Contents[0]!["parts"]![0]!["functionResponse"]!["name"]
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should convert tool result content with image-data into functionResponse parts",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_tool_result_content_with_image_data_into_functionResponse_parts()
    {
        var prompt = Convert(
            new GoogleMessageOptions { SupportsFunctionResponseParts = true },
            new GoogleToolTurn([
                new GoogleToolResultPart("imageGenerator")
                {
                    ToolCallId = "testCallId",
                    OutputKind = "content",
                    Content =
                    [
                        new GoogleToolContentPart("text") { Text = "Here is the generated image:" },
                        new GoogleToolContentPart("file")
                        {
                            DataKind = "data",
                            Base64 = "base64encodedimagedata",
                            MediaType = "image/jpeg",
                        },
                    ],
                },
            ])
        );

        Assert.Null(prompt.SystemInstruction);
        GoogleTestSupport.JsonEqual(
            prompt.Contents,
            "[{\"role\":\"user\",\"parts\":[{\"functionResponse\":{\"id\":\"testCallId\",\"name\":\"imageGenerator\",\"response\":{\"name\":\"imageGenerator\",\"content\":\"Here is the generated image:\"},\"parts\":[{\"inlineData\":{\"mimeType\":\"image/jpeg\",\"data\":\"base64encodedimagedata\"}}]}}]}]"
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should convert tool result content with file-data into functionResponse parts",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_tool_result_content_with_file_data_into_functionResponse_parts()
    {
        var prompt = Convert(
            new GoogleMessageOptions { SupportsFunctionResponseParts = true },
            new GoogleToolTurn([
                new GoogleToolResultPart("documentReader")
                {
                    ToolCallId = "testCallId",
                    OutputKind = "content",
                    Content =
                    [
                        new GoogleToolContentPart("file")
                        {
                            DataKind = "data",
                            Base64 = "base64pdfdata",
                            MediaType = "application/pdf",
                        },
                    ],
                },
            ])
        );
        GoogleTestSupport.JsonEqual(
            prompt.Contents[0]!["parts"]![0]!,
            "{\"functionResponse\":{\"id\":\"testCallId\",\"name\":\"documentReader\",\"response\":{\"name\":\"documentReader\",\"content\":\"Tool executed successfully.\"},\"parts\":[{\"inlineData\":{\"mimeType\":\"application/pdf\",\"data\":\"base64pdfdata\"}}]}}"
        );
    }

    [Fact]
    [UpstreamTest(
        Suite
            + "should convert tool result content with image-url data URL into functionResponse parts",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_tool_result_content_with_image_url_data_URL_into_functionResponse_parts()
    {
        var prompt = Convert(
            new GoogleMessageOptions { SupportsFunctionResponseParts = true },
            new GoogleToolTurn([
                new GoogleToolResultPart("imageGenerator")
                {
                    ToolCallId = "testCallId",
                    OutputKind = "content",
                    Content =
                    [
                        new GoogleToolContentPart("file")
                        {
                            DataKind = "url",
                            Url = "data:image/png;base64,base64pngdata",
                            MediaType = "image/png",
                        },
                    ],
                },
            ])
        );
        GoogleTestSupport.JsonEqual(
            prompt.Contents[0]!["parts"]![0]!,
            "{\"functionResponse\":{\"id\":\"testCallId\",\"name\":\"imageGenerator\",\"response\":{\"name\":\"imageGenerator\",\"content\":\"Tool executed successfully.\"},\"parts\":[{\"inlineData\":{\"mimeType\":\"image/png\",\"data\":\"base64pngdata\"}}]}}"
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should derive the full media type from a tool result data URL",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_derive_the_full_media_type_from_a_tool_result_data_URL()
    {
        var prompt = Convert(
            new GoogleMessageOptions { SupportsFunctionResponseParts = true },
            new GoogleToolTurn([
                new GoogleToolResultPart("imageGenerator")
                {
                    ToolCallId = "testCallId",
                    OutputKind = "content",
                    Content =
                    [
                        new GoogleToolContentPart("file")
                        {
                            DataKind = "url",
                            Url = "data:image/png;base64,base64pngdata",
                            MediaType = "image",
                        },
                    ],
                },
            ])
        );
        GoogleTestSupport.JsonEqual(
            prompt.Contents[0]!["parts"]![0]!,
            "{\"functionResponse\":{\"id\":\"testCallId\",\"name\":\"imageGenerator\",\"response\":{\"name\":\"imageGenerator\",\"content\":\"Tool executed successfully.\"},\"parts\":[{\"inlineData\":{\"mimeType\":\"image/png\",\"data\":\"base64pngdata\"}}]}}"
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should convert supported tool result URLs into functionResponse file data",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_supported_tool_result_URLs_into_functionResponse_file_data()
    {
        var prompt = Convert(
            new GoogleMessageOptions
            {
                SupportsFunctionResponseParts = true,
                SupportedFunctionResponseUrls = GcsUrls,
            },
            new GoogleToolTurn([
                new GoogleToolResultPart("imageGenerator")
                {
                    ToolCallId = "testCallId",
                    OutputKind = "content",
                    Content =
                    [
                        new GoogleToolContentPart("file")
                        {
                            DataKind = "url",
                            Url = "gs://example-bucket/renditions/hero.png",
                            MediaType = "image/png",
                        },
                    ],
                },
            ])
        );
        GoogleTestSupport.JsonEqual(
            prompt.Contents[0]!["parts"]![0]!,
            "{\"functionResponse\":{\"id\":\"testCallId\",\"name\":\"imageGenerator\",\"response\":{\"name\":\"imageGenerator\",\"content\":\"Tool executed successfully.\"},\"parts\":[{\"fileData\":{\"mimeType\":\"image/png\",\"fileUri\":\"gs://example-bucket/renditions/hero.png\"}}]}}"
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should preserve the original supported GCS tool result URL",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_preserve_the_original_supported_GCS_tool_result_URL()
    {
        var prompt = Convert(
            new GoogleMessageOptions
            {
                SupportsFunctionResponseParts = true,
                SupportedFunctionResponseUrls = GcsUrls,
            },
            new GoogleToolTurn([
                new GoogleToolResultPart("imageGenerator")
                {
                    ToolCallId = "testCallId",
                    OutputKind = "content",
                    Content =
                    [
                        new GoogleToolContentPart("file")
                        {
                            DataKind = "url",
                            Url = "gs://example-bucket/renditions/My%20Hero.png",
                            OriginalUrl = "gs://example-bucket/renditions/My Hero.png",
                            MediaType = "image/png",
                        },
                    ],
                },
            ])
        );
        GoogleTestSupport.JsonEqual(
            prompt.Contents[0]!["parts"]![0]!,
            "{\"functionResponse\":{\"id\":\"testCallId\",\"name\":\"imageGenerator\",\"response\":{\"name\":\"imageGenerator\",\"content\":\"Tool executed successfully.\"},\"parts\":[{\"fileData\":{\"mimeType\":\"image/png\",\"fileUri\":\"gs://example-bucket/renditions/My Hero.png\"}}]}}"
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should forward non-data image-url tool result parts as text content",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_forward_non_data_image_url_tool_result_parts_as_text_content()
    {
        var prompt = Convert(
            new GoogleMessageOptions { SupportsFunctionResponseParts = true },
            new GoogleToolTurn([
                new GoogleToolResultPart("imageGenerator")
                {
                    ToolCallId = "testCallId",
                    OutputKind = "content",
                    Content =
                    [
                        new GoogleToolContentPart("file")
                        {
                            DataKind = "url",
                            Url = "https://example.com/image.png",
                            MediaType = "image/png",
                        },
                    ],
                },
            ])
        );

        Assert.Equal(
            "{\"type\":\"file\",\"data\":{\"type\":\"url\",\"url\":\"https://example.com/image.png\"},\"mediaType\":\"image/png\"}",
            (string?)prompt.Contents[0]!["parts"]![0]!["functionResponse"]!["response"]!["content"]
        );
        Assert.Equal(
            "imageGenerator",
            (string?)prompt.Contents[0]!["parts"]![0]!["functionResponse"]!["name"]
        );
        Assert.Null(prompt.Contents[0]!["parts"]![0]!["functionResponse"]!["parts"]);
    }

    [Fact]
    [UpstreamTest(
        Suite
            + "should forward unsupported non-data URLs with top-level media types as text content",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_forward_unsupported_non_data_URLs_with_top_level_media_types_as_text_content()
    {
        var prompt = Convert(
            new GoogleMessageOptions { SupportsFunctionResponseParts = true },
            new GoogleToolTurn([
                new GoogleToolResultPart("imageGenerator")
                {
                    ToolCallId = "testCallId",
                    OutputKind = "content",
                    Content =
                    [
                        new GoogleToolContentPart("file")
                        {
                            DataKind = "url",
                            Url = "https://example.com/image.png",
                            MediaType = "image",
                        },
                    ],
                },
            ])
        );

        Assert.Equal(
            "{\"type\":\"file\",\"data\":{\"type\":\"url\",\"url\":\"https://example.com/image.png\"},\"mediaType\":\"image\"}",
            (string?)prompt.Contents[0]!["parts"]![0]!["functionResponse"]!["response"]!["content"]
        );
        Assert.Equal(
            "imageGenerator",
            (string?)prompt.Contents[0]!["parts"]![0]!["functionResponse"]!["name"]
        );
        Assert.Null(prompt.Contents[0]!["parts"]![0]!["functionResponse"]!["parts"]);
    }

    [Fact]
    [UpstreamTest(
        Suite + "should forward non-data file-url tool result parts as text content",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_forward_non_data_file_url_tool_result_parts_as_text_content()
    {
        var prompt = Convert(
            new GoogleMessageOptions { SupportsFunctionResponseParts = true },
            new GoogleToolTurn([
                new GoogleToolResultPart("documentReader")
                {
                    ToolCallId = "testCallId",
                    OutputKind = "content",
                    Content =
                    [
                        new GoogleToolContentPart("file")
                        {
                            DataKind = "url",
                            Url = "https://example.com/report.pdf",
                            MediaType = "application/pdf",
                        },
                    ],
                },
            ])
        );

        Assert.Equal(
            "{\"type\":\"file\",\"data\":{\"type\":\"url\",\"url\":\"https://example.com/report.pdf\"},\"mediaType\":\"application/pdf\"}",
            (string?)prompt.Contents[0]!["parts"]![0]!["functionResponse"]!["response"]!["content"]
        );
        Assert.Equal(
            "documentReader",
            (string?)prompt.Contents[0]!["parts"]![0]!["functionResponse"]!["name"]
        );
        Assert.Null(prompt.Contents[0]!["parts"]![0]!["functionResponse"]!["parts"]);
    }

    [Fact]
    [UpstreamTest(
        Suite
            + "should use legacy tool-result conversion when functionResponse parts are unsupported",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_use_legacy_tool_result_conversion_when_functionResponse_parts_are_unsupported()
    {
        var prompt = Convert(
            new GoogleMessageOptions { SupportsFunctionResponseParts = false },
            new GoogleToolTurn([
                new GoogleToolResultPart("imageGenerator")
                {
                    ToolCallId = "testCallId",
                    OutputKind = "content",
                    Content =
                    [
                        new GoogleToolContentPart("text") { Text = "Here is the generated image:" },
                        new GoogleToolContentPart("file")
                        {
                            DataKind = "data",
                            Base64 = "base64encodedimagedata",
                            MediaType = "image/jpeg",
                        },
                        new GoogleToolContentPart("file")
                        {
                            DataKind = "data",
                            Base64 = "base64pdfdata",
                            MediaType = "application/pdf",
                        },
                    ],
                },
            ])
        );
        GoogleTestSupport.JsonEqual(
            prompt.Contents[0]!["parts"]!,
            "[{\"functionResponse\":{\"id\":\"testCallId\",\"name\":\"imageGenerator\",\"response\":{\"name\":\"imageGenerator\",\"content\":\"Here is the generated image:\"}}},{\"inlineData\":{\"mimeType\":\"image/jpeg\",\"data\":\"base64encodedimagedata\"}},{\"text\":\"Tool executed successfully and returned this image as a response\"},{\"inlineData\":{\"mimeType\":\"application/pdf\",\"data\":\"base64pdfdata\"}},{\"text\":\"Tool executed successfully and returned this file as a response\"}]"
        );
    }

    [Fact]
    [UpstreamTest(
        Suite
            + "issue #16072: should not serialize PDF file tool results as text on the non-Gemini-3 path",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Issue_16072_should_not_serialize_PDF_file_tool_results_as_text_on_the_non_Gemini_3_path()
    {
        var prompt = Convert(
            new GoogleMessageOptions { SupportsFunctionResponseParts = false },
            new GoogleToolTurn([
                new GoogleToolResultPart("catalogSearch")
                {
                    ToolCallId = "testCallId",
                    OutputKind = "content",
                    Content =
                    [
                        new GoogleToolContentPart("text") { Text = "metadata" },
                        new GoogleToolContentPart("file")
                        {
                            DataKind = "data",
                            Base64 = "JVBERi0xLjQK",
                            MediaType = "application/pdf",
                        },
                    ],
                },
            ])
        );

        var textParts = prompt
            .Contents.SelectMany(content => content!["parts"]!.AsArray())
            .Where(part => part!["text"] != null)
            .Select(part => (string)part!["text"]!)
            .ToList();
        Assert.DoesNotContain(textParts, text => text.Contains("JVBERi0xLjQK"));
        Assert.Contains(prompt.Contents[0]!["parts"]!.AsArray(), part =>
            part!.ToJsonString()
            == "{\"inlineData\":{\"mimeType\":\"application/pdf\",\"data\":\"JVBERi0xLjQK\"}}"
        );
    }

    [Fact]
    [UpstreamTest(
        Suite + "should keep URL tool result parts on the legacy path",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_keep_URL_tool_result_parts_on_the_legacy_path()
    {
        var prompt = Convert(
            new GoogleMessageOptions { SupportsFunctionResponseParts = false },
            new GoogleToolTurn([
                new GoogleToolResultPart("documentReader")
                {
                    ToolCallId = "testCallId",
                    OutputKind = "content",
                    Content =
                    [
                        new GoogleToolContentPart("file")
                        {
                            DataKind = "url",
                            Url = "https://example.com/image.png",
                            MediaType = "image/png",
                        },
                        new GoogleToolContentPart("file")
                        {
                            DataKind = "url",
                            Url = "https://example.com/report.pdf",
                            MediaType = "application/pdf",
                        },
                    ],
                },
            ])
        );
        GoogleTestSupport.JsonEqual(
            prompt.Contents[0]!["parts"]!,
            "[{\"text\":\"{\\\"type\\\":\\\"file\\\",\\\"data\\\":{\\\"type\\\":\\\"url\\\",\\\"url\\\":\\\"https://example.com/image.png\\\"},\\\"mediaType\\\":\\\"image/png\\\"}\"},{\"text\":\"{\\\"type\\\":\\\"file\\\",\\\"data\\\":{\\\"type\\\":\\\"url\\\",\\\"url\\\":\\\"https://example.com/report.pdf\\\"},\\\"mediaType\\\":\\\"application/pdf\\\"}\"}]"
        );
    }
}
