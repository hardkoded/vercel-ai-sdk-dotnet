// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Text.Json.Nodes;
using Vercel.AI.Fireworks;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream;
using static Vercel.AI.Tests.FireworksTestSupport;

namespace Vercel.AI.Tests.Upstream.Fireworks.FireworksImageModelTests;

/// <summary>Port of <c>fireworks-image-model.test.ts</c> &gt; <c>FireworksImageModel</c> &gt; <c>Image Editing</c>.</summary>
public sealed class ImageEditingTests
{
    [Fact]
    [UpstreamTest(
        "packages/fireworks/src/fireworks-image-model.test.ts::FireworksImageModel > Image Editing::should warn when multiple files are provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Extra_reference_images_warn()
    {
        var capture = new RequestCaptureHandler { ResponseBody = "PNG" };
        var model = Image(capture, Flux);
        var files = new[]
        {
            ImageModelFile.FromFile(new byte[] { 1 }, "image/png", "a.png"),
            ImageModelFile.FromFile(new byte[] { 2 }, "image/png", "b.png"),
        };
        var result = await model.DoGenerateAsync(
            new ImageCallOptions("edit") { Files = files },
            CancellationToken.None
        );
        Assert.Contains(result.CallWarnings, warning =>
            warning.Message
            == "Fireworks only supports a single input image. Additional images are ignored."
        );
    }

    [Fact]
    [UpstreamTest(
        ImageTests + "Image Editing::should send edit request with files as data URI",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Edit_bytes_are_sent_as_a_data_uri()
    {
        var capture = KontextCapture();
        var model = Image(capture, Kontext);
        var files = new[] { ImageModelFile.FromFile(new byte[] { 137, 80, 78, 71 }, "image/png") };
        await model.DoGenerateAsync(
            new ImageCallOptions("Turn the cat into a dog") { Files = files },
            CancellationToken.None
        );
        JsonAssert.Equal(
            JsonNode.Parse(capture.Requests[0].Body),
            "{\"input_image\":\"data:image/png;base64,iVBORw==\",\"prompt\":\"Turn the cat into a dog\",\"samples\":1}"
        );
    }

    [Fact]
    [UpstreamTest(
        ImageTests
            + "Image Editing::should use correct URL for Kontext model (no text_to_image suffix)",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Kontext_edits_post_to_the_workflow_url()
    {
        var capture = KontextCapture();
        var model = Image(capture, Kontext);
        var files = new[] { ImageModelFile.FromFile(new byte[] { 137, 80, 78, 71 }, "image/png") };
        await model.DoGenerateAsync(
            new ImageCallOptions("Edit this image") { Files = files },
            CancellationToken.None
        );
        Assert.Equal(
            "https://api.fireworks.ai/inference/v1/workflows/" + Kontext,
            capture.Requests[0].Uri!.AbsoluteUri
        );
    }

    [Fact]
    [UpstreamTest(
        ImageTests + "Image Editing::should send edit request with URL-based file",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Edit_urls_are_sent_as_is()
    {
        var capture = KontextCapture();
        var model = Image(capture, Kontext);
        var files = new[] { ImageModelFile.FromUrl("https://example.com/input.png") };
        await model.DoGenerateAsync(
            new ImageCallOptions("Edit this image") { Files = files },
            CancellationToken.None
        );
        JsonAssert.Equal(
            JsonNode.Parse(capture.Requests[0].Body),
            "{\"input_image\":\"https://example.com/input.png\",\"prompt\":\"Edit this image\",\"samples\":1}"
        );
    }

    [Fact]
    [UpstreamTest(
        ImageTests + "Image Editing::should send edit request with base64 string data",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Edit_base64_data_keeps_its_encoding()
    {
        var capture = KontextCapture();
        var model = Image(capture, Kontext);
        var files = new[]
        {
            ImageModelFile.FromFile(
                Convert.FromBase64String("iVBORw0KGgoAAAANSUhEUgAAAAE="),
                "image/png"
            ),
        };
        await model.DoGenerateAsync(
            new ImageCallOptions("Edit this image") { Files = files },
            CancellationToken.None
        );
        JsonAssert.Equal(
            JsonNode.Parse(capture.Requests[0].Body),
            "{\"input_image\":\"data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAAAE=\",\"prompt\":\"Edit this image\",\"samples\":1}"
        );
    }

    [Fact]
    [UpstreamTest(
        ImageTests + "Image Editing::should warn when mask is provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task A_mask_warns()
    {
        var model = Image(KontextCapture(), Kontext);
        var files = new[] { ImageModelFile.FromFile(new byte[] { 137, 80, 78, 71 }, "image/png") };
        var mask = ImageModelFile.FromFile(new byte[] { 255, 255, 255, 0 }, "image/png");
        var result = await model.DoGenerateAsync(
            new ImageCallOptions("Edit with mask") { Files = files, Mask = mask },
            CancellationToken.None
        );
        Assert.Contains(result.CallWarnings, warning =>
            warning.Type == "unsupported"
            && warning.Feature == "mask"
            && warning.Message
                == "Fireworks Kontext models do not support explicit masks. Use the prompt to describe the areas to edit."
        );
    }

    [Fact]
    [UpstreamTest(
        ImageTests + "Image Editing::should pass provider options with edit request",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Edit_requests_include_provider_options()
    {
        var capture = KontextCapture();
        var model = Image(capture, Kontext);
        var files = new[] { ImageModelFile.FromFile(new byte[] { 137, 80, 78, 71 }, "image/png") };
        var seed = 42;
        var providerOptions = ChatTestSupport.Bag(
            "fireworks",
            "{\"output_format\":\"jpeg\",\"safety_tolerance\":2}"
        );
        await model.DoGenerateAsync(
            new ImageCallOptions("Edit with options")
            {
                AspectRatio = "16:9",
                Seed = seed,
                Files = files,
                ProviderOptions = providerOptions,
            },
            CancellationToken.None
        );
        JsonAssert.Equal(
            JsonNode.Parse(capture.Requests[0].Body),
            "{\"aspect_ratio\":\"16:9\",\"input_image\":\"data:image/png;base64,iVBORw==\",\"output_format\":\"jpeg\",\"prompt\":\"Edit with options\",\"safety_tolerance\":2,\"samples\":1,\"seed\":42}"
        );
    }
}
