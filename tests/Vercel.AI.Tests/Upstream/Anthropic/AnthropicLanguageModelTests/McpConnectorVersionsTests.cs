// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Anthropic;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using static Vercel.AI.Tests.AnthropicLanguageModelTests.AnthropicLanguageModelTestSupport;

namespace Vercel.AI.Tests.AnthropicLanguageModelTests;

/// <summary>Port of <c>anthropic-language-model.test.ts</c> &gt; <c>AnthropicLanguageModel &gt; MCP connector versions</c>.</summary>
public sealed class McpConnectorVersionsTests
{
    private const string Describe = Prefix + "MCP connector versions::";
    private const string Beta = "mcp-client-2026-11-21";
    private const string ListingKind = "anthropic.mcp_tool_listing";

    private const string Connection =
        """{"type":"url","name":"echo","url":"https://example.com/mcp"}""";

    private const string AllowChart = """{"allowedTools":["chart"]}""";

    private const string Toolset =
        """{"type":"mcp_toolset","mcp_server_name":"echo","default_config":{"enabled":false},"configs":{"chart":{"enabled":true}}}""";

    private const string Content =
        """[{"type":"text","text":"Revenue"},{"type":"image","source":{"type":"base64","media_type":"image/png","data":"aW1hZ2U="}}]""";

    private const string ToolUseBlock =
        """{"type":"mcp_tool_use","id":"mcptoolu_1","name":"chart","input":{},"server_name":"echo"}""";

    private const string ToolResultBlock =
        """{"type":"mcp_tool_result","tool_use_id":"mcptoolu_1","is_error":false,"content":"""
        + Content
        + "}";

    private const string Listing =
        """{"type":"mcp_tool_listing","mcp_server_name":"echo","tools":[{"name":"chart","description":"Draw a chart","input_schema":{"type":"object","properties":{"values":{"type":"array","items":{"type":"number"}}}}}]}""";

    [Fact]
    [UpstreamTest(
        Describe + "preserves an MCP tool listing before the tool call and result",
        Coverage = UpstreamCoverage.Covered,
        Commit = "5c5b6c36ce27dcc1ef5fbe9b3120d04bbdd6abfa"
    )]
    public async Task Preserves_an_MCP_tool_listing_before_the_tool_call_and_result()
    {
        var handler = JsonValue(Message($"[{Listing},{ToolUseBlock},{ToolResultBlock}]"));

        var result = await DoGenerate(handler, ListingOptions());

        var content = ContentJson(result.Content).AsArray();
        Assert.Equal(3, content.Count);
        AssertJson(ListingPart(Listing), content[0]);
        AssertJsonContains(
            JsonNode.Parse("""{"type":"tool-call","toolName":"chart"}"""),
            content[1]
        );
        AssertJsonContains(
            JsonNode.Parse("""{"type":"tool-result","result":""" + Content + "}"),
            content[2]
        );
    }

    [Fact]
    [UpstreamTest(
        Describe + "streams each MCP tool listing in server order",
        Coverage = UpstreamCoverage.Covered,
        Commit = "5c5b6c36ce27dcc1ef5fbe9b3120d04bbdd6abfa"
    )]
    public async Task Streams_each_MCP_tool_listing_in_server_order()
    {
        const string Second =
            """{"type":"mcp_tool_listing","mcp_server_name":"second","tools":[]}""";
        var handler = Events(Listing, Second);

        var parts = await DoStream(
            handler,
            Options(
                $$"""{"mcpServers":[{{Server(AllowChart)}},{"type":"url","name":"second","url":"https://example.com/mcp"}],"anthropicBeta":["{{Beta}}"]}"""
            )
        );

        Assert.DoesNotContain(parts, part => part is ErrorStreamPart);
        var listings = parts
            .OfType<CustomStreamPart>()
            .Where(part => part.Kind == ListingKind)
            .Select(StreamPartJson)
            .ToList();
        Assert.Equal(2, listings.Count);
        AssertJson(ListingPart(Listing), listings[0]);
        AssertJson(ListingPart(Second), listings[1]);
    }

    [Fact]
    [UpstreamTest(
        Describe + "replays the complete MCP tool listing on the next turn",
        Coverage = UpstreamCoverage.Covered,
        Commit = "5c5b6c36ce27dcc1ef5fbe9b3120d04bbdd6abfa"
    )]
    public async Task Replays_the_complete_MCP_tool_listing_on_the_next_turn()
    {
        var handler = JsonFixture("anthropic-text");

        await DoGenerate(handler, Replay(Listing, "I can draw charts."));

        AssertJson(
            $$"""[{{Listing}},{"type":"text","text":"I can draw charts."}]""",
            RequestBody(handler)["messages"]![1]!["content"]
        );
    }

