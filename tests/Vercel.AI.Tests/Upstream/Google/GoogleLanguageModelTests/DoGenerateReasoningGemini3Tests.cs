// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Google;
using Vercel.AI.Operations;
using Vercel.AI.Provider;

namespace Vercel.AI.Tests.GoogleLanguageModelTests;

/// <summary>Port of <c>google-language-model.test.ts</c> &gt; <c>doGenerate</c> &gt; <c>reasoning-gemini3</c>.</summary>
public sealed class DoGenerateReasoningGemini3Tests
{
    [Fact]
    [UpstreamTest(
        "packages/google/src/google-language-model.test.ts::doGenerate > reasoning-gemini3::should extract reasoning with thoughtSignature",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_extract_reasoning_with_thoughtSignature()
    {
        var fixture = GoogleTestSupport.Fixture("google-reasoning-gemini3");
        var handler = new SequencedHandler().Json(fixture);

        var result = await GoogleTestSupport
            .Model(handler)
            .DoGenerateAsync(GoogleTestSupport.Hello(), CancellationToken.None);

        var text = Assert.IsAssignableFrom<GeneratedText>(Assert.Single(result.Content));
        Assert.Equal(
            "There are **3** \"r\"s in strawberry.\n\nHere is the breakdown: st**r**awbe**rr**y.",
            text.Text
        );
        GoogleTestSupport.JsonEqual(
            text.ProviderMetadata!.Value,
            """{"google":{"thoughtSignature":"EswFCskFAb4+9vu5+eCedpmcjHHK+yjyrSAIGVBHj03GrObE+hduQ213f7FDz0UD+aLw3SDPDBkaK69ObgjN0U84Q1yKpmpLk6GnphX0+DrmRFYKnw2TJ8c7/DKa3z5x"}}"""
        );
        Assert.Equal(FinishReason.Stop, result.FinishReason);
        Assert.Equal("STOP", result.RawFinishReason);
        GoogleTestSupport.JsonEqual(
            result.ProviderMetadata!.Value,
            """{"google":{"promptFeedback":null,"groundingMetadata":null,"urlContextMetadata":null,"safetyRatings":null,"usageMetadata":{"promptTokenCount":9,"candidatesTokenCount":29,"totalTokenCount":296,"promptTokensDetails":[{"modality":"TEXT","tokenCount":9}],"thoughtsTokenCount":258},"finishMessage":null,"serviceTier":null}}"""
        );
        GoogleTestSupport.JsonEqual(
            JsonNode.Parse(handler.Bodies[0]),
            """{"contents":[{"role":"user","parts":[{"text":"Hello"}]}],"generationConfig":{}}"""
        );
        GoogleTestSupport.JsonEqual(JsonNode.Parse(result.RawResponse!), fixture);
        Assert.Equal("DniLab2dFPeSxN8PpqXY4Ag", result.ResponseId);
    }
}
