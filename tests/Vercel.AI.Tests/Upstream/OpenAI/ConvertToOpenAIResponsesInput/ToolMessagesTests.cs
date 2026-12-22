// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.OpenAI;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.ConvertToOpenAIResponsesInput.ConvertToOpenAIResponsesInputSupport;

namespace Vercel.AI.Tests.ConvertToOpenAIResponsesInput;

/// <summary>Port of <c>convert-to-openai-responses-input.test.ts</c> &gt; <c>convertToOpenAIResponsesInput &gt; tool messages</c>.</summary>
public sealed class ToolMessagesTests
{
    private static readonly JsonElement Breakpoint = JsonDocument
        .Parse("{\"openai\":{\"promptCacheBreakpoint\":{\"mode\":\"explicit\"}}}")
        .RootElement;

    [Fact]
    [UpstreamTest(
        "packages/openai/src/responses/convert-to-openai-responses-input.test.ts::convertToOpenAIResponsesInput > tool messages::should preserve prompt cache breakpoints on scalar tool results",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_preserve_prompt_cache_breakpoints_on_scalar_tool_results()
    {
        var scalarOutputs = ScalarOutputs.Cases;
        var messages = new List<ModelMessage>();
        var expected = new JsonArray();
        for (var outputIndex = 0; outputIndex < scalarOutputs.Length; outputIndex++)
        {
            var (type, value, expectedText) = scalarOutputs[outputIndex];
            foreach (var placement in new[] { "output", "tool-result" })
            {
                var id = "call_" + outputIndex + "_" + placement;
                messages.Add(
                    new ToolModelMessage(
                        id,
                        "lookup",
                        value,
                        isError: false,
                        outputType: type,
                        providerMetadata: placement == "tool-result" ? Breakpoint : null
                    )
                    {
                        OutputProviderOptions =
                            placement == "output" ? OperationJson.ToDictionary(Breakpoint) : null,
                    }
                );
                expected.Add(
                    new JsonObject
                    {
                        ["type"] = "function_call_output",
                        ["call_id"] = id,
                        ["output"] = new JsonArray(
                            new JsonObject
                            {
                                ["type"] = "input_text",
                                ["text"] = expectedText,
                                ["prompt_cache_breakpoint"] = new JsonObject
                                {
                                    ["mode"] = "explicit",
                                },
                            }
                        ),
                    }
                );
            }
        }

        var result = OpenAIResponsesLanguageModel.ConvertInput(
            messages,
            "system",
            false,
            null,
            "openai",
            false,
            true
        );

        Assert.True(JsonNode.DeepEquals(expected, result.Input), result.Input.ToJsonString());
        Assert.Empty(result.Warnings);
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/responses/convert-to-openai-responses-input.test.ts::convertToOpenAIResponsesInput > tool messages::should JSON-encode text outputs only for tools with an output schema",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_JSON_encode_text_outputs_only_for_tools_with_an_output_schema()
    {
        var result = OpenAIResponsesLanguageModel.ConvertInput(
            new ModelMessage[]
            {
                new ToolModelMessage(
                    "call_text",
                    "search",
                    "The weather is sunny",
                    isError: false,
                    outputType: "text"
                ),
                new ToolModelMessage(
                    "call_error",
                    "search",
                    "Error: boom",
                    isError: true,
                    outputType: "error-text"
                ),
                new ToolModelMessage(
                    "call_denied",
                    "search",
                    "User denied the tool execution",
                    isError: true,
                    outputType: "execution-denied"
                ),
                new ToolModelMessage(
                    "call_without_schema",
                    "lookup",
                    "Error: unchanged",
                    isError: true,
                    outputType: "error-text"
                ),
                new ToolModelMessage(
                    "call_schema_breakpoint",
                    "search",
                    "Structured output",
                    isError: false,
                    outputType: "text"
                )
                {
                    OutputProviderOptions = OperationJson.ToDictionary(Breakpoint),
                },
            },
            "system",
            false,
            null,
            "openai",
            false,
            true,
            outputSchemaToolNames: new HashSet<string> { "search" }
        );

        var expected = new JsonArray(
            new JsonObject
            {
                ["type"] = "function_call_output",
                ["call_id"] = "call_text",
                ["output"] = "\"The weather is sunny\"",
            },
            new JsonObject
            {
                ["type"] = "function_call_output",
                ["call_id"] = "call_error",
                ["output"] = "{\"error\":\"Error: boom\"}",
            },
            new JsonObject
            {
                ["type"] = "function_call_output",
                ["call_id"] = "call_denied",
                ["output"] = "\"User denied the tool execution\"",
            },
            new JsonObject
            {
                ["type"] = "function_call_output",
                ["call_id"] = "call_without_schema",
                ["output"] = "{\"error\":\"Error: unchanged\"}",
            },
            new JsonObject
            {
                ["type"] = "function_call_output",
                ["call_id"] = "call_schema_breakpoint",
                ["output"] = new JsonArray(
                    new JsonObject
                    {
                        ["type"] = "input_text",
                        ["text"] = "\"Structured output\"",
                        ["prompt_cache_breakpoint"] = new JsonObject { ["mode"] = "explicit" },
                    }
                ),
            }
        );
        Assert.True(JsonNode.DeepEquals(expected, result.Input), result.Input.ToJsonString());
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/responses/convert-to-openai-responses-input.test.ts::convertToOpenAIResponsesInput > tool messages::should reject execution-denied programmatic tool results",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_reject_execution_denied_programmatic_tool_results()
    {
        var call = new GeneratedToolCall("call_denied_123", "search", """{"query":"test"}""");
        var assistant = new AssistantModelMessage(
            new AssistantContentPart[]
            {
                new AssistantToolCallPart(
                    call,
                    new Dictionary<string, JsonElement>
                    {
                        ["openai"] = JsonDocument
                            .Parse(
                                """{"caller":{"type":"program","callerId":"program_call_123"}}"""
                            )
                            .RootElement,
                    }
                ),
            }
        );
        var denied = new ToolModelMessage(
            "call_denied_123",
            "search",
            "User denied the tool execution",
            false,
            "execution-denied"
        );

        Assert.Throws<UnsupportedFunctionalityException>(() =>
            OpenAIResponsesLanguageModel.ConvertInput(
                new ModelMessage[] { assistant, denied },
                "system",
                false,
                null,
                "openai",
                false,
                true
            )
        );
    }

    private const string P =
        "packages/openai/src/responses/convert-to-openai-responses-input.test.ts::convertToOpenAIResponsesInput > tool messages::";

    private static OpenAIResponsesLanguageModel.ResponsesInput ConvertContent(
        params UserContentPart[] content
    ) =>
        ConvertInput(
            new ModelMessage[] { new ToolModelMessage("call_123", "search", content) },
            store: true
        );

    [Fact]
    [UpstreamTest(
        P + "should convert single tool result part with json value",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_single_tool_result_part_with_json_value()
    {
        var result = ConvertInput(
            new ModelMessage[]
            {
                new ToolModelMessage(
                    "call_123",
                    "search",
                    "{\"temperature\":\"72°F\",\"condition\":\"Sunny\"}",
                    isError: false,
                    outputType: "json"
                ),
            },
            store: true
        );

        AssertInput(
            """
            [{
              "call_id": "call_123",
              "output": "{\"temperature\":\"72°F\",\"condition\":\"Sunny\"}",
              "type": "function_call_output"
            }]
            """,
            result.Input
        );
    }

    [Fact]
    [UpstreamTest(
        P + "should convert single tool result part with text value",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_single_tool_result_part_with_text_value()
    {
        var result = ConvertInput(
            new ModelMessage[]
            {
                new ToolModelMessage(
                    "call_123",
                    "search",
                    "The weather in San Francisco is 72°F",
                    isError: false,
                    outputType: "text"
                ),
            },
            store: true
        );

        AssertInput(
            """
            [{
              "call_id": "call_123",
              "output": "The weather in San Francisco is 72°F",
              "type": "function_call_output"
            }]
            """,
            result.Input
        );
    }

    [Fact]
    [UpstreamTest(
        P + "should convert execution-denied tool result to function_call_output",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_execution_denied_tool_result_to_function_call_output()
    {
        var result = ConvertInput(
            new ModelMessage[]
            {
                new ToolModelMessage(
                    "call_denied_123",
                    "search",
                    "User denied the tool execution",
                    false,
                    "execution-denied"
                ),
            },
            store: true
        );

        AssertInput(
            """
            [{
              "type": "function_call_output",
              "call_id": "call_denied_123",
              "output": "User denied the tool execution"
            }]
            """,
            result.Input
        );
    }

    [Fact]
    [UpstreamTest(
        P + "should convert single tool result part with multipart that contains text",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_single_tool_result_part_with_multipart_that_contains_text()
    {
        var result = ConvertContent(new TextContentPart("The weather in San Francisco is 72°F"));

        AssertInput(
            """
            [{
              "call_id": "call_123",
              "output": [{ "text": "The weather in San Francisco is 72°F", "type": "input_text" }],
              "type": "function_call_output"
            }]
            """,
            result.Input
        );
    }

    [Fact]
    [UpstreamTest(
        P + "should convert single tool result part with multipart that contains image",
        Coverage = UpstreamCoverage.Covered,
        Note = "The port's inline file data is bytes, so the expected data URL holds the base64 of those bytes. The undefined detail is an absent property."
    )]
    public void Should_convert_single_tool_result_part_with_multipart_that_contains_image()
    {
        var result = ConvertContent(
            new FileContentPart("image/png", null, new byte[] { 1, 2, 3, 4, 5 }, null)
        );

        AssertInput(
            """
            [{
              "call_id": "call_123",
              "output": [{ "image_url": "data:image/png;base64,AQIDBAU=", "type": "input_image" }],
              "type": "function_call_output"
            }]
            """,
            result.Input
        );
    }

    [Fact]
    [UpstreamTest(
        P + "should forward openai.imageDetail providerOptions on tool-result image (data)",
        Coverage = UpstreamCoverage.Covered,
        Note = "The port's inline file data is bytes, so the expected data URL holds the base64 of those bytes."
    )]
    public void Should_forward_openai_imageDetail_providerOptions_on_tool_result_image_data()
    {
        var result = ConvertInput(
            new ModelMessage[]
            {
                new ToolModelMessage(
                    "call_123",
                    "view_image",
                    new UserContentPart[]
                    {
                        new FileContentPart("image/png", null, new byte[] { 1, 2, 3, 4, 5 }, null)
                        {
                            ProviderOptions = Options("openai", """{"imageDetail":"original"}"""),
                        },
                    }
                ),
            },
            store: true
        );

        AssertInput(
            """
            [{
              "call_id": "call_123",
              "output": [{
                "detail": "original",
                "image_url": "data:image/png;base64,AQIDBAU=",
                "type": "input_image"
              }],
              "type": "function_call_output"
            }]
            """,
            result.Input
        );
    }

    [Fact]
    [UpstreamTest(
        P + "should forward openai.imageDetail providerOptions on tool-result image (url)",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_forward_openai_imageDetail_providerOptions_on_tool_result_image_url()
    {
        var result = ConvertInput(
            new ModelMessage[]
            {
                new ToolModelMessage(
                    "call_123",
                    "view_image",
                    new UserContentPart[]
                    {
                        new FileContentPart("image/png", "https://example.com/x.png", null, null)
                        {
                            ProviderOptions = Options("openai", """{"imageDetail":"high"}"""),
                        },
                    }
                ),
            },
            store: true
        );

        AssertInput(
            """
            [{
              "call_id": "call_123",
              "output": [{ "detail": "high", "image_url": "https://example.com/x.png", "type": "input_image" }],
              "type": "function_call_output"
            }]
            """,
            result.Input
        );
    }

    [Fact]
    [UpstreamTest(
        P + "should convert single tool result part with multipart that contains image URL",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_single_tool_result_part_with_multipart_that_contains_image_URL()
    {
        var result = ConvertInput(
            new ModelMessage[]
            {
                new ToolModelMessage(
                    "call_123",
                    "screenshot",
                    new UserContentPart[]
                    {
                        new FileContentPart(
                            "image/png",
                            "https://example.com/screenshot.png",
                            null,
                            null
                        ),
                    }
                ),
            },
            store: true
        );

        AssertInput(
            """
            [{
              "call_id": "call_123",
              "output": [{ "image_url": "https://example.com/screenshot.png", "type": "input_image" }],
              "type": "function_call_output"
            }]
            """,
            result.Input
        );
    }

    [Fact]
    [UpstreamTest(
        P + "should convert provider references in tool result content",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_provider_references_in_tool_result_content()
    {
        var result = ConvertContent(
            new TextContentPart("Referenced files:"),
            FileContentPart.FromProviderReference(
                "application/pdf",
                new Dictionary<string, string> { ["openai"] = "file-pdf-123" },
                providerOptions: Options(
                    "openai",
                    """{"promptCacheBreakpoint":{"mode":"explicit"}}"""
                )
            ),
            FileContentPart.FromProviderReference(
                "image/png",
                new Dictionary<string, string> { ["openai"] = "file-image-123" },
                providerOptions: Options(
                    "openai",
                    """{"imageDetail":"high","promptCacheBreakpoint":{"mode":"explicit"}}"""
                )
            )
        );

        AssertInput(
            """
            [{
              "type": "function_call_output",
              "call_id": "call_123",
              "output": [
                { "type": "input_text", "text": "Referenced files:" },
                {
                  "type": "input_file",
                  "file_id": "file-pdf-123",
                  "prompt_cache_breakpoint": { "mode": "explicit" }
                },
                {
                  "type": "input_image",
                  "file_id": "file-image-123",
                  "detail": "high",
                  "prompt_cache_breakpoint": { "mode": "explicit" }
                }
              ]
            }]
            """,
            result.Input
        );
        Assert.Empty(result.Warnings);
    }

    [Fact]
    [UpstreamTest(
        P + "should convert single tool result part with multipart that contains file (PDF)",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_single_tool_result_part_with_multipart_that_contains_file_PDF()
    {
        var result = ConvertContent(
            new FileContentPart(
                "application/pdf",
                null,
                new byte[] { 1, 2, 3, 4, 5 },
                "document.pdf"
            )
        );

        AssertInput(
            """
            [{
              "call_id": "call_123",
              "output": [{
                "file_data": "data:application/pdf;base64,AQIDBAU=",
                "filename": "document.pdf",
                "type": "input_file"
              }],
              "type": "function_call_output"
            }]
            """,
            result.Input
        );
    }

    [Fact]
    [UpstreamTest(
        P + "should convert single tool result part with multipart that contains file-url",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_single_tool_result_part_with_multipart_that_contains_file_url()
    {
        var result = ConvertContent(
            new FileContentPart("application/pdf", "https://example.com/document.pdf", null, null)
        );

        AssertInput(
            """
            [{
              "call_id": "call_123",
              "output": [{ "file_url": "https://example.com/document.pdf", "type": "input_file" }],
              "type": "function_call_output"
            }]
            """,
            result.Input
        );
        Assert.Empty(result.Warnings);
    }

    [Fact]
    [UpstreamTest(
        P
            + "should convert single tool result part with multipart with mixed content including file-url",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_single_tool_result_part_with_multipart_with_mixed_content_including_file_url()
    {
        var result = ConvertContent(
            new TextContentPart("Here is the file you asked for:"),
            new FileContentPart("application/pdf", "https://example.com/test.pdf", null, null)
        );

        AssertInput(
            """
            [{
              "call_id": "call_123",
              "output": [
                { "text": "Here is the file you asked for:", "type": "input_text" },
                { "file_url": "https://example.com/test.pdf", "type": "input_file" }
              ],
              "type": "function_call_output"
            }]
            """,
            result.Input
        );
        Assert.Empty(result.Warnings);
    }

    [Fact]
    [UpstreamTest(
        P
            + "should convert single tool result part with multipart with mixed content (text, image, file)",
        Coverage = UpstreamCoverage.Covered,
        Note = "The port's inline file data is bytes, so the expected data URL holds the base64 of those bytes."
    )]
    public void Should_convert_single_tool_result_part_with_multipart_with_mixed_content_text_image_file()
    {
        var result = ConvertContent(
            new TextContentPart("The weather in San Francisco is 72°F"),
            new FileContentPart("image/png", null, new byte[] { 1, 2, 3 }, null),
            new FileContentPart("application/pdf", null, new byte[] { 1, 2, 3, 4, 5 }, null)
        );

        AssertInput(
            """
            [{
              "call_id": "call_123",
              "output": [
                { "text": "The weather in San Francisco is 72°F", "type": "input_text" },
                { "image_url": "data:image/png;base64,AQID", "type": "input_image" },
                {
                  "file_data": "data:application/pdf;base64,AQIDBAU=",
                  "filename": "data",
                  "type": "input_file"
                }
              ],
              "type": "function_call_output"
            }]
            """,
            result.Input
        );
    }

    [Fact]
    [UpstreamTest(
        P + "should convert multiple tool result parts in a single message",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_convert_multiple_tool_result_parts_in_a_single_message()
    {
        var result = ConvertInput(
            new ModelMessage[]
            {
                new ToolModelMessage(
                    new[]
                    {
                        new ToolModelMessage(
                            "call_123",
                            "search",
                            "{\"temperature\":\"72°F\",\"condition\":\"Sunny\"}",
                            isError: false,
                            outputType: "json"
                        ),
                        new ToolModelMessage(
                            "call_456",
                            "calculator",
                            "4",
                            isError: false,
                            outputType: "json"
                        ),
                    }
                ),
            },
            store: true
        );

        AssertInput(
            """
            [
              {
                "type": "function_call_output",
                "call_id": "call_123",
                "output": "{\"temperature\":\"72°F\",\"condition\":\"Sunny\"}"
              },
              { "type": "function_call_output", "call_id": "call_456", "output": "4" }
            ]
            """,
            result.Input
        );
    }
}

internal static class ScalarOutputs
{
    // Output type, output value, and the text the request carries.
    public static readonly (string Type, string Value, string ExpectedText)[] Cases =
    {
        ("text", "stable tool output", "stable tool output"),
        ("json", "{\"stable\":true}", "{\"stable\":true}"),
        ("error-text", "tool error", "{\"error\":\"tool error\"}"),
        ("error-json", "{\"error\":\"boom\"}", "{\"error\":{\"error\":\"boom\"}}"),
        ("execution-denied", "execution denied", "execution denied"),
    };
}
