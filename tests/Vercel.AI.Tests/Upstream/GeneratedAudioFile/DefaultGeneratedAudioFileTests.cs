// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Operations;
using Vercel.AI.Provider;

namespace Vercel.AI.Tests.Upstream.GeneratedAudioFile;

/// <summary>Port of <c>generated-audio-file.test.ts</c> &gt; <c>DefaultGeneratedAudioFile</c>.</summary>
public sealed class DefaultGeneratedAudioFileTests
{
    private const string Prefix =
        "packages/ai/src/generate-speech/generated-audio-file.test.ts::DefaultGeneratedAudioFile::";

    [Fact]
    [UpstreamTest(
        Prefix + "should throw an SDK error when the audio subtype is empty",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_throw_an_SDK_error_when_the_audio_subtype_is_empty()
    {
        var error = Assert.ThrowsAny<AiSdkException>(() =>
            new GeneratedAudio(new byte[] { 0 }, "audio/")
        );
        var invalid = Assert.IsType<InvalidResponseDataException>(error);
        Assert.Equal("audio/", invalid.Data);
        Assert.Equal("Could not determine audio format from media type: audio/", invalid.Message);
    }

    [Theory]
    [InlineData("audio/mpeg", "mp3")]
    [InlineData("audio/mp3", "mp3")]
    [InlineData("audio/wav", "wav")]
    [InlineData("audio/ogg", "ogg")]
    [InlineData("", "mp3")]
    [InlineData("audio", "mp3")]
    [InlineData("audio/mp3/extra", "mp3")]
    [UpstreamTest(
        Prefix + "should derive $format from \"$mediaType\"",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_derive_format_from_mediaType(string mediaType, string format)
    {
        var data = new byte[] { 0 };
        var audio = new GeneratedAudio(data, mediaType);
        Assert.Equal(format, audio.Format);
        Assert.Equal(mediaType, audio.MediaType);
        Assert.Same(data, audio.Data);
    }
}
