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

/// <summary>Port of <c>deepinfra-image-model.test.ts</c> &gt; <c>DeepInfraImageModel</c> &gt; <c>doGenerate</c> &gt; <c>response metadata</c>.</summary>
public sealed class DoGenerateResponseMetadataTests
{
    [Fact]
    [UpstreamTest(
        "packages/deepinfra/src/deepinfra-image-model.test.ts::DeepInfraImageModel > doGenerate > response metadata::should include timestamp, headers and modelId in response",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Image_generation_records_timestamp_headers_and_model_id()
    {
        var model = new DeepInfraImageModel(
            DeepInfraProvider.Create(
                new OpenAICompatibleOptions { ApiKey = "secret" },
                new RequestCaptureHandler { ResponseBody = ImageResponse }
            ),
            ImageModelId,
            () => Stamp
        );
        var result = await model.DoGenerateAsync(
            new ImageCallOptions(DeepInfraTestSupport.Prompt),
            CancellationToken.None
        );
        Assert.Equal(Stamp, result.Response!.Timestamp);
        Assert.Equal(ImageModelId, model.ModelId);
        Assert.NotEmpty(result.Response!.Headers);
    }

    [Fact]
    [UpstreamTest(
        "packages/deepinfra/src/deepinfra-image-model.test.ts::DeepInfraImageModel > doGenerate > response metadata::should include response headers from API call",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Image_generation_returns_the_response_headers()
    {
        var capture = new RequestCaptureHandler { ResponseBody = ImageResponse };
        capture.ResponseHeaders["x-request-id"] = "test-request-id";
        var model = Image(capture, ImageModelId);
        var result = await model.DoGenerateAsync(
            new ImageCallOptions(DeepInfraTestSupport.Prompt),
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
