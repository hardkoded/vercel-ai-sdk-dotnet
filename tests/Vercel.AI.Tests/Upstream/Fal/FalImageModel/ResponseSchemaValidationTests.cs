// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Text.Json.Nodes;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Tests.MoreProviders;
using static Vercel.AI.Tests.Upstream.Fal.FalImageModel.FalImageModelSupport;
using FalImageModelType = Vercel.AI.Fal.FalImageModel;
using FalProviderType = Vercel.AI.Fal.FalProvider;

namespace Vercel.AI.Tests.Upstream.Fal.FalImageModel;

/// <summary>Port of <c>fal-image-model.test.ts</c> &gt; <c>FalImageModel</c> &gt; <c>response schema validation</c>.</summary>
public sealed class ResponseSchemaValidationTests
{
    [Fact]
    [UpstreamTest(
        ImagePrefix + "response schema validation::should parse single image response",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_parse_single_image_response()
    {
        var result = await Generate(
            Server(
                "{\"image\":{\"url\":\"https://api.example.com/image.png\",\"width\":1024,\"height\":1024,\"content_type\":\"image/png\"}}"
            ),
            Call()
        );
        Assert.Equal(ImageBytes, (byte[])Assert.Single(result.Images)!);
    }

    [Fact]
    [UpstreamTest(
        ImagePrefix + "response schema validation::should parse multiple images response",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_parse_multiple_images_response()
    {
        var image =
            "{\"url\":\"https://api.example.com/image.png\",\"width\":1024,\"height\":1024,\"content_type\":\"image/png\"}";
        var result = await Generate(
            Server("{\"images\":[" + image + "," + image + "]}"),
            Call(n: 2)
        );
        Assert.Equal(2, result.Images.Count);
        Assert.All(result.Images, downloaded => Assert.Equal(ImageBytes, (byte[])downloaded!));
    }

    [Fact]
    [UpstreamTest(
        ImagePrefix
            + "response schema validation::should handle null file_name and file_size values",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_handle_null_file_name_and_file_size_values()
    {
        var handler = Server(
            "{\"images\":[{\"url\":\"https://api.example.com/image.png\",\"content_type\":\"image/png\",\"file_name\":null,\"file_size\":null,\"width\":944,\"height\":1104}],"
                + "\"timings\":{\"inference\":5.875932216644287},\"seed\":328395684,\"has_nsfw_concepts\":[false],\"prompt\":\"A female model holding this book, keeping the book unchanged.\"}"
        );
        var result = await Generate(handler, Call());
        Assert.Equal(ImageBytes, (byte[])Assert.Single(result.Images)!);
        JsonAssert.Equal(
            result.ProviderMetadata!.Value,
            "{\"fal\":{\"images\":[{\"width\":944,\"height\":1104,\"contentType\":\"image/png\",\"fileName\":null,\"fileSize\":null,\"nsfw\":false}],\"timings\":{\"inference\":5.875932216644287},\"seed\":328395684}}"
        );
    }

    [Fact]
    [UpstreamTest(
        ImagePrefix + "response schema validation::should handle empty timings object",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_handle_empty_timings_object()
    {
        var handler = Server(
            "{\"images\":[{\"url\":\"https://api.example.com/image.png\",\"content_type\":\"image/png\",\"file_name\":null,\"file_size\":null,\"width\":880,\"height\":1184}],"
                + "\"timings\":{},\"seed\":235205040,\"has_nsfw_concepts\":[false],\"prompt\":\"Change the plates to colorful ones\"}"
        );
        var result = await Generate(handler, Call());
        Assert.Equal(ImageBytes, (byte[])Assert.Single(result.Images)!);
        JsonAssert.Equal(
            result.ProviderMetadata!.Value,
            "{\"fal\":{\"images\":[{\"width\":880,\"height\":1184,\"contentType\":\"image/png\",\"fileName\":null,\"fileSize\":null,\"nsfw\":false}],\"timings\":{},\"seed\":235205040}}"
        );
    }

    [Fact]
    [UpstreamTest(
        ImagePrefix
            + "response schema validation::should handle null width and height values with images array only",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_handle_null_width_and_height_values_with_images_array_only()
    {
        var handler = Server(
            "{\"images\":[{\"url\":\"https://api.example.com/image.png\",\"content_type\":\"image/png\",\"file_name\":\"output.png\",\"file_size\":663399,\"width\":null,\"height\":null}],"
                + "\"description\":\"here is an image with null width and height\"}"
        );
        var result = await Generate(handler, Call());
        Assert.Equal(ImageBytes, (byte[])Assert.Single(result.Images)!);
        JsonAssert.Equal(
            result.ProviderMetadata!.Value,
            "{\"fal\":{\"images\":[{\"width\":null,\"height\":null,\"contentType\":\"image/png\",\"fileName\":\"output.png\",\"fileSize\":663399}],\"description\":\"here is an image with null width and height\"}}"
        );
    }
}
