// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.HuggingFace;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream;
using static Vercel.AI.Tests.HuggingFaceTestSupport;

namespace Vercel.AI.Tests.HuggingFaceResponsesLanguageModelTests;

/// <summary>Port of <c>huggingface-responses-language-model.test.ts</c> &gt; <c>HuggingFaceResponsesLanguageModel</c> &gt; <c>doGenerate</c> &gt; <c>basic text response</c>.</summary>
public sealed class DoGenerateBasicTextResponseTests
{
    [Fact]
    [UpstreamTest(BasicText + "should generate text", Coverage = UpstreamCoverage.Covered)]
    public async Task Generate_returns_output_text()
    {
        var result = await Generate(
            "{\"output\":[{\"id\":\"msg_67c97c02656c81908e080dfdf4a03cd1\",\"type\":\"message\",\"role\":\"assistant\",\"status\":\"completed\",\"content\":[{\"type\":\"output_text\",\"text\":\"Hello! How can I help you today?\"}]}],\"output_text\":\"Hello! How can I help you today?\"}"
        );
        AssertText(
            Assert.Single(result.Content),
            "Hello! How can I help you today?",
            "msg_67c97c02656c81908e080dfdf4a03cd1"
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/huggingface/src/responses/huggingface-responses-language-model.test.ts::HuggingFaceResponsesLanguageModel > doGenerate > basic text response::should extract usage",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Usage_maps_input_output_and_total()
    {
        var result = await Generate(
            "{\"usage\":{\"input_tokens\":12,\"output_tokens\":25,\"total_tokens\":37},\"output\":[{\"type\":\"message\",\"content\":[{\"type\":\"output_text\",\"text\":\"Hello\"}]}]}"
        );
        Assert.Equal(12, result.Usage.InputTokens);
        Assert.Equal(12, result.Usage.NoCacheInputTokens);
        Assert.Equal(0, result.Usage.CacheReadTokens);
        Assert.Null(result.Usage.CacheWriteTokens);
        Assert.Equal(25, result.Usage.OutputTokens);
        Assert.Equal(25, result.Usage.TextTokens);
        Assert.Equal(0, result.Usage.ReasoningTokens);
        Assert.Equal(37, result.Usage.TotalTokens);
        Assert.Equal(
            "{\"input_tokens\":12,\"output_tokens\":25,\"total_tokens\":37}",
            result.Usage.Raw!.Value.GetRawText()
        );
    }

    [Fact]
    [UpstreamTest(
        BasicText + "should extract text from output array when output_text is missing",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Text_is_read_from_the_output_array()
    {
        var result = await Generate(
            "{\"output_text\":null,\"output\":[{\"id\":\"msg_test\",\"type\":\"message\",\"role\":\"assistant\",\"content\":[{\"type\":\"output_text\",\"text\":\"Extracted from output array\"}]}]}"
        );
        AssertText(Assert.Single(result.Content), "Extracted from output array", "msg_test");
    }

    [Fact]
    [UpstreamTest(
        "packages/huggingface/src/responses/huggingface-responses-language-model.test.ts::HuggingFaceResponsesLanguageModel > doGenerate > basic text response::should handle missing usage gracefully",
        Coverage = UpstreamCoverage.Partial,
        Note = "Missing usage leaves input and output null. Total becomes 0 because LanguageModelUsage fills a null total."
    )]
    public async Task Missing_usage_leaves_token_counts_unset()
    {
        var result = await Generate(
            "{\"usage\":null,\"output\":[],\"output_text\":\"Test response\"}"
        );
        Assert.Null(result.Usage.InputTokens);
        Assert.Null(result.Usage.OutputTokens);
        Assert.Null(result.Usage.CacheReadTokens);
        Assert.Null(result.Usage.ReasoningTokens);
        Assert.Equal(0, result.Usage.TotalTokens);
    }

    [Fact]
    [UpstreamTest(
        "packages/huggingface/src/responses/huggingface-responses-language-model.test.ts::HuggingFaceResponsesLanguageModel > doGenerate > basic text response::should send model id, settings, and input",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Generate_sends_model_settings_and_input()
    {
        var capture = new RequestCaptureHandler();
        var model = Responses(capture);
        await model.DoGenerateAsync(
            new LanguageModelCallOptions
            {
                Prompt = new ModelMessage[]
                {
                    new SystemModelMessage("You are a helpful assistant."),
                    new UserModelMessage("Hello"),
                },
                Temperature = 0.5,
                TopP = 0.3,
                MaxOutputTokens = 100,
            },
            CancellationToken.None
        );
        var body = JsonNode.Parse(capture.Requests[0].Body)!;
        Assert.Equal(
            "https://router.huggingface.co/v1/responses",
            capture.Requests[0].Uri!.GetLeftPart(UriPartial.Path)
        );
        Assert.Equal("deepseek-ai/DeepSeek-V3-0324", body["model"]!.GetValue<string>());
        Assert.Equal(0.5, body["temperature"]!.GetValue<double>(), 5);
        Assert.Equal(0.3, body["top_p"]!.GetValue<double>(), 5);
        Assert.Equal(100, body["max_output_tokens"]!.GetValue<int>());
        Assert.False(body["stream"]!.GetValue<bool>());
        Assert.Equal("system", body["input"]![0]!["role"]!.GetValue<string>());
        Assert.Equal(
            "You are a helpful assistant.",
            body["input"]![0]!["content"]!.GetValue<string>()
        );
        Assert.Equal("user", body["input"]![1]!["role"]!.GetValue<string>());
        Assert.Equal("input_text", body["input"]![1]!["content"]![0]!["type"]!.GetValue<string>());
        Assert.Equal("Hello", body["input"]![1]!["content"]![0]!["text"]!.GetValue<string>());
    }

    [Fact]
    [UpstreamTest(
        "packages/huggingface/src/responses/huggingface-responses-language-model.test.ts::HuggingFaceResponsesLanguageModel > doGenerate > basic text response::should handle unsupported settings with warnings",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Unsupported_settings_warn()
    {
        var capture = new RequestCaptureHandler();
        var result = await Responses(capture)
            .DoGenerateAsync(
                new LanguageModelCallOptions
                {
                    Prompt = new ModelMessage[] { new UserModelMessage("Hello") },
                    TopK = 10,
                    Seed = 123,
                    PresencePenalty = 0.5,
                    FrequencyPenalty = 0.3,
                    StopSequences = new[] { "stop" },
                },
                CancellationToken.None
            );
        Assert.Equal(
            new[] { "topK", "seed", "presencePenalty", "frequencyPenalty", "stopSequences" },
            result.Warnings.Select(warning => warning.Message).ToArray()
        );
        Assert.All(result.Warnings, warning => Assert.Equal("unsupported", warning.Type));
    }

    [Fact]
    [UpstreamTest(
        BasicText + "should generate text and sources from annotations",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Annotations_become_sources()
    {
        const string text =
            "Here are some recent articles about AI: The first article discusses new developments ([example.com](https://example.com/article1)). Another piece covers industry trends ([test.com](https://test.com/article2)).";
        var result = await Generate(
            "{\"output\":[{\"id\":\"msg_test_annotations\",\"type\":\"message\",\"role\":\"assistant\",\"content\":[{\"type\":\"output_text\",\"text\":\""
                + text
                + "\",\"annotations\":[{\"type\":\"url_citation\",\"url\":\"https://example.com/article1\",\"title\":\"AI Developments Article\"},{\"type\":\"url_citation\",\"url\":\"https://test.com/article2\",\"title\":\"Industry Trends Report\"}]}]}]}"
        );
        Assert.Equal(3, result.Content.Count);
        AssertText(result.Content[0], text, "msg_test_annotations");
        AssertSource(
            result.Content[1],
            "id-0",
            "https://example.com/article1",
            "AI Developments Article"
        );
        AssertSource(
            result.Content[2],
            "id-1",
            "https://test.com/article2",
            "Industry Trends Report"
        );
    }

    [Fact]
    [UpstreamTest(
        BasicText + "should handle MCP tools with annotations",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Mcp_calls_are_provider_executed_tool_calls()
    {
        const string text =
            "Based on the search results, here are the latest tech events in San Francisco: There are several AI conferences ([techevents.com](https://techevents.com/sf-ai)) and startup meetups ([eventbrite.com](https://eventbrite.com/sf-startups)) happening this week.";
        var result = await Generate(
            "{\"output\":[{\"id\":\"mcp_search_test\",\"type\":\"mcp_call\",\"server_label\":\"web_search\",\"name\":\"search\",\"arguments\":\"{\\\"query\\\": \\\"San Francisco tech events\\\"}\",\"output\":\"Found 25 tech events in San Francisco\"},{\"id\":\"msg_mcp_response\",\"type\":\"message\",\"role\":\"assistant\",\"content\":[{\"type\":\"output_text\",\"text\":\""
                + text
                + "\",\"annotations\":[{\"type\":\"url_citation\",\"url\":\"https://techevents.com/sf-ai\",\"title\":\"SF AI Conference 2025\"},{\"type\":\"url_citation\",\"url\":\"https://eventbrite.com/sf-startups\",\"title\":\"SF Startup Meetups\"}]}]}]}"
        );
        Assert.Equal(5, result.Content.Count);
        var call = Assert.IsType<HuggingFaceToolCall>(result.Content[0]);
        Assert.Equal("mcp_search_test", call.ToolCallId);
        Assert.Equal("search", call.ToolName);
        Assert.Equal("{\"query\": \"San Francisco tech events\"}", call.ArgumentsJson);
        Assert.True(call.ProviderExecuted);
        AssertToolResult(
            result.Content[1],
            "mcp_search_test",
            "search",
            "\"Found 25 tech events in San Francisco\""
        );
        AssertText(result.Content[2], text, "msg_mcp_response");
        AssertSource(
            result.Content[3],
            "id-0",
            "https://techevents.com/sf-ai",
            "SF AI Conference 2025"
        );
        AssertSource(
            result.Content[4],
            "id-1",
            "https://eventbrite.com/sf-startups",
            "SF Startup Meetups"
        );
    }
}
