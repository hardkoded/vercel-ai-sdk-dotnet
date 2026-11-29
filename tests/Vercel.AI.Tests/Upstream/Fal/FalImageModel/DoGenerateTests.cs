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

/// <summary>Port of <c>fal-image-model.test.ts</c> &gt; <c>FalImageModel</c> &gt; <c>doGenerate</c>.</summary>
public sealed class DoGenerateTests
{
    [Fact]
    [UpstreamTest(
        ImagePrefix + "doGenerate::should pass the correct parameters including size",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_pass_the_correct_parameters_including_size()
    {
        var handler = Server();
        await Generate(
            handler,
            Call(size: "1024x1024", seed: 123, fal: "{\"additional_param\":\"value\"}")
        );
        JsonAssert.Equal(
            JsonNode.Parse(handler.Calls[0].Text),
            "{\"prompt\":\"A cute baby sea otter\",\"seed\":123,\"image_size\":{\"width\":1024,\"height\":1024},\"num_images\":1,\"additional_param\":\"value\"}"
        );
    }

    [Fact]
    [UpstreamTest(
        ImagePrefix + "doGenerate::should convert camelCase provider options to snake_case for API",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_convert_camelCase_provider_options_to_snake_case_for_API()
    {
        var handler = Server();
        var result = await Generate(
            handler,
            Call(
                fal: "{\"imageUrl\":\"https://example.com/image.png\",\"guidanceScale\":7.5,\"numInferenceSteps\":50,\"enableSafetyChecker\":false}"
            )
        );
        JsonAssert.Equal(
            JsonNode.Parse(handler.Calls[0].Text),
            "{\"prompt\":\"A cute baby sea otter\",\"num_images\":1,\"image_url\":\"https://example.com/image.png\",\"guidance_scale\":7.5,\"num_inference_steps\":50,\"enable_safety_checker\":false}"
        );
        Assert.Empty(result.Warnings);
    }

    [Fact]
    [UpstreamTest(
        ImagePrefix
            + "doGenerate::should accept deprecated snake_case provider options with warning",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_accept_deprecated_snake_case_provider_options_with_warning()
    {
        var handler = Server();
        var result = await Generate(
            handler,
            Call(
                fal: "{\"image_url\":\"https://example.com/image.png\",\"guidance_scale\":7.5,\"num_inference_steps\":50}"
            )
        );
        JsonAssert.Equal(
            JsonNode.Parse(handler.Calls[0].Text),
            "{\"prompt\":\"A cute baby sea otter\",\"num_images\":1,\"image_url\":\"https://example.com/image.png\",\"guidance_scale\":7.5,\"num_inference_steps\":50}"
        );
        var warning = Assert.Single(result.Warnings);
        Assert.Equal("other", warning.Type);
        Assert.Contains("deprecated snake_case", warning.Message);
        Assert.Contains("'image_url' (use 'imageUrl')", warning.Message);
        Assert.Contains("'guidance_scale' (use 'guidanceScale')", warning.Message);
        Assert.Contains("'num_inference_steps' (use 'numInferenceSteps')", warning.Message);
    }

    [Fact]
    [UpstreamTest(
        ImagePrefix + "doGenerate::should convert aspect ratio to size",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_convert_aspect_ratio_to_size()
    {
        var handler = Server();
        await Generate(handler, Call(aspectRatio: "16:9", fal: "{}"));
        JsonAssert.Equal(
            JsonNode.Parse(handler.Calls[0].Text),
            "{\"prompt\":\"A cute baby sea otter\",\"image_size\":\"landscape_16_9\",\"num_images\":1}"
        );
    }

    [Fact]
    [UpstreamTest(
        ImagePrefix + "doGenerate::should pass headers",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_pass_headers()
    {
        var handler = Server();
        var options = new OpenAICompatibleOptions { BaseUrl = "https://api.example.com" };
        options.Headers["Custom-Provider-Header"] = "provider-header-value";
        var model = new FalImageModelType(
            FalProviderType.Create(options, handler),
            "fal-ai/qwen-image"
        );
        await model.DoGenerateAsync(
            Call(
                headers: new Dictionary<string, string>
                {
                    ["Custom-Request-Header"] = "request-header-value",
                }
            ),
            CancellationToken.None
        );
        var call = handler.Calls[0];
        Assert.Equal(GenerateUrl, call.Uri.AbsoluteUri);
        Assert.Equal("application/json", call.Header("Content-Type"));
        Assert.Equal("provider-header-value", call.Header("Custom-Provider-Header"));
        Assert.Equal("request-header-value", call.Header("Custom-Request-Header"));
    }

    [Fact]
    [UpstreamTest(
        ImagePrefix + "doGenerate::should handle API errors",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_handle_API_errors()
    {
        var handler = Server();
        handler.Respond = _ => new HttpResponseMessage(HttpStatusCode.BadRequest)
        {
            Content = new StringContent(
                "{\"detail\":[{\"loc\":[\"prompt\"],\"msg\":\"Invalid prompt\",\"type\":\"value_error\"}]}"
            ),
        };
        var error = await Assert.ThrowsAsync<BadRequestException>(() => Generate(handler, Call()));
        Assert.Equal("prompt: Invalid prompt", error.Message);
        Assert.Equal(400, error.StatusCode);
        Assert.Equal(GenerateUrl, Assert.Single(handler.Calls).Uri.AbsoluteUri);
    }
}
