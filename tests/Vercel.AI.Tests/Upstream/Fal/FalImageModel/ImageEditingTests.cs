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

/// <summary>Port of <c>fal-image-model.test.ts</c> &gt; <c>FalImageModel</c> &gt; <c>Image Editing</c>.</summary>
public sealed class ImageEditingTests
{
    [Fact]
    [UpstreamTest(
        ImagePrefix + "Image Editing::should send edit request with files as data URI",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_send_edit_request_with_files_as_data_URI()
    {
        var handler = Server();
        await Generate(
            handler,
            Call(
                "Turn the cat into a dog",
                files: new[] { ImageModelFile.FromFile(PngBytes, "image/png") }
            )
        );
        JsonAssert.Equal(
            JsonNode.Parse(handler.Calls[0].Text),
            "{\"image_url\":\"data:image/png;base64,iVBORw==\",\"num_images\":1,\"prompt\":\"Turn the cat into a dog\"}"
        );
    }

    [Fact]
    [UpstreamTest(
        ImagePrefix + "Image Editing::should send edit request with files and mask",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_send_edit_request_with_files_and_mask()
    {
        var handler = Server();
        await Generate(
            handler,
            Call(
                "Add a flamingo to the pool",
                files: new[] { ImageModelFile.FromFile(PngBytes, "image/png") },
                mask: ImageModelFile.FromFile(new byte[] { 255, 255, 255, 0 }, "image/png")
            )
        );
        JsonAssert.Equal(
            JsonNode.Parse(handler.Calls[0].Text),
            "{\"image_url\":\"data:image/png;base64,iVBORw==\",\"mask_url\":\"data:image/png;base64,////AA==\",\"num_images\":1,\"prompt\":\"Add a flamingo to the pool\"}"
        );
    }

    [Fact]
    [UpstreamTest(
        ImagePrefix + "Image Editing::should send edit request with URL-based file",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_send_edit_request_with_URL_based_file()
    {
        var handler = Server();
        await Generate(
            handler,
            Call(
                "Edit this image",
                files: new[] { ImageModelFile.FromUrl("https://example.com/input.png") }
            )
        );
        JsonAssert.Equal(
            JsonNode.Parse(handler.Calls[0].Text),
            "{\"image_url\":\"https://example.com/input.png\",\"num_images\":1,\"prompt\":\"Edit this image\"}"
        );
    }

    [Fact]
    [UpstreamTest(
        ImagePrefix + "Image Editing::should send edit request with base64 string data",
        Coverage = UpstreamCoverage.Covered,
        Note = "ImageModelFile holds bytes, so the base64 text is decoded first. The data URI must carry the same base64."
    )]
    public async Task Should_send_edit_request_with_base64_string_data()
    {
        var handler = Server();
        await Generate(
            handler,
            Call(
                "Edit this image",
                files: new[]
                {
                    ImageModelFile.FromFile(
                        Convert.FromBase64String("iVBORw0KGgoAAAANSUhEUgAAAAE="),
                        "image/png"
                    ),
                }
            )
        );
        JsonAssert.Equal(
            JsonNode.Parse(handler.Calls[0].Text),
            "{\"image_url\":\"data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAAAE=\",\"num_images\":1,\"prompt\":\"Edit this image\"}"
        );
    }

    [Fact]
    [UpstreamTest(
        ImagePrefix + "Image Editing::should warn when multiple files are provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_warn_when_multiple_files_are_provided()
    {
        var result = await Generate(
            Server(),
            Call(
                "Edit images",
                files: new[]
                {
                    ImageModelFile.FromFile(PngBytes, "image/png"),
                    ImageModelFile.FromFile(PngBytes, "image/png"),
                }
            )
        );
        var warning = Assert.Single(result.Warnings);
        Assert.Equal("other", warning.Type);
        Assert.Contains("useMultipleImages is not enabled", warning.Message);
    }

    [Fact]
    [UpstreamTest(
        ImagePrefix + "Image Editing::should send files as image_urls for fal-ai/flux-2/edit",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_send_files_as_image_urls_for_fal_ai_flux_2_edit()
    {
        var handler = new ParityHandler(_ => ParityHandler.Json(DefaultResponse));
        await Generate(
            handler,
            Call(
                "Edit these images",
                files: new[]
                {
                    ImageModelFile.FromFile(PngBytes, "image/png"),
                    ImageModelFile.FromFile(PngBytes, "image/png"),
                },
                fal: "{\"useMultipleImages\":true}"
            ),
            modelId: "fal-ai/flux-2/edit"
        );
        Assert.Equal(
            "https://api.example.com/fal-ai/flux-2/edit",
            handler.Calls[0].Uri.AbsoluteUri
        );
        var body = JsonNode.Parse(handler.Calls[0].Text)!.AsObject();
        JsonAssert.Equal(
            body,
            "{\"image_urls\":[\"data:image/png;base64,iVBORw==\",\"data:image/png;base64,iVBORw==\"],\"num_images\":1,\"prompt\":\"Edit these images\"}"
        );
        Assert.False(body.ContainsKey("image_url"));
    }

    [Fact]
    [UpstreamTest(
        ImagePrefix
            + "Image Editing::should not warn when multiple files provided with useMultipleImages",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_not_warn_when_multiple_files_provided_with_useMultipleImages()
    {
        var result = await Generate(
            Server(),
            Call(
                "Edit images",
                files: new[]
                {
                    ImageModelFile.FromFile(PngBytes, "image/png"),
                    ImageModelFile.FromFile(PngBytes, "image/png"),
                },
                fal: "{\"useMultipleImages\":true}"
            )
        );
        Assert.Empty(result.Warnings);
    }

    [Fact]
    [UpstreamTest(
        ImagePrefix
            + "Image Editing::should send single image as image_urls array when useMultipleImages is true",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_send_single_image_as_image_urls_array_when_useMultipleImages_is_true()
    {
        var handler = Server();
        await Generate(
            handler,
            Call(
                "Edit this image",
                files: new[] { ImageModelFile.FromFile(PngBytes, "image/png") },
                fal: "{\"useMultipleImages\":true}"
            )
        );
        JsonAssert.Equal(
            JsonNode.Parse(handler.Calls[0].Text),
            "{\"image_urls\":[\"data:image/png;base64,iVBORw==\"],\"num_images\":1,\"prompt\":\"Edit this image\"}"
        );
    }

    [Fact]
    [UpstreamTest(
        ImagePrefix + "Image Editing::should allow imageUrl via provider options",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_allow_imageUrl_via_provider_options()
    {
        var handler = Server();
        await Generate(
            handler,
            Call(
                "Edit via provider options",
                fal: "{\"imageUrl\":\"https://example.com/provider-image.png\"}"
            )
        );
        JsonAssert.Equal(
            JsonNode.Parse(handler.Calls[0].Text),
            "{\"image_url\":\"https://example.com/provider-image.png\",\"num_images\":1,\"prompt\":\"Edit via provider options\"}"
        );
    }

    [Fact]
    [UpstreamTest(
        ImagePrefix + "Image Editing::should allow maskUrl via provider options",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_allow_maskUrl_via_provider_options()
    {
        var handler = Server();
        await Generate(
            handler,
            Call(
                "Inpaint this",
                fal: "{\"imageUrl\":\"https://example.com/image.png\",\"maskUrl\":\"https://example.com/mask.png\"}"
            )
        );
        JsonAssert.Equal(
            JsonNode.Parse(handler.Calls[0].Text),
            "{\"image_url\":\"https://example.com/image.png\",\"mask_url\":\"https://example.com/mask.png\",\"num_images\":1,\"prompt\":\"Inpaint this\"}"
        );
    }
}
