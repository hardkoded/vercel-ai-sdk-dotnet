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

/// <summary>Port of <c>deepinfra-image-model.test.ts</c> &gt; <c>DeepInfraImageModel</c> &gt; <c>doGenerate</c>.</summary>
public sealed class DoGenerateTests
{
    [Fact]
    [UpstreamTest(
        "packages/deepinfra/src/deepinfra-image-model.test.ts::DeepInfraImageModel > doGenerate::should pass the correct parameters including aspect ratio and seed",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Image_requests_send_aspect_ratio_seed_and_count()
    {
        var capture = new RequestCaptureHandler { ResponseBody = "{\"images\":[]}" };
        var model = Image(capture, "stabilityai/sdxl");
        var seed = 3;
        await model.DoGenerateAsync(
            new ImageCallOptions("a cat")
            {
                AspectRatio = "16:9",
                Count = 2,
                Seed = seed,
            },
            CancellationToken.None
        );
        var body = JsonNode.Parse(capture.Requests[0].Body)!;
        Assert.Equal("a cat", body["prompt"]!.GetValue<string>());
        Assert.Equal("16:9", body["aspect_ratio"]!.GetValue<string>());
        Assert.Equal(2, body["num_images"]!.GetValue<int>());
        Assert.Equal(3, body["seed"]!.GetValue<int>());
    }

    [Fact]
    [UpstreamTest(
        "packages/deepinfra/src/deepinfra-image-model.test.ts::DeepInfraImageModel > doGenerate::should call the correct url",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Image_requests_use_the_inference_route()
    {
        var capture = new RequestCaptureHandler { ResponseBody = "{\"images\":[]}" };
        await Image(capture, "stabilityai/sdxl")
            .DoGenerateAsync(new ImageCallOptions("a cat"), CancellationToken.None);
        Assert.Equal(
            "https://api.deepinfra.com/v1/inference/stabilityai/sdxl",
            capture.Requests[0].Uri!.AbsoluteUri
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/deepinfra/src/deepinfra-image-model.test.ts::DeepInfraImageModel > doGenerate::should handle size parameter",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Size_is_sent_as_width_and_height()
    {
        var capture = new RequestCaptureHandler { ResponseBody = "{\"images\":[]}" };
        await Image(capture, "stabilityai/sdxl")
            .DoGenerateAsync(
                new ImageCallOptions("a cat") { Size = "1024x768" },
                CancellationToken.None
            );
        var body = JsonNode.Parse(capture.Requests[0].Body)!;
        Assert.Equal("1024", body["width"]!.GetValue<string>());
        Assert.Equal("768", body["height"]!.GetValue<string>());
    }

    [Fact]
    [UpstreamTest(
        "packages/deepinfra/src/deepinfra-image-model.test.ts::DeepInfraImageModel > doGenerate::should pass headers",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Image_requests_send_provider_and_request_headers()
    {
        var capture = new RequestCaptureHandler { ResponseBody = ImageResponse };
        var options = new OpenAICompatibleOptions { ApiKey = "secret" };
        options.Headers["Custom-Provider-Header"] = "provider-header-value";
        var model = (DeepInfraImageModel)
            DeepInfraProvider.Create(options, capture).ImageModel(ImageModelId);
        var requestHeaders = new Dictionary<string, string?>
        {
            ["Custom-Request-Header"] = "request-header-value",
        };
        await model.DoGenerateAsync(
            new ImageCallOptions(DeepInfraTestSupport.Prompt) { Headers = requestHeaders },
            CancellationToken.None
        );
        var headers = capture.Requests[0].Headers;
        Assert.StartsWith("application/json", headers["Content-Type"], StringComparison.Ordinal);
        Assert.Equal("provider-header-value", headers["Custom-Provider-Header"]);
        Assert.Equal("request-header-value", headers["Custom-Request-Header"]);
    }

    [Fact]
    [UpstreamTest(
        "packages/deepinfra/src/deepinfra-image-model.test.ts::DeepInfraImageModel > doGenerate::should handle API errors",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Image_errors_use_the_provider_message()
    {
        var capture = new RequestCaptureHandler
        {
            Status = HttpStatusCode.BadRequest,
            ResponseBody = "{\"error\":{\"message\":\"Bad Request\"}}",
        };
        var error = await Assert.ThrowsAnyAsync<ApiException>(() =>
            Image(capture, ImageModelId)
                .DoGenerateAsync(
                    new ImageCallOptions(DeepInfraTestSupport.Prompt),
                    CancellationToken.None
                )
        );
        Assert.Contains("Bad Request", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    [UpstreamTest(
        "packages/deepinfra/src/deepinfra-image-model.test.ts::DeepInfraImageModel > doGenerate::should respect the abort signal",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Image_generation_honors_cancellation()
    {
        using var cancellation = new CancellationTokenSource();
        var provider = DeepInfraProvider.Create(
            new OpenAICompatibleOptions { ApiKey = "secret" },
            new PendingHandler()
        );
        var generating = provider
            .ImageModel(ImageModelId)
            .DoGenerateAsync(new ImageCallOptions(DeepInfraTestSupport.Prompt), cancellation.Token);
        cancellation.Cancel();
        await Assert.ThrowsAsync<ApiUserAbortException>(() => generating);
    }
}
