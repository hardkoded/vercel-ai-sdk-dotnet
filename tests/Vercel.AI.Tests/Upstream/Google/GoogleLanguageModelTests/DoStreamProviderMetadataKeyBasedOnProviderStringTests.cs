// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Google;
using Vercel.AI.Provider;

namespace Vercel.AI.Tests.GoogleLanguageModelTests;

/// <summary>Port of <c>google-language-model.test.ts</c> &gt; <c>doStream</c> &gt; <c>providerMetadata key based on provider string</c>.</summary>
public sealed class DoStreamProviderMetadataKeyBasedOnProviderStringTests
{
    private const string Prefix =
        "packages/google/src/google-language-model.test.ts::doStream > providerMetadata key based on provider string::";

    // Upstream builds a GoogleLanguageModel with a provider string. The port gets the same
    // "google.vertex.chat" / "google.generative-ai" strings from the Vertex and Google providers.
    private static async Task<List<LanguageModelStreamPart>> StreamAsync(
        bool vertex,
        params string[] chunks
    )
    {
        var handler = DoStreamSupport.Chunks(chunks);
        ILanguageModel model;
        if (vertex)
        {
            var provider = GoogleVertexProvider.Create(
                new VertexOptions
                {
                    Project = "test-project",
                    Region = "us-central1",
                    ApiKey = "test-api-key",
                    GenerateId = () => "test-id",
                },
                handler
            );
            model = provider.LanguageModel("gemini-pro");
            Assert.Equal("google.vertex.chat", model.Provider);
        }
        else
        {
            var provider = GoogleTestSupport.Client(
                handler,
                new GoogleOptions { ApiKey = "test-api-key", GenerateId = () => "test-id" }
            );
            model = provider.LanguageModel("gemini-pro");
            Assert.Equal("google.generative-ai", model.Provider);
        }

        var result = await model.DoStreamAsync(GoogleTestSupport.Hello(), CancellationToken.None);
        return await GoogleTestSupport.Collect(result.Stream);
    }

    private static readonly string[] FinishChunks =
    [
        """{"candidates":[{"content":{"parts":[{"text":"Hello"}],"role":"model"}}]}""",
        """{"candidates":[{"content":{"parts":[{"text":" World!"}],"role":"model"},"finishReason":"STOP","safetyRatings":"""
            + DoStreamSupport.SafetyRatings
            + ""","groundingMetadata":{"webSearchQueries":["test query"]}}],"usageMetadata":{"promptTokenCount":1,"candidatesTokenCount":2,"totalTokenCount":3}}""",
    ];

    [Fact]
    [UpstreamTest(
        Prefix
            + "should use \"vertex\" as providerMetadata key in finish event when provider includes \"vertex\"",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_use_vertex_as_providerMetadata_key_in_finish_event_when_provider_includes_vertex()
    {
        var events = await StreamAsync(true, FinishChunks);

        var finish = DoStreamSupport.Finish(events);
        var metadata = finish.ProviderMetadata!.Value;
        Assert.True(metadata.TryGetProperty("vertex", out var vertex));
        Assert.Equal(JsonValueKind.Null, vertex.GetProperty("promptFeedback").ValueKind);
        Assert.Equal(JsonValueKind.Object, vertex.GetProperty("groundingMetadata").ValueKind);
        Assert.Equal(JsonValueKind.Array, vertex.GetProperty("safetyRatings").ValueKind);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should use \"google\" as providerMetadata key in finish event when provider does not include \"vertex\"",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_use_google_as_providerMetadata_key_in_finish_event_when_provider_does_not_include_vertex()
    {
        var events = await StreamAsync(false, FinishChunks);

        var finish = DoStreamSupport.Finish(events);
        var metadata = finish.ProviderMetadata!.Value;
        Assert.True(metadata.TryGetProperty("google", out var google));
        Assert.False(metadata.TryGetProperty("vertex", out _));
        Assert.Equal(JsonValueKind.Null, google.GetProperty("promptFeedback").ValueKind);
        Assert.Equal(JsonValueKind.Object, google.GetProperty("groundingMetadata").ValueKind);
        Assert.Equal(JsonValueKind.Array, google.GetProperty("safetyRatings").ValueKind);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should use \"vertex\" as providerMetadata key in streaming reasoning events when provider includes \"vertex\"",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_use_vertex_as_providerMetadata_key_in_streaming_reasoning_events_when_provider_includes_vertex()
    {
        var events = await StreamAsync(
            true,
            """{"candidates":[{"content":{"parts":[{"text":"thinking...","thought":true,"thoughtSignature":"stream_sig"}],"role":"model"}}]}""",
            """{"candidates":[{"content":{"parts":[{"text":"Final answer"}],"role":"model"},"finishReason":"STOP","safetyRatings":"""
                + DoStreamSupport.SafetyRatings
                + """}],"usageMetadata":{"promptTokenCount":1,"candidatesTokenCount":2,"totalTokenCount":3}}"""
        );

        var start = events.OfType<ReasoningStartStreamPart>().First();
        Assert.True(start.ProviderMetadata!.Value.TryGetProperty("vertex", out var vertex));
        Assert.False(start.ProviderMetadata!.Value.TryGetProperty("google", out _));
        Assert.Equal("stream_sig", vertex.GetProperty("thoughtSignature").GetString());
        var delta = events.OfType<ReasoningDeltaStreamPart>().First();
        Assert.True(delta.ProviderMetadata!.Value.TryGetProperty("vertex", out _));
        Assert.False(delta.ProviderMetadata!.Value.TryGetProperty("google", out _));
    }
}
