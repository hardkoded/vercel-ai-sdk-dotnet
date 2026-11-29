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

/// <summary>Port of <c>bytedance-image-model.test.ts</c> &gt; <c>ByteDanceImageModel</c> &gt; <c>doGenerate</c>.</summary>
public sealed class DoGenerateTests
{
    private const string Prefix =
        "packages/bytedance/src/bytedance-image-model.test.ts::ByteDanceImageModel > doGenerate::";

    [Fact]
    [UpstreamTest(
        Prefix + "should send a JSON text-to-image request to /images/generations",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_send_a_JSON_text_to_image_request_to__images_generations()
    {
        var handler = ImageHandler();
        await ImageModel(handler)
            .DoGenerateAsync(
                ImageCall(size: "2048x2048", options: "{\"watermark\":false}"),
                CancellationToken.None
            )
            .ConfigureAwait(false);
        Assert.Equal(
            "https://api.example.com/images/generations",
            handler.Calls[0].Uri.AbsoluteUri
        );
        JsonAssert.Equal(
            Body(handler),
            "{\"model\":\""
                + ImageModelId
                + "\",\"prompt\":\""
                + ByteDanceImageModelFixture.ImagePrompt
                + "\",\"size\":\"2048x2048\",\"watermark\":false,\"response_format\":\"b64_json\"}"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should map typed provider options to ByteDance request fields",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_map_typed_provider_options_to_ByteDance_request_fields()
    {
        var handler = ImageHandler();
        await ImageModel(handler)
            .DoGenerateAsync(
                ImageCall(
                    options: "{\"sequentialImageGeneration\":\"auto\",\"maxImages\":4,\"outputFormat\":\"png\",\"optimizePromptMode\":\"fast\"}"
                ),
                CancellationToken.None
            )
            .ConfigureAwait(false);
        JsonAssert.Equal(
            Body(handler),
            "{\"model\":\""
                + ImageModelId
                + "\",\"prompt\":\""
                + ByteDanceImageModelFixture.ImagePrompt
                + "\",\"sequential_image_generation\":\"auto\",\"sequential_image_generation_options\":{\"max_images\":4},\"output_format\":\"png\",\"optimize_prompt_options\":{\"mode\":\"fast\"},\"response_format\":\"b64_json\"}"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should let a resolution-level size override the top-level pixel size",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_let_a_resolution_level_size_override_the_top_level_pixel_size()
    {
        var handler = ImageHandler();
        await ImageModel(handler)
            .DoGenerateAsync(
                ImageCall(size: "2048x2048", options: "{\"size\":\"2K\"}"),
                CancellationToken.None
            )
            .ConfigureAwait(false);
        Assert.Equal("2K", Body(handler)["size"]!.GetValue<string>());
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should pass through unknown provider options unchanged",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_pass_through_unknown_provider_options_unchanged()
    {
        var handler = ImageHandler();
        await ImageModel(handler)
            .DoGenerateAsync(ImageCall(options: "{\"seed\":42}"), CancellationToken.None)
            .ConfigureAwait(false);
        Assert.Equal(42, Body(handler)["seed"]!.GetValue<int>());
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should warn for unsupported settings (aspectRatio, seed, mask)",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_warn_for_unsupported_settings_aspectRatio__seed__mask()
    {
        var call = ImageCall(
            aspectRatio: "16:9",
            seed: 123,
            mask: ImageModelFile.FromFile(new byte[] { 1 }, "image/png")
        );
        var result = await ImageModel(ImageHandler())
            .DoGenerateAsync(call, CancellationToken.None)
            .ConfigureAwait(false);
        Assert.Equal(
            new[] { "aspectRatio", "seed", "mask" },
            result.Warnings.Select(warning => warning.Feature)
        );
    }

    [Fact]
    [UpstreamTest(Prefix + "should pass headers", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_pass_headers()
    {
        var handler = ImageHandler();
        await ImageModel(
                handler,
                providerHeaders: new Dictionary<string, string>
                {
                    ["Custom-Provider-Header"] = "provider-header-value",
                }
            )
            .DoGenerateAsync(
                ImageCall(
                    headers: new Dictionary<string, string>
                    {
                        ["Custom-Request-Header"] = "request-header-value",
                    }
                ),
                CancellationToken.None
            )
            .ConfigureAwait(false);
        var call = handler.Calls[0];
        Assert.Equal("application/json", call.Header("Content-Type"));
        Assert.Equal("provider-header-value", call.Header("Custom-Provider-Header"));
        Assert.Equal("request-header-value", call.Header("Custom-Request-Header"));
    }

    [Fact]
    [UpstreamTest(Prefix + "should handle API errors", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_handle_API_errors()
    {
        var handler = new ParityHandler(_ =>
            Error(
                HttpStatusCode.BadRequest,
                "{\"error\":{\"message\":\"Invalid prompt content\",\"code\":\"InvalidParameter\"}}"
            )
        );
        var error = await Assert
            .ThrowsAsync<BadRequestException>(() =>
                ImageModel(handler).DoGenerateAsync(ImageCall(), CancellationToken.None)
            )
            .ConfigureAwait(false);
        Assert.Equal("Invalid prompt content", error.Message);
        Assert.Equal(400, error.StatusCode);
        Assert.Equal("https://api.example.com/images/generations", error.Url);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should return the raw b64_json content",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_return_the_raw_b64_json_content()
    {
        var result = await ImageModel(ImageHandler())
            .DoGenerateAsync(ImageCall(), CancellationToken.None)
            .ConfigureAwait(false);
        Assert.Equal(new object?[] { "test1234", "test5678" }, result.Images);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should include timestamp, headers and modelId in response",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_include_timestamp__headers_and_modelId_in_response()
    {
        var result = await ImageModel(ImageHandler(), () => TestDate)
            .DoGenerateAsync(ImageCall(), CancellationToken.None)
            .ConfigureAwait(false);
        Assert.Equal(TestDate.UtcDateTime, result.Response.Timestamp);
        Assert.Equal(ImageModelId, result.Response.ModelId);
        Assert.NotNull(result.Response.Headers);
    }
}
