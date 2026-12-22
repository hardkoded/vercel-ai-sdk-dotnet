// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Text;
using System.Text.Json.Nodes;
using Vercel.AI.Luma;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Tests.MoreProviders;
using Vercel.AI.Util;
using static Vercel.AI.Tests.Upstream.Luma.LumaFixture;
using LumaProviderType = Vercel.AI.Luma.LumaProvider;

namespace Vercel.AI.Tests.Upstream.Luma.LumaImageModel;

/// <summary>Port of <c>luma-image-model.test.ts</c> &gt; <c>LumaImageModel</c> &gt; <c>doGenerate</c>.</summary>
public sealed class DoGenerateTests
{
    private const string Prefix =
        "packages/luma/src/luma-image-model.test.ts::LumaImageModel > doGenerate::";
    private const string Prompt = "A cute baby sea otter";

    [Fact]
    [UpstreamTest(
        Prefix + "should encode the generation ID as a single URL path segment",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_encode_the_generation_ID_as_a_single_URL_path_segment()
    {
        var generationId = "abc/../../internal";
        var queued =
            "{\"id\":\""
            + generationId
            + "\",\"generation_type\":\"image\",\"state\":\"queued\",\"created_at\":\"2024-01-01T00:00:00Z\",\"model\":\"test-model\",\"request\":{\"generation_type\":\"image\",\"model\":\"test-model\",\"prompt\":\""
            + Prompt
            + "\"}}";
        var completed =
            "{\"id\":\""
            + generationId
            + "\",\"generation_type\":\"image\",\"state\":\"completed\",\"created_at\":\"2024-01-01T00:00:00Z\",\"assets\":{\"image\":\"https://api.example.com/image.png\"},\"model\":\"test-model\",\"request\":{\"generation_type\":\"image\",\"model\":\"test-model\",\"prompt\":\""
            + Prompt
            + "\"}}";
        var handler = new ParityHandler(call =>
            call.Uri.AbsoluteUri switch
            {
                "https://api.example.com/dream-machine/v1/generations/image" => ParityHandler.Json(
                    queued
                ),
                "https://api.example.com/dream-machine/v1/generations/abc%2F..%2F..%2Finternal" =>
                    ParityHandler.Json(completed),
                "https://api.example.com/image.png" => ParityHandler.Bytes(
                    Encoding.UTF8.GetBytes("test-binary-content"),
                    null
                ),
                _ => new HttpResponseMessage(HttpStatusCode.NotFound),
            }
        );
        var options = new OpenAICompatibleOptions { BaseUrl = "https://api.example.com" };
        options.Headers["api-key"] = "test-key";

        await LumaProviderType
            .Create(options, handler)
            .GenerateImageAsync(
                "test-model",
                new LumaImageRequest(Prompt) { AspectRatio = "16:9" },
                CancellationToken.None
            );

        Assert.Equal(
            "https://api.example.com/dream-machine/v1/generations/"
                + Uri.EscapeDataString(generationId),
            handler.Calls[1].Uri.AbsoluteUri
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should pass the correct parameters including aspect ratio",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_pass_the_correct_parameters_including_aspect_ratio()
    {
        var handler = Server();
        await Generate(
            handler,
            new LumaImageRequest(LumaFixture.Prompt)
            {
                AspectRatio = "16:9",
                ProviderOptions = OperationJson.ToDictionary(
                    Options("{\"additional_param\":\"value\"}")
                ),
            }
        );
        JsonAssert.Equal(
            JsonNode.Parse(handler.Calls[0].Text),
            "{\"prompt\":\"A cute baby sea otter\",\"aspect_ratio\":\"16:9\",\"model\":\"test-model\",\"additional_param\":\"value\"}"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should call the correct urls in sequence",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_call_the_correct_urls_in_sequence()
    {
        var handler = Server();
        await Generate(handler, new LumaImageRequest(LumaFixture.Prompt) { AspectRatio = "16:9" });
        Assert.Equal(HttpMethod.Post, handler.Calls[0].Method);
        Assert.Equal(GenerationUrl, handler.Calls[0].Uri.AbsoluteUri);
        Assert.Equal(HttpMethod.Get, handler.Calls[1].Method);
        Assert.Equal(StatusUrl, handler.Calls[1].Uri.AbsoluteUri);
        Assert.Equal(HttpMethod.Get, handler.Calls[2].Method);
        Assert.Equal(ImageUrl, handler.Calls[2].Uri.AbsoluteUri);
    }

    [Fact]
    [UpstreamTest(Prefix + "should pass headers", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_pass_headers()
    {
        var handler = Server();
        var options = new OpenAICompatibleOptions { BaseUrl = "https://api.example.com" };
        options.Headers["Custom-Provider-Header"] = "provider-header-value";
        var request = new LumaImageRequest(LumaFixture.Prompt)
        {
            Headers = new Dictionary<string, string>
            {
                ["Custom-Request-Header"] = "request-header-value",
            },
        };
        await LumaProviderType
            .Create(options, handler)
            .GenerateImageAsync("test-model", request, CancellationToken.None);
        var call = handler.Calls[0];
        Assert.Equal("application/json", call.Header("Content-Type"));
        Assert.Equal("provider-header-value", call.Header("Custom-Provider-Header"));
        Assert.Equal("request-header-value", call.Header("Custom-Request-Header"));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should not pass providerOptions.{pollIntervalMillis,maxPollAttempts}",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_not_pass_providerOptions_pollIntervalMillis_maxPollAttempts()
    {
        var handler = Server();
        await Generate(
            handler,
            new LumaImageRequest(LumaFixture.Prompt)
            {
                AspectRatio = "16:9",
                ProviderOptions = OperationJson.ToDictionary(
                    Options(
                        "{\"pollIntervalMillis\":1000,\"maxPollAttempts\":5,\"additional_param\":\"value\"}"
                    )
                ),
            }
        );
        JsonAssert.Equal(
            JsonNode.Parse(handler.Calls[0].Text),
            "{\"prompt\":\"A cute baby sea otter\",\"aspect_ratio\":\"16:9\",\"model\":\"test-model\",\"additional_param\":\"value\"}"
        );
    }

    [Fact]
    [UpstreamTest(Prefix + "should handle API errors", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_handle_API_errors()
    {
        var handler = Server();
        var poll = handler.Respond;
        handler.Respond = call =>
            call.Uri.AbsoluteUri == GenerationUrl
                ? new HttpResponseMessage(HttpStatusCode.BadRequest)
                {
                    Content = new StringContent("Bad Request"),
                }
                : poll(call);
        var error = await Assert.ThrowsAsync<BadRequestException>(() =>
            Generate(handler, new LumaImageRequest(LumaFixture.Prompt))
        );
        Assert.Equal("Bad Request", error.Message);
        Assert.Equal(400, error.StatusCode);
        Assert.Equal("Bad Request", error.ResponseBody);
        Assert.Equal(GenerationUrl, Assert.Single(handler.Calls).Uri.AbsoluteUri);
        Assert.Equal(
            LumaFixture.Prompt,
            JsonNode.Parse(handler.Calls[0].Text)!["prompt"]!.GetValue<string>()
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should handle failed generation state",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_handle_failed_generation_state()
    {
        var handler = Server(
            "{\"id\":\"test-generation-id\",\"generation_type\":\"image\",\"state\":\"failed\",\"failure_reason\":\"Generation failed\",\"created_at\":\"2024-01-01T00:00:00Z\",\"model\":\"test-model\"}"
        );
        var error = await Assert.ThrowsAsync<InvalidResponseDataException>(() =>
            Generate(handler, new LumaImageRequest(LumaFixture.Prompt))
        );
        Assert.Equal("Image generation failed.", error.Message);
    }
}
