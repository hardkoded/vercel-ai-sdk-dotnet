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

/// <summary>Port of <c>togetherai-image-model.test.ts</c> &gt; <c>doGenerate</c>.</summary>
public sealed class DoGenerateTests
{
    [Fact]
    [UpstreamTest(
        "packages/togetherai/src/togetherai-image-model.test.ts::doGenerate::should pass the correct parameters including size and seed",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Image_generation_sends_width_height_and_seed()
    {
        var capture = new RequestCaptureHandler { ResponseBody = "{\"data\":[]}" };
        var model = Image(capture, "black-forest-labs/FLUX.1-dev");
        var seed = 7;
        await model.DoGenerateAsync(
            new ImageCallOptions("a cat") { Size = "1024x1024", Seed = seed },
            CancellationToken.None
        );
        var body = JsonNode.Parse(capture.Requests[0].Body)!;
        Assert.Equal("black-forest-labs/FLUX.1-dev", body["model"]!.GetValue<string>());
        Assert.Equal("a cat", body["prompt"]!.GetValue<string>());
        Assert.Equal("base64", body["response_format"]!.GetValue<string>());
        Assert.Equal(1024, body["width"]!.GetValue<int>());
        Assert.Equal(1024, body["height"]!.GetValue<int>());
        Assert.Equal(7, body["seed"]!.GetValue<int>());
        Assert.Null(body["n"]);
    }

    [Fact]
    [UpstreamTest(
        "packages/togetherai/src/togetherai-image-model.test.ts::doGenerate::should omit seed from request body when seed is undefined",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task An_unset_seed_is_omitted()
    {
        var capture = new RequestCaptureHandler { ResponseBody = "{\"data\":[]}" };
        await Image(capture, "black-forest-labs/FLUX.1-dev")
            .DoGenerateAsync(new ImageCallOptions("a cat"), CancellationToken.None);
        Assert.Null(JsonNode.Parse(capture.Requests[0].Body)!["seed"]);
    }

    [Fact]
    [UpstreamTest(
        "packages/togetherai/src/togetherai-image-model.test.ts::doGenerate::should include n parameter when requesting multiple images",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Multiple_images_send_n()
    {
        var capture = new RequestCaptureHandler { ResponseBody = "{\"data\":[]}" };
        await Image(capture, "black-forest-labs/FLUX.1-dev")
            .DoGenerateAsync(new ImageCallOptions("a cat") { Count = 3 }, CancellationToken.None);
        Assert.Equal(3, JsonNode.Parse(capture.Requests[0].Body)!["n"]!.GetValue<int>());
    }

    [Fact]
    [UpstreamTest(
        "packages/togetherai/src/togetherai-image-model.test.ts::doGenerate::should call the correct url",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Image_generation_posts_to_images_generations()
    {
        var capture = new RequestCaptureHandler { ResponseBody = "{\"data\":[]}" };
        await Image(capture, "black-forest-labs/FLUX.1-dev")
            .DoGenerateAsync(new ImageCallOptions("a cat"), CancellationToken.None);
        Assert.Equal(
            "https://api.together.xyz/v1/images/generations",
            capture.Requests[0].Uri!.GetLeftPart(UriPartial.Path)
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/togetherai/src/togetherai-image-model.test.ts::doGenerate::should pass headers",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Image_calls_pass_headers()
    {
        var capture = new RequestCaptureHandler { ResponseBody = "{\"data\":[]}" };
        var model = Image(capture, "black-forest-labs/FLUX.1-dev");
        var requestHeaders = new Dictionary<string, string?> { ["X-Custom"] = "yes" };
        await model.DoGenerateAsync(
            new ImageCallOptions("a cat") { Headers = requestHeaders },
            CancellationToken.None
        );
        Assert.Equal("yes", capture.Requests[0].Headers["X-Custom"]);
        Assert.Equal("Bearer secret", capture.Requests[0].Headers["Authorization"]);
    }

    [Fact]
    [UpstreamTest(
        "packages/togetherai/src/togetherai-image-model.test.ts::doGenerate::should omit diffusion options for non-diffusion models",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Non_diffusion_models_drop_diffusion_options_and_seed()
    {
        var capture = new RequestCaptureHandler { ResponseBody = ImageResponse };
        var model = Image(capture, "google/gemini-3-pro-image");
        var seed = 42;
        var providerOptions = Options(
            "{\"steps\":20,\"guidance\":3.5,\"negative_prompt\":\"blurry\",\"disable_safety_checker\":true,\"additional_param\":\"value\"}"
        );
        var result = await model.DoGenerateAsync(
            new ImageCallOptions(TogetherAITestSupport.Prompt)
            {
                Size = "1264x848",
                Seed = seed,
                ProviderOptions = providerOptions,
            },
            CancellationToken.None
        );
        Assert.Equal(
            "{\"model\":\"google/gemini-3-pro-image\",\"prompt\":\"A cute baby sea otter\",\"response_format\":\"base64\",\"width\":1264,\"height\":848,\"additional_param\":\"value\"}",
            capture.Requests[0].Body
        );
        Assert.Equal(2, result.CallWarnings.Count);
        Assert.Equal("unsupported", result.CallWarnings[0].Type);
        Assert.Equal("aspectRatio", result.CallWarnings[0].Feature);
        Assert.Equal(
            "This model does not support the `aspectRatio` option. Use `size` instead.",
            result.CallWarnings[0].Message
        );
        var warning = result.CallWarnings[1];
        Assert.Equal("unsupported", warning.Type);
        Assert.Equal("seed", warning.Feature);
        Assert.Equal(
            "The google/gemini-3-pro-image model does not support the `seed` option.",
            warning.Message
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/togetherai/src/togetherai-image-model.test.ts::doGenerate::should handle API errors",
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
            Image(capture, DiffusionModel)
                .DoGenerateAsync(
                    new ImageCallOptions(TogetherAITestSupport.Prompt),
                    CancellationToken.None
                )
        );
        Assert.Equal("Bad Request", error.Message);
    }

    [Fact]
    [UpstreamTest(
        "packages/togetherai/src/togetherai-image-model.test.ts::doGenerate::should respect the abort signal",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Image_generation_honors_cancellation()
    {
        using var cancellation = new CancellationTokenSource();
        var provider = TogetherAIProvider.Create(
            new OpenAICompatibleOptions { ApiKey = "secret" },
            new PendingHandler()
        );
        var generating = provider
            .ImageModel(DiffusionModel)
            .DoGenerateAsync(
                new ImageCallOptions(TogetherAITestSupport.Prompt),
                cancellation.Token
            );
        cancellation.Cancel();
        await Assert.ThrowsAsync<ApiUserAbortException>(() => generating);
    }
}
