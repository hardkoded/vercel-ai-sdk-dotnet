// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Google;
using Vercel.AI.Provider;
using S = Vercel.AI.Tests.Upstream.Google.ConvertToGoogleInteractionsInput.ConvertToGoogleInteractionsInputMessageSupport;

namespace Vercel.AI.Tests.Upstream.Google.ConvertToGoogleInteractionsInput;

/// <summary>Port of <c>convert-to-google-interactions-input.test.ts</c> &gt; <c>convertToGoogleInteractionsInput</c> &gt; <c>provider-executed built-in tool replay</c>.</summary>
public sealed class ConvertToGoogleInteractionsInputProviderExecutedBuiltInToolReplayTests
{
    private const string Prefix =
        ConvertToGoogleInteractionsInputSupport.Id + "provider-executed built-in tool replay::";

    private static AssistantToolCallPart BuiltinCall(
        string id,
        string name,
        string argumentsJson,
        string? providerOptionsJson = null
    )
    {
        return new AssistantToolCallPart(
            new GeneratedToolCall(id, name, argumentsJson) { ProviderExecuted = true },
            providerOptionsJson == null
                ? null
                : GoogleTestSupport.ProviderOptions(providerOptionsJson)
        );
    }

    private static AssistantToolResultPart BuiltinResult(
        string id,
        string name,
        string outputJson,
        string outputType,
        string? providerOptionsJson = null
    )
    {
        return new AssistantToolResultPart(
            id,
            name,
            new ToolModelMessage(id, name, outputJson, false, outputType),
            providerOptionsJson == null
                ? null
                : GoogleTestSupport.ProviderOptions(providerOptionsJson)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "replays mixed google_search and client function_call without unmatched function calls or warnings",
        Coverage = UpstreamCoverage.Covered,
        Commit = "c04b75428e70193be8b3da0c1ead5b3d7ac0a941"
    )]
    public void Replays_mixed_google_search_and_client_function_call_without_unmatched_function_calls_or_warnings()
    {
        var result = ConvertToGoogleInteractionsInputSupport.Convert(
            new UserModelMessage("Latest zod version?"),
            S.Assistant(
                BuiltinCall(
                    "search-1",
                    "google_search",
                    "{\"queries\":[\"zod npm latest\"]}",
                    "{\"google\":{\"signature\":\"search-call-sig\",\"searchType\":\"web_search\"}}"
                ),
                S.ToolCall("fn-1", "fetch_package_info", "{\"packageName\":\"zod\"}"),
                BuiltinResult(
                    "search-1",
                    "google_search",
                    "[{\"url\":\"https://zod.dev\",\"title\":\"Zod\"}]",
                    "json",
                    "{\"google\":{\"signature\":\"search-result-sig\"}}"
                )
            ),
            new ToolModelMessage(
                "fn-1",
                "fetch_package_info",
                "{\"latestVersion\":\"4.3.6\"}",
                false,
                "json"
            )
        );

        Assert.Empty(result.Warnings);
        GoogleTestSupport.JsonEqual(
            result.Input,
            "[{\"type\":\"user_input\",\"content\":[{\"type\":\"text\",\"text\":\"Latest zod version?\"}]},{\"type\":\"google_search_call\",\"id\":\"search-1\",\"arguments\":{\"queries\":[\"zod npm latest\"]},\"search_type\":\"web_search\",\"signature\":\"search-call-sig\"},{\"type\":\"function_call\",\"id\":\"fn-1\",\"name\":\"fetch_package_info\",\"arguments\":{\"packageName\":\"zod\"}},{\"type\":\"google_search_result\",\"call_id\":\"search-1\",\"result\":[{\"url\":\"https://zod.dev\",\"title\":\"Zod\"}],\"signature\":\"search-result-sig\"},{\"type\":\"function_result\",\"call_id\":\"fn-1\",\"name\":\"fetch_package_info\",\"result\":\"{\\\"latestVersion\\\":\\\"4.3.6\\\"}\"}]"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "replays code_execution, url_context, file_search, google_maps, and mcp_server_tool steps",
        Coverage = UpstreamCoverage.Covered,
        Commit = "c04b75428e70193be8b3da0c1ead5b3d7ac0a941"
    )]
    public void Replays_code_execution_url_context_file_search_google_maps_and_mcp_server_tool_steps()
    {
        var result = ConvertToGoogleInteractionsInputSupport.Convert(
            new UserModelMessage("Run tools"),
            S.Assistant(
                BuiltinCall(
                    "code-1",
                    "code_execution",
                    "{\"language\":\"python\",\"code\":\"print(2 + 2)\"}",
                    "{\"google\":{\"signature\":\"code-sig\"}}"
                ),
                BuiltinResult("code-1", "code_execution", "4\n", "text"),
                BuiltinCall("url-1", "url_context", "{\"urls\":[\"https://example.com\"]}"),
                BuiltinResult(
                    "url-1",
                    "url_context",
                    "[{\"url\":\"https://example.com\",\"status\":\"success\"}]",
                    "json"
                ),
                BuiltinCall("file-1", "file_search", "{}"),
                BuiltinResult("file-1", "file_search", "[{\"file\":\"doc.pdf\"}]", "json"),
                BuiltinCall("maps-1", "google_maps", "{\"queries\":[\"coffee near me\"]}"),
                BuiltinResult(
                    "maps-1",
                    "google_maps",
                    "[{\"places\":[{\"name\":\"Blue Bottle\"}]}]",
                    "json"
                ),
                BuiltinCall(
                    "mcp-1",
                    "lookup_ticket",
                    "{\"id\":\"T-1\"}",
                    "{\"google\":{\"serverName\":\"tickets\",\"signature\":\"mcp-call-sig\"}}"
                ),
                BuiltinResult(
                    "mcp-1",
                    "lookup_ticket",
                    "{\"error\":\"not found\"}",
                    "error-json",
                    "{\"google\":{\"signature\":\"mcp-res-sig\"}}"
                )
            ),
            new UserModelMessage("Continue")
        );

        Assert.Empty(result.Warnings);
        GoogleTestSupport.JsonEqual(
            result.Input,
            "[{\"type\":\"user_input\",\"content\":[{\"type\":\"text\",\"text\":\"Run tools\"}]},{\"type\":\"code_execution_call\",\"id\":\"code-1\",\"arguments\":{\"language\":\"python\",\"code\":\"print(2 + 2)\"},\"signature\":\"code-sig\"},{\"type\":\"code_execution_result\",\"call_id\":\"code-1\",\"result\":\"4\\n\"},{\"type\":\"url_context_call\",\"id\":\"url-1\",\"arguments\":{\"urls\":[\"https://example.com\"]}},{\"type\":\"url_context_result\",\"call_id\":\"url-1\",\"result\":[{\"url\":\"https://example.com\",\"status\":\"success\"}]},{\"type\":\"file_search_call\",\"id\":\"file-1\"},{\"type\":\"file_search_result\",\"call_id\":\"file-1\",\"result\":[{\"file\":\"doc.pdf\"}]},{\"type\":\"google_maps_call\",\"id\":\"maps-1\",\"arguments\":{\"queries\":[\"coffee near me\"]}},{\"type\":\"google_maps_result\",\"call_id\":\"maps-1\",\"result\":[{\"places\":[{\"name\":\"Blue Bottle\"}]}]},{\"type\":\"mcp_server_tool_call\",\"id\":\"mcp-1\",\"name\":\"lookup_ticket\",\"server_name\":\"tickets\",\"arguments\":{\"id\":\"T-1\"},\"signature\":\"mcp-call-sig\"},{\"type\":\"mcp_server_tool_result\",\"call_id\":\"mcp-1\",\"name\":\"lookup_ticket\",\"server_name\":\"tickets\",\"result\":{\"error\":\"not found\"},\"is_error\":true,\"signature\":\"mcp-res-sig\"},{\"type\":\"user_input\",\"content\":[{\"type\":\"text\",\"text\":\"Continue\"}]}]"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "replays MCP tools whose name collides with a built-in Google tool as mcp_server_tool steps",
        Coverage = UpstreamCoverage.Covered,
        Commit = "c04b75428e70193be8b3da0c1ead5b3d7ac0a941"
    )]
    public void Replays_MCP_tools_whose_name_collides_with_a_built_in_Google_tool_as_mcp_server_tool_steps()
    {
        var result = ConvertToGoogleInteractionsInputSupport.Convert(
            new UserModelMessage("Search docs"),
            S.Assistant(
                BuiltinCall(
                    "mcp-collision-1",
                    "file_search",
                    "{\"query\":\"readme\"}",
                    "{\"google\":{\"serverName\":\"docs\",\"signature\":\"mcp-call-sig\"}}"
                ),
                BuiltinResult(
                    "mcp-collision-1",
                    "file_search",
                    "{\"matches\":[\"README.md\"]}",
                    "json",
                    "{\"google\":{\"signature\":\"mcp-res-sig\"}}"
                )
            ),
            new UserModelMessage("Continue")
        );

        Assert.Empty(result.Warnings);
        GoogleTestSupport.JsonEqual(
            result.Input,
            "[{\"type\":\"user_input\",\"content\":[{\"type\":\"text\",\"text\":\"Search docs\"}]},{\"type\":\"mcp_server_tool_call\",\"id\":\"mcp-collision-1\",\"name\":\"file_search\",\"server_name\":\"docs\",\"arguments\":{\"query\":\"readme\"},\"signature\":\"mcp-call-sig\"},{\"type\":\"mcp_server_tool_result\",\"call_id\":\"mcp-collision-1\",\"name\":\"file_search\",\"server_name\":\"docs\",\"result\":{\"matches\":[\"README.md\"]},\"signature\":\"mcp-res-sig\"},{\"type\":\"user_input\",\"content\":[{\"type\":\"text\",\"text\":\"Continue\"}]}]"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "drops unrecognized provider-executed tool calls and assistant tool results with warnings",
        Coverage = UpstreamCoverage.Covered,
        Commit = "c04b75428e70193be8b3da0c1ead5b3d7ac0a941"
    )]
    public void Drops_unrecognized_provider_executed_tool_calls_and_assistant_tool_results_with_warnings()
    {
        var result = ConvertToGoogleInteractionsInputSupport.Convert(
            new UserModelMessage("Hello"),
            S.Assistant(
                BuiltinCall("unknown-1", "some_other_provider_tool", "{\"foo\":\"bar\"}"),
                BuiltinResult("unknown-1", "some_other_provider_tool", "ok", "text")
            ),
            new UserModelMessage("Next")
        );

        GoogleTestSupport.JsonEqual(
            result.Input,
            "[{\"type\":\"user_input\",\"content\":[{\"type\":\"text\",\"text\":\"Hello\"}]},{\"type\":\"user_input\",\"content\":[{\"type\":\"text\",\"text\":\"Next\"}]}]"
        );
        GoogleTestSupport.JsonEqual(
            S.Warnings(result),
            "[{\"type\":\"other\",\"message\":\"google.interactions: unsupported provider-executed tool call \\\"some_other_provider_tool\\\"; part dropped.\"},{\"type\":\"other\",\"message\":\"google.interactions: unsupported assistant tool-result \\\"some_other_provider_tool\\\"; part dropped.\"}]"
        );
    }
}