    [Fact]
    [UpstreamTest(
        Describe + "warns and skips malformed MCP tool listing metadata",
        Coverage = UpstreamCoverage.Covered,
        Commit = "5c5b6c36ce27dcc1ef5fbe9b3120d04bbdd6abfa"
    )]
    public async Task Warns_and_skips_malformed_MCP_tool_listing_metadata()
    {
        var handler = JsonFixture("anthropic-text");

        var result = await DoGenerate(handler, Replay("""{"type":"mcp_tool_listing"}""", "Hello"));

        Assert.Contains(result.Warnings, warning =>
            warning.Type == "other"
            && warning.Message == "Invalid Anthropic MCP tool listing metadata."
        );
        AssertJson(
            """[{"type":"text","text":"Hello"}]""",
            RequestBody(handler)["messages"]![1]!["content"]
        );
    }

    [Fact]
    [UpstreamTest(
        Describe + "preserves image results and replays them with a single connector beta",
        Coverage = UpstreamCoverage.Covered,
        Commit = "7e6a8732ee567309bb1b5812a64b272a71f8502c"
    )]
    public async Task Preserves_image_results_and_replays_them_with_a_single_connector_beta()
    {
        var handler = JsonValue(Message($"[{ToolUseBlock},{ToolResultBlock}]"));
        var options = Options(McpServers(AllowChart));
        options.Prompt = new ModelMessage[]
        {
            new UserModelMessage("Hello"),
            new AssistantModelMessage(
                new AssistantContentPart[]
                {
                    new AssistantToolCallPart(
                        new GeneratedToolCall("mcptoolu_1", "chart", "{}")
                        {
                            ProviderExecuted = true,
                        },
                        AnthropicProviderOptions("""{"type":"mcp-tool-use","serverName":"echo"}""")
                    ),
                    new AssistantToolResultPart(
                        "mcptoolu_1",
                        "chart",
                        new ToolModelMessage("mcptoolu_1", "chart", Content, false, "json")
                    ),
                }
            ),
            new UserModelMessage("Hello"),
        };
        options.Headers = new Dictionary<string, string?>
        {
            ["Anthropic-Beta"] = "other-beta, " + Beta,
        };

        var result = await DoGenerate(handler, options);

        AssertJsonContains(
            JsonNode.Parse("""{"type":"tool-result","result":""" + Content + "}"),
            ContentJson(result.Content)[1]
        );
        Assert.Equal(
            new[] { Beta, "other-beta" },
            handler.Headers["anthropic-beta"].Split(',').Order(StringComparer.Ordinal)
        );
        var body = RequestBody(handler);
        AssertJson($"[{Connection}]", body["mcp_servers"]);
        AssertJson($"[{Toolset}]", body["tools"]);
        AssertJson(ToolResultBlock, body["messages"]![1]!["content"]![1]);
    }

    [Fact]
    [UpstreamTest(
        Describe + "streams mixed text and image results with the provider beta option",
        Coverage = UpstreamCoverage.Covered,
        Commit = "7e6a8732ee567309bb1b5812a64b272a71f8502c"
    )]
    public async Task Streams_mixed_text_and_image_results_with_the_provider_beta_option()
    {
        var handler = Events(ToolUseBlock, ToolResultBlock);

        var parts = await DoStream(handler, ListingOptions());

        Assert.DoesNotContain(parts, part => part is ErrorStreamPart);
        var result = Assert.Single(parts.OfType<ToolResultStreamPart>());
        AssertJson(Content, JsonNode.Parse(result.Result.GetRawText()));
        Assert.Equal(Beta, handler.Headers["anthropic-beta"]);
        AssertJson($"[{Toolset}]", RequestBody(handler)["tools"]);
    }

