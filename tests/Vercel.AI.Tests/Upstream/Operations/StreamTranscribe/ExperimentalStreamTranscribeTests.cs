// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream.Logger;
using Vercel.AI.Util;
using static Vercel.AI.Tests.Upstream.Operations.Transcribe.TranscribeSupport;

namespace Vercel.AI.Tests.Upstream.Operations.StreamTranscribe;

/// <summary>Port of <c>stream-transcribe.test.ts</c> &gt; <c>experimental_streamTranscribe</c>.</summary>
[Collection("LogWarnings")]
public sealed class ExperimentalStreamTranscribeTests
{
    [Fact]
    [UpstreamTest(
        "packages/ai/src/transcribe/stream-transcribe.test.ts::experimental_streamTranscribe::should log a deprecation warning and delegate to streamTranscription",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Logs_a_deprecation_warning_and_delegates_to_stream_transcription()
    {
        var logged = new List<LogWarningsOptions>();
        using var recorder = new LogWarningsRecorder(new Action<LogWarningsOptions>(logged.Add));
#pragma warning disable CS0618 // the deprecated alias is what this test covers
        var result = Vercel.AI.Operations.StreamTranscribe.Start(
            new StreamTranscribeRequest
            {
                Model = new TranscriptFake
                {
                    Parts =
                    [
                        new ModelStreamPart { Type = "stream-start", Warnings = [] },
                        new ModelStreamPart
                        {
                            Type = "finish",
                            Text = "Hello",
                            Segments = [],
                        },
                    ],
                },
                Audio = new AudioChunkStream(),
                InputAudioFormat = "audio/pcm",
            }
        );
#pragma warning restore CS0618

        Assert.Equal("Hello", await result.Text);

        // the deprecation warning is logged before the call is delegated:
        var warning = Assert.IsType<DeprecatedWarning>(Assert.Single(logged[0].Warnings));
        Assert.Equal("experimental_streamTranscribe", warning.Setting);
        Assert.Equal("Use streamTranscription instead.", warning.Message);
    }
}
