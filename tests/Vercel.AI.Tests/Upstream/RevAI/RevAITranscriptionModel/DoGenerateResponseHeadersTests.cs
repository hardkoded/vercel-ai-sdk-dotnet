// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.RevAI;
using static Vercel.AI.Tests.Upstream.RevAI.RevAITranscriptionModel.RevAITranscriptionModelSupport;

namespace Vercel.AI.Tests.Upstream.RevAI.RevAITranscriptionModel;

/// <summary>Port of <c>revai-transcription-model.test.ts</c> &gt; <c>doGenerate</c> &gt; <c>response headers</c>.</summary>
public sealed class DoGenerateResponseHeadersTests
{
    private const string Prefix =
        "packages/revai/src/revai-transcription-model.test.ts::doGenerate > response headers::";

    [Fact]
    [UpstreamTest(
        Prefix + "should include response data with timestamp, modelId and headers",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_include_response_data_with_timestamp_modelId_and_headers()
    {
        var handler = RevaiHandler(
            ("x-request-id", "test-request-id"),
            ("x-ratelimit-remaining", "123")
        );
        var provider = RevAIProvider.Create(
            new RevAIOptions
            {
                ApiKey = "test-api-key",
                Clock = () => DateTimeOffset.UnixEpoch,
                PollDelay = _ => Task.CompletedTask,
            },
            handler
        );
        var result = await (
            (RevAIProvider.RevAITranscriptionModel)provider.TranscriptionModel("machine")
        ).TranscribeAsync(Audio(), null, CancellationToken.None);
        Assert.Equal(DateTimeOffset.UnixEpoch, result.Response.Timestamp);
        Assert.Equal("machine", result.Response.ModelId);
        Assert.Equal("test-request-id", Header(result.Response.Headers, "x-request-id"));
        Assert.Equal("123", Header(result.Response.Headers, "x-ratelimit-remaining"));
        Assert.Contains(
            "application/json",
            Header(result.Response.Headers, "content-type"),
            StringComparison.OrdinalIgnoreCase
        );
        Assert.Contains("A-I-S-D-K", result.Response.Body, StringComparison.Ordinal);
    }
}
