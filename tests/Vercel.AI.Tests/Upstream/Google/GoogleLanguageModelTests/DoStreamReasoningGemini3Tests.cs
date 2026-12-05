// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Provider;

namespace Vercel.AI.Tests.GoogleLanguageModelTests;

/// <summary>Port of <c>google-language-model.test.ts</c> &gt; <c>doStream</c> &gt; <c>reasoning-gemini3</c>.</summary>
public sealed class DoStreamReasoningGemini3Tests
{
    [Fact]
    [UpstreamTest(
        "packages/google/src/google-language-model.test.ts::doStream > reasoning-gemini3::should stream reasoning with thoughtSignature",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_stream_reasoning_with_thoughtSignature()
    {
        var lines = File.ReadAllLines(
                Path.Combine(
                    AppContext.BaseDirectory,
                    "Fixtures",
                    "google-reasoning-gemini3.chunks.txt"
                )
            )
            .Where(line => line.Trim().Length > 0)
            .ToArray();
        var handler = DoStreamSupport.Chunks(lines);

        var events = await DoStreamSupport.StreamAsync(handler);

        Assert.Equal(
            [
                "stream-start",
                "response-metadata",
                "text-start",
                "text-delta",
                "text-delta",
                "text-delta",
                "text-end",
                "finish",
            ],
            events.Select(e => e.Type).ToArray()
        );
        Assert.Empty(Assert.IsType<StreamStartStreamPart>(events[0]).Warnings);
        Assert.Equal(
            "M3iLaY-AI7zTxN8P3Piw4Qg",
            Assert.IsType<ResponseMetadataStreamPart>(events[1]).Id
        );
        var start = Assert.IsType<TextStartStreamPart>(events[2]);
        Assert.Equal("0", start.Id);
        Assert.Null(start.ProviderMetadata);
        var deltas = events.OfType<TextDeltaStreamPart>().ToArray();
        Assert.All(deltas, d => Assert.Equal("0", d.Id));
        Assert.Equal("There are **3** \"r\"s in strawberry.\n\n", deltas[0].Delta);
        Assert.Null(deltas[0].ProviderMetadata);
        Assert.Equal("St**r**awbe**rr**y", deltas[1].Delta);
        Assert.Null(deltas[1].ProviderMetadata);
        Assert.Equal(string.Empty, deltas[2].Delta);
        // The thought signature rides on the last, empty delta.
        var signature = JsonDocument
            .Parse(lines[^1])
            .RootElement.GetProperty("candidates")[0]
            .GetProperty("content")
            .GetProperty("parts")[0]
            .GetProperty("thoughtSignature")
            .GetString();
        Assert.Equal(
            signature,
            deltas[2]
                .ProviderMetadata!.Value.GetProperty("google")
                .GetProperty("thoughtSignature")
                .GetString()
        );
        Assert.Equal("0", Assert.IsType<TextEndStreamPart>(events[6]).Id);
        var finish = Assert.IsType<FinishStreamPart>(events[7]);
        Assert.Equal(FinishReason.Stop, finish.FinishReason);
        Assert.Equal("STOP", finish.RawFinishReason);
        const string usage =
            """{"candidatesTokenCount":23,"promptTokenCount":9,"promptTokensDetails":[{"modality":"TEXT","tokenCount":9}],"thoughtsTokenCount":302,"totalTokenCount":334}""";
        GoogleTestSupport.JsonEqual(
            finish.ProviderMetadata!.Value,
            "{\"google\":{\"finishMessage\":null,\"groundingMetadata\":null,\"promptFeedback\":null,\"safetyRatings\":null,\"serviceTier\":null,\"urlContextMetadata\":null,\"usageMetadata\":"
                + usage
                + "}}"
        );
        Assert.Equal(9, finish.Usage.InputTokens);
        Assert.Equal(9, finish.Usage.NoCacheInputTokens);
        Assert.Equal(0, finish.Usage.CacheReadTokens);
        Assert.Equal(302, finish.Usage.ReasoningTokens);
        Assert.Equal(23, finish.Usage.TextTokens);
        Assert.Equal(325, finish.Usage.OutputTokens);
        GoogleTestSupport.JsonEqual(finish.Usage.Raw!.Value, usage);
    }
}
