// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Google;
using static Vercel.AI.Tests.Upstream.Google.GoogleProviderTests.GoogleProviderTestSupport;

namespace Vercel.AI.Tests.Upstream.Google.GoogleProviderTests;

/// <summary>Port of <c>google-provider.test.ts</c> &gt; <c>google provider - speech</c>.</summary>
public sealed class GoogleProviderSpeechTests
{
    private const string Prefix =
        "packages/google/src/google-provider.test.ts::google provider - speech::";

    [Fact]
    [UpstreamTest(
        Prefix + "should create a speech model with default settings",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_create_a_speech_model_with_default_settings()
    {
        var (provider, _) = Create();

        var model = provider.Speech("gemini-2.5-flash-preview-tts");

        Assert.IsType<global::Vercel.AI.Google.GoogleSpeechModel>(model);
        Assert.Equal("gemini-2.5-flash-preview-tts", model.ModelId);
        Assert.Equal("google.generative-ai.speech", model.Provider);
        Assert.Equal(DefaultBaseUrl, provider.Options.BaseUrl);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should create a speech model via speechModel()",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_create_a_speech_model_via_speechModel()
    {
        var (provider, _) = Create();

        var model = provider.SpeechModel("gemini-2.5-pro-preview-tts");

        Assert.IsType<global::Vercel.AI.Google.GoogleSpeechModel>(model);
        Assert.Equal("google.generative-ai.speech", model.Provider);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should use custom baseURL for speech model when provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_use_custom_baseURL_for_speech_model_when_provided()
    {
        const string customBaseUrl = "https://custom-endpoint.example.com";
        var (provider, handler) = Create(options => options.BaseUrl = customBaseUrl);
        handler.ResponseText =
            "{\"candidates\":[{\"content\":{\"parts\":[{\"inlineData\":{\"mimeType\":\"audio/L16;rate=24000\",\"data\":\"AAAA\"}}]}}]}";

        var model = provider.Speech("gemini-2.5-flash-preview-tts");
        await model.DoGenerateAsync(
            new Vercel.AI.Provider.SpeechCallOptions("hello"),
            CancellationToken.None
        );

        Assert.StartsWith(customBaseUrl + "/", handler.Uris[0]);
    }
}