    [Fact]
    [UpstreamTest(
        Describe + "preserves local tools and does not enable disabled or empty allowlists",
        Coverage = UpstreamCoverage.Covered,
        Commit = "7e6a8732ee567309bb1b5812a64b272a71f8502c"
    )]
    public async Task Preserves_local_tools_and_does_not_enable_disabled_or_empty_allowlists()
    {
        var handler = JsonFixture("anthropic-mcp.1");
        var disabled = Server("""{"enabled":false,"allowedTools":["chart"]}""");
        var options = Options(
            $$$"""{"mcpServers":[{{{disabled}}},{"type":"url","name":"empty","url":"https://example.com/mcp","toolConfiguration":{"allowedTools":[]}},{"type":"url","name":"all","url":"https://example.com/mcp"}]}""",
            [FunctionTool("local", null, """{"type":"object"}""")]
        );
        options.Headers = new Dictionary<string, string?>
        {
            ["anthropic-beta"] = "mcp-client-2025-11-20",
        };

        await DoGenerate(handler, options);

        var tools = RequestBody(handler)["tools"]!.AsArray();
        Assert.Equal(4, tools.Count);
        Assert.Equal("local", tools[0]!["name"]!.GetValue<string>());
        AssertJson(
            """{"type":"mcp_toolset","mcp_server_name":"echo","default_config":{"enabled":false}}""",
            tools[1]
        );
        AssertJson(
            """{"type":"mcp_toolset","mcp_server_name":"empty","default_config":{"enabled":false}}""",
            tools[2]
        );
        AssertJson("""{"type":"mcp_toolset","mcp_server_name":"all"}""", tools[3]);
    }

    [Fact]
    [UpstreamTest(
        Describe + "keeps the JSON fallback from re-enabling allowlisted MCP tools",
        Coverage = UpstreamCoverage.Covered,
        Commit = "7e6a8732ee567309bb1b5812a64b272a71f8502c"
    )]
    public async Task Keeps_the_JSON_fallback_from_re_enabling_allowlisted_MCP_tools()
    {
        var handler = JsonFixture("anthropic-json-tool.1");
        var options = Options(
            $$"""{"mcpServers":[{{Server(AllowChart)}}],"anthropicBeta":["{{Beta}}"],"structuredOutputMode":"jsonTool"}"""
        );
        options.ToolChoice = ToolChoice.None;
        options.JsonResponse = true;
        options.JsonSchema = AnthropicParity.Json("""{"type":"object"}""");

        await DoGenerate(handler, options);

        Assert.Contains(RequestBody(handler)["tools"]!.AsArray(), tool =>
            JsonNode.DeepEquals(
                tool,
                JsonNode.Parse(
                    """{"type":"mcp_toolset","mcp_server_name":"echo","default_config":{"enabled":false}}"""
                )
            )
        );
    }

    [Theory]
    [InlineData("allowlist")]
    [InlineData("disabled")]
    [InlineData("none")]
    [UpstreamTest(
        Describe + "rejects a restricted MCP toolset on thread continuation (%s)",
        Coverage = UpstreamCoverage.Covered,
        Commit = "7e6a8732ee567309bb1b5812a64b272a71f8502c"
    )]
    public async Task Rejects_a_restricted_MCP_toolset_on_thread_continuation(string restriction)
    {
        var server = restriction switch
        {
            "allowlist" => Server(AllowChart),
            "disabled" => Server("""{"enabled":false}"""),
            _ => Connection,
        };
        var handler = new CaptureHandler();
        var options = Options(
            $$"""{"thread":{"type":"continue","previousMessageId":"msg_previous"},"anthropicBeta":["{{Beta}}"],"mcpServers":[{{server}}]}"""
        );
        options.ToolChoice = restriction == "none" ? ToolChoice.None : null;

        var error = await Assert.ThrowsAsync<InvalidArgumentException>(() =>
            DoGenerate(handler, options, "claude-opus-5-5")
        );

        Assert.Contains("MCP tool restrictions", error.Message, StringComparison.Ordinal);
        Assert.Equal(0, handler.Calls);
    }

    [Fact]
    [UpstreamTest(
        Describe + "keeps the legacy shape for an explicit legacy beta",
        Coverage = UpstreamCoverage.Covered,
        Commit = "7e6a8732ee567309bb1b5812a64b272a71f8502c"
    )]
    public async Task Keeps_the_legacy_shape_for_an_explicit_legacy_beta()
    {
        var handler = JsonFixture("anthropic-mcp.1");

        await DoGenerate(
            handler,
            Options(
                $$"""{"mcpServers":[{{Server(AllowChart)}}],"anthropicBeta":["mcp-client-2025-04-04"]}"""
            )
        );

        var body = RequestBody(handler);
        AssertJson(
            """[{"type":"url","name":"echo","url":"https://example.com/mcp","tool_configuration":{"allowed_tools":["chart"]}}]""",
            body["mcp_servers"]
        );
        Assert.Null(body["tools"]);
    }

