// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Text.Json.Nodes;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Tests.MoreProviders;
using Vercel.AI.Util;
using static Vercel.AI.Tests.Upstream.ByteDance.ByteDanceFixture;
using static Vercel.AI.Tests.Upstream.ByteDance.ByteDanceImageModel.ByteDanceImageModelFixture;

namespace Vercel.AI.Tests.Upstream.ByteDance.ByteDanceImageModel;

/// <summary>Port of <c>bytedance-image-model.test.ts</c> &gt; <c>ByteDanceImageModel</c> &gt; <c>image editing</c>.</summary>
public sealed class ImageEditingTests
{
    private const string Prefix =
        "packages/bytedance/src/bytedance-image-model.test.ts::ByteDanceImageModel > image editing::";

    [Fact]
    [UpstreamTest(
        Prefix + "should send a single input image as the `image` field on /images/generations",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_send_a_single_input_image_as_the_image_field_on__images_generations()
    {
        var handler = ImageHandler();
        var call = ImageCall(
            prompt: "Change the salamander to a snow weasel",
            files: new[] { ImageModelFile.FromFile(PngBytes, "image/png") }
        );
        var result = await ImageModel(handler)
            .DoGenerateAsync(call, CancellationToken.None)
            .ConfigureAwait(false);
        Assert.Equal(
            "https://api.example.com/images/generations",
            handler.Calls[0].Uri.AbsoluteUri
        );
        JsonAssert.Equal(
            Body(handler),
            "{\"model\":\""
                + ImageModelId
                + "\",\"prompt\":\"Change the salamander to a snow weasel\",\"image\":\""
                + PngDataUri
                + "\",\"response_format\":\"b64_json\"}"
        );
        Assert.Equal(new object?[] { "test1234", "test5678" }, result.Images);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should send multiple input images as an array in the `image` field",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_send_multiple_input_images_as_an_array_in_the_image_field()
    {
        var handler = ImageHandler();
        var file = ImageModelFile.FromFile(PngBytes, "image/png");
        await ImageModel(handler)
            .DoGenerateAsync(
                ImageCall(prompt: "Combine these images", files: new[] { file, file }),
                CancellationToken.None
            )
            .ConfigureAwait(false);
        JsonAssert.Equal(
            Body(handler),
            "{\"model\":\""
                + ImageModelId
                + "\",\"prompt\":\"Combine these images\",\"image\":[\""
                + PngDataUri
                + "\",\""
                + PngDataUri
                + "\"],\"response_format\":\"b64_json\"}"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should pass a URL input image through unchanged",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_pass_a_URL_input_image_through_unchanged()
    {
        var handler = ImageHandler();
        await ImageModel(handler)
            .DoGenerateAsync(
                ImageCall(
                    prompt: "Edit this",
                    files: new[] { ImageModelFile.FromUrl("https://example.com/input.png") }
                ),
                CancellationToken.None
            )
            .ConfigureAwait(false);
        Assert.Equal("https://example.com/input.png", Body(handler)["image"]!.GetValue<string>());
    }
}
