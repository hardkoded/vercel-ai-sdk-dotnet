// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.Provider;
using Converter = Vercel.AI.Mistral.ConvertToMistralChatMessages;

namespace Vercel.AI.Tests.Upstream.Mistral.ConvertToMistralChatMessages;

/// <summary>Port of <c>convert-to-mistral-chat-messages.test.ts</c> &gt; <c>tool calls</c>.</summary>
public sealed class ToolCallsTests
{
    private const string Prefix =
        "packages/mistral/src/convert-to-mistral-chat-messages.test.ts::tool calls::";

    [Fact]
    [UpstreamTest(
        Prefix + "should stringify arguments to tool calls",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_stringify_arguments_to_tool_calls()
    {
        const string input = "{\"key\":\"arg-value\"}";
        var (result, _) = Converter.Convert(
            new ModelMessage[]
            {
                new AssistantModelMessage(
                    new AssistantContentPart[]
                    {
                        new AssistantToolCallPart(
                            new GeneratedToolCall("tool-call-id-1", "tool-1", input)
                        ),
                    }
                ),
                new ToolModelMessage(
                    "tool-call-id-1",
                    "tool-1",
                    "{\"key\":\"result-value\"}",
                    false
                ),
            }
        );

        var assistant = result[0]!;
        Assert.Equal("assistant", assistant["role"]!.GetValue<string>());
        Assert.Equal("", assistant["content"]!.GetValue<string>());
        var call = assistant["tool_calls"]![0]!;
        Assert.Equal("tool-call-id-1", call["id"]!.GetValue<string>());
        Assert.Equal("function", call["type"]!.GetValue<string>());
        Assert.Equal("tool-1", call["function"]!["name"]!.GetValue<string>());
        Assert.Equal(input, call["function"]!["arguments"]!.GetValue<string>());
        var tool = result[1]!;
        Assert.Equal("tool", tool["role"]!.GetValue<string>());
        Assert.Equal("tool-1", tool["name"]!.GetValue<string>());
        Assert.Equal("tool-call-id-1", tool["tool_call_id"]!.GetValue<string>());
        Assert.Equal("{\"key\":\"result-value\"}", tool["content"]!.GetValue<string>());
    }

    [Fact]
    [UpstreamTest(Prefix + "should handle text output format", Coverage = UpstreamCoverage.Covered)]
    public void Should_handle_text_output_format()
    {
        const string input = "{\"query\":\"test\"}";
        var (result, _) = Converter.Convert(
            new ModelMessage[]
            {
                new AssistantModelMessage(
                    new AssistantContentPart[]
                    {
                        new AssistantToolCallPart(
                            new GeneratedToolCall("tool-call-id-2", "text-tool", input)
                        ),
                    }
                ),
                new ToolModelMessage(
                    "tool-call-id-2",
                    "text-tool",
                    "This is a text response",
                    false,
                    "text"
                ),
            }
        );

        var assistant = result[0]!;
        Assert.Equal("assistant", assistant["role"]!.GetValue<string>());
        Assert.Equal("", assistant["content"]!.GetValue<string>());
        var call = assistant["tool_calls"]![0]!;
        Assert.Equal("tool-call-id-2", call["id"]!.GetValue<string>());
        Assert.Equal("function", call["type"]!.GetValue<string>());
        Assert.Equal("text-tool", call["function"]!["name"]!.GetValue<string>());
        Assert.Equal(input, call["function"]!["arguments"]!.GetValue<string>());
        var tool = result[1]!;
        Assert.Equal("tool", tool["role"]!.GetValue<string>());
        Assert.Equal("text-tool", tool["name"]!.GetValue<string>());
        Assert.Equal("tool-call-id-2", tool["tool_call_id"]!.GetValue<string>());
        Assert.Equal("This is a text response", tool["content"]!.GetValue<string>());
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should handle content output format",
        Coverage = UpstreamCoverage.Covered,
        Commit = "beee8e872b7a36d35b3d35f3871b003df2678a1c"
    )]
    public void Should_handle_content_output_format()
    {
        const string input = "{\"query\":\"generate image\"}";
        var (result, warnings) = Converter.Convert(
            new ModelMessage[]
            {
                new AssistantModelMessage(
                    new AssistantContentPart[]
                    {
                        new AssistantToolCallPart(
                            new GeneratedToolCall("tool-call-id-3", "image-tool", input)
                        ),
                    }
                ),
                new ToolModelMessage(
                    "tool-call-id-3",
                    "image-tool",
                    new UserContentPart[]
                    {
                        new TextContentPart("Here is the result:"),
                        new FileContentPart("image/png", null, "base64data"u8.ToArray(), null),
                    }
                ),
            }
        );

        var assistant = result[0]!;
        Assert.Equal("assistant", assistant["role"]!.GetValue<string>());
        Assert.Equal("", assistant["content"]!.GetValue<string>());
        var call = assistant["tool_calls"]![0]!;
        Assert.Equal("tool-call-id-3", call["id"]!.GetValue<string>());
        Assert.Equal("function", call["type"]!.GetValue<string>());
        Assert.Equal("image-tool", call["function"]!["name"]!.GetValue<string>());
        Assert.Equal(input, call["function"]!["arguments"]!.GetValue<string>());
        Assert.True(
            JsonNode.DeepEquals(
                JsonNode.Parse(
                    "{\"role\":\"tool\",\"name\":\"image-tool\",\"tool_call_id\":\"tool-call-id-3\",\"content\":[{\"type\":\"text\",\"text\":\"Here is the result:\"},{\"type\":\"image_url\",\"image_url\":\"data:image/png;base64,"
                        + System.Convert.ToBase64String("base64data"u8.ToArray())
                        + "\"}]}"
                ),
                result[1]
            )
        );
        Assert.Empty(warnings);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should convert PDF and image URLs and data in content tool outputs",
        Coverage = UpstreamCoverage.Covered,
        Commit = "beee8e872b7a36d35b3d35f3871b003df2678a1c"
    )]
    public void Should_convert_PDF_and_image_URLs_and_data_in_content_tool_outputs()
    {
        var (messages, warnings) = Converter.Convert(
            new ModelMessage[]
            {
                new ToolModelMessage(
                    "tool-call-id-pdf",
                    "read-file",
                    new UserContentPart[]
                    {
                        new FileContentPart(
                            "application/pdf",
                            "https://example.com/document.pdf",
                            null,
                            null
                        ),
                        new FileContentPart(
                            "application/pdf",
                            null,
                            new byte[] { 0, 1, 2, 3 },
                            null
                        ),
                        new FileContentPart(
                            "image/png",
                            "https://example.com/image.png",
                            null,
                            null
                        ),
                    }
                ),
            }
        );

        Assert.True(
            JsonNode.DeepEquals(
                JsonNode.Parse(
                    "[{\"role\":\"tool\",\"name\":\"read-file\",\"tool_call_id\":\"tool-call-id-pdf\",\"content\":[{\"type\":\"document_url\",\"document_url\":\"https://example.com/document.pdf\"},{\"type\":\"document_url\",\"document_url\":\"data:application/pdf;base64,AAECAw==\"},{\"type\":\"image_url\",\"image_url\":\"https://example.com/image.png\"}]}]"
                ),
                messages
            )
        );
        Assert.Empty(warnings);
    }

