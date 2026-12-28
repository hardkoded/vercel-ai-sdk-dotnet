// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.HuggingFace;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream;
using static Vercel.AI.Tests.HuggingFaceTestSupport;

namespace Vercel.AI.Tests.HuggingFaceResponsesLanguageModelTests;

/// <summary>Port of <c>huggingface-responses-language-model.test.ts</c> &gt; <c>HuggingFaceResponsesLanguageModel</c> &gt; <c>message conversion</c>.</summary>
public sealed class MessageConversionTests
{
    [Fact]
    [UpstreamTest(
        "packages/huggingface/src/responses/huggingface-responses-language-model.test.ts::HuggingFaceResponsesLanguageModel > message conversion::should convert user messages with images",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task User_images_are_sent_as_input_image()
    {
        var capture = new RequestCaptureHandler();
        await Responses(capture)
            .DoGenerateAsync(
                new LanguageModelCallOptions
                {
                    Prompt = new ModelMessage[]
                    {
                        new UserModelMessage(
                            new UserContentPart[]
                            {
                                new TextContentPart("What do you see?"),
                                new FileContentPart(
                                    "image/jpeg",
                                    null,
                                    Convert.FromBase64String("AQIDBA=="),
                                    null
                                ),
                            }
                        ),
                    },
                },
                CancellationToken.None
            );
        var content = JsonNode.Parse(capture.Requests[0].Body)!["input"]![0]!["content"]!;
        Assert.Equal("input_text", content[0]!["type"]!.GetValue<string>());
        Assert.Equal("What do you see?", content[0]!["text"]!.GetValue<string>());
        Assert.Equal("input_image", content[1]!["type"]!.GetValue<string>());
        Assert.Equal(
            "data:image/jpeg;base64,AQIDBA==",
            content[1]!["image_url"]!.GetValue<string>()
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/huggingface/src/responses/huggingface-responses-language-model.test.ts::HuggingFaceResponsesLanguageModel > message conversion::should throw for file parts with provider references",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Provider_file_references_are_rejected()
    {
        var capture = new RequestCaptureHandler();
        var error = await Assert.ThrowsAsync<AiSdkException>(() =>
            Responses(capture, "Qwen/Qwen2.5-VL-32B-Instruct")
                .DoGenerateAsync(
                    new LanguageModelCallOptions
                    {
                        Prompt = new ModelMessage[]
                        {
                            new UserModelMessage(
                                new UserContentPart[]
                                {
                                    new FileContentPart("image/jpeg", null, null, null),
                                }
                            ),
                        },
                    },
                    CancellationToken.None
                )
        );
        Assert.Equal(
            "'file parts with provider references' functionality not supported.",
            error.Message
        );
        Assert.Empty(capture.Requests);
    }

    [Fact]
    [UpstreamTest(
        "packages/huggingface/src/responses/huggingface-responses-language-model.test.ts::HuggingFaceResponsesLanguageModel > message conversion::should handle assistant messages",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Assistant_text_is_output_text()
    {
        var capture = new RequestCaptureHandler();
        await Responses(capture)
            .DoGenerateAsync(
                new LanguageModelCallOptions
                {
                    Prompt = new ModelMessage[]
                    {
                        new UserModelMessage("Hello"),
                        new AssistantModelMessage("Hi there!", null, null),
                        new UserModelMessage("How are you?"),
                    },
                },
                CancellationToken.None
            );
        var input = JsonNode.Parse(capture.Requests[0].Body)!["input"]!;
        Assert.Equal("user", input[0]!["role"]!.GetValue<string>());
        Assert.Equal("Hello", input[0]!["content"]![0]!["text"]!.GetValue<string>());
        Assert.Equal("assistant", input[1]!["role"]!.GetValue<string>());
        Assert.Equal("output_text", input[1]!["content"]![0]!["type"]!.GetValue<string>());
        Assert.Equal("Hi there!", input[1]!["content"]![0]!["text"]!.GetValue<string>());
        Assert.Equal("How are you?", input[2]!["content"]![0]!["text"]!.GetValue<string>());
    }

    [Fact]
    [UpstreamTest(
        "packages/huggingface/src/responses/huggingface-responses-language-model.test.ts::HuggingFaceResponsesLanguageModel > message conversion::should warn about unsupported assistant content types",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Assistant_tool_calls_and_reasoning_do_not_warn()
    {
        var capture = new RequestCaptureHandler();
        var result = await Responses(capture)
            .DoGenerateAsync(
                new LanguageModelCallOptions
                {
                    Prompt = new ModelMessage[]
                    {
                        new AssistantModelMessage(
                            new AssistantContentPart[]
                            {
                                new AssistantToolCallPart(
                                    new GeneratedToolCall("test", "test", "{}")
                                ),
                                new AssistantToolResultPart(
                                    "test",
                                    "test",
                                    new ToolModelMessage("test", "test", "\"test\"", false)
                                ),
                                new AssistantReasoningPart("thinking..."),
                            }
                        ),
                    },
                },
                CancellationToken.None
            );
        Assert.Empty(result.Warnings);
        var input = Assert.Single(JsonNode.Parse(capture.Requests[0].Body)!["input"]!.AsArray())!;
        Assert.Equal("thinking...", input["content"]![0]!["text"]!.GetValue<string>());
    }

    [Fact]
    [UpstreamTest(
        "packages/huggingface/src/responses/huggingface-responses-language-model.test.ts::HuggingFaceResponsesLanguageModel > message conversion::should warn about tool messages",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Tool_messages_warn()
    {
        var capture = new RequestCaptureHandler();
        var result = await Responses(capture)
            .DoGenerateAsync(
                new LanguageModelCallOptions
                {
                    Prompt = new ModelMessage[]
                    {
                        new ToolModelMessage("test", "test", "\"test\"", false),
                    },
                },
                CancellationToken.None
            );
        var warning = Assert.Single(result.Warnings);
        Assert.Equal("unsupported", warning.Type);
        Assert.Equal("tool messages", warning.Message);

        // One warning per tool message, as upstream: not one per result or approval response.
        ToolModelMessage Grouped() =>
            new(
                new[]
                {
                    new ToolModelMessage("a", "test", "\"a\"", false),
                    new ToolModelMessage("b", "test", "\"b\"", false),
                }
            )
            {
                ApprovalResponses =
                [
                    new ToolApprovalResponseModelMessage(
                        "approval-1",
                        true,
                        providerExecuted: true
                    ),
                ],
            };

        var grouped = await Responses(new RequestCaptureHandler())
            .DoGenerateAsync(
                new LanguageModelCallOptions
                {
                    Prompt =
                    [
                        Grouped(),
                        new UserModelMessage("next"),
                        new ToolModelMessage([
                            new ToolApprovalResponseModelMessage(
                                "approval-2",
                                true,
                                providerExecuted: true
                            ),
                        ]),
                        new UserModelMessage("next"),
                        // The shape the prompt conversion gives a tool message with an approval response.
                        new ToolApprovalResponseModelMessage("approval-3", true, null, true),
                        Grouped(),
                    ],
                },
                CancellationToken.None
            );
        Assert.Equal(
            ["tool messages", "tool messages", "tool messages"],
            grouped.Warnings.Select(item => item.Message)
        );
    }
}
