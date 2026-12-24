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
        Assert.Contains("name=\"model\"", capture.Requests[0].Body, StringComparison.Ordinal);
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
        var mask = ImageModelFile.FromUrl("data:image/png;base64,bWFzaw==");
        var result = await model.DoGenerateAsync(
            new ImageCallOptions("Add a flamingo to the pool") { Files = files, Mask = mask },
            CancellationToken.None
        );
        Assert.Equal(EditedImage, Assert.Single(result.Images).Data);
        Assert.Equal(
            "https://edit.example.com/openai/images/edits",
            capture.Requests[0].Uri!.AbsoluteUri
        );
        Assert.Contains(
            "name=\"mask\"; filename=\"blob\"",
            capture.Requests[0].Body,
            StringComparison.Ordinal
        );
        Assert.Contains("\r\n\r\nmask\r\n", capture.Requests[0].Body, StringComparison.Ordinal);
    }

    [Fact]
    [UpstreamTest(
        "packages/deepinfra/src/deepinfra-image-model.test.ts::DeepInfraImageModel > Image Editing::should send edit request with multiple images",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Edits_send_every_image_under_the_same_field()
    {
        var capture = new RequestCaptureHandler { ResponseBody = EditResponse };
        // The first request downloads the URL input.
        capture.Bodies.Enqueue("downloaded");
        var options = new OpenAICompatibleOptions
        {
            ApiKey = "secret",
            ImageBaseUrl = "https://edit.example.com/inference",
            DownloadHttpClient = new HttpClient(capture),
        };
        var model = DeepInfraProvider.Create(options, capture).ImageModel(EditModelId);
        var files = new[] { Png(), ImageModelFile.FromUrl("https://example.com/two.png") };
        var result = await model.DoGenerateAsync(
            new ImageCallOptions("Combine these images") { Files = files },
            CancellationToken.None
        );
        Assert.Equal(EditedImage, Assert.Single(result.Images).Data);
        Assert.Equal("https://example.com/two.png", capture.Requests[0].Uri!.AbsoluteUri);
        Assert.False(capture.Requests[0].Headers.ContainsKey("Authorization"));
        var parts = capture.Requests[^1].Body.Split("name=\"image\"; filename=\"blob\"");
        Assert.Equal(3, parts.Length);
        Assert.Contains("downloaded", parts[2], StringComparison.Ordinal);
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
        var providerOptions = ChatTestSupport.Bag(
            "deepinfra",
            "{\"guidance\":7.5,\"tags\":[\"a\",\"b\"]}"
        );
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
        Assert.Matches("name=\"guidance\"\r\n\r\n7.5\r\n", capture.Requests[0].Body);
        Assert.Matches("name=\"tags\"\r\n\r\na\r\n", capture.Requests[0].Body);
        Assert.Matches("name=\"tags\"\r\n\r\nb\r\n", capture.Requests[0].Body);
    }
}
