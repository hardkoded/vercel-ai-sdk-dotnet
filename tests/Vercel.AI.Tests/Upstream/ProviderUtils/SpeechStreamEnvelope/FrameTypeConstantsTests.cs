// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Tests.Upstream.ProviderUtils.SpeechStreamEnvelope;

/// <summary>Port of <c>speech-stream-envelope.test.ts</c> &gt; <c>frame type constants</c>.</summary>
public sealed class FrameTypeConstantsTests
{
    [Fact]
    [UpstreamTest(
        "packages/provider-utils/src/speech-stream-envelope.test.ts::frame type constants::should use the speech-stream namespace",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_use_the_speech_stream_namespace()
    {
        Assert.Equal(
            "speech-stream.start",
            Vercel.AI.ProviderUtils.SpeechStreamEnvelope.SpeechStreamStartFrameType
        );
        Assert.Equal(
            "speech-stream.text-delta",
            Vercel.AI.ProviderUtils.SpeechStreamEnvelope.SpeechStreamTextDeltaFrameType
        );
        Assert.Equal(
            "speech-stream.text-done",
            Vercel.AI.ProviderUtils.SpeechStreamEnvelope.SpeechStreamTextDoneFrameType
        );
    }
}
