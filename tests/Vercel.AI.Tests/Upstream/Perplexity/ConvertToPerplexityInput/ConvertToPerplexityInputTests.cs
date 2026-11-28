// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Operations;
using Vercel.AI.Perplexity;
using Vercel.AI.Provider;

namespace Vercel.AI.Tests.Upstream.Perplexity.ConvertToPerplexityInput;

/// <summary>Port of <c>convert-to-perplexity-input.test.ts</c>.</summary>
public sealed class ConvertToPerplexityInputTests
{
    private const string Prefix =
        "packages/perplexity/src/convert-to-perplexity-input.test.ts::convertToPerplexityInput::";

    [Fact]
    [UpstreamTest(
        Prefix + "converts system and text messages to Agent API input items",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Converts_system_and_text_messages_to_Agent_API_input_items()
    {
        var result = PerplexityInput.ConvertToPerplexityInput(
            new ModelMessage[]
            {
                new SystemModelMessage("Be concise."),
                new UserModelMessage(
                    new UserContentPart[]
                    {
                        new TextContentPart("Hello "),
                        new TextContentPart("world"),
                    }
                ),
                new AssistantModelMessage("Hello!", null, null),
            }
        );

        JsonAssert.Equal(
            result.Input,
            """
            [
              { "type": "message", "role": "system", "content": "Be concise." },
              { "type": "message", "role": "user", "content": "Hello world" },
              { "type": "message", "role": "assistant", "content": "Hello!" }
            ]
            """
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "converts image URLs and inline image data",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Converts_image_URLs_and_inline_image_data()
    {
        var result = PerplexityInput.ConvertToPerplexityInput(
            new ModelMessage[]
            {
                new UserModelMessage(
                    new UserContentPart[]
                    {
                        new TextContentPart("Describe these images"),
                        new FileContentPart(
                            "image/png",
                            "https://example.com/image.png",
                            null,
                            null
                        ),
                        new FileContentPart("image/png", null, new byte[] { 0, 1, 2, 3 }, null),
                    }
                ),
            }
        );

        JsonAssert.Equal(
            result.Input,
            """
            [
              {
                "type": "message",
                "role": "user",
                "content": [
                  { "type": "input_text", "text": "Describe these images" },
                  { "type": "input_image", "image_url": "https://example.com/image.png" },
                  { "type": "input_image", "image_url": "data:image/png;base64,AAECAw==" }
                ]
              }
            ]
            """
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "converts function calls and tool results for multi-turn input",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Converts_function_calls_and_tool_results_for_multi_turn_input()
    {
        var call = new GeneratedToolCall(
            "call-1",
            "weather",
            "{\"city\":\"San Francisco\"}",
            Parse("{\"perplexity\":{\"thoughtSignature\":\"signature-1\"}}")
        );

        var result = PerplexityInput.ConvertToPerplexityInput(
            new ModelMessage[]
            {
                new AssistantModelMessage(null, new[] { call }, null),
                new ToolModelMessage("call-1", "weather", "{\"temperature\":18}", false),
            }
        );

        JsonAssert.Equal(
            result.Input,
            """
            [
              {
                "type": "function_call",
                "call_id": "call-1",
                "name": "weather",
                "arguments": "{\"city\":\"San Francisco\"}",
                "thought_signature": "signature-1"
              },
              {
                "type": "function_call_output",
                "call_id": "call-1",
                "name": "weather",
                "output": "{\"temperature\":18}"
              }
            ]
            """
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "omits null thought signatures from multi-turn input",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Omits_null_thought_signatures_from_multi_turn_input()
    {
        var call = new GeneratedToolCall(
            "call-1",
            "weather",
            "{\"city\":\"San Francisco\"}",
            Parse("{\"perplexity\":{\"thoughtSignature\":null}}")
        );

        var result = PerplexityInput.ConvertToPerplexityInput(
            new ModelMessage[] { new AssistantModelMessage(null, new[] { call }, null) }
        );

        JsonAssert.Equal(
            result.Input,
            """
            [
              {
                "type": "function_call",
                "call_id": "call-1",
                "name": "weather",
                "arguments": "{\"city\":\"San Francisco\"}"
              }
            ]
            """
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "warns when reasoning prompt parts cannot be replayed",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Warns_when_reasoning_prompt_parts_cannot_be_replayed()
    {
        var result = PerplexityInput.ConvertToPerplexityInput(
            new ModelMessage[] { new AssistantModelMessage(null, null, "private reasoning") }
        );

        var warning = Assert.Single(result.Warnings);
        Assert.Equal("unsupported", warning.Type);
        Assert.Equal("reasoning content in prompt", warning.Message);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "rejects PDFs because the Agent API only supports image input",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Rejects_PDFs_because_the_Agent_API_only_supports_image_input()
    {
        Assert.Throws<UnsupportedFunctionalityException>(() =>
            PerplexityInput.ConvertToPerplexityInput(
                new ModelMessage[]
                {
                    new UserModelMessage(
                        new UserContentPart[]
                        {
                            new FileContentPart(
                                "application/pdf",
                                null,
                                new byte[] { 0x25, 0x50, 0x44, 0x46 },
                                null
                            ),
                        }
                    ),
                }
            )
        );
    }

    private static JsonElement Parse(string json)
    {
        using var document = JsonDocument.Parse(json);
        return document.RootElement.Clone();
    }
}
