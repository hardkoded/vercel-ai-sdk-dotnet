// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Google;
using Vercel.AI.Operations;
using Vercel.AI.Provider;

namespace Vercel.AI.Tests.GoogleLanguageModelTests;

/// <summary>Port of <c>google-language-model.test.ts</c> &gt; <c>doGenerate</c> &gt; <c>text</c>.</summary>
public sealed class DoGenerateTextTests
{
    private const string TestId =
        "packages/google/src/google-language-model.test.ts::doGenerate > text::";

    private const string CompleteUsageMetadata =
        """{"promptTokenCount":12,"cachedContentTokenCount":4,"candidatesTokenCount":71,"toolUsePromptTokenCount":65,"thoughtsTokenCount":89,"totalTokenCount":237,"promptTokensDetails":[{"modality":"TEXT","tokenCount":12,"nestedSentinel":"prompt"}],"cacheTokensDetails":[{"modality":"TEXT","tokenCount":4,"nestedSentinel":"cache"}],"candidatesTokensDetails":[{"modality":"TEXT","tokenCount":71,"nestedSentinel":"candidate"}],"toolUsePromptTokensDetails":[{"modality":"TEXT","tokenCount":65,"nestedSentinel":"tool"}],"serviceTier":"standard","topLevelSentinel":"preserve-me"}""";

    private static Task<LanguageModelGenerateResult> GenerateAsync(SequencedHandler handler) =>
        GoogleTestSupport
            .Model(handler)
            .DoGenerateAsync(GoogleTestSupport.Hello(), CancellationToken.None);

    [Fact]
    [UpstreamTest(TestId + "should extract text response", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_extract_text_response()
    {
        var fixture = GoogleTestSupport.Fixture("google-text");
        var handler = new SequencedHandler().Json(fixture);

        var result = await GenerateAsync(handler);

        var text = Assert.IsAssignableFrom<GeneratedText>(Assert.Single(result.Content));
        Assert.Equal(
            "There are **3** r's in strawberry.\n\nHere is the breakdown: st**r**awbe**rr**y.",
            text.Text
        );
        GoogleTestSupport.JsonEqual(
            text.ProviderMetadata!.Value,
            """{"google":{"thoughtSignature":"EtoFCtcFAb4+9vtfe4MXRxQjw48U1WKrR/7lYsgFkVi/bepqsSPjY0VU7HEzkeCBIfy1fu5t9aUZ4IZ65aWagqbBrV45fc97olcg"}}"""
        );
        Assert.Equal(FinishReason.Stop, result.FinishReason);
        Assert.Equal("STOP", result.RawFinishReason);
        GoogleTestSupport.JsonEqual(
            result.ProviderMetadata!.Value,
            """{"google":{"promptFeedback":null,"groundingMetadata":null,"urlContextMetadata":null,"safetyRatings":null,"usageMetadata":{"promptTokenCount":9,"candidatesTokenCount":28,"totalTokenCount":281,"promptTokensDetails":[{"modality":"TEXT","tokenCount":9}],"thoughtsTokenCount":244},"finishMessage":null,"serviceTier":null}}"""
        );
        GoogleTestSupport.JsonEqual(
            JsonNode.Parse(handler.Bodies[0]),
            """{"contents":[{"role":"user","parts":[{"text":"Hello"}]}],"generationConfig":{}}"""
        );
        GoogleTestSupport.JsonEqual(JsonNode.Parse(result.RawResponse!), fixture);
        Assert.Equal("Un6LacrVMcjUxs0PmJfWoQc", result.ResponseId);
    }

    [Fact]
    [UpstreamTest(TestId + "should extract usage", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_extract_usage()
    {
        var result = await GenerateAsync(
            new SequencedHandler().Json(GoogleTestSupport.Fixture("google-text"))
        );

        var usage = result.Usage;
        Assert.Equal(9, usage.InputTokens);
        Assert.Equal(9, usage.NoCacheInputTokens);
        Assert.Equal(0, usage.CacheReadTokens);
        Assert.Null(usage.CacheWriteTokens);
        Assert.Equal(272, usage.OutputTokens);
        Assert.Equal(28, usage.TextTokens);
        Assert.Equal(244, usage.ReasoningTokens);
        GoogleTestSupport.JsonEqual(
            usage.Raw!.Value,
            """{"promptTokenCount":9,"candidatesTokenCount":28,"totalTokenCount":281,"promptTokensDetails":[{"modality":"TEXT","tokenCount":9}],"thoughtsTokenCount":244}"""
        );
    }

    [Fact]
    [UpstreamTest(
        TestId + "should preserve complete raw usage metadata",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_preserve_complete_raw_usage_metadata()
    {
        var body =
            """{"candidates":[{"content":{"parts":[{"text":"Blue."}],"role":"model"},"finishReason":"STOP"}],"usageMetadata":"""
            + CompleteUsageMetadata
            + "}";

        var result = await GenerateAsync(new SequencedHandler().Json(body));

        var usage = result.Usage;
        Assert.Equal(77, usage.InputTokens);
        Assert.Equal(73, usage.NoCacheInputTokens);
        Assert.Equal(4, usage.CacheReadTokens);
        Assert.Null(usage.CacheWriteTokens);
        Assert.Equal(160, usage.OutputTokens);
        Assert.Equal(71, usage.TextTokens);
        Assert.Equal(89, usage.ReasoningTokens);
        GoogleTestSupport.JsonEqual(usage.Raw!.Value, CompleteUsageMetadata);
    }

    [Fact]
    [UpstreamTest(
        TestId + "should send additional response information",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_send_additional_response_information()
    {
        var result = await GenerateAsync(
            new SequencedHandler().Json(GoogleTestSupport.Fixture("google-text"))
        );

        Assert.Equal("Un6LacrVMcjUxs0PmJfWoQc", result.ResponseId);
        Assert.Null(result.ResponseModelId);
        Assert.Null(result.ResponseTimestamp);
    }
}
