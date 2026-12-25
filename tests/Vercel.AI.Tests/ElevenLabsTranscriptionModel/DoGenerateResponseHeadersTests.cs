// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using System.Text;
using System.Text.Json;
using S = Vercel.AI.Tests.ElevenLabsTranscriptionModel.ElevenLabsTranscriptionTestSupport;

namespace Vercel.AI.Tests.ElevenLabsTranscriptionModel;

/// <summary>Port of <c>elevenlabs-transcription-model.test.ts</c> &gt; <c>doGenerate</c> &gt; <c>response headers</c>.</summary>
public sealed class DoGenerateResponseHeadersTests
{
    private const string Prefix =
        "packages/elevenlabs/src/elevenlabs-transcription-model.test.ts::doGenerate > response headers::";

    [Fact]
    [UpstreamTest(
        Prefix + "should include response data with timestamp, modelId and headers",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_include_response_data_with_timestamp_modelId_and_headers()
    {
        var result = await S.Model(
                S.FixtureHandler(
                    ("x-request-id", "test-request-id"),
                    ("x-ratelimit-remaining", "123")
                )
            )
            .TranscribeAsync(S.ModelAudio(), null, CancellationToken.None);
        Assert.Equal(DateTimeOffset.UnixEpoch, result.Response.Timestamp);
        Assert.Equal("scribe_v1", result.Response.ModelId);
        Assert.Equal("test-request-id", result.Response.Headers["x-request-id"]);
        Assert.Equal("123", result.Response.Headers["x-ratelimit-remaining"]);
        Assert.Equal("application/json", result.Response.Headers["Content-Type"]);
        Assert.Equal(
            Encoding.UTF8.GetByteCount(S.TranscriptJson).ToString(CultureInfo.InvariantCulture),
            result.Response.Headers["Content-Length"]
        );
        using var expected = JsonDocument.Parse(S.TranscriptJson);
        Assert.True(JsonElement.DeepEquals(expected.RootElement, result.Response.Body!.Value));
    }
}
