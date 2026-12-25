// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using System.Text;
using System.Text.Json;
using S = Vercel.AI.Tests.ElevenLabsTranscriptionModel.ElevenLabsTranscriptionTestSupport;

namespace Vercel.AI.Tests.ElevenLabsTranscriptionModel;

/// <summary>Port of <c>elevenlabs-transcription-model.test.ts</c> &gt; <c>doGenerate</c> &gt; <c>no additional formats</c>.</summary>
public sealed class DoGenerateNoAdditionalFormatsTests
{
    private const string Prefix =
        "packages/elevenlabs/src/elevenlabs-transcription-model.test.ts::doGenerate > no additional formats::";

    [Fact]
    [UpstreamTest(
        Prefix + "should work when no additional formats are returned",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_work_when_no_additional_formats_are_returned()
    {
        var result = await S.Model(S.FixtureHandler())
            .TranscribeAsync(S.ModelAudio(), null, CancellationToken.None);
        Assert.Equal("Hello from the Vercel AI SDK.", result.Text);
        Assert.Equal("eng", result.Language);
        Assert.Equal(2.479, result.DurationInSeconds);
        Assert.Empty(result.Warnings);
        Assert.Equal(
            [
                ("Hello", 0.199, 0.479),
                (" ", 0.479, 0.499),
                ("from", 0.5, 0.639),
                (" ", 0.639, 0.66),
                ("the", 0.66, 0.759),
                (" ", 0.759, 0.759),
                ("Vercel", 0.759, 1.12),
                (" ", 1.12, 1.2),
                ("AI", 1.2, 1.519),
                (" ", 1.519, 1.58),
                ("SDK.", 1.58, 2.479),
            ],
            result.Segments.Select(segment =>
                (segment.Text, segment.StartSecond, segment.EndSecond)
            )
        );
        Assert.NotNull(result.ProviderMetadata);
        Assert.Equal(DateTimeOffset.UnixEpoch, result.Response.Timestamp);
        Assert.Equal("scribe_v1", result.Response.ModelId);
        Assert.Equal("application/json", result.Response.Headers["Content-Type"]);
        Assert.Equal(
            Encoding.UTF8.GetByteCount(S.TranscriptJson).ToString(CultureInfo.InvariantCulture),
            result.Response.Headers["Content-Length"]
        );
        using var expected = JsonDocument.Parse(S.TranscriptJson);
        Assert.True(JsonElement.DeepEquals(expected.RootElement, result.Response.Body!.Value));
    }
}
