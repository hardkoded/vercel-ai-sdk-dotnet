// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.ElevenLabs;

namespace Vercel.AI.Tests.ElevenLabsModelCapabilities;

/// <summary>Port of <c>elevenlabs-model-capabilities.test.ts</c> &gt; <c>elevenLabsModelCapabilities</c>.</summary>
public sealed class ElevenLabsModelCapabilitiesTests
{
    private const string Prefix =
        "packages/elevenlabs/src/elevenlabs-model-capabilities.test.ts::elevenLabsModelCapabilities::";

    [Fact]
    [UpstreamTest(
        Prefix + "should report Scribe v3 Live as a streaming model with turn prediction",
        Coverage = UpstreamCoverage.Covered,
        Commit = "fd3d9336bdb71544a61ba35c8a4596bcc4379774"
    )]
    public void Should_report_Scribe_v3_Live_as_a_streaming_model_with_turn_prediction()
    {
        var result = ElevenLabsModelCapabilitiesLookup.Get("scribe_v3_live")!;
        var capabilities = result.Endpoints["transcription"].Capabilities.Transcription!;

        Assert.False(capabilities.Transcription.IsSupported);
        Assert.True(capabilities.Streaming.IsSupported);
        Assert.True(result.Transcription!.Timestamps.IsSupported);
        Assert.True(result.Transcription.LanguageDetection.IsSupported);
        Assert.True(result.Transcription.TurnPrediction.IsSupported);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should report Scribe v3 as a batch model",
        Coverage = UpstreamCoverage.Covered,
        Commit = "fd3d9336bdb71544a61ba35c8a4596bcc4379774"
    )]
    public void Should_report_Scribe_v3_as_a_batch_model()
    {
        var result = ElevenLabsModelCapabilitiesLookup.Get("scribe_v3")!;
        var capabilities = result.Endpoints["transcription"].Capabilities.Transcription!;

        Assert.True(capabilities.Transcription.IsSupported);
        Assert.False(capabilities.Streaming.IsSupported);
        Assert.False(result.Transcription!.TurnPrediction.IsSupported);
    }

    [Theory]
    [InlineData("scribe_v3", true)]
    [InlineData("scribe_v2", false)]
    [InlineData("scribe_v1", false)]
    [InlineData("scribe_v3_live", false)]
    [UpstreamTest(
        Prefix + "should report numbersFormat and secondaryLanguageCodes support for %s as %s",
        Coverage = UpstreamCoverage.Covered,
        Commit = "0f1bddd33b4fa019781e96a5a5c1829a3bcf1c25"
    )]
    public void Should_report_numbersFormat_and_secondaryLanguageCodes_support(
        string modelId,
        bool support
    )
    {
        var providerOptions = ElevenLabsModelCapabilitiesLookup
            .Get(modelId)!
            .Endpoints["transcription"]
            .ProviderOptions!;

        Assert.Equal(support, providerOptions["numbersFormat"].Support.IsSupported);
        Assert.Equal(support, providerOptions["secondaryLanguageCodes"].Support.IsSupported);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should report no turn prediction for Scribe v2 Realtime",
        Coverage = UpstreamCoverage.Covered,
        Commit = "fd3d9336bdb71544a61ba35c8a4596bcc4379774"
    )]
    public void Should_report_no_turn_prediction_for_Scribe_v2_Realtime()
    {
        var result = ElevenLabsModelCapabilitiesLookup.Get("scribe_v2_realtime")!;

        Assert.True(
            result.Endpoints["transcription"].Capabilities.Transcription!.Streaming.IsSupported
        );
        Assert.False(result.Transcription!.TurnPrediction.IsSupported);
    }
}