    [Fact]
    [UpstreamTest(
        Describe + "disables modern MCP tools for toolChoice none without a JSON fallback",
        Coverage = UpstreamCoverage.Covered,
        Commit = "7e6a8732ee567309bb1b5812a64b272a71f8502c"
    )]
    public async Task Disables_modern_MCP_tools_for_toolChoice_none_without_a_JSON_fallback()
    {
        var handler = JsonFixture("anthropic-mcp.1");
        var options = ListingOptions();
        options.ToolChoice = ToolChoice.None;

        await DoGenerate(handler, options);

        AssertJson(
            """[{"type":"mcp_toolset","mcp_server_name":"echo","default_config":{"enabled":false}}]""",
            RequestBody(handler)["tools"]
        );
    }

    [Fact]
    [UpstreamTest(
        Describe + "rejects conflicting connector versions before sending a request",
        Coverage = UpstreamCoverage.Covered,
        Commit = "7e6a8732ee567309bb1b5812a64b272a71f8502c"
    )]
    public async Task Rejects_conflicting_connector_versions_before_sending_a_request()
    {
        var handler = new CaptureHandler();
        var options = Options(
            $$"""{"mcpServers":[{{Server(AllowChart)}}],"anthropicBeta":["mcp-client-2025-04-04"]}"""
        );
        options.Headers = new Dictionary<string, string?> { ["anthropic-beta"] = Beta };

        var error = await Assert.ThrowsAsync<InvalidArgumentException>(() =>
            DoGenerate(handler, options)
        );

        Assert.Contains("MCP connector", error.Message, StringComparison.Ordinal);
        Assert.Equal(0, handler.Calls);
    }

    private static string Server(string toolConfiguration) =>
        Connection[..^1] + ",\"toolConfiguration\":" + toolConfiguration + "}";

    private static string McpServers(string toolConfiguration) =>
        $$"""{"mcpServers":[{{Server(toolConfiguration)}}]}""";

    private static LanguageModelCallOptions ListingOptions() =>
        Options($$"""{"mcpServers":[{{Server(AllowChart)}}],"anthropicBeta":["{{Beta}}"]}""");

    private static Dictionary<string, JsonElement> AnthropicProviderOptions(string json) =>
        new() { ["anthropic"] = AnthropicParity.Json(json) };

    private static LanguageModelCallOptions Replay(string listing, string text)
    {
        var options = ListingOptions();
        options.Prompt = new ModelMessage[]
        {
            new UserModelMessage("Hello"),
            new AssistantModelMessage(
                new AssistantContentPart[]
                {
                    new AssistantCustomPart(ListingKind, AnthropicProviderOptions(listing)),
                    new AssistantTextPart(text),
                }
            ),
            new UserModelMessage("Hello"),
        };
        return options;
    }

    private static string Message(string content) =>
        """{"id":"msg_1","role":"assistant","type":"message","model":"claude-sonnet-5-5","usage":{"input_tokens":1,"output_tokens":1},"stop_reason":"end_turn","content":"""
        + content
        + "}";

    private static CaptureHandler Events(params string[] blocks)
    {
        var message = JsonNode.Parse(Message("[]"))!.AsObject();
        message["stop_reason"] = null;
        var events = new List<string>
        {
            """{"type":"message_start","message":""" + message.StringifyJson() + "}",
        };
        for (var index = 0; index < blocks.Length; index++)
        {
            events.Add(
                """{"type":"content_block_start","index":"""
                    + index
                    + ""","content_block":"""
                    + blocks[index]
                    + "}"
            );
            events.Add($$"""{"type":"content_block_stop","index":{{index}}}""");
        }

        events.Add(
            """{"type":"message_delta","delta":{"stop_reason":"end_turn"},"usage":{"output_tokens":1}}"""
        );
        events.Add("""{"type":"message_stop"}""");
        return StreamChunks(events.Select(item => $"data: {item}\n\n"));
    }

    private static JsonNode ListingPart(string listing) =>
        new JsonObject
        {
            ["type"] = "custom",
            ["kind"] = ListingKind,
            ["providerMetadata"] = new JsonObject { ["anthropic"] = JsonNode.Parse(listing) },
        };
}
