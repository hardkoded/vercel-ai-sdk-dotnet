// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Gateway;
using static Vercel.AI.Tests.GatewayModelCatalog.GatewayModelCatalogTestSupport;
using Catalog = Vercel.AI.Gateway.GatewayModelCatalog;

namespace Vercel.AI.Tests.GatewayModelCatalog;

/// <summary>Port of <c>gateway-model-catalog.test.ts</c> &gt; <c>gatewayModelCatalog</c> &gt; <c>Non-obvious namespaces, aliases, and modality-specific rules</c>.</summary>
public sealed class NonObviousNamespacesAliasesAndModalitySpecificRulesTests
{
    private const string Id =
        Prefix
        + "gatewayModelCatalog > Non-obvious namespaces, aliases, and modality-specific rules::";

    [Fact]
    [UpstreamTest(
        Id + "maps spacexai alias on language/image/video but not speech/transcription",
        Coverage = UpstreamCoverage.Covered,
        Commit = CatalogCommit
    )]
    public void Maps_spacexai_alias_on_language_image_video_but_not_speech_transcription()
    {
        Assert.True(Entry("spacexai/grok-4.6").ProviderOptions.ContainsKey("spacexai"));
        AssertFalse(Option(Entry("spacexai/grok-4.20-non-reasoning"), "xai", "reasoningEffort"));
        Assert.True(Entry("spacexai/grok-imagine-image").ProviderOptions.ContainsKey("spacexai"));
        Assert.True(Entry("spacexai/grok-imagine-video").ProviderOptions.ContainsKey("spacexai"));
        AssertCondition(Option(Entry("spacexai/grok-imagine-video"), "xai", "output"), "uploadUrl");
        Assert.True(Entry("spacexai/grok-tts").ProviderOptions.ContainsKey("xai"));
        Assert.False(Entry("spacexai/grok-tts").ProviderOptions.ContainsKey("spacexai"));
        Assert.True(Entry("spacexai/grok-stt").ProviderOptions.ContainsKey("xai"));
        Assert.False(Entry("spacexai/grok-stt").ProviderOptions.ContainsKey("spacexai"));
    }

    [Fact]
    [UpstreamTest(
        Id
            + "uses exact AI SDK runtime namespace keys for bfl, fish-audio, and typesafe decision models",
        Coverage = UpstreamCoverage.Covered,
        Commit = CatalogCommit
    )]
    public void Uses_exact_AI_SDK_runtime_namespace_keys_for_bfl_fish_audio_and_typesafe_decision_models()
    {
        Assert.True(Entry("bfl/flux-2-pro").ProviderOptions.ContainsKey("blackForestLabs"));
        Assert.False(Entry("bfl/flux-2-pro").ProviderOptions.ContainsKey("bfl"));

        Assert.True(Entry("fish-audio/s2-pro").ProviderOptions.ContainsKey("fishAudio"));
        Assert.False(Entry("fish-audio/s2-pro").ProviderOptions.ContainsKey("fish-audio"));

        foreach (
            var id in new[]
            {
                "typesafe-ai/jev",
                "typesafe-ai/jev-1.16.0",
                "microsoft/decision-1.1",
                "modaic/mo",
                "nace-ai/drex-max-v1.2",
                "convaiinnovations/laya",
            }
        )
        {
            Assert.True(Entry(id).ProviderOptions.ContainsKey("typesafe"));
        }
    }

