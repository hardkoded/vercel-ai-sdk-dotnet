// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Deepgram;
using Vercel.AI.Provider;

namespace Vercel.AI.Tests.Upstream.Deepgram.DeepgramModelCatalog;

/// <summary>Port of <c>deepgram-model-catalog.test.ts</c> &gt; <c>getDeepgramSpeechModelEntry</c>.</summary>
public sealed class GetDeepgramSpeechModelEntryTests
{
    private const string Prefix =
        "packages/deepgram/src/deepgram-model-catalog.test.ts::getDeepgramSpeechModelEntry::";

    private const string Commit = "1b3488c5f9833178778449f449b0884ca7783235";

    [Fact]
    [UpstreamTest(
        Prefix + "declares every listed ID as a voice family with a default voice",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Declares_every_listed_ID_as_a_voice_family_with_a_default_voice()
    {
        Assert.Equal(
            new (string?, string?, bool)[]
            {
                ("aura", "asteria", false),
                ("aura-2", "thalia", false),
                ("flux", "alexis", true),
            },
            Vercel.AI.Deepgram.DeepgramModelCatalog.DeepgramSpeechModelIds.Select(id =>
            {
                var entry = Vercel.AI.Deepgram.DeepgramModelCatalog.GetDeepgramSpeechModelEntry(id);
                return (entry.VoiceFamily?.Name, entry.VoiceFamily?.DefaultVoice, entry.Flux);
            })
        );
    }

    [Theory]
    [InlineData("aura-2-thalia-en", false)]
    [InlineData("flux-haley-en", true)]
    [InlineData("fluxx", false)]
    [InlineData("constructor", false)]
    [UpstreamTest(
        Prefix + "declares no voice family for %s, which is not listed",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Declares_no_voice_family_for_an_unlisted_id(string id, bool flux)
    {
        var entry = Vercel.AI.Deepgram.DeepgramModelCatalog.GetDeepgramSpeechModelEntry(id);

        Assert.Null(entry.VoiceFamily);
        Assert.Equal(flux, entry.Flux);
        Assert.Equal(ModelCapability.Unknown, entry.ProviderOptions["tag"]);
    }
}
