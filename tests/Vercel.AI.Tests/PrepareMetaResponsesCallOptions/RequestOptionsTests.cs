// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;
using static Vercel.AI.Tests.PrepareMetaResponsesCallOptions.Support;

namespace Vercel.AI.Tests.PrepareMetaResponsesCallOptions;

public sealed class RequestOptionsTests
{
    private const string Id = Prefix + " > request options::";

    [Fact]
    [UpstreamTest(
        Id + "applies the Meta defaults under providerOptions.meta",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Applies_the_Meta_defaults_under_providerOptions_meta()
    {
        var result = Prepare();

        AssertJson(
            "{\"meta\":{\"forceReasoning\":true,\"reasoningSummary\":\"detailed\",\"store\":false}}",
            result.Options.ProviderOptions
        );
        Assert.Empty(result.Warnings);
    }

    [Fact]
    [UpstreamTest(
        Id + "keeps the options that the caller set",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Keeps_the_options_that_the_caller_set()
    {
        var result = Prepare(
            new LanguageModelCallOptions
            {
                ProviderOptions = Options(
                    "{\"meta\":{\"forceReasoning\":true,\"reasoningEffort\":\"high\",\"reasoningSummary\":\"auto\",\"store\":true,\"safetyIdentifier\":\"user-1\"},\"gateway\":{\"only\":[\"meta\"]}}"
                ),
            }
        );

        AssertJson(
            "{\"meta\":{\"forceReasoning\":true,\"reasoningEffort\":\"high\",\"reasoningSummary\":\"auto\",\"store\":true,\"safetyIdentifier\":\"user-1\"},\"gateway\":{\"only\":[\"meta\"]}}",
            result.Options.ProviderOptions
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "applies the defaults to providerOptions.openai when meta is absent",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Applies_the_defaults_to_providerOptions_openai_when_meta_is_absent()
    {
        var result = Prepare(
            new LanguageModelCallOptions
            {
                ProviderOptions = Options("{\"openai\":{\"reasoningEffort\":\"low\"}}"),
            }
        );

        AssertJson(
            "{\"openai\":{\"forceReasoning\":true,\"reasoningEffort\":\"low\",\"reasoningSummary\":\"detailed\",\"store\":false}}",
            result.Options.ProviderOptions
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "prefers providerOptions.meta over providerOptions.openai",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Prefers_providerOptions_meta_over_providerOptions_openai()
    {
        var result = Prepare(
            new LanguageModelCallOptions
            {
                ProviderOptions = Options(
                    "{\"meta\":{\"reasoningEffort\":\"high\"},\"openai\":{\"reasoningEffort\":\"low\"}}"
                ),
            }
        );

        AssertJson(
            "{\"meta\":{\"forceReasoning\":true,\"reasoningEffort\":\"high\",\"reasoningSummary\":\"detailed\",\"store\":false},\"openai\":{\"reasoningEffort\":\"low\"}}",
            result.Options.ProviderOptions
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "keeps a disabled reasoning summary",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Keeps_a_disabled_reasoning_summary()
    {
        var result = Prepare(
            new LanguageModelCallOptions
            {
                ProviderOptions = Options("{\"meta\":{\"reasoningSummary\":null}}"),
            }
        );

        var meta = result.Options.ProviderOptions!["meta"];
        Assert.True(meta.TryGetProperty("reasoningSummary", out var summary));
        Assert.Equal(System.Text.Json.JsonValueKind.Null, summary.ValueKind);
    }

    [Fact]
    [UpstreamTest(
        Id + "does not add reasoning defaults when reasoning is not forced",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Does_not_add_reasoning_defaults_when_reasoning_is_not_forced()
    {
        var result = Prepare(
            new LanguageModelCallOptions
            {
                Reasoning = "none",
                ProviderOptions = Options("{\"meta\":{\"forceReasoning\":false}}"),
            }
        );

        Assert.Equal("none", result.Options.Reasoning);
        AssertJson(
            "{\"meta\":{\"forceReasoning\":false,\"store\":false}}",
            result.Options.ProviderOptions
        );
        Assert.Empty(result.Warnings);
    }

    [Fact]
    [UpstreamTest(
        Id + "keeps the store default of the API with previousResponseId",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Keeps_the_store_default_of_the_API_with_previousResponseId()
    {
        var result = Prepare(
            new LanguageModelCallOptions
            {
                ProviderOptions = Options("{\"meta\":{\"previousResponseId\":\"resp_1\"}}"),
            }
        );

        Assert.False(result.Options.ProviderOptions!["meta"].TryGetProperty("store", out _));
    }
}