    [Fact]
    [UpstreamTest(
        Id + "distinguishes Inworld TTS-2 and Flash speech options",
        Coverage = UpstreamCoverage.Covered,
        Commit = CatalogCommit
    )]
    public void Distinguishes_Inworld_TTS_2_and_Flash_speech_options()
    {
        AssertOptions(
            Entry("inworld/inworld-tts-2").ProviderOptions["inworld"],
            ("sampleRate", true),
            ("bitRate", "MP3"),
            ("timestampType", true),
            ("applyTextNormalization", true),
            ("enhanceGeneration", true),
            ("lipsyncConfig", true),
            ("deliveryMode", true),
            ("temperature", false),
            ("synthesisContext", true),
            ("enableCustomPronunciation", true),
            ("pronunciationDictionarySettings", true)
        );
        AssertOptions(
            Entry("inworld/inworld-tts-2-flash").ProviderOptions["inworld"],
            ("sampleRate", true),
            ("bitRate", "MP3"),
            ("timestampType", true),
            ("applyTextNormalization", true),
            ("enhanceGeneration", true),
            ("lipsyncConfig", true),
            ("deliveryMode", false),
            ("temperature", true),
            ("synthesisContext", "previousRequests"),
            ("enableCustomPronunciation", false),
            ("pronunciationDictionarySettings", false)
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "exposes Inworld transcription options with language as a hint",
        Coverage = UpstreamCoverage.Covered,
        Commit = CatalogCommit
    )]
    public void Exposes_Inworld_transcription_options_with_language_as_a_hint()
    {
        AssertOptions(
            Entry("inworld/inworld-stt-1").ProviderOptions["inworld"],
            ("audioEncoding", true),
            ("language", "hint"),
            ("sampleRate", true),
            ("numberOfChannels", true),
            ("prompts", true),
            ("includeWordTimestamps", true),
            ("voiceProfile", true)
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "reflects Azure MAI image 2.6 vs 2.7 background and webGrounding rules",
        Coverage = UpstreamCoverage.Covered,
        Commit = CatalogCommit
    )]
    public void Reflects_Azure_MAI_image_2_6_vs_2_7_background_and_webGrounding_rules()
    {
        var mai26 = Entry("microsoft/mai-image-2.6");
        AssertFalse(Option(mai26, "azure", "webGrounding"));
        AssertFalse(Option(mai26, "azure", "background"));

        var mai27 = Entry("microsoft/mai-image-2.7");
        AssertFalse(Option(mai27, "azure", "webGrounding"));
        AssertCondition(Option(mai27, "azure", "background"), "openai.background");
        Assert.True(mai27.ProviderOptions["openai"].ContainsKey("background"));
    }

    [Fact]
    [UpstreamTest(
        Id + "reflects AssemblyAI, ByteDance, HeyGen, Fireworks, Perplexity, and Realtime WS rules",
        Coverage = UpstreamCoverage.Covered,
        Commit = CatalogCommit
    )]
    public void Reflects_AssemblyAI_ByteDance_HeyGen_Fireworks_Perplexity_and_Realtime_WS_rules()
    {
        var stt = Entry("assemblyai/stt-3.7");
        AssertCondition(Option(stt, "assemblyai", "autoChapters"), "BYOK");
        AssertCondition(Option(stt, "assemblyai", "webhookUrl"), "BYOK");

        var seedance = Entry("bytedance/seedance-2.0");
        AssertCondition(Option(seedance, "bytedance", "serviceTier"), "flex");

        var heygen = Entry("heygen/heygen-video-1");
        AssertFalse(Option(heygen, "heygen", "pollIntervalMillis"));
        AssertFalse(Option(heygen, "heygen", "pollTimeoutMillis"));

        var fireworks = Entry("fireworks/ember-1");
        AssertFalse(Option(fireworks, "fireworks", "parallelToolCalls"));

        var sonar = Entry("perplexity/sonar");
        AssertFalse(Option(sonar, "perplexity", "background"));
        AssertFalse(Option(sonar, "perplexity", "models"));

        var live = Entry("openai/gpt-live-1");
        Assert.False(live.ProviderOptions["gateway"].ContainsKey("only"));
        AssertTrue(Option(live, "gateway", "inferenceRegion"));
        AssertCondition(Option(live, "openai", "store"), "Forced to false");
        AssertTrue(Option(live, "openai", "speechEagerness"));
        // Every advertised OpenAI Live option is one Gateway's validator accepts.
        Assert.Equal(
            ["delegation", "input", "speechEagerness", "store", "voice"],
            live.ProviderOptions["openai"]
                .Where(pair =>
                    pair.Value.IsSupported || pair.Value.IsUnknown || pair.Value.Condition != null
                )
                .Select(pair => pair.Key)
                .OrderBy(key => key, StringComparer.Ordinal)
        );

        var live12 = Entry("openai/gpt-live-1.2");
        Assert.Equal(["openai"], live12.Providers);
        Assert.Equal(live.ProviderOptions["openai"], live12.ProviderOptions["openai"]);

        var geminiLive = Entry("google/gemini-3.8-live");
        AssertFalse(Option(geminiLive, "google", "thinkingConfig"));
        AssertFalse(Option(geminiLive, "google", "translationConfig"));

        var geminiLiveThinking = Entry("google/gemini-3.8-live-extended-thinking");
        AssertTrue(Option(geminiLiveThinking, "google", "thinkingConfig"));
    }

