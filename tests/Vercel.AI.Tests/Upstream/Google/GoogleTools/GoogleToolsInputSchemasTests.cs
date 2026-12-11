// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Google;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Tests.Upstream.Google.GoogleTools;

/// <summary>Port of <c>google-tools.test.ts</c> &gt; <c>googleTools input schemas</c>.</summary>
public sealed class GoogleToolsInputSchemasTests
{
    private const string Prefix =
        "packages/google/src/google-tools.test.ts::googleTools input schemas::";

    private static void AssertPreserved(Tool tool, string json)
    {
        using var document = JsonDocument.Parse(json);
        var result = JsonParsing.SafeValidateTypes(
            document.RootElement,
            JsonNode.Parse(tool.InputSchema.GetRawText())!
        );

        Assert.True(result.Success);
        Assert.True(
            JsonNode.DeepEquals(
                JsonNode.Parse(json),
                JsonNode.Parse(result.Value!.Value.GetRawText())
            )
        );
        Assert.True(
            JsonNode.DeepEquals(
                JsonNode.Parse(json),
                JsonNode.Parse(result.RawValue!.Value.GetRawText())
            )
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "preserves google_search queries and extra fields",
        Coverage = UpstreamCoverage.Covered,
        Commit = "c04b75428e70193be8b3da0c1ead5b3d7ac0a941"
    )]
    public void Preserves_google_search_queries_and_extra_fields()
    {
        AssertPreserved(
            Vercel.AI.Google.GoogleTools.GoogleSearch(),
            """{"queries":["zod npm latest"],"extra":"kept"}"""
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "preserves url_context urls",
        Coverage = UpstreamCoverage.Covered,
        Commit = "c04b75428e70193be8b3da0c1ead5b3d7ac0a941"
    )]
    public void Preserves_url_context_urls()
    {
        AssertPreserved(
            Vercel.AI.Google.GoogleTools.UrlContext(),
            """{"urls":["https://example.com"]}"""
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "preserves google_maps queries",
        Coverage = UpstreamCoverage.Covered,
        Commit = "c04b75428e70193be8b3da0c1ead5b3d7ac0a941"
    )]
    public void Preserves_google_maps_queries()
    {
        AssertPreserved(
            Vercel.AI.Google.GoogleTools.GoogleMaps(),
            """{"queries":["coffee near me"]}"""
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "preserves file_search and mcp_server arguments",
        Coverage = UpstreamCoverage.Covered,
        Commit = "c04b75428e70193be8b3da0c1ead5b3d7ac0a941"
    )]
    public void Preserves_file_search_and_mcp_server_arguments()
    {
        AssertPreserved(
            Vercel.AI.Google.GoogleTools.FileSearch(
                new GoogleFileSearchOptions(["fileSearchStores/store-1"])
            ),
            """{"query":"quarterly report"}"""
        );
        AssertPreserved(
            Vercel.AI.Google.GoogleTools.McpServer(
                new GoogleMcpServerOptions { Name = "tickets", Url = "https://mcp.example.com" }
            ),
            """{"ticketId":"T-123"}"""
        );
    }
}
