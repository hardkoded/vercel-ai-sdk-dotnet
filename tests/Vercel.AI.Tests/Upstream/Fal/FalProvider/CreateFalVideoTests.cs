// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Tests.MoreProviders;
using FalProviderType = Vercel.AI.Fal.FalProvider;
using FalVideoModelType = Vercel.AI.Fal.FalVideoModel;

namespace Vercel.AI.Tests.Upstream.Fal.FalProvider;

/// <summary>Port of <c>fal-provider.test.ts</c> &gt; <c>createFal</c> &gt; <c>video</c>.</summary>
public sealed class CreateFalVideoTests
{
    private const string ProviderPrefix =
        "packages/fal/src/fal-provider.test.ts::createFal > video::";

    [Fact]
    [UpstreamTest(
        ProviderPrefix + "should construct a video model with default configuration",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_construct_a_video_model_with_default_configuration()
    {
        var provider = FalProviderType.Create();
        var modelId = "luma-dream-machine";

        var model = provider.Video(modelId);

        var video = Assert.IsType<FalVideoModelType>(model);
        Assert.Equal(modelId, video.ModelId);
        Assert.Equal("fal.video", video.Provider);
    }

    [Fact]
    [UpstreamTest(
        ProviderPrefix + "should respect custom configuration options",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_respect_custom_configuration_options()
    {
        var handler = new ParityHandler(_ =>
            ParityHandler.Json("{\"response_url\":\"https://queue.fal.run/status/1\"}")
        );
        var options = new OpenAICompatibleOptions { ApiKey = "custom-api-key" };
        options.Headers["X-Custom-Header"] = "value";
        var provider = FalProviderType.Create(options, handler);
        var modelId = "luma-ray-2";

        var model = Assert.IsType<FalVideoModelType>(provider.Video(modelId));
        await model.DoStartAsync(
            new VideoModelCall(
                "A cat",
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
                OperationJson.ToDictionary(JsonSerializer.SerializeToElement(new { })),
                new Dictionary<string, string>(),
                CancellationToken.None
            ),
            CancellationToken.None
        );

        var call = handler.Calls[0];
        Assert.Equal(modelId, model.ModelId);
        Assert.Equal("fal.video", model.Provider);
        Assert.Equal("Key custom-api-key", call.Header("Authorization"));
        Assert.Equal("value", call.Header("X-Custom-Header"));
    }

    [Fact]
    [UpstreamTest(
        ProviderPrefix + "should support various video model IDs",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_support_various_video_model_IDs()
    {
        var provider = FalProviderType.Create();
        var modelIds = new[]
        {
            "luma-dream-machine",
            "luma-ray-2",
            "luma-ray-2-flash",
            "minimax-video",
            "minimax-video-01",
            "hunyuan-video",
            "custom-model",
        };

        foreach (var modelId in modelIds)
        {
            var model = Assert.IsType<FalVideoModelType>(provider.Video(modelId));
            Assert.Equal(modelId, model.ModelId);
            Assert.Equal("fal.video", model.Provider);
        }
    }
}
