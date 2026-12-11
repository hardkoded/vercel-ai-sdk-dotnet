// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;

namespace Vercel.AI.Tests.Upstream.Google.BuildGoogleInteractionsStreamTransform;

/// <summary>Port of <c>build-google-interactions-stream-transform.test.ts</c> &gt; <c>buildGoogleInteractionsStreamTransform — tool call IDs</c>.</summary>
public sealed class ToolCallIdsTests
{
    [Fact]
    [UpstreamTest(
        "packages/google/src/interactions/build-google-interactions-stream-transform.test.ts::buildGoogleInteractionsStreamTransform — tool call IDs::uses the generated block ID when a function call ID is empty",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Uses_the_generated_block_ID_when_a_function_call_ID_is_empty()
    {
        var parts = GoogleInteractionsStreamSupport.Run(
            "{\"event_type\":\"interaction.created\",\"interaction\":{\"id\":\"interaction-1\",\"status\":\"in_progress\"}}",
            "{\"event_type\":\"step.start\",\"index\":0,\"step\":{\"type\":\"function_call\",\"id\":\"\",\"name\":\"get_weather\",\"arguments\":{}}}",
            "{\"event_type\":\"step.delta\",\"index\":0,\"delta\":{\"type\":\"arguments_delta\",\"id\":\"\",\"arguments\":\"{}\"}}",
            "{\"event_type\":\"step.stop\",\"index\":0}",
            "{\"event_type\":\"interaction.completed\",\"interaction\":{\"id\":\"interaction-1\",\"status\":\"completed\"}}"
        );

        var tools = GoogleInteractionsStreamSupport.Snapshot(
            parts.Where(part => part.Type.StartsWith("tool-", StringComparison.Ordinal))
        );

        Assert.True(
            JsonNode.DeepEquals(
                JsonNode.Parse(
                    "[{\"type\":\"tool-input-start\",\"id\":\"interaction-1:0\",\"toolName\":\"get_weather\"},{\"type\":\"tool-input-delta\",\"id\":\"interaction-1:0\",\"delta\":\"{}\"},{\"type\":\"tool-input-end\",\"id\":\"interaction-1:0\"},{\"type\":\"tool-call\",\"toolCallId\":\"interaction-1:0\",\"toolName\":\"get_weather\",\"input\":\"{}\",\"providerMetadata\":{\"google\":{\"interactionId\":\"interaction-1\"}}}]"
                ),
                tools
            ),
            tools.ToJsonString()
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/google/src/interactions/build-google-interactions-stream-transform.test.ts::buildGoogleInteractionsStreamTransform — tool call IDs::preserves generated block IDs when built-in tool deltas contain empty IDs",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Preserves_generated_block_IDs_when_built_in_tool_deltas_contain_empty_IDs()
    {
        var parts = GoogleInteractionsStreamSupport.Run(
            "{\"event_type\":\"interaction.created\",\"interaction\":{\"id\":\"interaction-1\",\"status\":\"in_progress\"}}",
            "{\"event_type\":\"step.start\",\"index\":0,\"step\":{\"type\":\"google_search_call\",\"id\":\"\",\"arguments\":{}}}",
            "{\"event_type\":\"step.delta\",\"index\":0,\"delta\":{\"type\":\"google_search_call\",\"id\":\"\",\"arguments\":{\"queries\":[\"weather\"]}}}",
            "{\"event_type\":\"step.stop\",\"index\":0}",
            "{\"event_type\":\"step.start\",\"index\":1,\"step\":{\"type\":\"google_search_result\",\"call_id\":\"\",\"result\":null}}",
            "{\"event_type\":\"step.delta\",\"index\":1,\"delta\":{\"type\":\"google_search_result\",\"call_id\":\"\",\"result\":[]}}",
            "{\"event_type\":\"step.stop\",\"index\":1}",
            "{\"event_type\":\"interaction.completed\",\"interaction\":{\"id\":\"interaction-1\",\"status\":\"completed\"}}"
        );

        var tools = GoogleInteractionsStreamSupport.Snapshot(
            parts.Where(part => part.Type.StartsWith("tool-", StringComparison.Ordinal))
        );

        Assert.True(
            JsonNode.DeepEquals(
                JsonNode.Parse(
                    "[{\"type\":\"tool-call\",\"toolCallId\":\"interaction-1:0\",\"toolName\":\"google_search\",\"input\":\"{\\\"queries\\\":[\\\"weather\\\"]}\",\"providerMetadata\":{\"google\":{\"interactionId\":\"interaction-1\"}},\"providerExecuted\":true},{\"type\":\"tool-result\",\"toolCallId\":\"interaction-1:1\",\"toolName\":\"google_search\",\"result\":[],\"providerMetadata\":{\"google\":{\"interactionId\":\"interaction-1\"}}}]"
                ),
                tools
            ),
            tools.ToJsonString()
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/google/src/interactions/build-google-interactions-stream-transform.test.ts::buildGoogleInteractionsStreamTransform — tool call IDs::preserves signature, searchType, serverName, and isError across built-in tool start and delta events",
        Coverage = UpstreamCoverage.Covered,
        Commit = "c04b75428e70193be8b3da0c1ead5b3d7ac0a941"
    )]
    public void Preserves_signature_searchType_serverName_and_isError_across_built_in_tool_start_and_delta_events()
    {
        var parts = GoogleInteractionsStreamSupport.Run(
            "{\"event_type\":\"interaction.created\",\"interaction\":{\"id\":\"interaction-1\",\"status\":\"in_progress\"}}",
            "{\"event_type\":\"step.start\",\"index\":0,\"step\":{\"type\":\"google_search_call\",\"id\":\"search-1\",\"signature\":\"\",\"search_type\":\"web_search\"}}",
            "{\"event_type\":\"step.delta\",\"index\":0,\"delta\":{\"type\":\"google_search_call\",\"signature\":\"search-call-sig\",\"arguments\":{\"queries\":[\"zod latest\"]}}}",
            "{\"event_type\":\"step.stop\",\"index\":0}",
            "{\"event_type\":\"step.start\",\"index\":1,\"step\":{\"type\":\"google_search_result\",\"call_id\":\"search-1\",\"signature\":\"\"}}",
            "{\"event_type\":\"step.delta\",\"index\":1,\"delta\":{\"type\":\"google_search_result\",\"signature\":\"search-result-sig\",\"result\":[{\"title\":\"Zod\"}],\"is_error\":false}}",
            "{\"event_type\":\"step.stop\",\"index\":1}",
            "{\"event_type\":\"step.start\",\"index\":2,\"step\":{\"type\":\"mcp_server_tool_call\",\"id\":\"mcp-1\",\"name\":\"lookup_ticket\",\"server_name\":\"tickets\",\"signature\":\"mcp-call-sig\"}}",
            "{\"event_type\":\"step.delta\",\"index\":2,\"delta\":{\"type\":\"mcp_server_tool_call\",\"arguments\":{\"id\":\"T-1\"}}}",
            "{\"event_type\":\"step.stop\",\"index\":2}",
            "{\"event_type\":\"step.start\",\"index\":3,\"step\":{\"type\":\"mcp_server_tool_result\",\"call_id\":\"mcp-1\",\"name\":\"lookup_ticket\",\"server_name\":\"tickets\"}}",
            "{\"event_type\":\"step.delta\",\"index\":3,\"delta\":{\"type\":\"mcp_server_tool_result\",\"signature\":\"mcp-result-sig\",\"is_error\":true,\"result\":{\"message\":\"boom\"}}}",
            "{\"event_type\":\"step.stop\",\"index\":3}",
            "{\"event_type\":\"interaction.completed\",\"interaction\":{\"id\":\"interaction-1\",\"status\":\"completed\"}}"
        );

        var tools = GoogleInteractionsStreamSupport.Snapshot(
            parts.Where(part => part.Type.StartsWith("tool-", StringComparison.Ordinal))
        );

        Assert.True(
            JsonNode.DeepEquals(
                JsonNode.Parse(
                    "[{\"type\":\"tool-call\",\"toolCallId\":\"search-1\",\"toolName\":\"google_search\",\"input\":\"{\\\"queries\\\":[\\\"zod latest\\\"]}\",\"providerExecuted\":true,\"providerMetadata\":{\"google\":{\"signature\":\"search-call-sig\",\"interactionId\":\"interaction-1\",\"searchType\":\"web_search\"}}},{\"type\":\"tool-result\",\"toolCallId\":\"search-1\",\"toolName\":\"google_search\",\"result\":[{\"title\":\"Zod\"}],\"providerMetadata\":{\"google\":{\"signature\":\"search-result-sig\",\"interactionId\":\"interaction-1\"}}},{\"type\":\"tool-call\",\"toolCallId\":\"mcp-1\",\"toolName\":\"lookup_ticket\",\"input\":\"{\\\"id\\\":\\\"T-1\\\"}\",\"providerExecuted\":true,\"providerMetadata\":{\"google\":{\"signature\":\"mcp-call-sig\",\"interactionId\":\"interaction-1\",\"serverName\":\"tickets\"}}},{\"type\":\"tool-result\",\"toolCallId\":\"mcp-1\",\"toolName\":\"lookup_ticket\",\"result\":{\"message\":\"boom\"},\"isError\":true,\"providerMetadata\":{\"google\":{\"signature\":\"mcp-result-sig\",\"interactionId\":\"interaction-1\",\"serverName\":\"tickets\"}}}]"
                ),
                tools
            ),
            tools.ToJsonString()
        );
    }
}
