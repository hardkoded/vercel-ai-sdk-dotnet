// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Gateway;
using static Vercel.AI.Tests.GatewayModelCatalog.GatewayModelCatalogTestSupport;

namespace Vercel.AI.Tests.GatewayModelCatalog;

/// <summary>Port of <c>gateway-model-catalog.test.ts</c> &gt; <c>gatewayModelCatalog</c> &gt; <c>Anthropic Gateway rules</c>.</summary>
public sealed class AnthropicGatewayRulesTests
{
    private const string Id = Prefix + "gatewayModelCatalog > Anthropic Gateway rules::";

    [Fact]
    [UpstreamTest(
        Id
            + "maps multi-provider namespaces and Gateway restrictions on claude-opus-4.6 and claude-opus-4.8",
        Coverage = UpstreamCoverage.Covered,
        Commit = CatalogCommit
    )]
    public void Maps_multi_provider_namespaces_and_Gateway_restrictions_on_claude_opus_4_6_and_claude_opus_4_8()
    {
        var entry = Entry("anthropic/claude-opus-4.6");
        foreach (var provider in new[] { "anthropic", "bedrock", "vertex" })
        {
            Assert.Contains(provider, entry.Providers);
        }

        foreach (var ns in new[] { "gateway", "anthropic", "bedrock", "googleVertex", "vertex" })
        {
            Assert.Contains(ns, entry.ProviderOptions.Keys);
        }

        AssertFalse(Option(entry, "anthropic", "thread"));
        AssertCondition(Option(entry, "anthropic", "speed"), "First-party Anthropic only");
        AssertCondition(Option(entry, "anthropic", "inferenceGeo"), "First-party Anthropic only");
        AssertCondition(
            Option(entry, "anthropic", "container"),
            "unsupported on Bedrock and Vertex"
        );
        AssertCondition(
            Option(entry, "anthropic", "mcpServers"),
            "unsupported on Bedrock and Vertex"
        );

        // First-party / Anthropic-only options must NOT be enabled on Bedrock or Vertex.
        foreach (var ns in new[] { "bedrock", "vertex", "googleVertex" })
        {
            AssertFalse(Option(entry, ns, "speed"));
            AssertFalse(Option(entry, ns, "inferenceGeo"));
            AssertFalse(Option(entry, ns, "fallbacks"));
            AssertFalse(Option(entry, ns, "serviceTier"));
            AssertFalse(Option(entry, ns, "container"));
            AssertFalse(Option(entry, ns, "mcpServers"));
            AssertFalse(Option(entry, ns, "thread"));
        }

        AssertCondition(Option(entry, "bedrock", "reasoningConfig"), "Translated");
        AssertCondition(Option(entry, "vertex", "labels"), "Vertex");

        var opus48 = Entry("anthropic/claude-opus-4.8");
        Assert.Contains("claudeaws", opus48.Providers);
        Assert.True(opus48.ProviderOptions.ContainsKey("claudeaws"));
        Assert.True(opus48.ProviderOptions.ContainsKey("anthropic-aws"));
        // First-party-only options stay false on claudeaws, while Anthropic-operated options remain available.
        AssertFalse(Option(opus48, "claudeaws", "speed"));
        AssertFalse(Option(opus48, "claudeaws", "inferenceGeo"));
        AssertFalse(Option(opus48, "claudeaws", "fallbacks"));
        AssertCondition(Option(opus48, "claudeaws", "container"), "Claude on AWS");
        AssertCondition(Option(opus48, "claudeaws", "mcpServers"), "Claude on AWS");
    }

    [Fact]
    [UpstreamTest(
        Id + "strips server-side fallbacks on Claude 5 / 5.5 / Fable 5 models",
        Coverage = UpstreamCoverage.Covered,
        Commit = CatalogCommit
    )]
    public void Strips_server_side_fallbacks_on_Claude_5_5_5_Fable_5_models()
    {
        foreach (
            var id in new[]
            {
                "anthropic/claude-fable-5",
                "anthropic/claude-opus-5",
                "anthropic/claude-opus-5.6",
                "anthropic/claude-sonnet-5.5",
                "anthropic/claude-sonnet-5.6",
                "anthropic/claude-haiku-5.5",
            }
        )
        {
            AssertFalse(Option(Entry(id), "anthropic", "fallbacks"));
        }
    }

    [Fact]
    [UpstreamTest(
        Id + "propagates per-model Anthropic capability disables across merged namespaces",
        Coverage = UpstreamCoverage.Covered,
        Commit = CatalogCommit
    )]
    public void Propagates_per_model_Anthropic_capability_disables_across_merged_namespaces()
    {
        var entry = Entry("anthropic/claude-haiku-4.5");
        AssertFalse(Option(entry, "anthropic", "effort"));
        AssertFalse(Option(entry, "bedrock", "effort"));
        AssertFalse(Option(entry, "vertex", "effort"));
        AssertFalse(Option(entry, "claudeaws", "effort"));
        AssertFalse(Option(entry, "anthropic", "compaction"));
    }

    [Fact]
    [UpstreamTest(
        Id
            + "scopes -batch variants to batch-capable providers and disables ZDR, mcpServers, and sync tiers",
        Coverage = UpstreamCoverage.Covered,
        Commit = CatalogCommit
    )]
    public void Scopes_batch_variants_to_batch_capable_providers_and_disables_ZDR_mcpServers_and_sync_tiers()
    {
        var entry = Entry("anthropic/claude-opus-4.6-batch");
        Assert.Equal(["anthropic"], entry.Providers);
        Assert.False(entry.ProviderOptions.ContainsKey("bedrock"));
        Assert.False(entry.ProviderOptions.ContainsKey("vertex"));
        AssertFalse(Option(entry, "anthropic", "mcpServers"));
        AssertFalse(Option(entry, "gateway", "zeroDataRetention"));
        AssertFalse(Option(entry, "gateway", "speed"));
        AssertFalse(Option(entry, "gateway", "serviceTier"));
        AssertCondition(Option(entry, "gateway", "idempotencyKey"), "experimental_startBatch");
    }
}
