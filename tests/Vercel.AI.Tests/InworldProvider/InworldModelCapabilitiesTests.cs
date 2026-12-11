// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Inworld;
using Vercel.AI.Provider;

namespace Vercel.AI.Tests.InworldProvider;

public sealed class InworldModelCapabilitiesTests
{
    private const string Prefix =
        "packages/inworld/src/inworld-provider.test.ts::inworldModelCapabilities::";

    [Fact]
    [UpstreamTest(
        Prefix + "should expose per-model speech capabilities",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_expose_per_model_speech_capabilities()
    {
        var tts2 = (InworldSpeechCapabilities)
            InworldModelCapabilitiesLookup
                .Get("inworld-tts-2")!
                .Endpoints["speech"]
                .Capabilities.Speech!;
        var flash = (InworldSpeechCapabilities)
            InworldModelCapabilitiesLookup
                .Get("inworld-tts-2-flash")!
                .Endpoints["speech"]
                .Capabilities.Speech!;

        Assert.Equal(ModelCapability.Unsupported, tts2.Instructions);
        Assert.True(tts2.DeliveryMode.IsSupported);
        Assert.Equal(ModelCapability.Unsupported, tts2.Temperature);
        Assert.True(tts2.Steering.IsSupported);
        Assert.True(tts2.Reasoning.IsSupported);
        Assert.True(tts2.CustomPronunciation.IsSupported);

        Assert.Equal(ModelCapability.Unsupported, flash.Instructions);
        Assert.Equal(ModelCapability.Unsupported, flash.DeliveryMode);
        Assert.True(flash.Temperature.IsSupported);
        Assert.Equal(ModelCapability.Unsupported, flash.Steering);
        Assert.Equal(ModelCapability.Unsupported, flash.Reasoning);
        Assert.Equal(ModelCapability.Unsupported, flash.CustomPronunciation);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should expose transcription capabilities",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_expose_transcription_capabilities()
    {
        var stt = InworldModelCapabilitiesLookup
            .Get("inworld/inworld-stt-1")!
            .Endpoints["transcription"]
            .Capabilities.Transcription!;

        Assert.True(stt.Transcription.IsSupported);
        Assert.Equal(ModelCapability.Unsupported, stt.Streaming);
        Assert.Equal(ModelCapability.Unsupported, stt.Language);
    }
}
