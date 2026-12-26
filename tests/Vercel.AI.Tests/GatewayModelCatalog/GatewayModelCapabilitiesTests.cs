// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Gateway;
using static Vercel.AI.Tests.GatewayModelCatalog.GatewayModelCatalogTestSupport;
using Catalog = Vercel.AI.Gateway.GatewayModelCatalog;

namespace Vercel.AI.Tests.GatewayModelCatalog;

/// <summary>Port of <c>gateway-model-catalog.test.ts</c> &gt; <c>gatewayModelCapabilities</c>.</summary>
public sealed class GatewayModelCapabilitiesTests
{
    private const string Id = Prefix + "gatewayModelCapabilities::";

    [Fact]
    [UpstreamTest(
        Id
            + "exposes each model through its operation with public capabilities and resolved options",
        Coverage = UpstreamCoverage.Covered,
        Commit = RouterCommit
    )]
    public void Exposes_each_model_through_its_operation_with_public_capabilities_and_resolved_options()
    {
        string[] internalFields =
        [
            "Overrides",
            "AutoCache",
            "GeminiInteractions",
            "BedrockMantle",
            "BedrockAnthropic",
            "VertexAnthropic",
            "VertexMaas",
            "VertexXai",
            "AzureDeepSeek",
            "AzureMai",
            "AzureTypesafe",
            "OpenaiLive",
            "Router",
        ];

        foreach (var (modelId, entry) in Catalog.Entries)
        {
            var row = Catalog.Definitions[entry.Type][modelId];

            var result = GatewayModelCapabilitiesLookup.Get(modelId);
            Assert.NotNull(result);
            Assert.Equal("gateway", result.Provider);
            Assert.Equal(modelId, result.ModelId);
            var endpoint = Assert.Single(result.Endpoints);
            Assert.Equal(entry.Type.ToWireString(), endpoint.Key);
            Assert.Equal(entry.Type, endpoint.Value.Operation);

            var capabilities = endpoint.Value.Capabilities;
            Assert.Equal(row.Providers, capabilities.Providers);
            Assert.Equal(row.Variant, capabilities.Variant);
            Assert.Equal(row.Reasoning, capabilities.Reasoning);
            Assert.Equal(row.Fast, capabilities.Fast);
            if (row.Tiers is null)
            {
                Assert.Null(capabilities.Tiers);
            }
            else
            {
                Assert.Equal(
                    row.Tiers.OrderBy(pair => pair.Key, StringComparer.Ordinal),
                    capabilities.Tiers!.OrderBy(pair => pair.Key, StringComparer.Ordinal)
                );
            }

            Assert.Equal(
                entry.ProviderOptions.Keys.OrderBy(key => key, StringComparer.Ordinal),
                endpoint.Value.ProviderOptions.Keys.OrderBy(key => key, StringComparer.Ordinal)
            );
            foreach (var (ns, options) in entry.ProviderOptions)
            {
                Assert.Equal(
                    options.OrderBy(pair => pair.Key, StringComparer.Ordinal),
                    endpoint
                        .Value.ProviderOptions[ns]
                        .OrderBy(pair => pair.Key, StringComparer.Ordinal)
                );
            }

            var returnedFields = typeof(GatewayPublicModelCapabilities)
                .GetProperties()
                .Select(property => property.Name)
                .ToHashSet(StringComparer.Ordinal);
            foreach (var field in internalFields)
            {
                Assert.DoesNotContain(field, returnedFields);
            }
        }
    }

    [Fact]
    [UpstreamTest(
        Id + "returns isolated clones so caller mutations do not corrupt the catalog",
        Coverage = UpstreamCoverage.Covered,
        Commit = RouterCommit,
        Note = "A ModelCapability is immutable, so the condition cannot be mutated as upstream does. The lists and dictionaries are mutated through their mutable interfaces."
    )]
    public void Returns_isolated_clones_so_caller_mutations_do_not_corrupt_the_catalog()
    {
        // Any language model with OpenAI service tiers and a conditional `store`
        // exercises every mutable shape, so the test does not depend on one model.
        var modelId = Catalog
            .Definitions[GatewayModelType.Language]
            .FirstOrDefault(row =>
                row.Value.Tiers?.ContainsKey("openai") == true
                && Catalog
                    .GetGatewayModelEntry(row.Key)!
                    .ProviderOptions.TryGetValue("openai", out var options)
                && options.TryGetValue("store", out var store)
                && store.Condition != null
            )
            .Key;
        Assert.NotNull(modelId);
        var first = GatewayModelCapabilitiesLookup.Get(modelId);
        Assert.NotNull(first);
        var endpoint = first.Endpoints["language"];
        var originalTier = endpoint.Capabilities.Tiers!["openai"];
        var originalStore = endpoint.ProviderOptions["openai"]["store"];

        ((IList<string>)endpoint.Capabilities.Providers).Add("mutated-provider");
        ((IDictionary<string, ServiceTierSupport>)endpoint.Capabilities.Tiers)["openai"] =
            ServiceTierSupport.None;
        var openai = (IDictionary<string, ModelCapability>)endpoint.ProviderOptions["openai"];
        openai["store"] = ModelCapability.When("mutated");
        openai["extra"] = ModelCapability.Supported;

        var second = GatewayModelCapabilitiesLookup.Get(modelId)!.Endpoints["language"];
        Assert.DoesNotContain("mutated-provider", second.Capabilities.Providers);
        Assert.Equal(originalTier, second.Capabilities.Tiers!["openai"]);
        Assert.Equal(originalStore.Condition, second.ProviderOptions["openai"]["store"].Condition);
        Assert.False(second.ProviderOptions["openai"].ContainsKey("extra"));
    }

    [Fact]
    [UpstreamTest(
        Id + "returns undefined for unlisted IDs",
        Coverage = UpstreamCoverage.Covered,
        Commit = CapabilitiesCommit
    )]
    public void Returns_undefined_for_unlisted_IDs()
    {
        Assert.Null(GatewayModelCapabilitiesLookup.Get("unknown/model"));
        Assert.Null(GatewayModelCapabilitiesLookup.Get("constructor"));
    }
}
