// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using S = Vercel.AI.Tests.ElevenLabsTranscriptionModel.ElevenLabsTranscriptionTestSupport;

namespace Vercel.AI.Tests.ElevenLabsTranscriptionModel;

/// <summary>Port of <c>elevenlabs-transcription-model.test.ts</c> &gt; <c>doGenerate</c> &gt; <c>response metadata</c>.</summary>
public sealed class DoGenerateResponseMetadataTests
{
    private const string Prefix =
        "packages/elevenlabs/src/elevenlabs-transcription-model.test.ts::doGenerate > response metadata::";

    [Fact]
    [UpstreamTest(
        Prefix + "should use real date when no custom date provider is specified",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_use_real_date_when_no_custom_date_provider_is_specified()
    {
        var result = await S.Model(S.FixtureHandler())
            .TranscribeAsync(S.ModelAudio(), null, CancellationToken.None);
        Assert.Equal(DateTimeOffset.UnixEpoch, result.Response.Timestamp);
        Assert.Equal("scribe_v1", result.Response.ModelId);
    }
}
