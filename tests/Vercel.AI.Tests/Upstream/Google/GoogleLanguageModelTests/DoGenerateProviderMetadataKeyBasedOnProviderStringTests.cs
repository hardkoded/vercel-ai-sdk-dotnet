// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Google;
using Vercel.AI.Provider;

namespace Vercel.AI.Tests.GoogleLanguageModelTests;

/// <summary>Port of <c>google-language-model.test.ts</c> &gt; <c>doGenerate</c> &gt; <c>providerMetadata key based on provider string</c>.</summary>
public sealed class DoGenerateProviderMetadataKeyBasedOnProviderStringTests
{
    private const string TestId =
        "packages/google/src/google-language-model.test.ts::doGenerate > providerMetadata key based on provider string::";

    private const string SafetyRatings =
        """[{"category":"HARM_CATEGORY_SEXUALLY_EXPLICIT","probability":"NEGLIGIBLE"},{"category":"HARM_CATEGORY_HATE_SPEECH","probability":"NEGLIGIBLE"}]""";

    private static string Response(string parts, string? grounding = null) =>
        "{\"candidates\":[{\"content\":{\"parts\":["
        + parts
        + "],\"role\":\"model\"},\"finishReason\":\"STOP\",\"safetyRatings\":"
        + SafetyRatings
        + (grounding is null ? string.Empty : ",\"groundingMetadata\":" + grounding)
        + "}],\"promptFeedback\":{\"safetyRatings\":"
        + SafetyRatings
        + "},\"usageMetadata\":{\"promptTokenCount\":1,\"candidatesTokenCount\":2,\"totalTokenCount\":3}}";

    private static LanguageModelGenerateResult Parse(string body, string provider) =>
        GoogleTestSupport.Parse(body, provider, () => "test-id");

    private static void AssertKey(JsonElement metadata, string present, string absent)
    {
        Assert.True(metadata.TryGetProperty(present, out _));
        Assert.False(metadata.TryGetProperty(absent, out _));
    }

    [Fact]
    [UpstreamTest(
        TestId + "should use \"vertex\" as providerMetadata key when provider includes \"vertex\"",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_use_vertex_as_providerMetadata_key_when_provider_includes_vertex()
    {
        var result = Parse(
            Response("""{"text":"Hello!"}""", """{"webSearchQueries":["test query"]}"""),
            "google.vertex.chat"
        );

        var metadata = result.ProviderMetadata!.Value;
        AssertKey(metadata, "vertex", "google");
        var vertex = metadata.GetProperty("vertex");
        Assert.Equal(JsonValueKind.Object, vertex.GetProperty("promptFeedback").ValueKind);
        Assert.Equal(JsonValueKind.Object, vertex.GetProperty("groundingMetadata").ValueKind);
        Assert.Equal(JsonValueKind.Array, vertex.GetProperty("safetyRatings").ValueKind);
    }

    [Fact]
    [UpstreamTest(
        TestId
            + "should use \"google\" as providerMetadata key when provider does not include \"vertex\"",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_use_google_as_providerMetadata_key_when_provider_does_not_include_vertex()
    {
        var result = Parse(
            Response("""{"text":"Hello!"}""", """{"webSearchQueries":["test query"]}"""),
            "google.generative-ai"
        );

        var metadata = result.ProviderMetadata!.Value;
        AssertKey(metadata, "google", "vertex");
        var google = metadata.GetProperty("google");
        Assert.Equal(JsonValueKind.Object, google.GetProperty("promptFeedback").ValueKind);
        Assert.Equal(JsonValueKind.Object, google.GetProperty("groundingMetadata").ValueKind);
        Assert.Equal(JsonValueKind.Array, google.GetProperty("safetyRatings").ValueKind);
    }

    [Fact]
    [UpstreamTest(
        TestId
            + "should use \"vertex\" as providerMetadata key in thoughtSignature content when provider includes \"vertex\"",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_use_vertex_as_providerMetadata_key_in_thoughtSignature_content_when_provider_includes_vertex()
    {
        var result = Parse(
            Response(
                """{"text":"thinking...","thought":true,"thoughtSignature":"sig123"},{"text":"Final answer"}"""
            ),
            "google.vertex.chat"
        );

        var reasoning = Assert.IsAssignableFrom<GeneratedReasoning>(
            result.Content.First(part => part.Type == "reasoning")
        );
        AssertKey(reasoning.ProviderMetadata!.Value, "vertex", "google");
        Assert.Equal(
            "sig123",
            reasoning
                .ProviderMetadata!.Value.GetProperty("vertex")
                .GetProperty("thoughtSignature")
                .GetString()
        );
    }

    [Fact]
    [UpstreamTest(
        TestId
            + "should use \"vertex\" as providerMetadata key in tool call content when provider includes \"vertex\"",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_use_vertex_as_providerMetadata_key_in_tool_call_content_when_provider_includes_vertex()
    {
        var result = Parse(
            Response(
                """{"functionCall":{"name":"test-tool","args":{"value":"test"}},"thoughtSignature":"tool_sig"}"""
            ),
            "google.vertex.chat"
        );

        var call = Assert.IsAssignableFrom<GeneratedToolCall>(
            result.Content.First(part => part.Type == "tool-call")
        );
        AssertKey(call.ProviderMetadata!.Value, "vertex", "google");
        Assert.Equal(
            "tool_sig",
            call.ProviderMetadata!.Value.GetProperty("vertex")
                .GetProperty("thoughtSignature")
                .GetString()
        );
    }
}
