// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.HuggingFace;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream;

namespace Vercel.AI.Tests;

/// <summary>Helpers shared by the tests ported from the split <c>HuggingFace</c> classes.</summary>
internal static class HuggingFaceTestSupport
{
    internal const string Model =
        "packages/huggingface/src/responses/huggingface-responses-language-model.test.ts::HuggingFaceResponsesLanguageModel > ";
    internal const string BasicText =
        "packages/huggingface/src/responses/huggingface-responses-language-model.test.ts::HuggingFaceResponsesLanguageModel > doGenerate > basic text response::";

    internal static async Task AssertImageUrl(string mediaType, string expected)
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
                                new FileContentPart(
                                    mediaType,
                                    null,
                                    Convert.FromBase64String("iVBORw0KGgo="),
                                    null
                                ),
                            }
                        ),
                    },
                },
                CancellationToken.None
            );
        var part = JsonNode.Parse(capture.Requests[0].Body)!["input"]![0]!["content"]![0]!;
        Assert.Equal("input_image", part["type"]!.GetValue<string>());
        Assert.Equal(expected, part["image_url"]!.GetValue<string>());
    }

    internal static void AssertText(GeneratedContent content, string text, string itemId)
    {
        var part = Assert.IsType<HuggingFaceText>(content);
        Assert.Equal(text, part.Text);
        JsonAssert.Equal(
            part.ProviderMetadata!.Value,
            "{\"huggingface\":{\"itemId\":\"" + itemId + "\"}}"
        );
    }

    internal static void AssertSource(GeneratedContent content, string id, string url, string title)
    {
        var source = Assert.IsType<GeneratedSource>(content);
        Assert.Equal(id, source.Id);
        Assert.Equal(url, source.Url);
        Assert.Equal(title, source.Title);
    }

    internal static void AssertToolResult(
        GeneratedContent content,
        string toolCallId,
        string toolName,
        string result
    )
    {
        var part = Assert.IsType<GeneratedToolResult>(content);
        Assert.Equal(toolCallId, part.ToolCallId);
        Assert.Equal(toolName, part.ToolName);
        JsonAssert.Equal(JsonNode.Parse(part.ResultJson), result);
    }

    internal static void AssertMetadata(LanguageModelStreamPart part, string id, string modelId)
    {
        var metadata = Assert.IsType<ResponseMetadataStreamPart>(part);
        Assert.Equal(id, metadata.Id);
        Assert.Equal(modelId, metadata.ModelId);
        Assert.Equal(
            DateTimeOffset.Parse(
                "2025-03-06T13:50:19Z",
                System.Globalization.CultureInfo.InvariantCulture
            ),
            metadata.Timestamp
        );
    }

    internal static void AssertTextStart(LanguageModelStreamPart part, string id)
    {
        var start = Assert.IsType<TextStartStreamPart>(part);
        Assert.Equal(id, start.Id);
        JsonAssert.Equal(
            start.ProviderMetadata!.Value,
            "{\"huggingface\":{\"itemId\":\"" + id + "\"}}"
        );
    }

    internal static void AssertFinish(
        LanguageModelStreamPart part,
        string responseId,
        int input,
        int output,
        string raw
    )
    {
        var finish = Assert.IsType<FinishStreamPart>(part);
        Assert.Equal(FinishReason.Stop, finish.FinishReason);
        Assert.Null(finish.RawFinishReason);
        JsonAssert.Equal(
            finish.ProviderMetadata!.Value,
            "{\"huggingface\":{\"responseId\":\"" + responseId + "\"}}"
        );
        Assert.Equal(input, finish.Usage.InputTokens);
        Assert.Equal(output, finish.Usage.OutputTokens);
        Assert.Equal(input, finish.Usage.NoCacheInputTokens);
        Assert.Equal(0, finish.Usage.CacheReadTokens);
        Assert.Null(finish.Usage.CacheWriteTokens);
        Assert.Equal(0, finish.Usage.ReasoningTokens);
        Assert.Equal(output, finish.Usage.TextTokens);
        JsonAssert.Equal(finish.Usage.Raw!.Value, raw);
    }

    internal static async Task<List<LanguageModelStreamPart>> Stream(params string[] events)
    {
        var capture = new RequestCaptureHandler
        {
            MediaType = "text/event-stream",
            ResponseBody = ChatTestSupport.Sse(events),
        };
        return await ChatTestSupport.Read(
            (
                await Responses(capture)
                    .DoStreamAsync(ChatTestSupport.Prompt(), CancellationToken.None)
            )
        );
    }

    internal static async Task<LanguageModelGenerateResult> Generate(string body)
    {
        var capture = new RequestCaptureHandler { ResponseBody = body };
        return await Responses(capture)
            .DoGenerateAsync(ChatTestSupport.Prompt(), CancellationToken.None);
    }

    internal static HuggingFaceResponsesLanguageModel Responses(
        RequestCaptureHandler capture,
        string modelId = "deepseek-ai/DeepSeek-V3-0324"
    )
    {
        var ids = 0;
        var provider = HuggingFaceProvider.Create(
            new OpenAICompatibleOptions { ApiKey = "APIKEY" },
            capture
        );
        return new HuggingFaceResponsesLanguageModel(provider, modelId, () =>
            "id-" + ids++.ToString(System.Globalization.CultureInfo.InvariantCulture)
        );
    }
}
