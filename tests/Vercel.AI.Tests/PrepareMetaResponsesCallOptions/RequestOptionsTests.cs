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
            "{\"meta\":{\"reasoningSummary\":\"detailed\",\"systemMessageMode\":\"developer\",\"store\":false,\"include\":[\"reasoning.encrypted_content\"]}}",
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
                    "{\"meta\":{\"reasoningEffort\":\"high\",\"reasoningSummary\":\"auto\",\"systemMessageMode\":\"system\",\"store\":true,\"safetyIdentifier\":\"user-1\"},\"gateway\":{\"only\":[\"meta\"]}}"
                ),
            }
        );

        AssertJson(
            "{\"meta\":{\"reasoningEffort\":\"high\",\"reasoningSummary\":\"auto\",\"systemMessageMode\":\"system\",\"store\":true,\"safetyIdentifier\":\"user-1\"},\"gateway\":{\"only\":[\"meta\"]}}",
            result.Options.ProviderOptions
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "adopts options from providerOptions.openai when meta is absent",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Adopts_options_from_providerOptions_openai_when_meta_is_absent()
    {
        var result = Prepare(
            new LanguageModelCallOptions
            {
                ProviderOptions = Options("{\"openai\":{\"reasoningEffort\":\"low\"}}"),
            }
        );

        AssertJson(
            "{\"openai\":{\"reasoningEffort\":\"low\"},\"meta\":{\"reasoningEffort\":\"low\",\"reasoningSummary\":\"detailed\",\"systemMessageMode\":\"developer\",\"store\":false,\"include\":[\"reasoning.encrypted_content\"]}}",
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
            "{\"meta\":{\"reasoningEffort\":\"high\",\"reasoningSummary\":\"detailed\",\"systemMessageMode\":\"developer\",\"store\":false,\"include\":[\"reasoning.encrypted_content\"]},\"openai\":{\"reasoningEffort\":\"low\"}}",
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
        Id
            + "keeps the store default of the API with previousResponseId and omits encrypted reasoning include",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Keeps_the_store_default_of_the_API_with_previousResponseId_and_omits_encrypted_reasoning_include()
    {
        var result = Prepare(
            new LanguageModelCallOptions
            {
                ProviderOptions = Options("{\"meta\":{\"previousResponseId\":\"resp_1\"}}"),
            }
        );

        var meta = result.Options.ProviderOptions!["meta"];
        Assert.False(meta.TryGetProperty("store", out _));
        Assert.False(meta.TryGetProperty("include", out _));
    }

    [Fact]
    [UpstreamTest(
        Id
            + "does not auto-add encrypted reasoning include when store is false with previousResponseId",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Does_not_auto_add_encrypted_reasoning_include_when_store_is_false_with_previousResponseId()
    {
        var result = Prepare(
            new LanguageModelCallOptions
            {
                ProviderOptions = Options(
                    "{\"meta\":{\"store\":false,\"previousResponseId\":\"resp_1\"}}"
                ),
            }
        );

        var meta = result.Options.ProviderOptions!["meta"];
        Assert.False(meta.GetProperty("store").GetBoolean());
        Assert.False(meta.TryGetProperty("include", out _));
    }

    [Fact]
    [UpstreamTest(
        Id + "preserves explicit include entries without duplicating reasoning.encrypted_content",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Preserves_explicit_include_entries_without_duplicating_reasoning_encrypted_content()
    {
        var result = Prepare(
            new LanguageModelCallOptions
            {
                ProviderOptions = Options(
                    "{\"meta\":{\"include\":[\"reasoning.encrypted_content\"]}}"
                ),
            }
        );

        var include = Assert.Single(
            result.Options.ProviderOptions!["meta"].GetProperty("include").EnumerateArray()
        );
        Assert.Equal("reasoning.encrypted_content", include.GetString());
    }
}
