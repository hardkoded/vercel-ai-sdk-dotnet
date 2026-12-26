// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Meta;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.PrepareMetaResponsesCallOptions.Support;

namespace Vercel.AI.Tests.PrepareMetaResponsesCallOptions;

public sealed class ReasoningEffortTests
{
    private const string Id = Prefix + " > reasoning effort::";

    private static string? Effort(PreparedMetaResponsesCallOptions result) =>
        result.Options.ProviderOptions!["meta"].GetProperty("reasoningEffort").GetString();

    private static void AssertCompatibility(CallWarning warning, string feature, string details)
    {
        Assert.Equal("compatibility", warning.Type);
        Assert.Equal(feature, warning.Feature);
        Assert.Equal(details, warning.Message);
    }

    [Fact]
    [UpstreamTest(
        Id + "sends the \"none\" provider option as \"minimal\"",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Sends_the_none_provider_option_as_minimal()
    {
        var result = Prepare(
            new LanguageModelCallOptions
            {
                ProviderOptions = Options("{\"meta\":{\"reasoningEffort\":\"none\"}}"),
            }
        );

        Assert.Equal(
            "minimal",
            result.Options.ProviderOptions!["meta"].GetProperty("reasoningEffort").GetString()
        );
        AssertCompatibility(
            Assert.Single(result.Warnings),
            "reasoningEffort",
            "reasoningEffort \"none\" is not supported by Meta models. mapped to effort \"minimal\"."
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "maps top-level reasoning \"none\" to \"minimal\"",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Maps_top_level_reasoning_none_to_minimal()
    {
        var result = Prepare(new LanguageModelCallOptions { Reasoning = "none" });

        Assert.Equal("minimal", Effort(result));
        Assert.Null(result.Options.Reasoning);
        AssertCompatibility(
            Assert.Single(result.Warnings),
            "reasoning",
            "reasoning \"none\" is not directly supported by this model. mapped to effort \"minimal\"."
        );
    }

    [Theory]
    [InlineData("muse-wonder-1.0")]
    [InlineData("muse-spark-1.3")]
    [InlineData("muse-spark-1.3-contributor")]
    [InlineData("muse-ember-1.1")]
    [InlineData("muse-ember-1.0")]
    [UpstreamTest(
        Id + "keeps top-level reasoning \"max\" for %s",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Keeps_top_level_reasoning_max_for(string modelId)
    {
        var result = Prepare(new LanguageModelCallOptions { Reasoning = "max" }, modelId);

        Assert.Equal("max", Effort(result));
        Assert.Empty(result.Warnings);
    }

    [Theory]
    [InlineData("muse-spark-1.2")]
    [InlineData("muse-spark-1.2-contributor")]
    [InlineData("muse-spark-1.1")]
    [UpstreamTest(
        Id + "maps top-level reasoning \"max\" to \"xhigh\" for %s",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Maps_top_level_reasoning_max_to_xhigh_for(string modelId)
    {
        var result = Prepare(new LanguageModelCallOptions { Reasoning = "max" }, modelId);

        Assert.Equal("xhigh", Effort(result));
        AssertCompatibility(
            Assert.Single(result.Warnings),
            "reasoning",
            "reasoning \"max\" is not directly supported by this model. mapped to effort \"xhigh\"."
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "keeps top-level reasoning \"max\" for unlisted model IDs",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Keeps_top_level_reasoning_max_for_unlisted_model_IDs()
    {
        var result = Prepare(new LanguageModelCallOptions { Reasoning = "max" }, "muse-next");

        Assert.Equal("max", Effort(result));
        Assert.Empty(result.Warnings);
    }

    [Fact]
    [UpstreamTest(
        Id + "keeps the provider default reasoning",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Keeps_the_provider_default_reasoning()
    {
        Assert.Equal(
            "provider-default",
            Prepare(
                new LanguageModelCallOptions { Reasoning = "provider-default" }
            ).Options.Reasoning
        );
        Assert.Null(Prepare().Options.Reasoning);
    }

    [Fact]
    [UpstreamTest(
        Id + "leaves top-level reasoning alone when the provider option is set",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public void Leaves_top_level_reasoning_alone_when_the_provider_option_is_set()
    {
        var result = Prepare(
            new LanguageModelCallOptions
            {
                Reasoning = "none",
                ProviderOptions = Options("{\"meta\":{\"reasoningEffort\":\"high\"}}"),
            }
        );

        Assert.Equal("none", result.Options.Reasoning);
        Assert.Equal(
            "high",
            result.Options.ProviderOptions!["meta"].GetProperty("reasoningEffort").GetString()
        );
        Assert.Empty(result.Warnings);
    }
}
