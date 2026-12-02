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

/// <summary>Port of <c>togetherai-image-model.test.ts</c> &gt; <c>doGenerate</c> &gt; <c>response metadata</c>.</summary>
public sealed class DoGenerateResponseMetadataTests
{
    [Fact]
    [UpstreamTest(
        "packages/togetherai/src/togetherai-image-model.test.ts::doGenerate > response metadata::should include timestamp, headers and modelId in response",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Image_generation_records_timestamp_headers_and_model_id()
    {
        var stamp = new DateTimeOffset(2024, 1, 1, 0, 0, 0, TimeSpan.Zero);
        var provider = TogetherAIProvider.Create(
            new OpenAICompatibleOptions { ApiKey = "secret" },
            new RequestCaptureHandler { ResponseBody = ImageResponse }
        );
        var model = new TogetherAIImageModel(provider, DiffusionModel, () => stamp);
        var result = await model.DoGenerateAsync(
            new ImageCallOptions(TogetherAITestSupport.Prompt),
            CancellationToken.None
        );
        Assert.Equal(stamp, result.Response!.Timestamp);
        Assert.Equal(DiffusionModel, model.ModelId);
        Assert.NotEmpty(result.Response!.Headers);
    }

    [Fact]
    [UpstreamTest(
        "packages/togetherai/src/togetherai-image-model.test.ts::doGenerate > response metadata::should include response headers from API call",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Image_generation_returns_the_response_headers()
    {
        var capture = new RequestCaptureHandler { ResponseBody = ImageResponse };
        capture.ResponseHeaders["x-request-id"] = "test-request-id";
        var model = Image(capture, DiffusionModel);
        var result = await model.DoGenerateAsync(
            new ImageCallOptions(TogetherAITestSupport.Prompt),
            CancellationToken.None
        );
        Assert.Equal("test-request-id", result.Response!.Headers["x-request-id"]);
        Assert.StartsWith(
            "application/json",
            result.Response!.Headers["content-type"],
            StringComparison.Ordinal
        );
        Assert.Equal(
            Encoding.UTF8.GetByteCount(ImageResponse).ToString(CultureInfo.InvariantCulture),
            result.Response!.Headers["content-length"]
        );
    }
}
