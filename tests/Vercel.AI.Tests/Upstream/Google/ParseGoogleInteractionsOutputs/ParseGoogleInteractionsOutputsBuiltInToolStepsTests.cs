// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.Provider;

namespace Vercel.AI.Tests.Upstream.Google.ParseGoogleInteractionsOutputs;

/// <summary>Port of <c>parse-google-interactions-outputs.test.ts</c> &gt; <c>parseGoogleInteractionsOutputs</c> &gt; <c>built-in tool steps</c>.</summary>
public sealed class ParseGoogleInteractionsOutputsBuiltInToolStepsTests
{
    private const string Prefix =
        ParseGoogleInteractionsOutputsSupport.Id + "built-in tool steps::";

    [Fact]
    [UpstreamTest(
        Prefix + "generates an ID when a built-in tool call ID is empty",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Generates_an_ID_when_a_built_in_tool_call_ID_is_empty()
    {
        var (content, _) = ParseGoogleInteractionsOutputsSupport.Parse(
            """[{"type":"google_search_call","id":"","arguments":{"query":"weather"}}]"""
        );

        var call = Assert.IsType<GeneratedToolCall>(content[0]);
        Assert.Equal("gen-id", call.ToolCallId);
        Assert.Equal("google_search", call.ToolName);
        Assert.True(call.ProviderExecuted);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "preserves signature, interactionId, searchType, serverName, and isError on built-in tool steps",
        Coverage = UpstreamCoverage.Covered,
        Commit = "c04b75428e70193be8b3da0c1ead5b3d7ac0a941"
    )]
    public void Preserves_signature_interactionId_searchType_serverName_and_isError_on_built_in_tool_steps()
    {
        var (content, _) = ParseGoogleInteractionsOutputsSupport.Parse(
            """
            [
              {"type":"google_search_call","id":"search-1","search_type":"web_search","signature":"search-call-sig","arguments":{"queries":["zod latest"]}},
              {"type":"google_search_result","call_id":"search-1","signature":"search-result-sig","result":[{"url":"https://zod.dev","title":"Zod"}]},
              {"type":"mcp_server_tool_call","id":"mcp-1","name":"lookup_ticket","server_name":"tickets","signature":"mcp-call-sig","arguments":{"id":"T-1"}},
              {"type":"mcp_server_tool_result","call_id":"mcp-1","name":"lookup_ticket","server_name":"tickets","signature":"mcp-result-sig","is_error":true,"result":{"error":"not found"}}
            ]
            """,
            "interaction-1"
        );

        var actual = ParseGoogleInteractionsOutputsSupport.Snapshot(
            content.Where(part => part.Type != "source")
        );

        Assert.True(
            JsonNode.DeepEquals(
                JsonNode.Parse(
                    """
                    [
                      {"type":"tool-call","toolCallId":"search-1","toolName":"google_search","input":"{\"queries\":[\"zod latest\"]}","providerExecuted":true,"providerMetadata":{"google":{"signature":"search-call-sig","interactionId":"interaction-1","searchType":"web_search"}}},
                      {"type":"tool-result","toolCallId":"search-1","toolName":"google_search","result":[{"url":"https://zod.dev","title":"Zod"}],"providerMetadata":{"google":{"signature":"search-result-sig","interactionId":"interaction-1"}}},
                      {"type":"tool-call","toolCallId":"mcp-1","toolName":"lookup_ticket","input":"{\"id\":\"T-1\"}","providerExecuted":true,"providerMetadata":{"google":{"signature":"mcp-call-sig","interactionId":"interaction-1","serverName":"tickets"}}},
                      {"type":"tool-result","toolCallId":"mcp-1","toolName":"lookup_ticket","result":{"error":"not found"},"isError":true,"providerMetadata":{"google":{"signature":"mcp-result-sig","interactionId":"interaction-1","serverName":"tickets"}}}
                    ]
                    """
                ),
                actual
            ),
            actual.ToJsonString()
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "omits empty signatures on built-in tool steps",
        Coverage = UpstreamCoverage.Covered,
        Commit = "c04b75428e70193be8b3da0c1ead5b3d7ac0a941"
    )]
    public void Omits_empty_signatures_on_built_in_tool_steps()
    {
        var (content, _) = ParseGoogleInteractionsOutputsSupport.Parse(
            """
            [
              {"type":"google_search_call","id":"search-1","signature":"","arguments":{"queries":["weather"]}},
              {"type":"google_search_result","call_id":"search-1","signature":"","result":[]}
            ]
            """
        );

        var actual = ParseGoogleInteractionsOutputsSupport.Snapshot(content);

        Assert.True(
            JsonNode.DeepEquals(
                JsonNode.Parse(
                    """
                    [
                      {"type":"tool-call","toolCallId":"search-1","toolName":"google_search","input":"{\"queries\":[\"weather\"]}","providerExecuted":true},
                      {"type":"tool-result","toolCallId":"search-1","toolName":"google_search","result":[]}
                    ]
                    """
                ),
                actual
            ),
            actual.ToJsonString()
        );
    }
}
