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

/// <summary>Port of <c>fireworks-image-model.test.ts</c> &gt; <c>FireworksImageModel</c> &gt; <c>async models (flux-kontext-*)</c>.</summary>
public sealed class AsyncModelsFluxKontextTests
{
    [Fact]
    [UpstreamTest(
        "packages/fireworks/src/fireworks-image-model.test.ts::FireworksImageModel > async models (flux-kontext-*)::should submit request and poll for result",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Kontext_models_poll_until_ready()
    {
        var capture = new RequestCaptureHandler { ResponseBody = "PNG" };
        capture.Bodies.Enqueue("{\"request_id\":\"req-1\"}");
        capture.Bodies.Enqueue(
            "{\"id\":\"req-1\",\"status\":\"Ready\",\"result\":{\"sample\":\"https://images.example/sample.png\"}}"
        );
        var result = await Image(capture, Kontext)
            .DoGenerateAsync(new ImageCallOptions("edit"), CancellationToken.None);
        Assert.EndsWith("/workflows/" + Kontext, capture.Requests[0].Uri!.AbsolutePath);
        Assert.EndsWith("/get_result", capture.Requests[1].Uri!.AbsolutePath);
        Assert.Equal("https://images.example/sample.png", capture.Requests[2].Uri!.AbsoluteUri);
        Assert.False(capture.Requests[2].Headers.ContainsKey("Authorization"));
        Assert.Equal("PNG", System.Text.Encoding.UTF8.GetString(result.Images[0].Data!));
    }

    [Fact]
    [UpstreamTest(
        "packages/fireworks/src/fireworks-image-model.test.ts::FireworksImageModel > async models (flux-kontext-*)::should throw error when generation fails",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task A_failed_poll_throws()
    {
        var capture = new RequestCaptureHandler
        {
            ResponseBody = "{\"id\":\"req-1\",\"status\":\"Error\",\"result\":null}",
        };
        capture.Bodies.Enqueue("{\"request_id\":\"req-1\"}");
        var error = await Assert.ThrowsAsync<AiSdkException>(() =>
            Image(capture, Kontext)
                .DoGenerateAsync(new ImageCallOptions("edit"), CancellationToken.None)
        );
        Assert.Equal("Fireworks image generation failed with status: Error", error.Message);
    }

    [Fact]
    [UpstreamTest(
        "packages/fireworks/src/fireworks-image-model.test.ts::FireworksImageModel > async models (flux-kontext-*)::should throw error when Ready but missing sample",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Ready_without_a_sample_throws()
    {
        var capture = new RequestCaptureHandler
        {
            ResponseBody = "{\"id\":\"req-1\",\"status\":\"Ready\",\"result\":{}}",
        };
        capture.Bodies.Enqueue("{\"request_id\":\"req-1\"}");
        var error = await Assert.ThrowsAsync<AiSdkException>(() =>
            Image(capture, Kontext)
                .DoGenerateAsync(new ImageCallOptions("edit"), CancellationToken.None)
        );
        Assert.Equal("Fireworks poll response is Ready but missing result.sample", error.Message);
    }

    [Fact]
    [UpstreamTest(
        "packages/fireworks/src/fireworks-image-model.test.ts::FireworksImageModel > async models (flux-kontext-*)::should enforce pollTimeoutMillis while a polling request is pending",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Polling_stops_at_the_timeout()
    {
        var capture = new RequestCaptureHandler
        {
            ResponseBody = "{\"id\":\"req-1\",\"status\":\"Pending\",\"result\":null}",
        };
        capture.Bodies.Enqueue("{\"request_id\":\"req-1\"}");
        var model = Image(capture, Kontext);
        model.PollTimeout = TimeSpan.FromMilliseconds(1);
        var error = await Assert.ThrowsAsync<AiSdkException>(() =>
            model.DoGenerateAsync(new ImageCallOptions("edit"), CancellationToken.None)
        );
        Assert.Equal("Fireworks image generation timed out after 1ms", error.Message);
    }

    [Fact]
    [UpstreamTest(
        AsyncTests + "should poll multiple times until Ready",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Kontext_models_poll_until_the_status_is_ready()
    {
        var capture = new RequestCaptureHandler { ResponseBody = "async-image-content" };
        capture.Bodies.Enqueue("{\"request_id\":\"test-request-123\"}");
        capture.Bodies.Enqueue(
            "{\"id\":\"test-request-123\",\"status\":\"Pending\",\"result\":null}"
        );
        capture.Bodies.Enqueue(
            "{\"id\":\"test-request-123\",\"status\":\"Pending\",\"result\":null}"
        );
        capture.Bodies.Enqueue(
            "{\"id\":\"test-request-123\",\"status\":\"Ready\",\"result\":{\"sample\":\"https://example.com/image.png\"}}"
        );
        var model = Image(capture, Kontext);
        model.PollInterval = TimeSpan.FromMilliseconds(10);
        var result = await model.DoGenerateAsync(
            new ImageCallOptions("A cute baby sea otter"),
            CancellationToken.None
        );
        Assert.Equal(
            3,
            capture.Requests.Count(request =>
                request.Uri!.AbsolutePath.EndsWith("/get_result", StringComparison.Ordinal)
            )
        );
        Assert.Single(result.Images);
    }

    [Fact]
    [UpstreamTest(
        AsyncTests + "should pass provider options to submit request",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Kontext_submit_includes_provider_options()
    {
        var capture = KontextCapture();
        var model = Image(capture, Kontext);
        var providerOptions = ChatTestSupport.Bag(
            "fireworks",
            "{\"safety_tolerance\":6,\"output_format\":\"jpeg\",\"prompt_upsampling\":true,\"webhook_url\":\"https://example.com/webhook\",\"webhook_secret\":\"secret\",\"input_image\":\"base64-image-data\"}"
        );
        await model.DoGenerateAsync(
            new ImageCallOptions("A cute baby sea otter") { ProviderOptions = providerOptions },
            CancellationToken.None
        );
        JsonAssert.Equal(
            JsonNode.Parse(capture.Requests[0].Body),
            "{\"prompt\":\"A cute baby sea otter\",\"samples\":1,\"safety_tolerance\":6,\"output_format\":\"jpeg\",\"prompt_upsampling\":true,\"webhook_url\":\"https://example.com/webhook\",\"webhook_secret\":\"secret\",\"input_image\":\"base64-image-data\"}"
        );
    }

    [Fact]
    [UpstreamTest(
        AsyncTests + "should include response metadata",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Kontext_calls_record_the_timestamp_and_headers()
    {
        var date = new DateTimeOffset(2024, 1, 1, 0, 0, 0, TimeSpan.Zero);
        var model = Image(KontextCapture(), Kontext);
        model.Clock = () => date;
        var result = await model.DoGenerateAsync(
            new ImageCallOptions("A cute baby sea otter"),
            CancellationToken.None
        );
        Assert.Equal(date, result.Response!.Timestamp);
        Assert.Equal(Kontext, model.ModelId);
        Assert.NotEmpty(result.Response!.Headers);
    }
}
