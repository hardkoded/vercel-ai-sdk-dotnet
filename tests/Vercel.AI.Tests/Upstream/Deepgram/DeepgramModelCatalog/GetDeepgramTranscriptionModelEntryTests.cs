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

    private const string FollowUpCommit = "409f5d409b25265594b1a56e0947e2d380dc0efd";

    private static ModelCapability Option(string modelId, string option) =>
        Vercel
            .AI.Deepgram.DeepgramModelCatalog.GetDeepgramTranscriptionModelEntry(modelId)
            .ProviderOptions[option];

    [Theory]
    [InlineData("nova-2")]
    [InlineData("nova-3-medical")]
    [InlineData("enhanced")]
    [InlineData("enhanced-meeting")]
    [UpstreamTest(
        Prefix + "lists detectEntities as supported on %s, batch and streaming",
        Coverage = UpstreamCoverage.Covered,
        Commit = FollowUpCommit
    )]
    public void Lists_detectEntities_as_supported_batch_and_streaming(string modelId)
    {
        Assert.True(Supported(modelId, "detectEntities"));
    }

    // Deepgram does not run entity detection on streaming Base models.
    [Theory]
    [InlineData("base")]
    [InlineData("base-general")]
    [InlineData("base-meeting")]
    [InlineData("base-phonecall")]
    [InlineData("base-finance")]
    [InlineData("base-conversationalai")]
    [InlineData("base-voicemail")]
    [InlineData("base-video")]
    [UpstreamTest(
        Prefix + "lists detectEntities as batch only on %s",
        Coverage = UpstreamCoverage.Covered,
        Commit = FollowUpCommit
    )]
    public void Lists_detectEntities_as_batch_only(string modelId)
    {
        Assert.Equal("Batch transcription only.", Option(modelId, "detectEntities").Condition);
    }

    [Theory]
    [InlineData("nova-3")]
    [InlineData("nova-3-general")]
    [InlineData("nova-3-medical")]
    [UpstreamTest(
        Prefix + "lists keyterm as supported on the Nova-3 model %s",
        Coverage = UpstreamCoverage.Covered,
        Commit = FollowUpCommit
    )]
    public void Lists_keyterm_as_supported_on_the_Nova_3_models(string modelId)
    {
        Assert.True(Supported(modelId, "keyterm"));
    }

    // Deepgram offers keyterm prompting on Nova-3 models and Flux only.
    [Fact]
    [UpstreamTest(
        Prefix + "lists keyterm as unsupported on %s",
        Coverage = UpstreamCoverage.Covered,
        Commit = FollowUpCommit
    )]
    public void Lists_keyterm_as_unsupported_on_every_other_model()
    {
        var others = Vercel
            .AI.Deepgram.DeepgramModelCatalog.DeepgramTranscriptionModelIds.Where(id =>
                !id.StartsWith("nova-3", StringComparison.Ordinal)
                && !id.StartsWith("flux", StringComparison.Ordinal)
            )
            .ToList();
        Assert.NotEmpty(others);
        foreach (var modelId in others)
        {
            var capability = Option(modelId, "keyterm");
            Assert.False(capability.IsSupported, modelId);
            Assert.False(capability.IsUnknown, modelId);
        }
    }

    [Fact]
    [UpstreamTest(
        Prefix + "names every known transcription model as Nova-3, Flux or unsupported for keyterm",
        Coverage = UpstreamCoverage.Covered,
        Commit = FollowUpCommit
    )]
    public void Names_every_known_transcription_model_as_Nova_3_Flux_or_unsupported_for_keyterm()
    {
        var ids = Vercel.AI.Deepgram.DeepgramModelCatalog.DeepgramTranscriptionModelIds;
        Assert.Equal(
            new[] { "nova-3", "nova-3-general", "nova-3-medical" },
            ids.Where(id => id.StartsWith("nova-3", StringComparison.Ordinal))
        );
        Assert.Equal(
            new[] { "flux-general-en", "flux-general-multi" },
            ids.Where(id => id.StartsWith("flux", StringComparison.Ordinal))
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "leaves keyterm unknown on a model ID the catalog does not list",
        Coverage = UpstreamCoverage.Covered,
        Commit = FollowUpCommit
    )]
    public void Leaves_keyterm_unknown_on_a_model_ID_the_catalog_does_not_list()
    {
        Assert.True(Option("nova-4-preview", "keyterm").IsUnknown);
    }
}
