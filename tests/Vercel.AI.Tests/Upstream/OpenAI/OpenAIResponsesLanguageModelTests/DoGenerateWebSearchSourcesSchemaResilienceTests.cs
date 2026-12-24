// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.OpenAI;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream;

namespace Vercel.AI.Tests.OpenAIResponsesLanguageModelTests;

/// <summary>Port of <c>openai-responses-language-model.test.ts</c> &gt; <c>OpenAIResponsesLanguageModel &gt; doGenerate &gt; web search sources schema resilience</c>.</summary>
public sealed class DoGenerateWebSearchSourcesSchemaResilienceTests
{
    private const string Id =
        "packages/openai/src/responses/openai-responses-language-model.test.ts::OpenAIResponsesLanguageModel > doGenerate > web search sources schema resilience::";

    private static readonly IReadOnlyList<LanguageModelTool> WebSearchTools =
    [
        LanguageModelTool.ProviderDefined(
            "openai.web_search",
            "webSearch",
            OpenAITestSupport.Json("{}")
        ),
    ];

    private static LanguageModelGenerateResult Generate(
        string id,
        string webSearchCall,
        string text
    )
    {
        var body = JsonNode.Parse(
            $$$"""
            {
              "id": "{{{id}}}",
              "object": "response",
              "created_at": 1741631111,
              "status": "completed",
              "error": null,
              "incomplete_details": null,
              "instructions": null,
              "max_output_tokens": null,
              "model": "gpt-4o",
              "output": [
                {{{webSearchCall}}},
                {"type":"message","id":"msg_done","status":"completed","role":"assistant","content":[{"type":"output_text","text":"{{{text}}}","annotations":[]}]}
              ],
              "usage": {"input_tokens":10,"output_tokens":5,"total_tokens":15},
              "previous_response_id": null,
              "parallel_tool_calls": true,
              "reasoning": {"effort":null,"summary":null},
              "store": true,
              "temperature": 0,
              "text": {"format":{"type":"text"}},
              "tool_choice": "auto",
              "tools": [{"type":"web_search","search_context_size":"medium"}],
              "top_p": 1,
              "truncation": "disabled",
              "user": null,
              "metadata": {}
            }
            """
        )!;
        return OpenAIResponsesSupport.Generate(body, WebSearchTools);
    }

