// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.OpenAI;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream;

namespace Vercel.AI.Tests.OpenAIResponsesLanguageModelTests;

/// <summary>Port of <c>openai-responses-language-model.test.ts</c> &gt; <c>OpenAIResponsesLanguageModel &gt; doStream &gt; web search tool</c>.</summary>
public sealed class DoStreamWebSearchToolTests
{
    private const string Id =
        "packages/openai/src/responses/openai-responses-language-model.test.ts::OpenAIResponsesLanguageModel > doStream > web search tool::";

    [Fact]
    [UpstreamTest(
        "packages/openai/src/responses/openai-responses-language-model.test.ts::OpenAIResponsesLanguageModel > doStream > web search tool::keeps citation metadata associated with each completed text block",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Keeps_citation_metadata_associated_with_each_completed_text_block()
    {
        var first = new JsonObject
        {
            ["type"] = "url_citation",
            ["url"] = "https://example.com/first",
            ["title"] = "First",
            ["start_index"] = 0,
            ["end_index"] = 5,
        };
        var second = new JsonObject
        {
            ["type"] = "url_citation",
            ["url"] = "https://example.com/second",
            ["title"] = "Second",
            ["start_index"] = 0,
            ["end_index"] = 6,
        };
        var events = new List<JsonNode>();
        var index = 0;
        foreach (var annotation in new[] { first, second })
        {
            events.Add(
                new JsonObject
                {
                    ["type"] = "response.output_item.added",
                    ["output_index"] = index,
                    ["item"] = new JsonObject
                    {
                        ["type"] = "message",
                        ["id"] = $"message-{index}",
                        ["role"] = "assistant",
                    },
                }
            );
            events.Add(
                new JsonObject
                {
                    ["type"] = "response.output_text.annotation.added",
                    ["annotation"] = annotation.DeepClone(),
                }
            );
            events.Add(
                new JsonObject
                {
                    ["type"] = "response.output_item.done",
                    ["output_index"] = index,
                    ["item"] = new JsonObject { ["type"] = "message", ["id"] = $"message-{index}" },
                }
            );
            index++;
        }

        var ends = (await OpenAIResponsesSupport.Stream(OpenAIResponsesSupport.Sse(events)))
            .OfType<TextEndStreamPart>()
            .ToList();

        Assert.Equal(2, ends.Count);
        JsonAssert.Equal(
            ends[0].ProviderMetadata!.Value.GetProperty("openai").GetProperty("annotations"),
            new JsonArray(first.DeepClone()).ToJsonString()
        );
        JsonAssert.Equal(
            ends[1].ProviderMetadata!.Value.GetProperty("openai").GetProperty("annotations"),
            new JsonArray(second.DeepClone()).ToJsonString()
        );
        var firstSource = Assert.IsType<GeneratedSource>(ends[0].Citations![0].Source);
        Assert.Equal("https://example.com/first", firstSource.Url);
        Assert.Equal("First", firstSource.Title);
        var secondSource = Assert.IsType<GeneratedSource>(ends[1].Citations![0].Source);
        Assert.Equal("https://example.com/second", secondSource.Url);
        Assert.Equal("Second", secondSource.Title);
    }

    [Theory]
    [InlineData("web_search_call")]
    [InlineData("file_search_call")]
    [UpstreamTest(
        Id + "does not emit citation fallback sources when %s results arrive later",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Does_not_emit_citation_fallback_sources_when_results_arrive_later(string type)
    {
        var web = type == "web_search_call";
        var annotation = web
            ? """{"type":"url_citation","url":"https://example.com/cited","title":"Cited","start_index":0,"end_index":6}"""
            : """{"type":"file_citation","file_id":"cited-file","filename":"cited.pdf","index":0}""";
        var item = web
            ? """{"type":"web_search_call","id":"search","status":"completed","action":{"type":"search","query":"question","sources":[{"type":"url","url":"https://example.com/retrieved"}]}}"""
            : """{"type":"file_search_call","id":"search","queries":["question"],"results":[{"file_id":"retrieved-file","filename":"retrieved.pdf","attributes":{},"score":1,"text":"Extracted text"},{"file_id":"retrieved-file","filename":"retrieved.pdf","attributes":{},"score":0.9,"text":"Another passage"}]}""";
        var events = new JsonNode[]
        {
            new JsonObject
            {
                ["type"] = "response.output_item.added",
                ["output_index"] = 0,
                ["item"] = JsonNode.Parse(
                    """{"type":"message","id":"message","role":"assistant"}"""
                ),
            },
            new JsonObject
            {
                ["type"] = "response.output_text.annotation.added",
                ["annotation"] = JsonNode.Parse(annotation),
            },
            new JsonObject
            {
                ["type"] = "response.output_item.done",
                ["output_index"] = 0,
                ["item"] = JsonNode.Parse("""{"type":"message","id":"message"}"""),
            },
            new JsonObject
            {
                ["type"] = "response.output_item.done",
                ["output_index"] = 1,
                ["item"] = JsonNode.Parse(item),
            },
        };

        var run = await OpenAIResponsesStreamSupport.Run(
            OpenAIResponsesStreamSupport.Sse(events),
            "gpt-5-nano"
        );

        Assert.Empty(run.Parts.OfType<ErrorStreamPart>());
        var sources = run
            .Parts.Where(part => part is SourceStreamPart or DocumentSourceStreamPart)
            .ToList();
        var retrieved = Assert.Single(sources);
        if (web)
        {
            Assert.Equal(
                "https://example.com/retrieved",
                Assert.IsType<SourceStreamPart>(retrieved).Url
            );
        }
        else
        {
            Assert.Equal(
                "retrieved.pdf",
                Assert.IsType<DocumentSourceStreamPart>(retrieved).Filename
            );
        }

        var citation = Assert.Single(run.Parts.OfType<TextEndStreamPart>().First().Citations!);
        if (web)
        {
            var source = Assert.IsType<GeneratedSource>(citation.Source);
            Assert.Equal("https://example.com/cited", source.Url);
            Assert.Equal("Cited", source.Title);
        }
        else
        {
            Assert.Equal(
                "cited.pdf",
                Assert.IsType<GeneratedDocumentSource>(citation.Source).Filename
            );
        }
    }

    [Fact]
    [UpstreamTest(
        Id + "should stream web search results (sources, tool calls, tool results)",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_stream_web_search_results_sources_tool_calls_tool_results()
    {
        var run = await OpenAIResponsesStreamSupport.Run(
            OpenAIResponsesStreamSupport.FixtureSse("openai-web-search-tool.1"),
            "gpt-5-nano",
            OpenAIResponsesStreamSupport.Options(
                new[]
                {
                    OpenAIResponsesStreamSupport.ProviderTool("openai.web_search", "webSearch"),
                }
            )
        );

        var sources = run.Parts.OfType<SourceStreamPart>().ToList();

        Assert.Equal(21, sources.Count);
        Assert.DoesNotContain(
            "https://www.wired.com/story/the-big-interview-2025-recap?utm_source=openai",
            sources.Select(source => source.Url)
        );
        OpenAIResponsesSupport.AssertStreamSnapshot(
            run.Parts,
            "openai-responses-do-stream.web-search-fixture",
            OpenAIResponsesStreamSupport.SequentialIds(),
            includeCitations: true
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "should handle streaming web search with action query field",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_handle_streaming_web_search_with_action_query_field()
    {
        var run = await OpenAIResponsesStreamSupport.Run(
            OpenAIResponsesStreamSupport.InlineSse("web-search-action-query"),
            "gpt-5-nano",
            OpenAIResponsesStreamSupport.Options(
                new[]
                {
                    OpenAIResponsesStreamSupport.ProviderTool("openai.web_search", "webSearch"),
                }
            )
        );

        OpenAIResponsesSupport.AssertStreamSnapshot(
            run.Parts,
            "openai-responses-do-stream.web-search-action-query",
            OpenAIResponsesStreamSupport.SequentialIds()
        );
    }

    [Fact]
    [UpstreamTest(
        Id + "should handle streaming web search without action",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_handle_streaming_web_search_without_action()
    {
        var run = await OpenAIResponsesStreamSupport.Run(
            OpenAIResponsesStreamSupport.InlineSse("web-search-no-action"),
            "gpt-5-nano",
            OpenAIResponsesStreamSupport.Options(
                new[]
                {
                    OpenAIResponsesStreamSupport.ProviderTool("openai.web_search", "webSearch"),
                }
            )
        );

        var toolResultPart = run.Parts.OfType<ToolResultStreamPart>().First();

        Assert.Equal("tool-result", toolResultPart.Type);
        Assert.Equal("webSearch", toolResultPart.ToolName);
        Assert.Equal(System.Text.Json.JsonValueKind.Object, toolResultPart.Result.ValueKind);
        Assert.Empty(toolResultPart.Result.EnumerateObject());
    }

    [Fact]
    [UpstreamTest(
        Id + "should stream web_search_call.results with image and text results",
        Coverage = UpstreamCoverage.Covered,
        Commit = "a4646a769b08918b3e7c2da695894482584dc1a1"
    )]
    public async Task Should_stream_web_search_call_results_with_image_and_text_results()
    {
        var events = new[]
        {
            """{"type":"response.created","response":{"id":"resp_stream_images","object":"response","created_at":1741630255,"status":"in_progress","error":null,"incomplete_details":null,"instructions":null,"max_output_tokens":null,"model":"gpt-6-luna","output":[]}}""",
            """{"type":"response.output_item.added","output_index":0,"item":{"type":"web_search_call","id":"ws_stream_img","status":"in_progress"}}""",
            """{"type":"response.web_search_call.in_progress","output_index":0,"item_id":"ws_stream_img"}""",
            """{"type":"response.web_search_call.searching","output_index":0,"item_id":"ws_stream_img"}""",
            """{"type":"response.web_search_call.completed","output_index":0,"item_id":"ws_stream_img"}""",
            """{"type":"response.output_item.done","output_index":0,"item":{"type":"web_search_call","id":"ws_stream_img","status":"completed","action":{"type":"search","query":"Golden Gate Bridge sunset","queries":["Golden Gate Bridge sunset"]},"results":[{"type":"image_result","image_url":"https://cdn.example/golden-gate.jpg","thumbnail_url":"https://cdn.example/golden-gate-thumb.jpg","source_website_url":"https://example.com/golden-gate","caption":"Golden Gate Bridge at sunset","image_width":2400,"image_height":1600,"thumbnail_width":640,"thumbnail_height":427},{"type":"text_result","url":"https://example.com/golden-gate","title":"Golden Gate Bridge","snippet":"Viewpoints at sunset."}]}}""",
            """{"type":"response.completed","response":{"id":"resp_stream_images","object":"response","created_at":1741630255,"status":"completed","error":null,"incomplete_details":null,"instructions":null,"max_output_tokens":null,"model":"gpt-6-luna","output":[],"usage":{"input_tokens":10,"output_tokens":5,"total_tokens":15}}}""",
        };
        var parts = await OpenAIResponsesSupport.Stream(
            OpenAIResponsesSupport.Sse(events.Select(@event => JsonNode.Parse(@event)!))
                + "data: [DONE]\n\n",
            [
                LanguageModelTool.ProviderDefined(
                    "openai.web_search",
                    "webSearch",
                    OpenAITestSupport.Json(
                        """{"searchContentTypes":["image","text"],"imageSettings":{"maxResults":2,"caption":true}}"""
                    )
                ),
            ]
        );

        var toolResult = Assert.Single(parts.OfType<ToolResultStreamPart>());
        Assert.Equal("ws_stream_img", toolResult.ToolCallId);
        Assert.Equal("webSearch", toolResult.ToolName);
        JsonAssert.Equal(
            toolResult.Result,
            """{"action":{"type":"search","query":"Golden Gate Bridge sunset","queries":["Golden Gate Bridge sunset"]},"results":[{"type":"imageResult","imageUrl":"https://cdn.example/golden-gate.jpg","thumbnailUrl":"https://cdn.example/golden-gate-thumb.jpg","sourceWebsiteUrl":"https://example.com/golden-gate","caption":"Golden Gate Bridge at sunset","imageWidth":2400,"imageHeight":1600,"thumbnailWidth":640,"thumbnailHeight":427},{"type":"textResult","url":"https://example.com/golden-gate","title":"Golden Gate Bridge","snippet":"Viewpoints at sunset."}]}"""
        );
    }
}
