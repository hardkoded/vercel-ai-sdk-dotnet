// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Gateway;
using static Vercel.AI.Tests.GatewayModelCatalog.GatewayModelCatalogTestSupport;

namespace Vercel.AI.Tests.GatewayModelCatalog;

/// <summary>Port of <c>gateway-model-catalog.test.ts</c> &gt; <c>buildGatewayModelEntry</c> &gt; <c>OpenAI &amp; Azure &amp; Bedrock Mantle Gateway rules</c>.</summary>
public sealed class OpenAIAzureBedrockMantleGatewayRulesTests
{
    private const string Id =
        Prefix + "buildGatewayModelEntry > OpenAI & Azure & Bedrock Mantle Gateway rules::";

    [Fact]
    [UpstreamTest(
        Id + "enforces store: false, BYOK-only state options, and per-model service tiers",
        Coverage = UpstreamCoverage.Covered,
        Commit = RouterCommit
    )]
    public void Enforces_store_false_BYOK_only_state_options_and_per_model_service_tiers()
    {
        var gpt54 = Entry("openai/gpt-5.4");
        AssertCondition(Option(gpt54, "openai", "store"), "Forced to false");
        AssertCondition(Option(gpt54, "openai", "conversation"), "BYOK");
        AssertCondition(Option(gpt54, "openai", "previousResponseId"), "BYOK");
        AssertCondition(Option(gpt54, "openai", "promptCacheKey"), "64");
        AssertTrue(Option(gpt54, "gateway", "serviceTier"));

        var gpt41 = Entry("openai/gpt-4.1");
        AssertFalse(Option(gpt41, "openai", "reasoningEffort"));
        AssertCondition(Option(gpt41, "gateway", "serviceTier"), "priority");

        var gpt5Nano = Entry("openai/gpt-5-nano");
        AssertCondition(Option(gpt5Nano, "gateway", "serviceTier"), "flex");
    }

    [Fact]
    [UpstreamTest(
        Id
            + "distinguishes Bedrock Mantle (openai namespace) from Bedrock Converse (bedrock namespace)",
        Coverage = UpstreamCoverage.Covered,
        Commit = RouterCommit
    )]
    public void Distinguishes_Bedrock_Mantle_openai_namespace_from_Bedrock_Converse_bedrock_namespace()
    {
        var mantleModel = Entry("openai/gpt-5.6-sol");
        Assert.Contains("bedrock", mantleModel.Providers);
        Assert.True(mantleModel.ProviderOptions.ContainsKey("openai"));
        Assert.False(mantleModel.ProviderOptions.ContainsKey("bedrock"));
        AssertCondition(Option(mantleModel, "gateway", "caching"), "promptCacheBreakpoint");

        var converseModel = Entry("openai/gpt-oss-120b");
        Assert.Contains("bedrock", converseModel.Providers);
        Assert.True(converseModel.ProviderOptions.ContainsKey("bedrock"));
        Assert.True(converseModel.ProviderOptions.ContainsKey("amazonBedrock"));
    }
}
