// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Perplexity;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.PerplexityLanguageModelTests.PerplexityAgentSupport;

namespace Vercel.AI.Tests.PerplexityLanguageModelTests;

/// <summary>Port of <c>perplexity-language-model.test.ts</c> &gt; <c>doGenerate</c>.</summary>
public sealed class DoGenerateTests
{
    private const string AgentResponse =
        "{\"id\":\"resp-123\",\"created_at\":1784292159,\"model\":\"openai/gpt-5.1\",\"object\":\"response\",\"output\":[{\"id\":\"msg-123\",\"type\":\"message\",\"content\":[{\"type\":\"output_text\",\"text\":\"Hello from Perplexity.\",\"annotations\":[]}]}],\"status\":\"completed\",\"usage\":{\"input_tokens\":1,\"output_tokens\":1,\"total_tokens\":2}}";

    [Fact]
    [UpstreamTest(
        "packages/perplexity/src/perplexity-language-model.test.ts::doGenerate::coerces top-level max reasoning to xhigh with a warning",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Coerces_top_level_max_reasoning_to_xhigh_with_a_warning()
    {
        var capture = new RequestCaptureHandler { ResponseBody = AgentResponse };
        var model = PerplexityProvider
            .Create(new OpenAICompatibleOptions { ApiKey = "secret" }, capture)
            .LanguageModel("low");
        var options = ChatTestSupport.Prompt();
        options.Reasoning = "max";

        var result = await model.DoGenerateAsync(options, CancellationToken.None);

        Assert.Equal(
            "xhigh",
            ChatTestSupport.Body(capture)["reasoning"]!["effort"]!.GetValue<string>()
        );
        Assert.Contains(result.Warnings, warning =>
            warning.Type == "compatibility"
            && warning.Message
                == "reasoning \"max\" is not directly supported by this model. mapped to effort \"xhigh\"."
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/perplexity/src/perplexity-language-model.test.ts::doGenerate::maps top-level none reasoning to the lowest effort with a warning",
        Coverage = UpstreamCoverage.Covered,
        Commit = "61a315e3331c0a147294fc1a391feba2631b3fa2"
    )]
    public async Task Maps_top_level_none_reasoning_to_the_lowest_effort_with_a_warning()
    {
        var capture = new RequestCaptureHandler { ResponseBody = AgentResponse };
        var model = PerplexityProvider
            .Create(new OpenAICompatibleOptions { ApiKey = "secret" }, capture)
            .LanguageModel("low");
        var options = ChatTestSupport.Prompt();
        options.Reasoning = "none";

        var result = await model.DoGenerateAsync(options, CancellationToken.None);

        Assert.Equal(
            "minimal",
            ChatTestSupport.Body(capture)["reasoning"]!["effort"]!.GetValue<string>()
        );
        Assert.Contains(result.Warnings, warning =>
            warning.Type == "compatibility"
            && warning.Feature == "reasoning"
            && warning.Message
                == "reasoning \"none\" is not directly supported by this model. mapped to effort \"minimal\"."
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/perplexity/src/perplexity-language-model.test.ts::doGenerate::passes request and provider headers and exposes response headers",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Passes_request_and_provider_headers_and_exposes_response_headers()
    {
        var capture = new RequestCaptureHandler { ResponseBody = AgentResponse };
        capture.ResponseHeaders["test-header"] = "test-value";
        var options = new OpenAICompatibleOptions { ApiKey = "custom-key" };
        options.Headers["custom-provider-header"] = "provider-value";
        var model = PerplexityProvider.Create(options, capture).LanguageModel("fast");
        var call = ChatTestSupport.Prompt();
        call.Headers = new Dictionary<string, string?>
        {
            ["custom-request-header"] = "request-value",
        };

        var result = await model.DoGenerateAsync(call, CancellationToken.None);

        var headers = capture.Requests[0].Headers;
        Assert.Equal("Bearer custom-key", headers["Authorization"]);
        Assert.Equal("provider-value", headers["custom-provider-header"]);
        Assert.Equal("request-value", headers["custom-request-header"]);
        Assert.Equal("test-value", result.ResponseHeaders["test-header"]);
    }

    [Fact]
    [UpstreamTest(
        "packages/perplexity/src/perplexity-language-model.test.ts::doGenerate::sends an Agent API preset request",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Sends_an_Agent_API_preset_request()
    {
        var handler = new AgentHandler(SampleResponse());
        var provider = Create(handler);

        var result = await provider
            .LanguageModel("low")
            .DoGenerateAsync(PromptOf("Hello"), CancellationToken.None);

        Assert.Equal("https://api.perplexity.ai/v1/agent", handler.Uri);
        Assert.Equal("Bearer secret", handler.Headers["Authorization"]);
        Assert.Equal("low", Body(handler).GetProperty("preset").GetString());
        Assert.False(Body(handler).TryGetProperty("model", out _));
        Assert.False(Body(handler).TryGetProperty("stream", out _));
        Assert.Equal(
            "Hello",
            Body(handler).GetProperty("input")[0].GetProperty("content").GetString()
        );
        Assert.Equal("Hello from Perplexity.", result.Text);
        Assert.Equal(FinishReason.Stop, result.FinishReason);
    }

    [Fact]
    [UpstreamTest(
        "packages/perplexity/src/perplexity-language-model.test.ts::doGenerate::sends direct model IDs as Agent API models",
        Coverage = UpstreamCoverage.Covered
    )]
    [UpstreamTest(
        "packages/perplexity/src/perplexity-language-model.test.ts::doGenerate::does not map legacy Sonar model IDs to Agent API presets",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Sends_direct_model_IDs_as_Agent_API_models()
    {
        var handler = new AgentHandler(SampleResponse());
        var provider = Create(handler);

        await provider
            .LanguageModel("openai/gpt-5.1")
            .DoGenerateAsync(PromptOf("Hello"), CancellationToken.None);
        Assert.Equal("openai/gpt-5.1", Body(handler).GetProperty("model").GetString());

        await provider
            .LanguageModel("sonar-pro")
            .DoGenerateAsync(PromptOf("Hello"), CancellationToken.None);
        Assert.Equal("sonar-pro", Body(handler).GetProperty("model").GetString());
        Assert.False(Body(handler).TryGetProperty("preset", out _));
    }

    [Fact]
    [UpstreamTest(
        "packages/perplexity/src/perplexity-language-model.test.ts::doGenerate::rejects invalid provider options",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Rejects_invalid_provider_options()
    {
        var handler = new AgentHandler(SampleResponse());
        var provider = Create(handler);
        var options = PromptOf("Hello");
        options.ProviderOptions = new Dictionary<string, JsonElement>
        {
            ["perplexity"] = Json("{\"max_steps\":0}"),
        };

        var exception = await Assert.ThrowsAsync<AiSdkException>(() =>
            provider.LanguageModel("low").DoGenerateAsync(options, CancellationToken.None)
        );

        Assert.Contains("max_steps", exception.Message);
        Assert.Equal(0, handler.Calls);
    }

    [Fact]
    [UpstreamTest(
        "packages/perplexity/src/perplexity-language-model.test.ts::doGenerate::throws an API call error for failed responses returned with HTTP 200",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Throws_an_API_call_error_for_failed_responses_returned_with_HTTP_200()
    {
        var json = SampleResponse(
            "{\"status\":\"failed\",\"error\":{\"message\":\"Agent run failed\",\"type\":\"server_error\"},\"output\":[]}"
        );
        var exception = await Assert.ThrowsAsync<BadRequestException>(() =>
            Create(new AgentHandler(json))
                .LanguageModel("low")
                .DoGenerateAsync(PromptOf("Hello"), CancellationToken.None)
        );

        Assert.Equal(400, exception.StatusCode);
        Assert.Equal("Agent run failed", exception.Message);
    }

    [Fact]
    [UpstreamTest(
        "packages/perplexity/src/perplexity-language-model.test.ts::doGenerate::still rejects malformed handled output items",
        Coverage = UpstreamCoverage.Covered
    )]
    [UpstreamTest(
        "packages/perplexity/src/perplexity-language-model.test.ts::doGenerate::rejects malformed successful responses",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Rejects_malformed_handled_output_items_and_successful_responses()
    {
        var missingUrl = SampleResponse(
            "{\"output\":[{\"type\":\"search_results\",\"results\":[{\"title\":\"Missing URL\"}]}]}"
        );
        var missingOutput =
            "{\"id\":\"resp-123\",\"created_at\":1,\"model\":\"m\",\"object\":\"response\",\"status\":\"completed\"}";
        var provider = Create(new AgentHandler(missingUrl));

        var invalidItem = await Assert.ThrowsAsync<ApiException>(() =>
            provider.LanguageModel("low").DoGenerateAsync(PromptOf("Hello"), CancellationToken.None)
        );
        var invalidBody = await Assert.ThrowsAsync<ApiException>(() =>
            Create(new AgentHandler(missingOutput))
                .LanguageModel("low")
                .DoGenerateAsync(PromptOf("Hello"), CancellationToken.None)
        );

        Assert.Equal(200, invalidItem.StatusCode);
        Assert.Equal("Invalid JSON response", invalidItem.Message);
        Assert.Equal(200, invalidBody.StatusCode);
    }

    [Fact]
    [UpstreamTest(
        "packages/perplexity/src/perplexity-language-model.test.ts::doGenerate::keeps the search result ID when an annotation with the same URL appears first",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Keeps_the_search_result_ID_when_an_annotation_with_the_same_URL_appears_first()
    {
        var json = SampleResponse(
            "{\"output\":[{\"type\":\"message\",\"content\":[{\"type\":\"output_text\",\"text\":\"Answer\",\"annotations\":[{\"type\":\"url_citation\",\"url\":\"https://example.com/source\",\"title\":\"Annotation title\"}]}]},{\"type\":\"search_results\",\"results\":[{\"id\":7,\"title\":\"Search result title\",\"url\":\"https://example.com/source\",\"snippet\":\"Search result snippet.\"}]}]}"
        );
        var result = await Create(new AgentHandler(json))
            .LanguageModel("low")
            .DoGenerateAsync(PromptOf("Hello"), CancellationToken.None);
        var source = Assert.IsType<GeneratedSource>(
            result.Content.First(part => part is GeneratedSource)
        );

        Assert.Equal("7", source.Id);
        Assert.Equal("Search result title", source.Title);
        Assert.Equal(
            7,
            source
                .ProviderMetadata!.Value.GetProperty("perplexity")
                .GetProperty("resultId")
                .GetInt32()
        );
        Assert.Equal(1, result.Content.Count(part => part is GeneratedSource));
    }

    [Fact]
    [UpstreamTest(
        "packages/perplexity/src/perplexity-language-model.test.ts::doGenerate::parses a captured Agent API web search response",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Parses_a_captured_Agent_API_web_search_response()
    {
        var json = File.ReadAllText(Fixture("perplexity-agent-web-search.json"));
        var result = await Create(new AgentHandler(json))
            .LanguageModel("fast")
            .DoGenerateAsync(PromptOf("Hello"), CancellationToken.None);

        Assert.Contains(result.Content, part =>
            part is GeneratedSource source && source.Url == "https://www.typescriptlang.org/"
        );
        Assert.Contains("TypeScript", result.Text);
        Assert.Equal(FinishReason.Stop, result.FinishReason);
        using var document = JsonDocument.Parse(json);
        Assert.Equal(
            document.RootElement.GetProperty("usage").GetRawText(),
            result.Usage.Raw!.Value.GetRawText()
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/perplexity/src/perplexity-language-model.test.ts::doGenerate::accepts native tool results without treating them as web search results",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Accepts_native_tool_results_without_treating_them_as_web_search_results()
    {
        var json = SampleResponse(
            "{\"output\":[{\"type\":\"finance_results\",\"categories\":[\"quote\"],\"tickers\":[\"AAPL\"],\"results\":[{\"category\":\"quote\",\"content\":\"AAPL: $230.00\",\"sources\":[\"https://example.com/quote\"],\"tickers\":[\"AAPL\"]}]},{\"id\":\"msg-123\",\"type\":\"message\",\"content\":[{\"type\":\"output_text\",\"text\":\"Hello from Perplexity.\",\"annotations\":[]}]}]}"
        );
        var result = await Create(new AgentHandler(json))
            .LanguageModel("low")
            .DoGenerateAsync(PromptOf("Hello"), CancellationToken.None);

        Assert.Equal("Hello from Perplexity.", result.Text);
        Assert.Equal(FinishReason.Stop, result.FinishReason);
        Assert.DoesNotContain(result.Content, part => part is GeneratedSource);
        Assert.Contains("finance_results", result.RawResponse);
    }

    [Fact]
    [UpstreamTest(
        "packages/perplexity/src/perplexity-language-model.test.ts::doGenerate::extracts text, sources, usage, cost, and response metadata",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Extracts_text_sources_usage_cost_and_response_metadata()
    {
        var json = SampleResponse();
        var result = await Create(new AgentHandler(json))
            .LanguageModel("low")
            .DoGenerateAsync(PromptOf("Hello"), CancellationToken.None);
        var source = Assert.IsType<GeneratedSource>(result.Content[0]);
        var text = Assert.IsType<GeneratedText>(result.Content[1]);

        Assert.Equal("1", source.Id);
        Assert.Equal("https://example.com/source", source.Url);
        Assert.Equal("Example source", source.Title);
        Assert.Equal("Hello from Perplexity.", text.Text);
        Assert.Equal(120, result.Usage.InputTokens);
        Assert.Equal(90, result.Usage.NoCacheInputTokens);
        Assert.Equal(20, result.Usage.CacheReadTokens);
        Assert.Equal(10, result.Usage.CacheWriteTokens);
        Assert.Equal(45, result.Usage.OutputTokens);
        Assert.Equal(40, result.Usage.TextTokens);
        Assert.Equal(5, result.Usage.ReasoningTokens);
        using var document = JsonDocument.Parse(json);
        Assert.Equal(
            document.RootElement.GetProperty("usage").GetRawText(),
            result.Usage.Raw!.Value.GetRawText()
        );
        var cost = result.ProviderMetadata!.Value.GetProperty("perplexity").GetProperty("cost");
        Assert.Equal(0.001, cost.GetProperty("inputTokensCost").GetDouble());
        Assert.Equal(0.002, cost.GetProperty("outputTokensCost").GetDouble());
        Assert.Equal(JsonValueKind.Null, cost.GetProperty("requestCost").ValueKind);
        Assert.Equal(0.006, cost.GetProperty("totalCost").GetDouble());
        Assert.Equal("USD", cost.GetProperty("currency").GetString());
        Assert.Equal(JsonValueKind.Null, cost.GetProperty("cacheCreationCost").ValueKind);
        Assert.Equal(JsonValueKind.Null, cost.GetProperty("cacheReadCost").ValueKind);
        Assert.Equal(0.003, cost.GetProperty("toolCallsCost").GetDouble());
        Assert.Equal("resp-123", result.ResponseId);
        Assert.Equal("openai/gpt-5.1", result.ResponseModelId);
        Assert.Equal(DateTimeOffset.FromUnixTimeSeconds(1784292159), result.ResponseTimestamp);
    }

    [Fact]
    [UpstreamTest(
        "packages/perplexity/src/perplexity-language-model.test.ts::doGenerate::passes Agent API provider options and AI SDK function tools",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Passes_Agent_API_provider_options_and_AI_SDK_function_tools()
    {
        var handler = new AgentHandler(SampleResponse());
        var options = PromptOf("Hello");
        options.MaxOutputTokens = 200;
        options.Temperature = 0.4;
        options.TopP = 0.9;
        options.Reasoning = "high";
        options.JsonSchemaName = "answer";
        options.JsonSchema = Json(
            "{\"type\":\"object\",\"properties\":{\"answer\":{\"type\":\"string\"}},\"required\":[\"answer\"],\"additionalProperties\":false}"
        );
        options.Tools = new[]
        {
            new LanguageModelTool(
                "weather",
                "Get the weather",
                Json(
                    "{\"type\":\"object\",\"properties\":{\"city\":{\"type\":\"string\"}},\"required\":[\"city\"]}"
                ),
                true
            ),
        };
        options.ProviderOptions = new Dictionary<string, JsonElement>
        {
            ["perplexity"] = Json(
                "{\"max_steps\":4,\"previous_response_id\":\"resp-previous\",\"store\":false,\"tools\":[{\"type\":\"web_search\",\"search_context_size\":\"low\"}],\"future_option\":{\"enabled\":true}}"
            ),
        };

        await Create(handler).LanguageModel("low").DoGenerateAsync(options, CancellationToken.None);

        var body = Body(handler);
        Assert.Equal("low", body.GetProperty("preset").GetString());
        Assert.Equal(
            "low",
            body.GetProperty("tools")[0].GetProperty("search_context_size").GetString()
        );
        var function = body.GetProperty("tools")[1];
        Assert.Equal("function", function.GetProperty("type").GetString());
        Assert.True(function.GetProperty("strict").GetBoolean());
        Assert.Equal(
            "string",
            function
                .GetProperty("parameters")
                .GetProperty("properties")
                .GetProperty("city")
                .GetProperty("type")
                .GetString()
        );
        Assert.Equal(
            "answer",
            body.GetProperty("response_format")
                .GetProperty("json_schema")
                .GetProperty("name")
                .GetString()
        );
        Assert.Equal(
            "object",
            body.GetProperty("response_format")
                .GetProperty("json_schema")
                .GetProperty("schema")
                .GetProperty("type")
                .GetString()
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/perplexity/src/perplexity-language-model.test.ts::doGenerate::extracts function calls",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Extracts_function_calls()
    {
        var json = SampleResponse(
            "{\"status\":\"requires_action\",\"output\":[{\"id\":\"fc-123\",\"type\":\"function_call\",\"call_id\":\"call-123\",\"name\":\"weather\",\"arguments\":\"{\\\"city\\\":\\\"San Francisco\\\"}\",\"thought_signature\":\"signature-123\"}]}"
        );
        var result = await Create(new AgentHandler(json))
            .LanguageModel("low")
            .DoGenerateAsync(PromptOf("Hello"), CancellationToken.None);
        var call = Assert.IsType<GeneratedToolCall>(Assert.Single(result.Content));

        Assert.Equal("call-123", call.ToolCallId);
        Assert.Equal("weather", call.ToolName);
        Assert.Equal("{\"city\":\"San Francisco\"}", call.ArgumentsJson);
        Assert.Equal(
            "fc-123",
            call.ProviderMetadata!.Value.GetProperty("perplexity").GetProperty("itemId").GetString()
        );
        Assert.Equal(
            "signature-123",
            call.ProviderMetadata.Value.GetProperty("perplexity")
                .GetProperty("thoughtSignature")
                .GetString()
        );
        Assert.Equal(FinishReason.ToolCalls, result.FinishReason);
        Assert.Equal("requires_action", result.RawFinishReason);
    }

    [Fact]
    [UpstreamTest(
        "packages/perplexity/src/perplexity-language-model.test.ts::doGenerate::omits missing function call thought signatures",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Omits_missing_function_call_thought_signatures()
    {
        var json = SampleResponse(
            "{\"status\":\"requires_action\",\"output\":[{\"id\":\"fc-123\",\"type\":\"function_call\",\"call_id\":\"call-123\",\"name\":\"weather\",\"arguments\":\"{\\\"city\\\":\\\"San Francisco\\\"}\"}]}"
        );
        var result = await Create(new AgentHandler(json))
            .LanguageModel("low")
            .DoGenerateAsync(PromptOf("Hello"), CancellationToken.None);
        var metadata = Assert
            .IsType<GeneratedToolCall>(result.Content[0])
            .ProviderMetadata!.Value.GetProperty("perplexity");

        Assert.Equal("fc-123", metadata.GetProperty("itemId").GetString());
        Assert.False(metadata.TryGetProperty("thoughtSignature", out _));
    }

    [Theory]
    [InlineData("max_output_tokens", FinishReason.Length)]
    [InlineData("content_filter", FinishReason.ContentFilter)]
    [UpstreamTest(
        "packages/perplexity/src/perplexity-language-model.test.ts::doGenerate::maps incomplete reason %s to %s",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Maps_incomplete_reason(string reason, FinishReason expected)
    {
        var json = SampleResponse(
            "{\"status\":\"incomplete\",\"incomplete_details\":{\"reason\":\"" + reason + "\"}}"
        );
        var result = await Create(new AgentHandler(json))
            .LanguageModel("low")
            .DoGenerateAsync(PromptOf("Hello"), CancellationToken.None);

        Assert.Equal(expected, result.FinishReason);
        Assert.Equal(reason, result.RawFinishReason);
    }
}
