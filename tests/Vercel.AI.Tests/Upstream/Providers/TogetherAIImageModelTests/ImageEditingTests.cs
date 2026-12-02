// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream;
using Vercel.AI.TogetherAI;
using static Vercel.AI.Tests.TogetherAITestSupport;

namespace Vercel.AI.Tests.TogetherAIImageModelTests;

/// <summary>Port of <c>togetherai-image-model.test.ts</c> &gt; <c>Image Editing</c>.</summary>
public sealed class ImageEditingTests
{
    [Fact]
    [UpstreamTest(
        "packages/togetherai/src/togetherai-image-model.test.ts::Image Editing::should throw error when mask is provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task A_mask_is_rejected()
    {
        var model = Image(new RequestCaptureHandler(), "black-forest-labs/FLUX.1-dev");
        var mask = ImageModelFile.FromFile(new byte[] { 255, 255, 255, 0 }, "image/png");
        var error = await Assert.ThrowsAsync<AiSdkException>(() =>
            model.DoGenerateAsync(
                new ImageCallOptions("edit") { Mask = mask },
                CancellationToken.None
            )
        );
        Assert.Equal(
            "Together AI does not support mask-based image editing. Use FLUX Kontext models (e.g., black-forest-labs/FLUX.1-kontext-pro) with a reference image and descriptive prompt instead.",
            error.Message
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/togetherai/src/togetherai-image-model.test.ts::Image Editing::should warn when multiple files are provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Extra_images_are_ignored()
    {
        var capture = new RequestCaptureHandler { ResponseBody = "{\"data\":[]}" };
        var model = Image(capture, "black-forest-labs/FLUX.1-dev");
        var files = new[]
        {
            ImageModelFile.FromUrl("https://example.test/a.png"),
            ImageModelFile.FromUrl("https://example.test/b.png"),
        };
        var result = await model.DoGenerateAsync(
            new ImageCallOptions("edit") { Files = files },
            CancellationToken.None
        );
        Assert.Contains(result.CallWarnings, warning =>
            warning.Message
            == "Together AI only supports a single input image. Additional images are ignored."
        );
        Assert.Equal(
            "https://example.test/a.png",
            JsonNode.Parse(capture.Requests[0].Body)!["image_url"]!.GetValue<string>()
        );
    }

    [Theory]
    [InlineData("black-forest-labs/FLUX.2-pro")]
    [InlineData("black-forest-labs/FLUX.2-flex")]
    [UpstreamTest(
        "packages/togetherai/src/togetherai-image-model.test.ts::Image Editing::should send standardized file inputs as image_url for %s",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Standardized_file_inputs_are_sent_as_image_url(string modelId)
    {
        var capture = new RequestCaptureHandler { ResponseBody = ImageResponse };
        var files = new[] { ImageModelFile.FromUrl("https://example.com/input.jpg") };
        await Image(capture, modelId)
            .DoGenerateAsync(
                new ImageCallOptions("Make the shirt yellow") { Files = files },
                CancellationToken.None
            );
        Assert.Equal(
            "{\"model\":\""
                + modelId
                + "\",\"prompt\":\"Make the shirt yellow\",\"response_format\":\"base64\",\"image_url\":\"https://example.com/input.jpg\"}",
            capture.Requests[0].Body
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/togetherai/src/togetherai-image-model.test.ts::Image Editing::should send image_url when URL file is provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task A_url_file_is_sent_as_image_url()
    {
        var capture = new RequestCaptureHandler { ResponseBody = ImageResponse };
        var model = Image(capture, DiffusionModel);
        var files = new[] { ImageModelFile.FromUrl("https://example.com/input.jpg") };
        await model.DoGenerateAsync(
            new ImageCallOptions("Make the shirt yellow") { Files = files },
            CancellationToken.None
        );
        Assert.Equal(
            "{\"model\":\"stabilityai/stable-diffusion-xl\",\"prompt\":\"Make the shirt yellow\",\"response_format\":\"base64\",\"image_url\":\"https://example.com/input.jpg\"}",
            capture.Requests[0].Body
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/togetherai/src/togetherai-image-model.test.ts::Image Editing::should convert Uint8Array file to data URI",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task File_bytes_are_sent_as_a_data_uri()
    {
        var capture = new RequestCaptureHandler { ResponseBody = ImageResponse };
        var model = Image(capture, DiffusionModel);
        var files = new[]
        {
            ImageModelFile.FromFile(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }, "image/png"),
        };
        await model.DoGenerateAsync(
            new ImageCallOptions("Transform this image") { Files = files },
            CancellationToken.None
        );
        var body = JsonNode.Parse(capture.Requests[0].Body)!;
        Assert.StartsWith(
            "data:image/png;base64,",
            body["image_url"]!.GetValue<string>(),
            StringComparison.Ordinal
        );
        Assert.Equal("Transform this image", body["prompt"]!.GetValue<string>());
    }

    [Fact]
    [UpstreamTest(
        "packages/togetherai/src/togetherai-image-model.test.ts::Image Editing::should convert file with base64 string data to data URI",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Base64_file_data_round_trips_into_the_data_uri()
    {
        const string Png =
            "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mNk+M9QDwADhgGAWjR9awAAAABJRU5ErkJggg==";
        var capture = new RequestCaptureHandler { ResponseBody = ImageResponse };
        var model = Image(capture, DiffusionModel);
        var files = new[] { ImageModelFile.FromFile(Convert.FromBase64String(Png), "image/png") };
        await model.DoGenerateAsync(
            new ImageCallOptions("Edit this") { Files = files },
            CancellationToken.None
        );
        Assert.Equal(
            "data:image/png;base64," + Png,
            JsonNode.Parse(capture.Requests[0].Body)!["image_url"]!.GetValue<string>()
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/togetherai/src/togetherai-image-model.test.ts::Image Editing::should pass provider options with image editing",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Provider_options_are_merged_into_an_edit()
    {
        var capture = new RequestCaptureHandler { ResponseBody = ImageResponse };
        var model = Image(capture, DiffusionModel);
        var files = new[] { ImageModelFile.FromUrl("https://example.com/input.jpg") };
        var providerOptions = Options("{\"steps\":28,\"guidance\":3.5}");
        await model.DoGenerateAsync(
            new ImageCallOptions("Transform the style")
            {
                Files = files,
                ProviderOptions = providerOptions,
            },
            CancellationToken.None
        );
        Assert.Equal(
            "{\"model\":\"stabilityai/stable-diffusion-xl\",\"prompt\":\"Transform the style\",\"response_format\":\"base64\",\"image_url\":\"https://example.com/input.jpg\",\"steps\":28,\"guidance\":3.5}",
            capture.Requests[0].Body
        );
    }
}
