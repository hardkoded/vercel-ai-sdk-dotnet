// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using System.Net;
using System.Text;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Vercel.AI.DeepInfra;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.DeepInfraTestSupport;
using ImageModelFile = Vercel.AI.Operations.ImageModelFile;

namespace Vercel.AI.Tests.Upstream.DeepInfra.DeepInfraImageModelTests;

/// <summary>Port of <c>deepinfra-image-model.test.ts</c> &gt; <c>DeepInfraImageModel</c> &gt; <c>Image Editing</c>.</summary>
public sealed class ImageEditingTests
{
    [Fact]
    [UpstreamTest(
        "packages/deepinfra/src/deepinfra-image-model.test.ts::DeepInfraImageModel > Image Editing::should send edit request with files",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Edits_post_files_to_the_openai_edits_route()
    {
        var capture = new RequestCaptureHandler { ResponseBody = EditResponse };
        var model = EditModel(capture);
        var files = new[] { Png() };
        var result = await model.DoGenerateAsync(
            new ImageCallOptions("Turn the cat into a dog") { Size = "1024x1024", Files = files },
            CancellationToken.None
        );
        Assert.Equal(EditedImage, Assert.Single(result.Images).Data);
        Assert.Equal(
            "https://edit.example.com/openai/images/edits",
            capture.Requests[0].Uri!.AbsoluteUri
        );
        Assert.Contains("name=model", capture.Requests[0].Body, StringComparison.Ordinal);
        Assert.Contains(
            "black-forest-labs/FLUX.1-Kontext-dev",
            capture.Requests[0].Body,
            StringComparison.Ordinal
        );
        Assert.Contains("1024x1024", capture.Requests[0].Body, StringComparison.Ordinal);
    }

    [Fact]
    [UpstreamTest(
        "packages/deepinfra/src/deepinfra-image-model.test.ts::DeepInfraImageModel > Image Editing::should send edit request with files and mask",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Edits_send_the_mask()
    {
        var capture = new RequestCaptureHandler { ResponseBody = EditResponse };
        var model = EditModel(capture);
        var files = new[] { Png() };
        var mask = ImageModelFile.FromFile(new byte[] { 255, 255, 255, 0 }, "image/png");
        var result = await model.DoGenerateAsync(
            new ImageCallOptions("Add a flamingo to the pool") { Files = files, Mask = mask },
            CancellationToken.None
        );
        Assert.Equal(EditedImage, Assert.Single(result.Images).Data);
        Assert.Equal(
            "https://edit.example.com/openai/images/edits",
            capture.Requests[0].Uri!.AbsoluteUri
        );
        Assert.Contains("name=mask", capture.Requests[0].Body, StringComparison.Ordinal);
    }

    [Fact]
    [UpstreamTest(
        "packages/deepinfra/src/deepinfra-image-model.test.ts::DeepInfraImageModel > Image Editing::should send edit request with multiple images",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Edits_send_every_image_under_the_same_field()
    {
        var capture = new RequestCaptureHandler { ResponseBody = EditResponse };
        var model = EditModel(capture);
        var files = new[] { Png(), Png() };
        var result = await model.DoGenerateAsync(
            new ImageCallOptions("Combine these images") { Files = files },
            CancellationToken.None
        );
        Assert.Equal(EditedImage, Assert.Single(result.Images).Data);
        Assert.Equal(2, Regex.Matches(capture.Requests[0].Body, "name=image;").Count);
    }

    [Fact]
    [UpstreamTest(
        "packages/deepinfra/src/deepinfra-image-model.test.ts::DeepInfraImageModel > Image Editing::should include response metadata for edit requests",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Edits_record_timestamp_headers_and_model_id()
    {
        var provider = DeepInfraProvider.Create(
            new OpenAICompatibleOptions
            {
                ApiKey = "secret",
                ImageBaseUrl = "https://edit.example.com/inference",
            },
            new RequestCaptureHandler { ResponseBody = EditResponse }
        );
        var model = new DeepInfraImageModel(provider, EditModelId, () => Stamp);
        var result = await model.DoGenerateAsync(
            new ImageCallOptions("Edit this image") { Files = new[] { Png() } },
            CancellationToken.None
        );
        Assert.Equal(Stamp, result.Response!.Timestamp);
        Assert.Equal(EditModelId, model.ModelId);
        Assert.NotEmpty(result.Response!.Headers);
    }

    [Fact]
    [UpstreamTest(
        "packages/deepinfra/src/deepinfra-image-model.test.ts::DeepInfraImageModel > Image Editing::should pass provider options in edit request",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Edits_send_provider_options_as_form_fields()
    {
        var capture = new RequestCaptureHandler { ResponseBody = EditResponse };
        var model = EditModel(capture);
        var files = new[] { Png() };
        var providerOptions = ChatTestSupport.Bag("deepinfra", "{\"guidance\":7.5}");
        await model.DoGenerateAsync(
            new ImageCallOptions("Edit with custom options")
            {
                Files = files,
                ProviderOptions = providerOptions,
            },
            CancellationToken.None
        );
        Assert.Equal(
            "https://edit.example.com/openai/images/edits",
            capture.Requests[0].Uri!.AbsoluteUri
        );
        Assert.Matches("name=guidance\\r\\n\\r\\n7.5\\r\\n", capture.Requests[0].Body);
    }
}
