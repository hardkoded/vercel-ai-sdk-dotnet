// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.OpenAI;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.ConvertToOpenAIResponsesInput.ConvertUserAndReasoningSupport;

namespace Vercel.AI.Tests.ConvertToOpenAIResponsesInput;

/// <summary>Port of <c>convert-to-openai-responses-input.test.ts</c> &gt; <c>convertToOpenAIResponsesInput &gt; user messages</c>.</summary>
public sealed class UserMessagesTests
{
    [Fact]
    [UpstreamTest(
        "packages/openai/src/responses/convert-to-openai-responses-input.test.ts::convertToOpenAIResponsesInput > user messages::should convert messages with only a text part to a string content",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_messages_with_only_a_text_part_to_a_string_content()
    {
        var result = ConvertPrompt(new ModelMessage[] { User(new TextContentPart("Hello")) });

        AssertInput(
            """[{"role":"user","content":[{"type":"input_text","text":"Hello"}]}]""",
            result
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/responses/convert-to-openai-responses-input.test.ts::convertToOpenAIResponsesInput > user messages::should add prompt cache breakpoints to supported content blocks",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_add_prompt_cache_breakpoints_to_supported_content_blocks()
    {
        var breakpoint = Options("""{"openai":{"promptCacheBreakpoint":{"mode":"explicit"}}}""");
        var result = ConvertPrompt(
            new ModelMessage[]
            {
                User(
                    new TextContentPart("Hello") { ProviderOptions = breakpoint },
                    new FileContentPart("image/png", "https://example.com/image.png", null, null)
                    {
                        ProviderOptions = breakpoint,
                    },
                    FileContentPart.FromProviderReference(
                        "application/pdf",
                        new Dictionary<string, string> { ["openai"] = "file-pdf-123" },
                        providerOptions: breakpoint
                    )
                ),
            }
        );

        AssertInput(
            """
            [{"role":"user","content":[
              {"type":"input_text","text":"Hello","prompt_cache_breakpoint":{"mode":"explicit"}},
              {"type":"input_image","image_url":"https://example.com/image.png","prompt_cache_breakpoint":{"mode":"explicit"}},
              {"type":"input_file","file_id":"file-pdf-123","prompt_cache_breakpoint":{"mode":"explicit"}}
            ]}]
            """,
            result
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/responses/convert-to-openai-responses-input.test.ts::convertToOpenAIResponsesInput > user messages::should convert messages with image parts using URL",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_messages_with_image_parts_using_URL()
    {
        var result = ConvertPrompt(
            new ModelMessage[]
            {
                User(
                    new TextContentPart("Hello"),
                    new FileContentPart("image/*", "https://example.com/image.jpg", null, null)
                ),
            }
        );

        AssertInput(
            """
            [{"role":"user","content":[
              {"type":"input_text","text":"Hello"},
              {"type":"input_image","image_url":"https://example.com/image.jpg"}
            ]}]
            """,
            result
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/responses/convert-to-openai-responses-input.test.ts::convertToOpenAIResponsesInput > user messages::should convert messages with image parts using binary data",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_messages_with_image_parts_using_binary_data()
    {
        var result = ConvertPrompt(
            new ModelMessage[] { User(FileContentPart.FromBase64("image/png", "AAECAw==")) }
        );

        AssertInput(
            """[{"role":"user","content":[{"type":"input_image","image_url":"data:image/png;base64,AAECAw=="}]}]""",
            result
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/responses/convert-to-openai-responses-input.test.ts::convertToOpenAIResponsesInput > user messages::should convert messages with image parts using Uint8Array",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_messages_with_image_parts_using_Uint8Array()
    {
        var result = ConvertPrompt(
            new ModelMessage[]
            {
                User(new FileContentPart("image/png", null, new byte[] { 0, 1, 2, 3 }, null)),
            }
        );

        AssertInput(
            """[{"role":"user","content":[{"type":"input_image","image_url":"data:image/png;base64,AAECAw=="}]}]""",
            result
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/responses/convert-to-openai-responses-input.test.ts::convertToOpenAIResponsesInput > user messages::should convert messages with image parts using file_id (deprecated)",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_messages_with_image_parts_using_file_id_deprecated()
    {
        var result = ConvertPrompt(
            new ModelMessage[] { User(FileContentPart.FromBase64("image/png", "file-12345")) },
            fileIdPrefixes: new[] { "file-" }
        );

        AssertInput(
            """[{"role":"user","content":[{"type":"input_image","file_id":"file-12345"}]}]""",
            result
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/responses/convert-to-openai-responses-input.test.ts::convertToOpenAIResponsesInput > user messages::should convert messages with image parts using provider reference",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_messages_with_image_parts_using_provider_reference()
    {
        var result = ConvertPrompt(
            new ModelMessage[]
            {
                User(
                    FileContentPart.FromProviderReference(
                        "image/png",
                        new Dictionary<string, string> { ["openai"] = "file-12345" }
                    )
                ),
            }
        );

        AssertInput(
            """[{"role":"user","content":[{"type":"input_image","file_id":"file-12345"}]}]""",
            result
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/responses/convert-to-openai-responses-input.test.ts::convertToOpenAIResponsesInput > user messages::detects mime type from bytes when wildcard image/*",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Detects_mime_type_from_bytes_when_wildcard_image()
    {
        var pngBase64 = System.Convert.ToBase64String(
            new byte[] { 0x89, 0x50, 0x4e, 0x47, 0x0d, 0x0a, 0x1a, 0x0a }
        );
        var result = ConvertPrompt(
            new ModelMessage[] { User(FileContentPart.FromBase64("image/*", pngBase64)) }
        );

        AssertInput(
            "[{\"role\":\"user\",\"content\":[{\"type\":\"input_image\",\"image_url\":\"data:image/png;base64,"
                + pngBase64
                + "\"}]}]",
            result
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/responses/convert-to-openai-responses-input.test.ts::convertToOpenAIResponsesInput > user messages::throws when wildcard image/* bytes cannot be detected",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Throws_when_wildcard_image_bytes_cannot_be_detected()
    {
        var error = Assert.Throws<UnsupportedFunctionalityException>(() =>
            ConvertPrompt(
                new ModelMessage[] { User(FileContentPart.FromBase64("image/*", "AAECAw==")) }
            )
        );

        Assert.Matches("media type \"image/\\*\"", error.Message);
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/responses/convert-to-openai-responses-input.test.ts::convertToOpenAIResponsesInput > user messages::passes through URL for top-level-only image (provider accepts URL)",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Passes_through_URL_for_top_level_only_image_provider_accepts_URL()
    {
        var result = ConvertPrompt(
            new ModelMessage[]
            {
                User(new FileContentPart("image", "https://example.com/x.png", null, null)),
            }
        );

        var firstItem = Assert.IsType<System.Text.Json.Nodes.JsonObject>(result.Input[0]);
        var content = Assert.IsType<System.Text.Json.Nodes.JsonArray>(firstItem["content"]);
        Assert.True(
            System.Text.Json.Nodes.JsonNode.DeepEquals(
                System.Text.Json.Nodes.JsonNode.Parse(
                    """{"type":"input_image","image_url":"https://example.com/x.png"}"""
                ),
                content[0]
            )
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/responses/convert-to-openai-responses-input.test.ts::convertToOpenAIResponsesInput > user messages::should add image detail when specified through extension",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_add_image_detail_when_specified_through_extension()
    {
        var result = ConvertPrompt(
            new ModelMessage[]
            {
                User(
                    FileContentPart.FromBase64(
                        "image/png",
                        "AAECAw==",
                        providerOptions: Options("""{"openai":{"imageDetail":"low"}}""")
                    )
                ),
            }
        );

        AssertInput(
            """[{"role":"user","content":[{"type":"input_image","image_url":"data:image/png;base64,AAECAw==","detail":"low"}]}]""",
            result
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/responses/convert-to-openai-responses-input.test.ts::convertToOpenAIResponsesInput > user messages::should read image detail from providerOptions when providerOptionsName is azure",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_read_image_detail_from_providerOptions_when_providerOptionsName_is_azure()
    {
        var result = ConvertPrompt(
            new ModelMessage[]
            {
                User(
                    FileContentPart.FromBase64(
                        "image/png",
                        "AAECAw==",
                        providerOptions: Options("""{"azure":{"imageDetail":"low"}}""")
                    )
                ),
            },
            providerOptionsName: "azure"
        );

        AssertInput(
            """[{"role":"user","content":[{"type":"input_image","image_url":"data:image/png;base64,AAECAw==","detail":"low"}]}]""",
            result
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/responses/convert-to-openai-responses-input.test.ts::convertToOpenAIResponsesInput > user messages::should fall back to openai.imageDetail when providerOptionsName is azure",
        Coverage = UpstreamCoverage.Covered,
        Commit = "293c9208ba0681fe017cd6cd22b2469b6dc8fa6a"
    )]
    public void Should_fall_back_to_openai_imageDetail_when_providerOptionsName_is_azure()
    {
        var result = ConvertPrompt(
            new ModelMessage[]
            {
                User(
                    new FileContentPart("image/png", "https://example.com/a.png", null, null)
                    {
                        ProviderOptions = new Dictionary<string, JsonElement>
                        {
                            ["openai"] = JsonDocument
                                .Parse("""{"imageDetail":"low"}""")
                                .RootElement.Clone(),
                            ["azure"] = JsonDocument
                                .Parse("""{"promptCacheBreakpoint":{"mode":"explicit"}}""")
                                .RootElement.Clone(),
                        },
                    },
                    FileContentPart.FromProviderReference(
                        "image/png",
                        new Dictionary<string, string> { ["azure"] = "assistant-img-1" },
                        providerOptions: Options("""{"openai":{"imageDetail":"high"}}""")
                    )
                ),
                new ToolModelMessage(
                    "call_1",
                    "screenshot",
                    new UserContentPart[]
                    {
                        new FileContentPart("image/png", "https://example.com/tool.png", null, null)
                        {
                            ProviderOptions = Options("""{"openai":{"imageDetail":"low"}}"""),
                        },
                    }
                ),
            },
            providerOptionsName: "azure"
        );

        AssertInput(
            """
            [
              {"role":"user","content":[
                {"type":"input_image","image_url":"https://example.com/a.png","detail":"low","prompt_cache_breakpoint":{"mode":"explicit"}},
                {"type":"input_image","file_id":"assistant-img-1","detail":"high"}
              ]},
              {"type":"function_call_output","call_id":"call_1","output":[
                {"type":"input_image","image_url":"https://example.com/tool.png","detail":"low"}
              ]}
            ]
            """,
            result
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/responses/convert-to-openai-responses-input.test.ts::convertToOpenAIResponsesInput > user messages::should prefer azure.imageDetail over openai.imageDetail when providerOptionsName is azure",
        Coverage = UpstreamCoverage.Covered,
        Commit = "293c9208ba0681fe017cd6cd22b2469b6dc8fa6a"
    )]
    public void Should_prefer_azure_imageDetail_over_openai_imageDetail_when_providerOptionsName_is_azure()
    {
        var result = ConvertPrompt(
            new ModelMessage[]
            {
                User(
                    new FileContentPart("image/png", "https://example.com/a.png", null, null)
                    {
                        ProviderOptions = new Dictionary<string, JsonElement>
                        {
                            ["openai"] = JsonDocument
                                .Parse("""{"imageDetail":"high"}""")
                                .RootElement.Clone(),
                            ["azure"] = JsonDocument
                                .Parse("""{"imageDetail":"low"}""")
                                .RootElement.Clone(),
                        },
                    }
                ),
            },
            providerOptionsName: "azure"
        );

        AssertInput(
            """[{"role":"user","content":[{"type":"input_image","image_url":"https://example.com/a.png","detail":"low"}]}]""",
            result
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/responses/convert-to-openai-responses-input.test.ts::convertToOpenAIResponsesInput > user messages::should not fall back to openai.imageDetail for non-azure custom providerOptionsName",
        Coverage = UpstreamCoverage.Covered,
        Commit = "293c9208ba0681fe017cd6cd22b2469b6dc8fa6a",
        Note = "The undefined detail is an absent property."
    )]
    public void Should_not_fall_back_to_openai_imageDetail_for_non_azure_custom_providerOptionsName()
    {
        var result = ConvertPrompt(
            new ModelMessage[]
            {
                User(
                    new FileContentPart("image/png", "https://example.com/a.png", null, null)
                    {
                        ProviderOptions = Options("""{"openai":{"imageDetail":"low"}}"""),
                    }
                ),
            },
            providerOptionsName: "meta"
        );

        AssertInput(
            """[{"role":"user","content":[{"type":"input_image","image_url":"https://example.com/a.png"}]}]""",
            result
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/responses/convert-to-openai-responses-input.test.ts::convertToOpenAIResponsesInput > user messages::should convert messages with PDF file parts",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_messages_with_PDF_file_parts()
    {
        var result = ConvertPrompt(
            new ModelMessage[]
            {
                User(FileContentPart.FromBase64("application/pdf", "AQIDBAU=", "document.pdf")),
            }
        );

        AssertInput(
            """[{"role":"user","content":[{"type":"input_file","filename":"document.pdf","file_data":"data:application/pdf;base64,AQIDBAU="}]}]""",
            result
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/responses/convert-to-openai-responses-input.test.ts::convertToOpenAIResponsesInput > user messages::should convert messages with PDF file parts using file_id (deprecated)",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_messages_with_PDF_file_parts_using_file_id_deprecated()
    {
        var result = ConvertPrompt(
            new ModelMessage[]
            {
                User(FileContentPart.FromBase64("application/pdf", "file-pdf-12345")),
            },
            fileIdPrefixes: new[] { "file-" }
        );

        AssertInput(
            """[{"role":"user","content":[{"type":"input_file","file_id":"file-pdf-12345"}]}]""",
            result
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/responses/convert-to-openai-responses-input.test.ts::convertToOpenAIResponsesInput > user messages::should convert messages with PDF file parts using provider reference",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_messages_with_PDF_file_parts_using_provider_reference()
    {
        var result = ConvertPrompt(
            new ModelMessage[]
            {
                User(
                    FileContentPart.FromProviderReference(
                        "application/pdf",
                        new Dictionary<string, string> { ["openai"] = "file-pdf-12345" }
                    )
                ),
            }
        );

        AssertInput(
            """[{"role":"user","content":[{"type":"input_file","file_id":"file-pdf-12345"}]}]""",
            result
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/responses/convert-to-openai-responses-input.test.ts::convertToOpenAIResponsesInput > user messages::should use default filename for PDF file parts when not provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_use_default_filename_for_PDF_file_parts_when_not_provided()
    {
        var result = ConvertPrompt(
            new ModelMessage[] { User(FileContentPart.FromBase64("application/pdf", "AQIDBAU=")) }
        );

        AssertInput(
            """[{"role":"user","content":[{"type":"input_file","filename":"part-0.pdf","file_data":"data:application/pdf;base64,AQIDBAU="}]}]""",
            result
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/responses/convert-to-openai-responses-input.test.ts::convertToOpenAIResponsesInput > user messages::should throw error for unsupported file types",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_throw_error_for_unsupported_file_types()
    {
        var error = Assert.Throws<UnsupportedFunctionalityException>(() =>
            ConvertPrompt(
                new ModelMessage[] { User(FileContentPart.FromBase64("text/plain", "AQIDBAU=")) }
            )
        );

        Assert.Contains("file part media type text/plain", error.Message);
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/responses/convert-to-openai-responses-input.test.ts::convertToOpenAIResponsesInput > user messages::should pass through unsupported file types when enabled",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_pass_through_unsupported_file_types_when_enabled()
    {
        var base64Data = "bmFtZSxyb2xlCkFkYSxlbmdpbmVlcgo=";

        var result = ConvertPrompt(
            new ModelMessage[]
            {
                User(FileContentPart.FromBase64("text/csv", base64Data, "names.csv")),
            },
            passThroughUnsupportedFiles: true
        );

        AssertInput(
            "[{\"role\":\"user\",\"content\":[{\"type\":\"input_file\",\"filename\":\"names.csv\",\"file_data\":\"data:text/csv;base64,"
                + base64Data
                + "\"}]}]",
            result
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/responses/convert-to-openai-responses-input.test.ts::convertToOpenAIResponsesInput > user messages::should convert PDF file parts with URL to input_file with file_url",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_PDF_file_parts_with_URL_to_input_file_with_file_url()
    {
        var result = ConvertPrompt(
            new ModelMessage[]
            {
                User(
                    new FileContentPart(
                        "application/pdf",
                        "https://example.com/document.pdf",
                        null,
                        null
                    )
                ),
            }
        );

        AssertInput(
            """[{"role":"user","content":[{"type":"input_file","file_url":"https://example.com/document.pdf"}]}]""",
            result
        );
    }
}
