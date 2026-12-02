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

/// <summary>Port of <c>fireworks-image-model.test.ts</c> &gt; <c>FireworksImageModel</c> &gt; <c>doGenerate</c> &gt; <c>response metadata</c>.</summary>
public sealed class DoGenerateResponseMetadataTests
{
    [Fact]
    [UpstreamTest(
        ImageTests
            + "doGenerate > response metadata::should include timestamp, headers and modelId in response",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Image_calls_record_the_timestamp_and_headers()
    {
        var date = new DateTimeOffset(2024, 1, 1, 0, 0, 0, TimeSpan.Zero);
        var model = Image(new RequestCaptureHandler { ResponseBody = "PNG" }, Flux);
        model.Clock = () => date;
        var result = await model.DoGenerateAsync(
            new ImageCallOptions("A cute baby sea otter"),
            CancellationToken.None
        );
        Assert.Equal(date, result.Response!.Timestamp);
        Assert.Equal(Flux, model.ModelId);
        Assert.NotEmpty(result.Response!.Headers);
    }

    [Fact]
    [UpstreamTest(
        ImageTests
            + "doGenerate > response metadata::should include response headers from API call",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Image_calls_keep_the_response_headers()
    {
        var capture = new RequestCaptureHandler
        {
            ResponseBody = "test-binary-content",
            MediaType = "image/png",
        };
        capture.ResponseHeaders["x-request-id"] = "test-request-id";
        var model = Image(capture, Flux);
        var result = await model.DoGenerateAsync(
            new ImageCallOptions("A cute baby sea otter"),
            CancellationToken.None
        );
        Assert.Equal("test-request-id", result.Response!.Headers["x-request-id"]);
        Assert.StartsWith(
            "image/png",
            result.Response!.Headers["Content-Type"],
            StringComparison.Ordinal
        );
        Assert.Equal("19", result.Response!.Headers["Content-Length"]);
    }
}
