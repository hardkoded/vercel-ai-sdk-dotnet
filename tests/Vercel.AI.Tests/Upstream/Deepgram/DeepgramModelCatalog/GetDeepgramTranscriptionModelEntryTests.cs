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
}
