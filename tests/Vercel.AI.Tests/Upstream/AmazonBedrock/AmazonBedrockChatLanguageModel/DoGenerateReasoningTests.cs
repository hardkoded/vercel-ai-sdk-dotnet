// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.Upstream.AmazonBedrock.AmazonBedrockChatLanguageModel.DoGenerateTests;

namespace Vercel.AI.Tests.Upstream.AmazonBedrock.AmazonBedrockChatLanguageModel;

public sealed class DoGenerateReasoningTests
{
    private const string Prefix =
        "packages/amazon-bedrock/src/amazon-bedrock-chat-language-model.test.ts::doGenerate > reasoning::";

    [Fact]
    [UpstreamTest(
        Prefix + "should extract reasoning and text response",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_extract_reasoning_and_text_response()
    {
        var response = await File.ReadAllTextAsync(
            Path.Combine(AppContext.BaseDirectory, "Fixtures", "amazon-bedrock-reasoning.json")
        );
        var handler = new BedrockRecordingHandler(response);
        var result = await GenerateWithId(response, recorder: handler);

        Assert.Equal(2, result.Content.Count);
        var reasoning = Assert.IsType<GeneratedReasoning>(result.Content[0]);
        Assert.Equal(
            "Let me count the r's in \"strawberry\":\n\ns-t-r-a-w-b-e-r-r-y\n\nThere are 3 r's.",
            reasoning.Text
        );
        var signature = JsonDocument
            .Parse(response)
            .RootElement.GetProperty("output")
            .GetProperty("message")
            .GetProperty("content")[0]
            .GetProperty("reasoningContent")
            .GetProperty("reasoningText")
            .GetProperty("signature")
            .GetString();
        Assert.Equal(
            signature,
            reasoning
                .ProviderMetadata!.Value.GetProperty("amazonBedrock")
                .GetProperty("signature")
                .GetString()
        );
        Assert.Equal(
            signature,
            reasoning
                .ProviderMetadata!.Value.GetProperty("bedrock")
                .GetProperty("signature")
                .GetString()
        );
        Assert.Equal(
            "There are **3** r's in \"strawberry\":\n\n1. st**r**awbe**r****r**y",
            Assert.IsType<GeneratedText>(result.Content[1]).Text
        );
        Assert.Equal(FinishReason.Stop, result.FinishReason);
        Assert.Equal("end_turn", result.RawFinishReason);
        AssertEqual(
            "{\"amazonBedrock\":{\"stopSequence\":null,\"usage\":{\"cacheWriteInputTokens\":0}},\"bedrock\":{\"stopSequence\":null,\"usage\":{\"cacheWriteInputTokens\":0}}}",
            result.ProviderMetadata!.Value
        );
        Assert.Equal(51, result.Usage.InputTokens);
        Assert.Equal(51, result.Usage.NoCacheInputTokens);
        Assert.Equal(0, result.Usage.CacheReadTokens);
        Assert.Equal(0, result.Usage.CacheWriteTokens);
        Assert.Equal(78, result.Usage.OutputTokens);
        Assert.Equal(78, result.Usage.TextTokens);
        Assert.Empty(result.Warnings);
        using var request = JsonDocument.Parse(handler.Body);
        AssertEqual(
            "{\"messages\":[{\"role\":\"user\",\"content\":[{\"text\":\"Hello\"}]}],\"system\":[{\"text\":\"System Prompt\"}],\"additionalModelResponseFieldPaths\":[\"/delta/stop_sequence\"]}",
            request.RootElement
        );
    }
}
