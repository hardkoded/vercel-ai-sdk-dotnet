// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.ElevenLabs;
using Vercel.AI.Provider;

namespace Vercel.AI.Tests.ElevenLabsModelCapabilities;

/// <summary>Port of <c>elevenlabs-model-capabilities.test.ts</c> &gt; <c>getElevenLabsTranscriptionModelEntry</c>.</summary>
public sealed class GetElevenLabsTranscriptionModelEntryTests
{
    private const string Prefix =
        "packages/elevenlabs/src/elevenlabs-model-capabilities.test.ts::getElevenLabsTranscriptionModelEntry::";

    [Fact]
    [UpstreamTest(
        Prefix + "should keep unlisted model ids on the batch endpoint",
        Coverage = UpstreamCoverage.Covered,
        Commit = "fd3d9336bdb71544a61ba35c8a4596bcc4379774"
    )]
    public void Should_keep_unlisted_model_ids_on_the_batch_endpoint()
    {
        var entry = ElevenLabsModelCatalog.GetElevenLabsTranscriptionModelEntry("scribe_v9");

        Assert.True(entry.Capabilities.Transcription.IsSupported);
        Assert.False(entry.Capabilities.Streaming.IsSupported);
        Assert.False(entry.Capabilities.TurnPrediction.IsSupported);
        Assert.Same(ModelCapability.Unknown, entry.ProviderOptions["numbersFormat"]);
        Assert.Same(ModelCapability.Unknown, entry.ProviderOptions["secondaryLanguageCodes"]);
    }
}
