// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Alibaba;
using Vercel.AI.Provider;

namespace Vercel.AI.Tests.Upstream.Alibaba.ConvertToAlibabaChatMessages;

/// <summary>Port of <c>convert-to-alibaba-chat-messages.test.ts</c> &gt; <c>audio file parts</c>.</summary>
public sealed class AudioFilePartsTests
{
    private const string Prefix =
        "packages/alibaba/src/convert-to-alibaba-chat-messages.test.ts::convertToAlibabaChatMessages > audio file parts::";

    [Fact]
    [UpstreamTest(
        Prefix + "should send an audio URL as input_audio",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_send_an_audio_URL_as_input_audio()
    {
        var result = AlibabaChatMessages.Convert(
            [
                new UserModelMessage([
                    new FileContentPart("audio/wav", "https://example.com/speech.wav", null, null),
                ]),
            ],
            preserveThinking: false
        );

        JsonAssert.Equal(
            result[0]!["content"]![0],
            """{"type":"input_audio","input_audio":{"data":"https://example.com/speech.wav","format":"wav"}}"""
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should send inline audio as a data URL without a media type",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_send_inline_audio_as_a_data_URL_without_a_media_type()
    {
        var result = AlibabaChatMessages.Convert(
            [
                new UserModelMessage([
                    new FileContentPart(
                        "audio/wav",
                        null,
                        System.Convert.FromBase64String("UklGRg=="),
                        null
                    ),
                ]),
            ],
            preserveThinking: false
        );

        JsonAssert.Equal(
            result[0]!["content"]![0],
            """{"type":"input_audio","input_audio":{"data":"data:;base64,UklGRg==","format":"wav"}}"""
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should map audio/mpeg to the mp3 format",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_map_audio_mpeg_to_the_mp3_format()
    {
        var result = AlibabaChatMessages.Convert(
            [
                new UserModelMessage([
                    new FileContentPart("audio/mpeg", "https://example.com/speech.mp3", null, null),
                ]),
            ],
            preserveThinking: false
        );

        Assert.Equal("mp3", (string?)result[0]!["content"]![0]!["input_audio"]!["format"]);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should detect the format of inline audio with a wildcard media type",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_detect_the_format_of_inline_audio_with_a_wildcard_media_type()
    {
        var result = AlibabaChatMessages.Convert(
            [
                new UserModelMessage([
                    new FileContentPart(
                        "audio/*",
                        null,
                        System.Convert.FromBase64String("//uQAA=="),
                        null
                    ),
                ]),
            ],
            preserveThinking: false
        );

        Assert.Equal("mp3", (string?)result[0]!["content"]![0]!["input_audio"]!["format"]);
    }
}
