// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.Gateway;

namespace Vercel.AI.Tests.Upstream.Gateway.ParallelSearch;

/// <summary>Port of <c>parallel-search.test.ts</c> &gt; <c>parallelSearch</c>.</summary>
public sealed class ParallelSearchTests
{
    private const string Prefix =
        "packages/gateway/src/tool/parallel-search.test.ts::parallelSearch::";

    [Fact]
    [UpstreamTest(
        Prefix + "creates a provider-executed Parallel Search tool",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Creates_a_provider_executed_Parallel_Search_tool()
    {
        var tool = GatewayParallelSearch.Create(
            new GatewayParallelSearchConfig
            {
                Mode = "fast",
                Location = "us",
                MaxCharsTotal = 8000,
                FetchPolicy = new GatewayParallelSearchFetchPolicy
                {
                    TimeoutSeconds = 10,
                    DisableCacheFallback = true,
                },
            }
        );

        Assert.True(tool.IsProviderDefined);
        Assert.True(tool.IsProviderExecuted);
        Assert.Equal("gateway.parallel_search", tool.ProviderToolId);
        Assert.Null(tool.Execute);
        Assert.True(
            JsonNode.DeepEquals(
                JsonNode.Parse(
                    """
                    {
                      "mode": "fast",
                      "location": "us",
                      "maxCharsTotal": 8000,
                      "fetchPolicy": { "timeoutSeconds": 10, "disableCacheFallback": true }
                    }
                    """
                ),
                JsonNode.Parse(tool.ProviderToolArgs.GetRawText())
            )
        );
    }
}
