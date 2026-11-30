// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream;
using static Vercel.AI.Tests.OpenAICompletionLanguageModelTests.OpenAICompletionSupport;

namespace Vercel.AI.Tests.OpenAICompletionLanguageModelTests;

/// <summary>Port of <c>openai-completion-language-model.test.ts</c> &gt; <c>doGenerate</c>.</summary>
public sealed class DoGenerateTests
{
    private const string Prefix =
        "packages/openai/src/completion/openai-completion-language-model.test.ts::doGenerate::";

    private const string Stop =
        "{\"choices\":[{\"text\":\"\",\"index\":0,\"finish_reason\":\"stop\"}],\"usage\":{\"prompt_tokens\":4,\"total_tokens\":34,\"completion_tokens\":30}}";

    [Fact]
    [UpstreamTest(Prefix + "should extract text response", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_extract_text_response()
    {
        var result = await Generate(
            "{\"id\":\"cmpl-96cAM1v77r4jXa4qb2NSmRREV5oWB\",\"object\":\"text_completion\",\"created\":1711363706,\"model\":\"gpt-3.5-turbo-instruct\",\"choices\":[{\"text\":\"Hello, World!\",\"index\":0,\"finish_reason\":\"stop\"}],\"usage\":{\"prompt_tokens\":4,\"total_tokens\":34,\"completion_tokens\":30}}"
        );

        var text = Assert.IsType<GeneratedText>(Assert.Single(result.Content));
        Assert.Equal("Hello, World!", text.Text);
    }

    [Fact]
    [UpstreamTest(Prefix + "should extract usage", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_extract_usage()
    {
        var result = await Generate(
            "{\"id\":\"cmpl-96cAM1v77r4jXa4qb2NSmRREV5oWB\",\"object\":\"text_completion\",\"created\":1711363706,\"model\":\"gpt-3.5-turbo-instruct\",\"choices\":[{\"text\":\"\",\"index\":0,\"finish_reason\":\"stop\"}],\"usage\":{\"prompt_tokens\":20,\"total_tokens\":25,\"completion_tokens\":5}}"
        );

        Assert.Equal(
            "input(total=20,noCache=20,cacheRead=,cacheWrite=)|output(total=5,text=5,reasoning=)|raw={\"prompt_tokens\":20,\"total_tokens\":25,\"completion_tokens\":5}",
            UsageSnapshot(result.Usage)
        );
    }

    [Fact]
    [UpstreamTest(Prefix + "should send request body", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_send_request_body()
    {
        var result = await Generate(Fixture("openai-completion-text.json"));

        OpenAITestSupport.Equal(
            JsonNode.Parse(result.Request!.Body!.Value.GetRawText()),
            "{\"model\":\"gpt-3.5-turbo-instruct\"," + PromptAndStop + "}"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should send additional response information",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_send_additional_response_information()
    {
        var result = await Generate(
            "{\"id\":\"test-id\",\"object\":\"text_completion\",\"created\":123,\"model\":\"test-model\",\"choices\":[{\"text\":\"\",\"index\":0,\"finish_reason\":\"stop\"}],\"usage\":{\"prompt_tokens\":4,\"total_tokens\":34,\"completion_tokens\":30}}"
        );

        Assert.Equal("test-id", result.ResponseId);
        Assert.Equal(DateTimeOffset.FromUnixTimeSeconds(123), result.ResponseTimestamp);
        Assert.Equal("test-model", result.ResponseModelId);
    }

    [Fact]
    [UpstreamTest(Prefix + "should extract logprobs", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_extract_logprobs()
    {
        var call = OpenAITestSupport.Hello();
        call.ProviderOptions = OpenAITestSupport.OpenAIOptionsJson("{\"logprobs\":1}");

        var result = await Generate(
            "{\"id\":\"cmpl-96cAM1v77r4jXa4qb2NSmRREV5oWB\",\"object\":\"text_completion\",\"created\":1711363706,\"model\":\"gpt-3.5-turbo-instruct\",\"choices\":[{\"text\":\"\",\"index\":0,\"logprobs\":"
                + TestLogprobs
                + ",\"finish_reason\":\"stop\"}],\"usage\":{\"prompt_tokens\":4,\"total_tokens\":34,\"completion_tokens\":30}}",
            "gpt-3.5-turbo",
            call
        );

        OpenAITestSupport.Equal(
            JsonNode.Parse(
                result
                    .ProviderMetadata!.Value.GetProperty("openai")
                    .GetProperty("logprobs")
                    .GetRawText()
            ),
            TestLogprobs
        );
    }

    [Fact]
    [UpstreamTest(Prefix + "should extract finish reason", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_extract_finish_reason()
    {
        var result = await Generate(Stop);

        Assert.Equal(FinishReason.Stop, result.FinishReason);
        Assert.Equal("stop", result.RawFinishReason);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should support unknown finish reason",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_support_unknown_finish_reason()
    {
        var result = await Generate(Stop.Replace("\"stop\"", "\"eos\"", StringComparison.Ordinal));

        Assert.Equal(FinishReason.Other, result.FinishReason);
        Assert.Equal("eos", result.RawFinishReason);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should expose the raw response headers",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_expose_the_raw_response_headers()
    {
        var json =
            "{\"id\":\"cmpl-96cAM1v77r4jXa4qb2NSmRREV5oWB\",\"object\":\"text_completion\",\"created\":1711363706,\"model\":\"gpt-3.5-turbo-instruct\",\"choices\":[{\"text\":\"\",\"index\":0,\"finish_reason\":\"stop\"}],\"usage\":{\"prompt_tokens\":4,\"total_tokens\":34,\"completion_tokens\":30}}";
        var capture = new OpenAICapture { ResponseBytes = Encoding.UTF8.GetBytes(json) };
        capture.ResponseHeaders["test-header"] = "test-value";

        var result = await OpenAITestSupport
            .Provider(capture)
            .CompletionModel(ModelId)
            .DoGenerateAsync(OpenAITestSupport.Hello(), CancellationToken.None);

        Assert.Equal(
            new Dictionary<string, string>
            {
                ["content-length"] = "250",
                ["content-type"] = "application/json",
                ["test-header"] = "test-value",
            },
            result.ResponseHeaders.ToDictionary(
                pair => pair.Key.ToLowerInvariant(),
                pair => pair.Value
            )
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should pass the model and the prompt",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_pass_the_model_and_the_prompt()
    {
        var capture = new OpenAICapture { ResponseJson = Fixture("openai-completion-text.json") };

        await OpenAITestSupport
            .Provider(capture)
            .CompletionModel(ModelId)
            .DoGenerateAsync(OpenAITestSupport.Hello(), CancellationToken.None);

        OpenAITestSupport.Equal(
            JsonNode.Parse(capture.Body),
            "{\"model\":\"gpt-3.5-turbo-instruct\"," + PromptAndStop + "}"
        );
    }

    [Fact]
    [UpstreamTest(Prefix + "should pass headers", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_pass_headers()
    {
        var capture = new OpenAICapture { ResponseJson = Fixture("openai-completion-text.json") };

        await StandardProvider(capture)
            .CompletionModel(ModelId)
            .DoGenerateAsync(CallWithRequestHeader(), CancellationToken.None);

        AssertHeaders(capture);
    }
}
