// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Alibaba;
using Vercel.AI.Provider;

namespace Vercel.AI.Tests.Upstream.Alibaba.ConvertToAlibabaChatMessages;

/// <summary>Port of <c>convert-to-alibaba-chat-messages.test.ts</c> &gt; <c>video file parts</c>.</summary>
public sealed class VideoFilePartsTests
{
    private const string Prefix =
        "packages/alibaba/src/convert-to-alibaba-chat-messages.test.ts::convertToAlibabaChatMessages > video file parts::";

    [Fact]
    [UpstreamTest(
        Prefix + "should send a video URL as video_url",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_send_a_video_URL_as_video_url()
    {
        var result = AlibabaChatMessages.Convert(
            [
                new UserModelMessage([
                    new FileContentPart("video/mp4", "https://example.com/clip.mp4", null, null),
                ]),
            ],
            preserveThinking: false
        );

        JsonAssert.Equal(
            result[0]!["content"]![0],
            """{"type":"video_url","video_url":{"url":"https://example.com/clip.mp4"}}"""
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should send inline video data as a base64 data URL",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_send_inline_video_data_as_a_base64_data_URL()
    {
        var result = AlibabaChatMessages.Convert(
            [
                new UserModelMessage([
                    new FileContentPart(
                        "video/mp4",
                        null,
                        System.Convert.FromBase64String("AAAAGGZ0eXA="),
                        null
                    ),
                ]),
            ],
            preserveThinking: false
        );

        JsonAssert.Equal(
            result[0]!["content"]![0],
            """{"type":"video_url","video_url":{"url":"data:video/mp4;base64,AAAAGGZ0eXA="}}"""
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should throw for file types other than image, audio, and video",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_throw_for_file_types_other_than_image_audio_and_video()
    {
        var exception = Assert.ThrowsAny<AiSdkException>(() =>
            AlibabaChatMessages.Convert(
                [
                    new UserModelMessage([
                        new FileContentPart(
                            "application/pdf",
                            null,
                            System.Convert.FromBase64String("JVBERi0="),
                            null
                        ),
                    ]),
                ],
                preserveThinking: false
            )
        );

        Assert.Contains(
            "'Only image, audio, and video file parts are supported' functionality not supported",
            exception.Message,
            StringComparison.Ordinal
        );
    }
}
