// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Google;
using Vercel.AI.Operations;
using Vercel.AI.Provider;

namespace Vercel.AI.Tests.GoogleLanguageModelTests;

/// <summary>Port of <c>google-language-model.test.ts</c> &gt; <c>doGenerate</c> &gt; <c>tool-call-gemini3</c>.</summary>
public sealed class DoGenerateToolCallGemini3Tests
{
    [Fact]
    [UpstreamTest(
        "packages/google/src/google-language-model.test.ts::doGenerate > tool-call-gemini3::should extract tool call with thoughtSignature",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_extract_tool_call_with_thoughtSignature()
    {
        var fixture = GoogleTestSupport.Fixture("google-tool-call-gemini3");
        var handler = new SequencedHandler().Json(fixture);

        var result = await GoogleTestSupport
            .Model(handler)
            .DoGenerateAsync(GoogleTestSupport.Hello(), CancellationToken.None);

        var call = Assert.IsAssignableFrom<GeneratedToolCall>(Assert.Single(result.Content));
        Assert.Equal("test-id", call.ToolCallId);
        Assert.Equal("weather", call.ToolName);
        GoogleTestSupport.JsonEqual(
            GoogleTestSupport.Element(call.ArgumentsJson),
            """{"location":"San Francisco"}"""
        );
        GoogleTestSupport.JsonEqual(
            call.ProviderMetadata!.Value,
            """{"google":{"thoughtSignature":"Eqo+Cqc+Ab4+9vtgONaaz6qwy6WXdp7gCd2w0X+Wz2gaBgY0Gv6A12JKo0y5vQwf9YQFyhMbKr1E9m17VT6HXd7jXzjaGYaE"}}"""
        );
        Assert.Equal(FinishReason.ToolCalls, result.FinishReason);
        Assert.Equal("STOP", result.RawFinishReason);
        GoogleTestSupport.JsonEqual(
            result.ProviderMetadata!.Value,
            """{"google":{"promptFeedback":null,"groundingMetadata":null,"urlContextMetadata":null,"safetyRatings":null,"usageMetadata":{"promptTokenCount":29,"candidatesTokenCount":15,"totalTokenCount":1845,"promptTokensDetails":[{"modality":"TEXT","tokenCount":29}],"thoughtsTokenCount":1801},"finishMessage":"Model generated function call(s).","serviceTier":null}}"""
        );
        GoogleTestSupport.JsonEqual(
            JsonNode.Parse(handler.Bodies[0]),
            """{"contents":[{"role":"user","parts":[{"text":"Hello"}]}],"generationConfig":{}}"""
        );
        GoogleTestSupport.JsonEqual(JsonNode.Parse(result.RawResponse!), fixture);
        Assert.Equal("JniLacKqGqH0xs0P0O776As", result.ResponseId);
    }
}
