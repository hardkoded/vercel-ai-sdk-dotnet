// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Fireworks;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream;
using static Vercel.AI.Tests.FireworksTestSupport;

namespace Vercel.AI.Tests.Upstream.Fireworks.FireworksImageModelTests;

/// <summary>Port of <c>fireworks-image-model.test.ts</c> &gt; <c>FireworksImageModel</c> &gt; <c>doGenerate</c>.</summary>
public sealed class DoGenerateTests
{
    [Fact]
    [UpstreamTest(
        "packages/fireworks/src/fireworks-image-model.test.ts::FireworksImageModel > doGenerate::should pass the correct parameters including aspect ratio and seed",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Image_requests_send_aspect_ratio_seed_and_samples()
    {
        var capture = new RequestCaptureHandler { ResponseBody = "PNG" };
        var model = Image(capture, Flux);
        var seed = 4;
        await model.DoGenerateAsync(
            new ImageCallOptions("A cute baby sea otter")
            {
                AspectRatio = "16:9",
                Count = 2,
                Seed = seed,
            },
            CancellationToken.None
        );
        var body = JsonNode.Parse(capture.Requests[0].Body)!;
        Assert.Equal("A cute baby sea otter", body["prompt"]!.GetValue<string>());
        Assert.Equal("16:9", body["aspect_ratio"]!.GetValue<string>());
        Assert.Equal(4, body["seed"]!.GetValue<int>());
        Assert.Equal(2, body["samples"]!.GetValue<int>());
    }

    [Fact]
    [UpstreamTest(
        "packages/fireworks/src/fireworks-image-model.test.ts::FireworksImageModel > doGenerate::should call the correct url",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Workflow_models_post_to_text_to_image()
    {
        var capture = new RequestCaptureHandler { ResponseBody = "PNG" };
        await Image(capture, Flux)
            .DoGenerateAsync(new ImageCallOptions("draw"), CancellationToken.None);
        Assert.EndsWith(
            "/workflows/" + Flux + "/text_to_image",
            capture.Requests[0].Uri!.AbsolutePath
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/fireworks/src/fireworks-image-model.test.ts::FireworksImageModel > doGenerate::should handle empty response body",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task An_empty_image_body_fails()
    {
        var capture = new RequestCaptureHandler { NullBody = true };
        var error = await Assert.ThrowsAsync<ApiException>(() =>
            Image(capture, Flux)
                .DoGenerateAsync(new ImageCallOptions("draw"), CancellationToken.None)
        );
        Assert.Equal("Response body is empty", error.Message);
        Assert.Equal(200, error.StatusCode);
        Assert.Equal(capture.Requests[0].Uri!.AbsoluteUri, error.Url);
        var values = Assert.IsType<JsonElement>(error.RequestBodyValues);
        Assert.Equal("draw", values.GetProperty("prompt").GetString());
    }

    [Fact]
    [UpstreamTest(
        "packages/fireworks/src/fireworks-image-model.test.ts::FireworksImageModel > doGenerate::should handle size parameter for supported models",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Size_supporting_models_send_width_and_height()
    {
        var capture = new RequestCaptureHandler { ResponseBody = "PNG" };
        await Image(capture, Sized)
            .DoGenerateAsync(
                new ImageCallOptions("draw") { Size = "1024x768" },
                CancellationToken.None
            );
        var body = JsonNode.Parse(capture.Requests[0].Body)!;
        Assert.Equal("1024", body["width"]!.GetValue<string>());
        Assert.Equal("768", body["height"]!.GetValue<string>());
        Assert.EndsWith("/image_generation/" + Sized, capture.Requests[0].Uri!.AbsolutePath);
    }

    [Fact]
    [UpstreamTest(
        ImageTests + "doGenerate::should pass headers",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Image_requests_send_json_and_custom_headers()
    {
        var capture = new RequestCaptureHandler { ResponseBody = "PNG" };
        var provider = FireworksProvider.Create(
            new OpenAICompatibleOptions { ApiKey = "secret" },
            capture
        );
        provider.Options.Headers["Custom-Provider-Header"] = "provider-header-value";
        var model = (FireworksImageModel)provider.ImageModel(Flux);
        var requestHeaders = new Dictionary<string, string?>
        {
            ["Custom-Request-Header"] = "request-header-value",
        };
        await model.DoGenerateAsync(
            new ImageCallOptions("A cute baby sea otter") { Headers = requestHeaders },
            CancellationToken.None
        );
        var headers = capture.Requests[0].Headers;
        Assert.StartsWith("application/json", headers["Content-Type"], StringComparison.Ordinal);
        Assert.Equal("provider-header-value", headers["Custom-Provider-Header"]);
        Assert.Equal("request-header-value", headers["Custom-Request-Header"]);
    }

    [Fact]
    [UpstreamTest(
        ImageTests + "doGenerate::should handle API errors",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Image_api_errors_keep_the_status_and_body()
    {
        var capture = new RequestCaptureHandler
        {
            Status = HttpStatusCode.BadRequest,
            ResponseBody = "Bad Request",
        };
        var error = await Assert.ThrowsAsync<BadRequestException>(() =>
            Image(capture, Flux)
                .DoGenerateAsync(
                    new ImageCallOptions("A cute baby sea otter"),
                    CancellationToken.None
                )
        );
        Assert.Equal("Bad Request", error.Message);
        Assert.Equal(400, error.StatusCode);
        Assert.Equal("Bad Request", error.ResponseBody);
        Assert.Equal(
            "https://api.fireworks.ai/inference/v1/workflows/" + Flux + "/text_to_image",
            capture.Requests[0].Uri!.AbsoluteUri
        );
        Assert.Equal(
            "A cute baby sea otter",
            JsonNode.Parse(capture.Requests[0].Body)!["prompt"]!.GetValue<string>()
        );
    }

    [Fact]
    [UpstreamTest(
        ImageTests + "doGenerate::should pass typed workflow provider options to the API",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Workflow_provider_options_are_merged_into_the_body()
    {
        var capture = new RequestCaptureHandler { ResponseBody = "PNG" };
        var model = Image(capture, Flux);
        var providerOptions = ChatTestSupport.Bag(
            "fireworks",
            "{\"guidance_scale\":4.5,\"num_inference_steps\":8}"
        );
        await model.DoGenerateAsync(
            new ImageCallOptions("A cute baby sea otter")
            {
                AspectRatio = "1:1",
                ProviderOptions = providerOptions,
            },
            CancellationToken.None
        );
        JsonAssert.Equal(
            JsonNode.Parse(capture.Requests[0].Body),
            "{\"aspect_ratio\":\"1:1\",\"guidance_scale\":4.5,\"num_inference_steps\":8,\"prompt\":\"A cute baby sea otter\",\"samples\":1}"
        );
    }

    [Fact]
    [UpstreamTest(
        ImageTests + "doGenerate::should pass typed image_generation provider options to the API",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Image_generation_provider_options_are_merged_into_the_body()
    {
        var capture = new RequestCaptureHandler { ResponseBody = "PNG" };
        var model = Image(capture, Sized);
        var providerOptions = ChatTestSupport.Bag("fireworks", "{\"cfg_scale\":10,\"steps\":30}");
        await model.DoGenerateAsync(
            new ImageCallOptions("A cute baby sea otter")
            {
                Size = "1024x1024",
                ProviderOptions = providerOptions,
            },
            CancellationToken.None
        );
        JsonAssert.Equal(
            JsonNode.Parse(capture.Requests[0].Body),
            "{\"cfg_scale\":10,\"height\":\"1024\",\"prompt\":\"A cute baby sea otter\",\"samples\":1,\"steps\":30,\"width\":\"1024\"}"
        );
    }

    [Fact]
    [UpstreamTest(
        ImageTests + "doGenerate::should reject invalid provider options",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Invalid_provider_options_are_rejected()
    {
        var capture = new RequestCaptureHandler { ResponseBody = "PNG" };
        var model = Image(capture, Flux);
        var providerOptions = ChatTestSupport.Bag("fireworks", "{\"output_format\":\"webp\"}");
        var error = await Assert.ThrowsAsync<InvalidArgumentException>(() =>
            model.DoGenerateAsync(
                new ImageCallOptions("A cute baby sea otter") { ProviderOptions = providerOptions },
                CancellationToken.None
            )
        );
        Assert.Contains(
            "invalid fireworks provider options",
            error.Message,
            StringComparison.Ordinal
        );
        Assert.Empty(capture.Requests);
    }

    [Fact]
    [UpstreamTest(
        ImageTests + "doGenerate::should respect the abort signal",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Cancelling_the_token_aborts_the_call()
    {
        using var cancellation = new CancellationTokenSource();
        var model = (FireworksImageModel)
            FireworksProvider
                .Create(new OpenAICompatibleOptions { ApiKey = "secret" }, new PendingHandler())
                .ImageModel(Flux);
        var call = model.DoGenerateAsync(
            new ImageCallOptions("A cute baby sea otter"),
            cancellation.Token
        );
        cancellation.Cancel();
        await Assert.ThrowsAsync<ApiUserAbortException>(() => call);
    }

    [Fact]
    [UpstreamTest(
        ImageTests + "doGenerate::should use custom fetch function when provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task The_custom_handler_receives_the_request()
    {
        var capture = new RequestCaptureHandler { ResponseBody = "mock-image-data" };
        var result = await Image(capture, Flux)
            .DoGenerateAsync(new ImageCallOptions("A cute baby sea otter"), CancellationToken.None);
        Assert.Single(capture.Requests);
        Assert.Equal(
            "mock-image-data",
            System.Text.Encoding.UTF8.GetString(result.Images[0].Data!)
        );
    }

    [Fact]
    [UpstreamTest(
        ImageTests + "doGenerate::should pass samples parameter to API",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Count_is_sent_as_samples()
    {
        var capture = new RequestCaptureHandler { ResponseBody = "PNG" };
        await Image(capture, Flux)
            .DoGenerateAsync(
                new ImageCallOptions("A cute baby sea otter") { Count = 42 },
                CancellationToken.None
            );
        Assert.Equal(42, JsonNode.Parse(capture.Requests[0].Body)!["samples"]!.GetValue<int>());
    }
}
