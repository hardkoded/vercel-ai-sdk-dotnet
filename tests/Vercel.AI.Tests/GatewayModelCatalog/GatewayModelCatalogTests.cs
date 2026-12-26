// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Gateway;
using static Vercel.AI.Tests.GatewayModelCatalog.GatewayModelCatalogTestSupport;
using Catalog = Vercel.AI.Gateway.GatewayModelCatalog;

namespace Vercel.AI.Tests.GatewayModelCatalog;

/// <summary>Port of <c>gateway-model-catalog.test.ts</c> &gt; <c>gatewayModelCatalog</c>.</summary>
public sealed class GatewayModelCatalogTests
{
    private const string Id = Prefix + "gatewayModelCatalog::";

    [Fact]
    [UpstreamTest(
        Id + "covers every model ID declared in gatewayModelDefinitions with a 1:1 bijection",
        Coverage = UpstreamCoverage.Covered,
        Commit = RouterCommit
    )]
    public void Covers_every_model_ID_declared_in_gatewayModelDefinitions_with_a_1_1_bijection()
    {
        var allIds = new HashSet<string>(StringComparer.Ordinal);
        foreach (var (type, models) in Catalog.Definitions)
        {
            foreach (var id in models.Keys)
            {
                allIds.Add(id);
                var entry = Catalog.GetGatewayModelEntry(id);
                Assert.NotNull(entry);
                Assert.Equal(type, entry.Type);
                // Routers pick a member model per request and advertise no options.
                if (models[id].Router)
                {
                    Assert.Empty(entry.ProviderOptions);
                    continue;
                }

                Assert.True(entry.Providers.Count > 0, $"no providers for {id}");
                Assert.True(entry.ProviderOptions.ContainsKey("gateway"));
            }
        }

        Assert.NotEmpty(allIds);
        Assert.Equal(allIds.Count, Catalog.Entries.Count);
        foreach (var id in Catalog.Entries.Keys)
        {
            Assert.True(allIds.Contains(id), $"extra catalog entry {id}");
        }
    }

    [Fact]
    [UpstreamTest(
        Id + "uses only valid ModelCapability values across every namespace and option",
        Coverage = UpstreamCoverage.Covered,
        Commit = CatalogCommit
    )]
    public void Uses_only_valid_ModelCapability_values_across_every_namespace_and_option()
    {
        foreach (var (id, entry) in Catalog.Entries)
        {
            foreach (var (ns, options) in entry.ProviderOptions)
            {
                foreach (var (option, capability) in options)
                {
                    var valid =
                        capability.Condition is null
                        || (
                            capability.Condition.Length > 0
                            && !capability.IsSupported
                            && !capability.IsUnknown
                        );
                    Assert.True(valid, $"invalid capability for {id} -> {ns}.{option}");
                }
            }
        }
    }

    [Fact]
    [UpstreamTest(
        Id + "declares gatewayProviderOptions for every modality",
        Coverage = UpstreamCoverage.Covered,
        Commit = CatalogCommit
    )]
    public void Declares_gatewayProviderOptions_for_every_modality()
    {
        foreach (var type in Catalog.Definitions.Keys)
        {
            var options = GatewayProviderOptionsFor(type);
            Assert.NotNull(options);
            Assert.True(options.Count > 0);
        }
    }

    [Fact]
    [UpstreamTest(
        Id + "returns undefined for unlisted or prototype-inherited keys",
        Coverage = UpstreamCoverage.Covered,
        Commit = CatalogCommit
    )]
    public void Returns_undefined_for_unlisted_or_prototype_inherited_keys()
    {
        Assert.Null(Catalog.GetGatewayModelEntry("unknown/model"));
        Assert.Null(Catalog.GetGatewayModelEntry("toString"));
        Assert.Null(Catalog.GetGatewayModelEntry("constructor"));
    }

    [Fact]
    [UpstreamTest(
        Id + "omits undocumented, entitlement-gated, and removed gateway options",
        Coverage = UpstreamCoverage.Covered,
        Commit = RouterCommit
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
                Assert.False(
                    entry.ProviderOptions.TryGetValue("gateway", out var gateway)
                        && gateway.ContainsKey(key)
                );
            }
        }
    }
}
