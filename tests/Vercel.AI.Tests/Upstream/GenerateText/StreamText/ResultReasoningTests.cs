// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Gateway;
using Vercel.AI.Provider;
using Vercel.AI.Testing;

namespace Vercel.AI.Tests.Upstream.GenerateText.StreamText;

/// <summary>Port of <c>stream-text.test.ts</c> &gt; <c>streamText &gt; result.reasoning</c>.</summary>
public sealed class ResultReasoningTests
{
    [Fact]
    [UpstreamTest(
        "packages/ai/src/generate-text/stream-text.test.ts::streamText > result.reasoning::should contain reasoning from model response",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_contain_reasoning_from_model_response()
    {
        var signature = Metadata("""{"testProvider":{"signature":"1234567890"}}""");
        var redacted = Metadata("""{"testProvider":{"redactedData":"redacted-reasoning-data"}}""");
        var lastSignature = Metadata("""{"testProvider":{"signature":"0987654321"}}""");
        var model = new TestLanguageModel
        {
            StreamParts = new LanguageModelStreamPart[]
            {
                new ReasoningStartStreamPart("1"),
                new ReasoningDeltaStreamPart("1", "I will open the conversation"),
                new ReasoningDeltaStreamPart("1", " with witty banter."),
                new ReasoningDeltaStreamPart("1", "", signature),
                new ReasoningEndStreamPart("1"),
                new ReasoningStartStreamPart("2", redacted),
                new ReasoningEndStreamPart("2"),
                new ReasoningStartStreamPart("3"),
                new ReasoningDeltaStreamPart("3", " Once the user has relaxed,"),
                new ReasoningDeltaStreamPart("3", " I will pry for valuable information."),
                new ReasoningEndStreamPart("3", signature),
                new ReasoningStartStreamPart("4", signature),
                new ReasoningDeltaStreamPart("4", " I need to think about"),
                new ReasoningDeltaStreamPart("4", " this problem carefully."),
                new ReasoningStartStreamPart("5", signature),
                new ReasoningDeltaStreamPart("5", " The best solution"),
                new ReasoningDeltaStreamPart("5", " requires careful"),
                new ReasoningDeltaStreamPart("5", " consideration of all factors."),
                new ReasoningEndStreamPart("4", lastSignature),
                new ReasoningEndStreamPart("5", lastSignature),
                new TextStartStreamPart("1"),
                new TextDeltaStreamPart("1", "Hi"),
                new TextDeltaStreamPart("1", " there!"),
                new TextEndStreamPart("1", providerMetadata: lastSignature),
                new FinishStreamPart(FinishReason.Stop, new LanguageModelUsage(3, 10, 13), "stop"),
            },
        };
        var result = new AiClient(
            GatewayProvider.Create(new GatewayOptions { ApiKey = "test" })
        ).StreamTextAsync(new StreamTextOptions { Model = model, Prompt = "prompt" });

        var reasoning = await result.Reasoning;

        Assert.All(reasoning, part => Assert.IsType<GeneratedReasoning>(part));
        Assert.Equal(
            new[]
            {
                ("I will open the conversation with witty banter.", signature.GetRawText()),
                ("", redacted.GetRawText()),
                (
                    " Once the user has relaxed, I will pry for valuable information.",
                    signature.GetRawText()
                ),
                (" I need to think about this problem carefully.", lastSignature.GetRawText()),
                (
                    " The best solution requires careful consideration of all factors.",
                    lastSignature.GetRawText()
                ),
            },
            reasoning
                .Cast<GeneratedReasoning>()
                .Select(part => (part.Text, part.ProviderMetadata!.Value.GetRawText()))
        );
    }

    private static JsonElement Metadata(string json) =>
        JsonDocument.Parse(json).RootElement.Clone();
}
