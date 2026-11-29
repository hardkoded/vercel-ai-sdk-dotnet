// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Groq;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;

namespace Vercel.AI.Tests;

public sealed class GroqTests
{
    [Fact]
    [UpstreamTest(
        "packages/groq/src/groq-chat-language-model.test.ts::doGenerate::should send request body",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Generate_sends_the_model_and_messages()
    {
        var capture = new RequestCaptureHandler();
        await Chat(capture, "gemma2-9b-it")
            .DoGenerateAsync(ChatTestSupport.Prompt("Hello"), CancellationToken.None);
        Assert.Equal(
            "{\"model\":\"gemma2-9b-it\",\"messages\":[{\"role\":\"user\",\"content\":\"Hello\"}]}",
            capture.Requests[0].Body
        );
        Assert.Equal("api.groq.com", capture.Requests[0].Uri!.Host);
        Assert.Equal("Bearer secret", capture.Requests[0].Headers["Authorization"]);
        Assert.Contains(
            "ai-sdk/groq/" + AiSdkVersion.Version,
            capture.Requests[0].Headers["User-Agent"]
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/groq/src/groq-chat-language-model.test.ts::doStream::should send request body",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Stream_sends_stream_true_without_usage_options()
    {
        var capture = Stream();
        await ChatTestSupport.Read(
            (
                await Chat(capture, "gemma2-9b-it")
                    .DoStreamAsync(ChatTestSupport.Prompt("Hello"), CancellationToken.None)
            )
        );
        Assert.Equal(
            "{\"model\":\"gemma2-9b-it\",\"messages\":[{\"role\":\"user\",\"content\":\"Hello\"}],\"stream\":true}",
            capture.Requests[0].Body
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/groq/src/groq-chat-language-model.test.ts::doGenerate::should pass headers",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Generate_passes_headers()
    {
        var capture = new RequestCaptureHandler();
        var provider = GroqProvider.Create(
            new OpenAICompatibleOptions { ApiKey = "test-api-key" },
            capture
        );
        provider.Options.Headers["Custom-Provider-Header"] = "provider-header-value";
        var options = ChatTestSupport.Prompt();
        options.Headers = new Dictionary<string, string?>
        {
            ["Custom-Request-Header"] = "request-header-value",
        };
        await (
            (OpenAICompatibleLanguageModel)provider.LanguageModel("gemma2-9b-it")
        ).DoGenerateAsync(options, CancellationToken.None);
        Assert.Equal("Bearer test-api-key", capture.Requests[0].Headers["Authorization"]);
        Assert.Equal(
            "provider-header-value",
            capture.Requests[0].Headers["Custom-Provider-Header"]
        );
        Assert.Equal("request-header-value", capture.Requests[0].Headers["Custom-Request-Header"]);
        Assert.Contains(
            "ai-sdk/groq/" + AiSdkVersion.Version,
            capture.Requests[0].Headers["User-Agent"]
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/groq/src/groq-chat-language-model.test.ts::doGenerate > top-level reasoning::should coerce top-level reasoning minimal to low",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Minimal_reasoning_is_sent_as_low()
    {
        var capture = new RequestCaptureHandler();
        var options = ChatTestSupport.Prompt();
        options.Reasoning = "minimal";
        var result = await Chat(capture, "llama-3.3-70b-versatile")
            .DoGenerateAsync(options, CancellationToken.None);
        Assert.Equal("low", ChatTestSupport.Body(capture)["reasoning_effort"]!.GetValue<string>());
        Assert.Contains(result.Warnings, warning =>
            warning.Type == "compatibility"
            && warning.Message.Contains("minimal")
            && warning.Message.Contains("low")
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/groq/src/groq-chat-language-model.test.ts::doGenerate > top-level reasoning::should coerce top-level reasoning xhigh to high",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Xhigh_reasoning_is_sent_as_high()
    {
        var capture = new RequestCaptureHandler();
        var options = ChatTestSupport.Prompt();
        options.Reasoning = "xhigh";
        var result = await Chat(capture, "llama-3.3-70b-versatile")
            .DoGenerateAsync(options, CancellationToken.None);
        Assert.Equal("high", ChatTestSupport.Body(capture)["reasoning_effort"]!.GetValue<string>());
        Assert.Contains(result.Warnings, warning =>
            warning.Type == "compatibility"
            && warning.Message.Contains("xhigh")
            && warning.Message.Contains("high")
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/groq/src/groq-chat-language-model.test.ts::doGenerate > top-level reasoning::should map top-level reasoning none to reasoning_effort for Qwen 3.6",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Qwen_keeps_reasoning_none()
    {
        var capture = new RequestCaptureHandler();
        var options = ChatTestSupport.Prompt();
        options.Reasoning = "none";
        var result = await Chat(capture, "qwen/qwen3.6-27b")
            .DoGenerateAsync(options, CancellationToken.None);
        Assert.Equal("none", ChatTestSupport.Body(capture)["reasoning_effort"]!.GetValue<string>());
        Assert.DoesNotContain(result.Warnings, warning => warning.Message.Contains("none"));
    }

    [Fact]
    [UpstreamTest(
        "packages/groq/src/groq-chat-language-model.test.ts::doGenerate > top-level reasoning::should map top-level reasoning none to the lowest effort for GPT-OSS models",
        Coverage = UpstreamCoverage.Covered,
        Commit = "61a315e3331c0a147294fc1a391feba2631b3fa2"
    )]
    public async Task Gpt_oss_maps_reasoning_none_to_the_lowest_effort()
    {
        var capture = new RequestCaptureHandler();
        var options = ChatTestSupport.Prompt();
        options.Reasoning = "none";
        var result = await Chat(capture, "openai/gpt-oss-120b")
            .DoGenerateAsync(options, CancellationToken.None);
        Assert.Equal("low", ChatTestSupport.Body(capture)["reasoning_effort"]!.GetValue<string>());
        Assert.Contains(result.Warnings, warning =>
            warning.Type == "compatibility"
            && warning.Feature == "reasoning"
            && warning.Message
                == "reasoning \"none\" is not directly supported by this model. mapped to effort \"low\"."
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/groq/src/groq-chat-language-model.test.ts::doGenerate > top-level reasoning::should omit top-level reasoning none for models without reasoning and warn",
        Coverage = UpstreamCoverage.Covered,
        Commit = "61a315e3331c0a147294fc1a391feba2631b3fa2"
    )]
    public async Task Other_models_drop_reasoning_none()
    {
        var capture = new RequestCaptureHandler();
        var options = ChatTestSupport.Prompt();
        options.Reasoning = "none";
        var result = await Chat(capture, "llama-3.3-70b-versatile")
            .DoGenerateAsync(options, CancellationToken.None);
        Assert.Null(ChatTestSupport.Body(capture)["reasoning_effort"]);
        Assert.Contains(result.Warnings, warning =>
            warning.Type == "unsupported"
            && warning.Feature == "reasoning"
            && warning.Message == "reasoning \"none\" is not supported by this model."
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/groq/src/groq-chat-language-model.test.ts::doGenerate::should pass response format information as json_schema when structuredOutputs enabled by default",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Structured_outputs_default_to_json_schema()
    {
        var capture = new RequestCaptureHandler();
        var options = ChatTestSupport.Prompt();
        options.JsonSchema = ChatTestSupport.Json("{\"type\":\"object\"}");
        options.ProviderOptions = ChatTestSupport.Bag("groq", "{\"responseFormat\":\"json\"}");
        await Chat(capture, "llama-3.3-70b-versatile")
            .DoGenerateAsync(options, CancellationToken.None);
        Assert.Equal(
            "json_schema",
            ChatTestSupport.Body(capture)["response_format"]!["type"]!.GetValue<string>()
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/groq/src/groq-chat-language-model.test.ts::doGenerate::should pass response format information as json_object when structuredOutputs explicitly disabled",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Disabling_structured_outputs_sends_json_object()
    {
        var capture = new RequestCaptureHandler();
        var options = ChatTestSupport.Prompt();
        options.JsonSchema = ChatTestSupport.Json("{\"type\":\"object\"}");
        options.ProviderOptions = ChatTestSupport.Bag(
            "groq",
            "{\"responseFormat\":\"json\",\"structuredOutputs\":false}"
        );
        var result = await Chat(capture, "llama-3.3-70b-versatile")
            .DoGenerateAsync(options, CancellationToken.None);
        Assert.Equal(
            "json_object",
            ChatTestSupport.Body(capture)["response_format"]!["type"]!.GetValue<string>()
        );
        Assert.Contains(result.Warnings, warning => warning.Message.Contains("structuredOutputs"));
    }

    private static OpenAICompatibleLanguageModel Chat(RequestCaptureHandler capture, string modelId)
    {
        return (OpenAICompatibleLanguageModel)
            GroqProvider
                .Create(new OpenAICompatibleOptions { ApiKey = "secret" }, capture)
                .LanguageModel(modelId);
    }

    private static RequestCaptureHandler Stream()
    {
        return new RequestCaptureHandler
        {
            MediaType = "text/event-stream",
            ResponseBody = ChatTestSupport.Sse(
                "{\"choices\":[{\"delta\":{\"content\":\"Hi\"},\"finish_reason\":\"stop\"}]}"
            ),
        };
    }
}