    [Theory]
    [InlineData("text/plain")]
    [InlineData("text")]
    [InlineData("text/*")]
    [InlineData("image")]
    [UpstreamTest(
        Prefix + "should drop and warn for %s content output files",
        Coverage = UpstreamCoverage.Covered,
        Commit = "beee8e872b7a36d35b3d35f3871b003df2678a1c"
    )]
    public void Should_drop_and_warn_for_content_output_files(string mediaType)
    {
        var (messages, warnings) = Converter.Convert(
            new ModelMessage[]
            {
                new ToolModelMessage(
                    "tool-call-id-unsupported",
                    "read-file",
                    new UserContentPart[]
                    {
                        new FileContentPart(mediaType, null, "hello"u8.ToArray(), null),
                    }
                ),
            }
        );

        Assert.True(
            JsonNode.DeepEquals(
                JsonNode.Parse(
                    "[{\"role\":\"tool\",\"name\":\"read-file\",\"tool_call_id\":\"tool-call-id-unsupported\",\"content\":[]}]"
                ),
                messages
            )
        );
        var warning = Assert.Single(warnings);
        Assert.Equal("other", warning.Type);
        Assert.Equal(
            "unsupported tool content part type: file with media type: " + mediaType,
            warning.Message
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should drop and warn for reference, text file, and custom parts while preserving supported parts",
        Coverage = UpstreamCoverage.Covered,
        Commit = "beee8e872b7a36d35b3d35f3871b003df2678a1c"
    )]
    public void Should_drop_and_warn_for_reference_text_file_and_custom_parts_while_preserving_supported_parts()
    {
        var (messages, warnings) = Converter.Convert(
            new ModelMessage[]
            {
                new ToolModelMessage(
                    "tool-call-id-other",
                    "read-file",
                    new UserContentPart[]
                    {
                        new TextContentPart("Kept text"),
                        FileContentPart.FromProviderReference(
                            "application/pdf",
                            new Dictionary<string, string> { ["mistral"] = "file-123" }
                        ),
                        FileContentPart.FromText("text/plain", "plain text content"),
                        new CustomContentPart(),
                    }
                ),
            }
        );

        Assert.True(
            JsonNode.DeepEquals(
                JsonNode.Parse(
                    "[{\"role\":\"tool\",\"name\":\"read-file\",\"tool_call_id\":\"tool-call-id-other\",\"content\":[{\"type\":\"text\",\"text\":\"Kept text\"}]}]"
                ),
                messages
            )
        );
        Assert.Equal(
            new[]
            {
                "unsupported tool content part type: file with data type: reference",
                "unsupported tool content part type: file with data type: text",
                "unsupported custom tool content part",
            },
            warnings.Select(warning => warning.Message).ToArray()
        );
        Assert.All(warnings, warning => Assert.Equal("other", warning.Type));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should handle error output format",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_handle_error_output_format()
    {
        const string input = "{\"query\":\"test\"}";
        var (result, _) = Converter.Convert(
            new ModelMessage[]
            {
                new AssistantModelMessage(
                    new AssistantContentPart[]
                    {
                        new AssistantToolCallPart(
                            new GeneratedToolCall("tool-call-id-4", "error-tool", input)
                        ),
                    }
                ),
                new ToolModelMessage(
                    "tool-call-id-4",
                    "error-tool",
                    "Invalid input provided",
                    true,
                    "error-text"
                ),
            }
        );

        var assistant = result[0]!;
        Assert.Equal("assistant", assistant["role"]!.GetValue<string>());
        Assert.Equal("", assistant["content"]!.GetValue<string>());
        var call = assistant["tool_calls"]![0]!;
        Assert.Equal("tool-call-id-4", call["id"]!.GetValue<string>());
        Assert.Equal("function", call["type"]!.GetValue<string>());
        Assert.Equal("error-tool", call["function"]!["name"]!.GetValue<string>());
        Assert.Equal(input, call["function"]!["arguments"]!.GetValue<string>());
        var tool = result[1]!;
        Assert.Equal("tool", tool["role"]!.GetValue<string>());
        Assert.Equal("error-tool", tool["name"]!.GetValue<string>());
        Assert.Equal("tool-call-id-4", tool["tool_call_id"]!.GetValue<string>());
        Assert.Equal("Invalid input provided", tool["content"]!.GetValue<string>());
    }
}
