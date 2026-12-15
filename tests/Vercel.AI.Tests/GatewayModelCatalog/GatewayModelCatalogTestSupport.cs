// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Gateway;
using Catalog = Vercel.AI.Gateway.GatewayModelCatalog;

namespace Vercel.AI.Tests.GatewayModelCatalog;

/// <summary>Helpers shared by the tests of <c>gateway-model-catalog.test.ts</c>.</summary>
internal static class GatewayModelCatalogTestSupport
{
    public const string Prefix = "packages/gateway/src/gateway-model-catalog.test.ts::";

    public const string CatalogCommit = "400bedd59ddae3f428bdd28378d834f485a38e52";

    public const string CapabilitiesCommit = "cf2201036dfc5508573a7af40cd80e7f6d249350";

    /// <summary>Upstream <c>gatewayProviderOptions[type]</c>.</summary>
    public static IReadOnlyDictionary<string, ProviderOptionDefinition> GatewayProviderOptionsFor(
        GatewayModelType type
    ) =>
        type switch
        {
            GatewayModelType.Language => GatewayCatalogProviderOptions.Language,
            GatewayModelType.Embedding => GatewayCatalogProviderOptions.Embedding,
            GatewayModelType.Decision => GatewayCatalogProviderOptions.Decision,
            GatewayModelType.Extraction => GatewayCatalogProviderOptions.Extraction,
            GatewayModelType.Image => GatewayCatalogProviderOptions.Image,
            GatewayModelType.Video => GatewayCatalogProviderOptions.Video,
            GatewayModelType.Realtime => GatewayCatalogProviderOptions.Realtime,
            GatewayModelType.Reranking => GatewayCatalogProviderOptions.Reranking,
            GatewayModelType.Speech => GatewayCatalogProviderOptions.Speech,
            GatewayModelType.Transcription => GatewayCatalogProviderOptions.Transcription,
            _ => throw new ArgumentOutOfRangeException(nameof(type)),
        };

    /// <summary>Upstream <c>gatewayModelCatalog[id]</c>.</summary>
    public static GatewayModelCatalogEntry Entry(string id) => Catalog.Entries[id];

    /// <summary>Upstream <c>entry.providerOptions[ns][key]</c>.</summary>
    public static ModelCapability Option(GatewayModelCatalogEntry entry, string ns, string key) =>
        entry.ProviderOptions[ns][key];

    /// <summary>Upstream <c>toBe(false)</c> on a capability.</summary>
    public static void AssertFalse(ModelCapability capability)
    {
        Assert.False(capability.IsSupported);
        Assert.False(capability.IsUnknown);
        Assert.Null(capability.Condition);
    }

    /// <summary>Upstream <c>toBe(true)</c> on a capability.</summary>
    public static void AssertTrue(ModelCapability capability)
    {
        Assert.True(capability.IsSupported);
        Assert.Null(capability.Condition);
    }

    /// <summary>Upstream <c>toMatchObject({ condition: expect.stringContaining(text) })</c>.</summary>
    public static void AssertCondition(ModelCapability capability, string text)
    {
        Assert.NotNull(capability.Condition);
        Assert.Contains(text, capability.Condition);
    }

    /// <summary>
    /// Upstream <c>toEqual</c> on a namespace: the same keys, and each value is a bool or the text a condition
    /// contains.
    /// </summary>
    public static void AssertOptions(
        IReadOnlyDictionary<string, ModelCapability> actual,
        params (string Key, object Expected)[] expected
    )
    {
        Assert.Equal(
            expected.Select(pair => pair.Key).OrderBy(key => key, StringComparer.Ordinal),
            actual.Keys.OrderBy(key => key, StringComparer.Ordinal)
        );
        foreach (var (key, value) in expected)
        {
            if (value is bool supported)
            {
                if (supported)
                {
                    AssertTrue(actual[key]);
                }
                else
                {
                    AssertFalse(actual[key]);
                }
            }
            else
            {
                AssertCondition(actual[key], (string)value);
            }
        }
    }
}
