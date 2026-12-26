// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Gateway;
using Catalog = Vercel.AI.Gateway.GatewayModelCatalog;

namespace Vercel.AI.Tests.GatewayRealtimeModelSettings;

/// <summary>Port of <c>packages/gateway/src/gateway-realtime-model-settings.test.ts</c>.</summary>
public sealed class GatewayRealtimeModelSettingsTests
{
    [Fact]
    [UpstreamTest(
        "packages/gateway/src/gateway-realtime-model-settings.test.ts::lists exactly the Live realtime models in the catalog",
        Coverage = UpstreamCoverage.Covered,
        Commit = "f95e48f42de475328582adc92ea30e20307ced81"
    )]
    public void Lists_exactly_the_Live_realtime_models_in_the_catalog()
    {
        var rows = Catalog.Definitions[GatewayModelType.Realtime];
        var liveRows = rows.Where(row => row.Value.OpenaiLive).Select(row => row.Key);
        // Listed IDs that are no longer in the catalog are skipped.
        var listedRows = GatewayKnownLiveModelId.GatewayLiveModelIds.Where(rows.ContainsKey);

        Assert.Equal(
            liveRows.OrderBy(id => id, StringComparer.Ordinal),
            listedRows.OrderBy(id => id, StringComparer.Ordinal)
        );
    }
}