    [Fact]
    [UpstreamTest(
        Id + "keeps stealth model backends private",
        Coverage = UpstreamCoverage.Covered,
        Commit = CatalogCommit
    )]
    public void Keeps_stealth_model_backends_private()
    {
        var stealth = Entry("stealth/glyph-cluster");
        Assert.Equal(["stealth"], stealth.Providers);
        Assert.Equal(
            ["gateway", "stealth"],
            stealth.ProviderOptions.Keys.OrderBy(key => key, StringComparer.Ordinal)
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "omits undocumented, entitlement-gated, and removed gateway options",
        Coverage = UpstreamCoverage.Covered,
        Commit = CatalogCommit
    )]
    public void Omits_undocumented_entitlement_gated_and_removed_gateway_options()
    {
        string[] excludedOptions =
        [
            "hipaaCompliant",
            "transcripts",
            "optIn",
            "allowFallbackFromFree",
            "contextManagement",
            "cacheTtl",
            "cacheAnchorMessageIndex",
        ];

        foreach (var type in Catalog.Definitions.Keys)
        {
            var options = GatewayProviderOptionsFor(type);
            foreach (var key in excludedOptions)
            {
                Assert.False(options.ContainsKey(key));
            }
        }

        foreach (var entry in Catalog.Entries.Values)
        {
            foreach (var key in excludedOptions)
            {
                Assert.False(entry.ProviderOptions["gateway"].ContainsKey(key));
            }
        }
    }

    [Fact]
    [UpstreamTest(
        Id + "keeps internal capacity and vendor tier details out of condition strings",
        Coverage = UpstreamCoverage.Covered,
        Commit = CatalogCommit
    )]
    public void Keeps_internal_capacity_and_vendor_tier_details_out_of_condition_strings()
    {
        var pro = Entry("google/gemini-2.5-pro");
        var requestType = Option(pro, "vertex", "requestType");
        Assert.NotNull(requestType.Condition);
        Assert.DoesNotContain("Provisioned Throughput", requestType.Condition);

        var fireworks = Entry("fireworks/ember-1");
        var serviceTier = Option(fireworks, "fireworks", "serviceTier");
        Assert.NotNull(serviceTier.Condition);
        Assert.DoesNotContain("Forced to priority", serviceTier.Condition);
    }

    [Fact]
    [UpstreamTest(
        Id + "disables dimensions on text-embedding-ada-002 and instructions on tts-1 / tts-1-hd",
        Coverage = UpstreamCoverage.Covered,
        Commit = CatalogCommit
    )]
    public void Disables_dimensions_on_text_embedding_ada_002_and_instructions_on_tts_1_tts_1_hd()
    {
        var ada = Entry("openai/text-embedding-ada-002");
        AssertFalse(Option(ada, "openai", "dimensions"));
        AssertFalse(Option(ada, "azure", "dimensions"));
        AssertTrue(Option(Entry("openai/text-embedding-3-small"), "openai", "dimensions"));

        foreach (var id in new[] { "openai/tts-1", "openai/tts-1-hd" })
        {
            AssertFalse(Option(Entry(id), "openai", "instructions"));
            AssertTrue(Option(Entry(id), "openai", "speed"));
        }
    }
}