    [Fact]
    [UpstreamTest(
        Id + "should accept api-type sources without throwing",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_accept_api_type_sources_without_throwing()
    {
        var result = Generate(
            "resp_api_sources",
            """{"type":"web_search_call","id":"ws_api_sources","status":"completed","action":{"type":"search","query":"current price of BTC","sources":[{"type":"url","url":"https://example.com?a=1&utm_source=openai"},{"type":"api","name":"oai-finance"}]}}""",
            "BTC is trading at ..."
        );

        Assert.Equal(4, result.Content.Count);
        var toolCall = Assert.IsType<GeneratedToolCall>(result.Content[0]);
        Assert.Equal("ws_api_sources", toolCall.ToolCallId);
        Assert.Equal("webSearch", toolCall.ToolName);
        Assert.Equal("{}", toolCall.ArgumentsJson);
        Assert.True(toolCall.ProviderExecuted);
        var toolResult = Assert.IsType<GeneratedToolResult>(result.Content[1]);
        Assert.Equal("ws_api_sources", toolResult.ToolCallId);
        Assert.Equal("webSearch", toolResult.ToolName);
        Assert.True(
            JsonNode.DeepEquals(
                JsonNode.Parse(
                    """{"action":{"query":"current price of BTC","type":"search"},"sources":[{"type":"url","url":"https://example.com?a=1&utm_source=openai"},{"name":"oai-finance","type":"api"}]}"""
                ),
                JsonNode.Parse(toolResult.ResultJson)
            )
        );
        var source = Assert.IsType<GeneratedSource>(result.Content[2]);
        Assert.Equal("id-0", source.Id);
        Assert.Equal("https://example.com?a=1&utm_source=openai", source.Url);
        var text = Assert.IsType<OpenAIText>(result.Content[3]);
        Assert.Equal("BTC is trading at ...", text.Text);
        Assert.Equal(
            "msg_done",
            text.ProviderMetadata.GetProperty("openai").GetProperty("itemId").GetString()
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "should accept web_search_call without action",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_accept_web_search_call_without_action()
    {
        var result = Generate(
            "resp_missing_web_search_action",
            """{"type":"web_search_call","id":"ws_missing_action","status":"completed"}""",
            "No action payload was returned."
        );

        var toolResult = Assert.IsType<GeneratedToolResult>(
            Assert.Single(result.Content.OfType<GeneratedToolResult>())
        );
        Assert.Equal("webSearch", toolResult.ToolName);
        Assert.Equal("{}", JsonNode.Parse(toolResult.ResultJson)!.ToJsonString());
    }

    [Fact]
    [UpstreamTest(
        Id + "should forward web_search_call.action.queries to tool-result",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_forward_web_search_call_action_queries_to_tool_result()
    {
        var result = Generate(
            "resp_queries",
            """{"type":"web_search_call","id":"ws_queries","status":"completed","action":{"type":"search","query":"sf news","queries":["sf news","bay area tech"]}}""",
            "Here is what I found."
        );

        var toolResult = Assert.IsType<GeneratedToolResult>(
            Assert.Single(result.Content.OfType<GeneratedToolResult>())
        );
        Assert.True(
            JsonNode.DeepEquals(
                JsonNode.Parse(
                    """{"action":{"type":"search","query":"sf news","queries":["sf news","bay area tech"]}}"""
                ),
                JsonNode.Parse(toolResult.ResultJson)
            )
        );
    }

    private static async Task<(
        LanguageModelGenerateResult Result,
        JsonNode Request
    )> GenerateImages(string responseJson, string argsJson)
    {
        var capture = new OpenAICapture { ResponseJson = responseJson };
        var options = OpenAITestSupport.Hello();
        options.Tools =
        [
            LanguageModelTool.ProviderDefined(
                "openai.web_search",
                "webSearch",
                OpenAITestSupport.Json(argsJson)
            ),
        ];
        var result = await OpenAITestSupport
            .Provider(capture)
            .ResponsesModel("gpt-6-luna")
            .DoGenerateAsync(options, CancellationToken.None);
        return (result, JsonNode.Parse(capture.Body)!);
    }

    private static string Response(string id, string output) =>
        $$$"""
            {"id":"{{{id}}}","object":"response","created_at":1741631111,"status":"completed","error":null,"incomplete_details":null,"instructions":null,"max_output_tokens":null,"model":"gpt-6-luna","output":[{{{output}}}],"usage":{"input_tokens":10,"output_tokens":5,"total_tokens":15}}
            """;

    [Fact]
    [UpstreamTest(
        Id
            + "should auto-include web_search_call.results and map image and text results when searchContentTypes includes image",
        Coverage = UpstreamCoverage.Covered,
        Commit = "a4646a769b08918b3e7c2da695894482584dc1a1"
    )]
    public async Task Should_auto_include_web_search_call_results_and_map_image_and_text_results_when_searchContentTypes_includes_image()
    {
        var (result, request) = await GenerateImages(
            Response(
                "resp_image_results",
                """
                {"type":"web_search_call","id":"ws_images","status":"completed","action":{"type":"search","query":"Golden Gate Bridge sunset","queries":["Golden Gate Bridge sunset"],"sources":[{"type":"url","url":"https://example.com/golden-gate"}]},"results":[{"type":"image_result","image_url":"https://cdn.example/golden-gate-sunset.jpg","thumbnail_url":"https://cdn.example/golden-gate-sunset-thumb.jpg","source_website_url":"https://example.com/golden-gate","caption":"Golden Gate Bridge at sunset","image_width":2400,"image_height":1600,"thumbnail_width":640,"thumbnail_height":427},{"type":"image_result","image_url":"https://cdn.example/minimal.jpg","source_website_url":"https://example.com/minimal","thumbnail_url":null,"caption":null},{"type":"text_result","url":"https://example.com/golden-gate","title":"Golden Gate Bridge","snippet":"Viewpoints at sunset."}]},
                {"type":"message","id":"msg_done","status":"completed","role":"assistant","content":[{"type":"output_text","text":"Here are photos of the Golden Gate Bridge at sunset.","annotations":[]}]}
                """
            ),
            """{"searchContentTypes":["image","text"],"imageSettings":{"maxResults":3,"caption":true}}"""
        );

        OpenAITestSupport.Equal(
            request["include"],
            "[\"web_search_call.action.sources\",\"web_search_call.results\"]"
        );
        OpenAITestSupport.Equal(
            request["tools"],
            """[{"type":"web_search","search_content_types":["image","text"],"image_settings":{"max_results":3,"caption":true}}]"""
        );

        var toolResult = Assert.Single(result.Content.OfType<GeneratedToolResult>());
        Assert.Equal("ws_images", toolResult.ToolCallId);
        Assert.Equal("webSearch", toolResult.ToolName);
        JsonAssert.Equal(
            OpenAITestSupport.Json(toolResult.ResultJson),
            """{"action":{"type":"search","query":"Golden Gate Bridge sunset","queries":["Golden Gate Bridge sunset"]},"sources":[{"type":"url","url":"https://example.com/golden-gate"}],"results":[{"type":"imageResult","imageUrl":"https://cdn.example/golden-gate-sunset.jpg","thumbnailUrl":"https://cdn.example/golden-gate-sunset-thumb.jpg","sourceWebsiteUrl":"https://example.com/golden-gate","caption":"Golden Gate Bridge at sunset","imageWidth":2400,"imageHeight":1600,"thumbnailWidth":640,"thumbnailHeight":427},{"type":"imageResult","imageUrl":"https://cdn.example/minimal.jpg","sourceWebsiteUrl":"https://example.com/minimal"},{"type":"textResult","url":"https://example.com/golden-gate","title":"Golden Gate Bridge","snippet":"Viewpoints at sunset."}]}"""
        );

        // Should only emit URL sources from action.sources, not duplicate results
        var source = Assert.Single(result.Content.OfType<GeneratedSource>());
        Assert.Equal("https://example.com/golden-gate", source.Url);
    }

    [Fact]
    [UpstreamTest(
        Id + "should preserve web_search_call.results even when action is absent",
        Coverage = UpstreamCoverage.Covered,
        Commit = "a4646a769b08918b3e7c2da695894482584dc1a1"
    )]
    public async Task Should_preserve_web_search_call_results_even_when_action_is_absent()
    {
        var (result, _) = await GenerateImages(
            Response(
                "resp_results_no_action",
                """{"type":"web_search_call","id":"ws_no_action","status":"completed","results":[{"type":"image_result","image_url":"https://cdn.example/eiffel.jpg","source_website_url":"https://example.com/eiffel"}]}"""
            ),
            """{"searchContentTypes":["image"]}"""
        );

        var toolResult = Assert.Single(result.Content.OfType<GeneratedToolResult>());
        Assert.Equal("ws_no_action", toolResult.ToolCallId);
        Assert.Equal("webSearch", toolResult.ToolName);
        JsonAssert.Equal(
            OpenAITestSupport.Json(toolResult.ResultJson),
            """{"results":[{"type":"imageResult","imageUrl":"https://cdn.example/eiffel.jpg","sourceWebsiteUrl":"https://example.com/eiffel"}]}"""
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "should not auto-include web_search_call.results when searchContentTypes is text only",
        Coverage = UpstreamCoverage.Covered,
        Commit = "a4646a769b08918b3e7c2da695894482584dc1a1"
    )]
    public async Task Should_not_auto_include_web_search_call_results_when_searchContentTypes_is_text_only()
    {
        var (_, request) = await GenerateImages(
            OpenAIResponsesSupport.Fixture("openai-web-search-tool.1.json"),
            """{"searchContentTypes":["text"]}"""
        );

        OpenAITestSupport.Equal(request["include"], "[\"web_search_call.action.sources\"]");
    }
}
