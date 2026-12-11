// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Deepgram;

namespace Vercel.AI.Tests.Upstream.Deepgram.DeepgramModelCatalog;

/// <summary>Port of <c>deepgram-model-catalog.test.ts</c> &gt; <c>getDeepgramTranscriptionModelEntry</c>.</summary>
public sealed class GetDeepgramTranscriptionModelEntryTests
{
    private const string Prefix =
        "packages/deepgram/src/deepgram-model-catalog.test.ts::getDeepgramTranscriptionModelEntry::";

    private const string Commit = "29dc37561de0db9e8dad6c6d348d12bf6789dbe2";

    [Theory]
    [InlineData("flux-general-en")]
    [InlineData("flux-general-multi")]
    [UpstreamTest(
        Prefix + "lists mipOptOut as supported on %s, which sends it on /v2/listen",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Lists_mipOptOut_as_supported_on_flux_models(string modelId)
    {
        Assert.True(
            Vercel
                .AI.Deepgram.DeepgramModelCatalog.GetDeepgramTranscriptionModelEntry(modelId)
                .MipOptOut
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "lists mipOptOut as supported on nova-3",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Lists_mipOptOut_as_supported_on_nova_3()
    {
        Assert.True(
            Vercel
                .AI.Deepgram.DeepgramModelCatalog.GetDeepgramTranscriptionModelEntry("nova-3")
                .MipOptOut
        );
    }

    private static bool Supported(string modelId, string option) =>
        Vercel
            .AI.Deepgram.DeepgramModelCatalog.GetDeepgramTranscriptionModelEntry(modelId)
            .ProviderOptions[option]
            .IsSupported;

    [Fact]
    [UpstreamTest(
        Prefix + "lists detectEntities as supported on nova-3, batch and streaming",
        Coverage = UpstreamCoverage.Covered,
        Commit = "2bb952675fb79e7ce97576296f54a4a2236bdf6a"
    )]
    public void Lists_detectEntities_as_supported_on_nova_3_batch_and_streaming()
    {
        Assert.True(Supported("nova-3", "detectEntities"));
    }

    [Theory]
    [InlineData("flux-general-en")]
    [InlineData("flux-general-multi")]
    [UpstreamTest(
        Prefix + "lists detectEntities as unsupported on %s",
        Coverage = UpstreamCoverage.Covered,
        Commit = "2bb952675fb79e7ce97576296f54a4a2236bdf6a"
    )]
    public void Lists_detectEntities_as_unsupported_on_flux_models(string modelId)
    {
        Assert.False(Supported(modelId, "detectEntities"));
    }

    [Theory]
    [InlineData("nova-3")]
    [InlineData("flux-general-en")]
    [InlineData("flux-general-multi")]
    [UpstreamTest(
        Prefix + "lists redactUsage and keyterm as supported on %s",
        Coverage = UpstreamCoverage.Covered,
        Commit = "2bb952675fb79e7ce97576296f54a4a2236bdf6a"
    )]
    public void Lists_redactUsage_and_keyterm_as_supported(string modelId)
    {
        Assert.True(Supported(modelId, "redactUsage"));
        Assert.True(Supported(modelId, "keyterm"));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "describes replace as Deepgram's find and replace",
        Coverage = UpstreamCoverage.Covered,
        Commit = "2bb952675fb79e7ce97576296f54a4a2236bdf6a"
    )]
    public void Describes_replace_as_Deepgram_find_and_replace()
    {
        Assert.Equal(
            "Find and replace terms in the transcript, as `find:replacement`.",
            DeepgramProviderOptions.Transcription["replace"].Description
        );
    }
}
