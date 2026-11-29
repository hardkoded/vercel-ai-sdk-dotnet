// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.ProviderUtils;
using static Vercel.AI.Tests.Upstream.Fal.FalTranscriptionModel.FalTranscriptionModelSupport;

namespace Vercel.AI.Tests.Upstream.Fal.FalTranscriptionModel;

/// <summary>Port of <c>fal-transcription-model.test.ts</c> &gt; <c>doGenerate</c> &gt; <c>response headers</c>.</summary>
public sealed class DoGenerateResponseHeadersTests
{
    private const string Prefix =
        "packages/fal/src/fal-transcription-model.test.ts::doGenerate > response headers::";

    [Fact]
    [UpstreamTest(
        Prefix + "should include response data with timestamp, modelId and headers",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_include_response_data_with_timestamp_modelId_and_headers()
    {
        var date = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var result = await CreateModel(
                Server(("x-request-id", "test-request-id"), ("x-ratelimit-remaining", "123")),
                () => date
            )
            .DoGenerateAsync(Call(), CancellationToken.None);
        var response = result.Response;
        JsonAssert.Equal(response.Body!.Value, Transcript);
        Assert.Equal("application/json", response.Headers!["content-type"]);
        Assert.Equal("123", response.Headers["x-ratelimit-remaining"]);
        Assert.Equal("test-request-id", response.Headers["x-request-id"]);
        Assert.Equal("wizper", response.ModelId);
        Assert.Equal(date, response.Timestamp);
    }
}
