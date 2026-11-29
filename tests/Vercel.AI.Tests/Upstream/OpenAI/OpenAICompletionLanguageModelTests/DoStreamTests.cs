// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.OpenAI;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Tests.Upstream;
using static Vercel.AI.Tests.OpenAICompletionLanguageModelTests.OpenAICompletionSupport;

namespace Vercel.AI.Tests.OpenAICompletionLanguageModelTests;

/// <summary>Port of <c>openai-completion-language-model.test.ts</c> &gt; <c>doStream</c>.</summary>
public sealed class DoStreamTests
{
    private const string Prefix =
        "packages/openai/src/completion/openai-completion-language-model.test.ts::doStream::";

    [Theory]
    [InlineData("missing", FinishReason.Interrupted)]
    [InlineData("unknown_reason", FinishReason.Other)]
    [InlineData("invalid-json", FinishReason.Error)]
    [UpstreamTest(
        Prefix + "handles a stream ending with %s as %s",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Handles_a_stream_ending_with_as(string ending, FinishReason unified)
    {
        var chunks = new List<string>
        {
            "data: "
                + new JsonObject
                {
                    ["id"] = "response-1",
                    ["object"] = "chat.completion.chunk",
                    ["created"] = 1,
                    ["model"] = "test-model",
                    ["choices"] = new JsonArray
                    {
                        new JsonObject
                        {
                            ["index"] = 0,
                            ["text"] = "Partial answer",
                            ["finish_reason"] = null,
                        },
                    },
                }.ToJsonString()
                + "\n\n",
        };
        if (ending == "invalid-json")
        {
            chunks.Add("data: {invalid-json}\n\n");
        }
        else if (ending != "missing")
        {
            chunks.Add(
                "data: "
                    + new JsonObject
                    {
                        ["choices"] = new JsonArray
                        {
                            new JsonObject
                            {
                                ["index"] = 0,
                                ["text"] = "",
                                ["finish_reason"] = ending,
                            },
                        },
                    }.ToJsonString()
                    + "\n\n"
            );
        }

        var capture = new OpenAICapture { ServerSentEvents = string.Concat(chunks) };

        var parts = await OpenAITestSupport.Read(
            await OpenAITestSupport
                .Provider(capture)
                .CompletionModel("gpt-3.5-turbo-instruct")
                .DoStreamAsync(OpenAITestSupport.Hello(), CancellationToken.None)
        );

        Assert.Contains(parts, part => part is TextDeltaStreamPart { Delta: "Partial answer" });
        Assert.Equal(ending == "invalid-json" ? 1 : 0, parts.OfType<ErrorStreamPart>().Count());
        var finish = Assert.Single(parts.OfType<FinishStreamPart>());
        Assert.Equal(unified, finish.FinishReason);
        Assert.Equal(ending == "unknown_reason" ? ending : null, finish.RawFinishReason);
    }

    [Fact]
    [UpstreamTest(Prefix + "should stream text deltas", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_stream_text_deltas()
    {
        string Chunk(string text, string? finish) =>
            "data: {\"id\":\"cmpl-96c64EdfhOw8pjFFgVpLuT8k2MtdT\",\"object\":\"text_completion\",\"created\":1711363440,\"choices\":[{\"text\":\""
            + text
            + "\",\"index\":0,\"logprobs\":"
            + TestLogprobs
            + ",\"finish_reason\":"
            + (finish == null ? "null" : "\"" + finish + "\"")
            + "}],\"model\":\"gpt-3.5-turbo-instruct\"}\n\n";

        var parts = await Stream(
            Chunk("Hello", null)
                + Chunk(", ", null)
                + Chunk("World!", null)
                + Chunk("", "stop")
                    .Replace(
                        "cmpl-96c64EdfhOw8pjFFgVpLuT8k2MtdT",
                        "cmpl-96c3yLQE1TtZCd6n6OILVmzev8M8H",
                        StringComparison.Ordinal
                    )
                    .Replace("1711363440", "1711363310", StringComparison.Ordinal)
                + "data: {\"id\":\"cmpl-96c3yLQE1TtZCd6n6OILVmzev8M8H\",\"object\":\"text_completion\",\"created\":1711363310,\"model\":\"gpt-3.5-turbo-instruct\",\"usage\":{\"prompt_tokens\":10,\"total_tokens\":372,\"completion_tokens\":362},\"choices\":[]}\n\n"
                + "data: [DONE]\n\n"
        );

        Assert.Equal(
            new[]
            {
                "stream-start",
                "response-metadata",
                "text-start",
                "text-delta",
                "text-delta",
                "text-delta",
                "text-end",
                "finish",
            },
            parts.Select(part => part.Type)
        );
        Assert.Empty(Assert.IsType<StreamStartStreamPart>(parts[0]).Warnings);
        var metadata = Assert.IsType<ResponseMetadataStreamPart>(parts[1]);
        Assert.Equal("cmpl-96c64EdfhOw8pjFFgVpLuT8k2MtdT", metadata.Id);
        Assert.Equal("gpt-3.5-turbo-instruct", metadata.ModelId);
        Assert.Equal("2024-03-25T10:44:00.000Z", Timestamp(metadata.Timestamp));
        Assert.Equal("0", Assert.IsType<TextStartStreamPart>(parts[2]).Id);
        Assert.Equal(
            new[] { "Hello", ", ", "World!" },
            parts.OfType<TextDeltaStreamPart>().Select(part => part.Delta)
        );
        Assert.All(parts.OfType<TextDeltaStreamPart>(), part => Assert.Equal("0", part.Id));
        Assert.Equal("0", Assert.IsType<TextEndStreamPart>(parts[6]).Id);
        var finish = Assert.IsType<FinishStreamPart>(parts[7]);
        Assert.Equal(FinishReason.Stop, finish.FinishReason);
        Assert.Equal("stop", finish.RawFinishReason);
        OpenAITestSupport.Equal(
            JsonNode.Parse(finish.ProviderMetadata!.Value.GetRawText()),
            "{\"openai\":{\"logprobs\":" + TestLogprobs + "}}"
        );
        Assert.Equal(
            "input(total=10,noCache=10,cacheRead=,cacheWrite=)|output(total=362,text=362,reasoning=)|raw={\"prompt_tokens\":10,\"total_tokens\":372,\"completion_tokens\":362}",
            UsageSnapshot(finish.Usage)
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should throw an api error when the first stream chunk is an error",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_throw_an_api_error_when_the_first_stream_chunk_is_an_error()
    {
        const string message =
            "The server had an error processing your request. Sorry about that! You can retry your request, or contact us through our help center at help.openai.com if you keep seeing this error.";

        var exception = await Assert.ThrowsAsync<InternalServerException>(() =>
            Stream(
                "data: {\"error\":{\"message\":\""
                    + message
                    + "\",\"type\":\"server_error\",\"param\":null,\"code\":null}}\n\ndata: [DONE]\n\n"
            )
        );

        Assert.Equal(message, exception.Message);
        Assert.Equal(500, exception.StatusCode);
        Assert.True(ProviderHttp.IsRetryable(exception.StatusCode));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should forward error stream parts after output has started",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_forward_error_stream_parts_after_output_has_started()
    {
        var parts = await Stream(
            "data: {\"id\":\"cmpl-error-after-output\",\"object\":\"text_completion\",\"created\":1711363440,\"choices\":[{\"text\":\"Hello\",\"index\":0,\"logprobs\":null,\"finish_reason\":null}],\"model\":\"gpt-3.5-turbo-instruct\"}\n\n"
                + "data: {\"error\":{\"message\":\"stream failed after output\",\"type\":\"server_error\",\"param\":null,\"code\":null}}\n\n"
                + "data: [DONE]\n\n"
        );

        Assert.Equal(
            new[]
            {
                "stream-start",
                "response-metadata",
                "text-start",
                "text-delta",
                "error",
                "text-end",
                "finish",
            },
            parts.Select(part => part.Type)
        );
        var metadata = Assert.IsType<ResponseMetadataStreamPart>(parts[1]);
        Assert.Equal("cmpl-error-after-output", metadata.Id);
        Assert.Equal("gpt-3.5-turbo-instruct", metadata.ModelId);
        Assert.Equal("2024-03-25T10:44:00.000Z", Timestamp(metadata.Timestamp));
        Assert.Equal("Hello", Assert.IsType<TextDeltaStreamPart>(parts[3]).Delta);
        var error = Assert.IsType<ErrorStreamPart>(parts[4]).Error!;
        Assert.Equal("stream failed after output", error.Message);
        Assert.Equal("server_error", error.Type);
        Assert.Null(error.Code);
        Assert.Equal(500, error.StatusCode);
        Assert.True(error.IsRetryable);
        OpenAITestSupport.Equal(
            JsonNode.Parse(System.Text.Json.JsonSerializer.Serialize(error.Data)),
            "{\"message\":\"stream failed after output\",\"type\":\"server_error\",\"param\":null,\"code\":null}"
        );
        AssertErrorFinish(parts[6]);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should handle unparsable stream parts",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_handle_unparsable_stream_parts()
    {
        var parts = await Stream("data: {unparsable}\n\ndata: [DONE]\n\n");

        Assert.Equal(new[] { "stream-start", "error", "finish" }, parts.Select(part => part.Type));
        Assert.Empty(Assert.IsType<StreamStartStreamPart>(parts[0]).Warnings);
        var exception = Assert.IsType<JsonParseException>(
            Assert.IsType<ErrorStreamPart>(parts[1]).Exception
        );
        Assert.Equal("{unparsable}", exception.Text);
        Assert.StartsWith("JSON parsing failed: Text: {unparsable}.", exception.Message);
        Assert.Contains("Error message:", exception.Message);
        AssertErrorFinish(parts[2]);
    }

    [Fact]
    [UpstreamTest(Prefix + "should send request body", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_send_request_body()
    {
        var capture = new OpenAICapture
        {
            ServerSentEvents = ChunksFixture("openai-completion-text"),
        };

        var result = await OpenAITestSupport
            .Provider(capture)
            .CompletionModel(ModelId)
            .DoStreamAsync(OpenAITestSupport.Hello(), CancellationToken.None);

        OpenAITestSupport.Equal(
            JsonNode.Parse(result.Request!.Body!.Value.GetRawText()),
            "{\"model\":\"gpt-3.5-turbo-instruct\","
                + PromptAndStop
                + ",\"stream\":true,\"stream_options\":{\"include_usage\":true}}"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should expose the raw response headers",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_expose_the_raw_response_headers()
    {
        var handler = new SseStreamHandler(
            new[]
            {
                "data: {\"id\":\"cmpl-96c3yLQE1TtZCd6n6OILVmzev8M8H\",\"object\":\"text_completion\",\"created\":1711363310,\"choices\":[{\"text\":\"\",\"index\":0,\"logprobs\":null,\"finish_reason\":\"stop\"}],\"model\":\"gpt-3.5-turbo-instruct\"}\n\n",
                "data: {\"id\":\"cmpl-96c3yLQE1TtZCd6n6OILVmzev8M8H\",\"object\":\"text_completion\",\"created\":1711363310,\"model\":\"gpt-3.5-turbo-instruct\",\"usage\":{\"prompt_tokens\":10,\"total_tokens\":372,\"completion_tokens\":362},\"choices\":[]}\n\n",
                "data: [DONE]\n\n",
            },
            new Dictionary<string, string> { ["test-header"] = "test-value" }
        );
        var provider = OpenAIProvider.Create(
            new OpenAIOptions { ApiKey = "test-api-key" },
            handler
        );

        var result = await provider
            .CompletionModel(ModelId)
            .DoStreamAsync(OpenAITestSupport.Hello(), CancellationToken.None);

        SseStreamHandler.AssertDefaultHeaders(result.Response!.Headers);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should pass the model and the prompt",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_pass_the_model_and_the_prompt()
    {
        var capture = new OpenAICapture
        {
            ServerSentEvents = ChunksFixture("openai-completion-text"),
        };

        await OpenAITestSupport.Read(
            await OpenAITestSupport
                .Provider(capture)
                .CompletionModel(ModelId)
                .DoStreamAsync(OpenAITestSupport.Hello(), CancellationToken.None)
        );

        OpenAITestSupport.Equal(
            JsonNode.Parse(capture.Body),
            "{\"model\":\"gpt-3.5-turbo-instruct\","
                + PromptAndStop
                + ",\"stream\":true,\"stream_options\":{\"include_usage\":true}}"
        );
    }

    [Fact]
    [UpstreamTest(Prefix + "should pass headers", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_pass_headers()
    {
        var capture = new OpenAICapture
        {
            ServerSentEvents = ChunksFixture("openai-completion-text"),
        };

        await OpenAITestSupport.Read(
            await StandardProvider(capture)
                .CompletionModel(ModelId)
                .DoStreamAsync(CallWithRequestHeader(), CancellationToken.None)
        );

        AssertHeaders(capture);
        Assert.Contains(
            OpenAIProvider.UserAgentSuffix,
            OpenAITestSupport.Header(capture, "user-agent"),
            StringComparison.Ordinal
        );
    }
}
