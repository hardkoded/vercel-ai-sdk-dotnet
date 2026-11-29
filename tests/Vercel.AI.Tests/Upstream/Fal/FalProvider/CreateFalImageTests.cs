// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.OpenAICompatible;
using Vercel.AI.Tests.MoreProviders;
using static Vercel.AI.Tests.Upstream.Fal.FalImageModel.FalImageModelSupport;
using FalImageModelType = Vercel.AI.Fal.FalImageModel;
using FalProviderType = Vercel.AI.Fal.FalProvider;

namespace Vercel.AI.Tests.Upstream.Fal.FalProvider;

/// <summary>Port of <c>fal-provider.test.ts</c> &gt; <c>createFal</c> &gt; <c>image</c>.</summary>
public sealed class CreateFalImageTests
{
    private const string ProviderPrefix =
        "packages/fal/src/fal-provider.test.ts::createFal > image::";

    [Fact]
    [UpstreamTest(
        ProviderPrefix + "should construct an image model with default configuration",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_construct_an_image_model_with_default_configuration()
    {
        var handler = Server(
            DefaultResponse.Replace("https://api.example.com", "https://fal.run"),
            "https://fal.run/image.png"
        );
        var model = Assert.IsType<FalImageModelType>(
            FalProviderType
                .Create(new OpenAICompatibleOptions { ApiKey = "test-api-key" }, handler)
                .ImageModel("fal-ai/flux/dev")
        );
        await model.DoGenerateAsync(Call(), CancellationToken.None);
        Assert.Equal("fal.image", model.Provider);
        Assert.Equal("https://fal.run/fal-ai/flux/dev", handler.Calls[0].Uri.AbsoluteUri);
    }

    [Fact]
    [UpstreamTest(
        ProviderPrefix + "should respect custom configuration options",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_respect_custom_configuration_options()
    {
        var handler = Server(
            DefaultResponse.Replace("https://api.example.com", "https://custom.fal.run"),
            "https://custom.fal.run/image.png"
        );
        var options = new OpenAICompatibleOptions
        {
            ApiKey = "custom-api-key",
            BaseUrl = "https://custom.fal.run",
        };
        options.Headers["X-Custom-Header"] = "value";
        var model = FalProviderType.Create(options, handler).ImageModel("fal-ai/flux/dev");
        await ((FalImageModelType)model).DoGenerateAsync(Call(), CancellationToken.None);
        var call = handler.Calls[0];
        Assert.Equal("fal.image", model.Provider);
        Assert.Equal("https://custom.fal.run/fal-ai/flux/dev", call.Uri.AbsoluteUri);
        Assert.Equal("Key custom-api-key", call.Header("Authorization"));
        Assert.Equal("value", call.Header("X-Custom-Header"));
    }
}
