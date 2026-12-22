// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Google;
using static Vercel.AI.Tests.Upstream.Google.GoogleProviderTests.GoogleProviderTestSupport;

namespace Vercel.AI.Tests.Upstream.Google.GoogleProviderTests;

/// <summary>Port of <c>google-provider.test.ts</c> &gt; <c>google provider - video</c>.</summary>
public sealed class GoogleProviderVideoTests
{
    private const string Prefix =
        "packages/google/src/google-provider.test.ts::google provider - video::";

    [Fact]
    [UpstreamTest(
        Prefix + "should create a video model with default settings",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_create_a_video_model_with_default_settings()
    {
        var (provider, _) = Create();

        var model = provider.Video("veo-3.1-generate-preview");

        Assert.IsType<global::Vercel.AI.Google.GoogleVideoModel>(model);
        Assert.Equal("veo-3.1-generate-preview", model.ModelId);
        Assert.Equal("google.generative-ai", model.Provider);
        Assert.Equal(DefaultBaseUrl, provider.Options.BaseUrl);
        Assert.NotNull(provider.Options.ApiKey);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should use custom baseURL for video model when provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_use_custom_baseURL_for_video_model_when_provided()
    {
        const string customBaseUrl = "https://custom-endpoint.example.com";
        var (provider, handler) = Create(options => options.BaseUrl = customBaseUrl);
        handler.ResponseText = "{\"name\":\"operations/1\",\"done\":false}";

        var model = (global::Vercel.AI.Google.GoogleVideoModel)provider.Video("veo-3.1-generate");
        await model.DoStartAsync(
            new Vercel.AI.Operations.VideoModelCall(
                "a cat",
                1,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                Vercel.AI.Operations.OperationJson.ToDictionary(
                    System.Text.Json.JsonDocument.Parse("{}").RootElement.Clone()
                ),
                new Dictionary<string, string>(),
                CancellationToken.None
            ),
            CancellationToken.None
        );

        Assert.StartsWith(customBaseUrl + "/", handler.Uris[0]);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should pass custom generateId to video model",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_pass_custom_generateId_to_video_model()
    {
        Func<string> customGenerateId = () => "custom-video-id";
        var (provider, _) = Create(options => options.GenerateId = customGenerateId);

        var model = provider.Video("veo-3.1-generate-preview");

        Assert.IsType<global::Vercel.AI.Google.GoogleVideoModel>(model);
        Assert.Same(customGenerateId, provider.Options.GenerateId);
    }
}
