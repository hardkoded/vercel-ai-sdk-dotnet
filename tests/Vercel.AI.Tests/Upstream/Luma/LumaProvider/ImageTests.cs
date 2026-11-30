// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Text.Json.Nodes;
using Vercel.AI.Luma;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Tests.MoreProviders;
using Vercel.AI.Util;
using static Vercel.AI.Tests.Upstream.Luma.LumaFixture;
using LumaImageModelType = Vercel.AI.Luma.LumaImageModel;
using LumaProviderType = Vercel.AI.Luma.LumaProvider;

namespace Vercel.AI.Tests.Upstream.Luma.LumaProvider;

/// <summary>Port of <c>luma-provider.test.ts</c> &gt; <c>createLuma</c> &gt; <c>image</c>.</summary>
public sealed class ImageTests
{
    private const string Prefix = "packages/luma/src/luma-provider.test.ts::createLuma > image::";

    [Fact]
    [UpstreamTest(
        Prefix + "should construct an image model with default configuration",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_construct_an_image_model_with_default_configuration()
    {
        var handler = new ParityHandler(call =>
            call.Uri.AbsolutePath.EndsWith("/image", StringComparison.Ordinal)
                ? ParityHandler.Json(Queued)
            : call.Uri.AbsoluteUri == "https://api.lumalabs.ai/image.png"
                ? ParityHandler.Bytes(ImageBytes, null)
            : ParityHandler.Json(
                Completed(string.Empty)
                    .Replace(
                        ImageUrl,
                        "https://api.lumalabs.ai/image.png",
                        StringComparison.Ordinal
                    )
            )
        );
        var model = LumaProviderType
            .Create(new OpenAICompatibleOptions { ApiKey = "test-key" }, handler)
            .ImageModel("luma-v1");
        Assert.IsType<LumaImageModelType>(model);
        Assert.Equal("luma.image", model.Provider);
        await model.DoGenerateAsync(
            new ImageCallOptions(LumaFixture.Prompt),
            CancellationToken.None
        );
        Assert.Equal(
            "https://api.lumalabs.ai/dream-machine/v1/generations/image",
            handler.Calls[0].Uri.AbsoluteUri
        );
        Assert.Equal("Bearer test-key", handler.Calls[0].Header("Authorization"));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should respect custom configuration options",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_respect_custom_configuration_options()
    {
        var handler = new ParityHandler(call =>
            call.Uri.AbsolutePath.EndsWith("/image", StringComparison.Ordinal)
                ? ParityHandler.Json(Queued)
            : call.Uri.AbsoluteUri == "https://custom-api.lumalabs.ai/image.png"
                ? ParityHandler.Bytes(ImageBytes, null)
            : ParityHandler.Json(
                Completed(string.Empty)
                    .Replace(
                        ImageUrl,
                        "https://custom-api.lumalabs.ai/image.png",
                        StringComparison.Ordinal
                    )
            )
        );
        var options = new OpenAICompatibleOptions
        {
            ApiKey = "custom-api-key",
            BaseUrl = "https://custom-api.lumalabs.ai",
        };
        options.Headers["X-Custom-Header"] = "value";
        var model = LumaProviderType.Create(options, handler).ImageModel("luma-v1");
        Assert.Equal("luma.image", model.Provider);
        await model.DoGenerateAsync(
            new ImageCallOptions(LumaFixture.Prompt),
            CancellationToken.None
        );
        Assert.Equal(
            "https://custom-api.lumalabs.ai/dream-machine/v1/generations/image",
            handler.Calls[0].Uri.AbsoluteUri
        );
        Assert.Equal("Bearer custom-api-key", handler.Calls[0].Header("Authorization"));
        Assert.Equal("value", handler.Calls[0].Header("X-Custom-Header"));
    }
}
