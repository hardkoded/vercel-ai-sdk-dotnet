// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Tests.Upstream;

namespace Vercel.AI.Tests.OpenAIChatLanguageModelTests;

public sealed partial class DoStreamTests
{
    private const string TextAndUsagePrefix =
        "packages/openai/src/chat/openai-chat-language-model.test.ts::doStream::";

    private static string TextChunk(string choices) =>
        OpenAIChatStreamSnapshot.TextHead + "\"choices\":" + choices + "}";

    private static string[] FixtureChunks(string name) =>
        File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", name))
            .Where(line => line.Trim().Length > 0)
            .ToArray();

    private static string TestLogprobs =>
        File.ReadAllText(
            Path.Combine(AppContext.BaseDirectory, "Fixtures", "openai-chat-test-logprobs.json")
        );

    [Fact]
    [UpstreamTest(
        TextAndUsagePrefix + "should stream text deltas",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_stream_text_deltas()
    {
        var logprobs = TestLogprobs;
        var (parts, _) = await OpenAIChatStreamSnapshot.Run(
            new[]
            {
                TextChunk(
                    "[{\"index\":0,\"delta\":{\"role\":\"assistant\",\"content\":\"\"},\"finish_reason\":null}]"
                ),
                TextChunk(
                    "[{\"index\":1,\"delta\":{\"content\":\"Hello\"},\"finish_reason\":null}]"
                ),
                TextChunk("[{\"index\":1,\"delta\":{\"content\":\", \"},\"finish_reason\":null}]"),
                TextChunk(
                    "[{\"index\":1,\"delta\":{\"content\":\"World!\"},\"finish_reason\":null}]"
                ),
                TextChunk(
                    "[{\"index\":0,\"delta\":{},\"finish_reason\":\"stop\",\"logprobs\":{\"content\":"
                        + logprobs
                        + "}}]"
                ),
                "{\"id\":\"chatcmpl-96aZqmeDpA9IPD6tACY8djkMsJCMP\",\"object\":\"chat.completion.chunk\",\"created\":1702657020,\"model\":\"gpt-3.5-turbo-0613\",\"system_fingerprint\":\"fp_3bc1b5746c\",\"choices\":[],\"usage\":{\"prompt_tokens\":17,\"total_tokens\":244,\"completion_tokens\":227}}",
            }
        );

        var lines = OpenAIChatStreamSnapshot.Describe(parts);
        var finish = Assert.IsType<FinishStreamPart>(parts[^1]);
        JsonAssert.Equal(
            finish.ProviderMetadata!.Value,
            "{\"openai\":{\"logprobs\":" + logprobs + "}}"
        );
        lines[^1] = lines[^1].Replace(finish.ProviderMetadata!.Value.GetRawText(), "<logprobs>");
        Assert.Equal(
            new[]
            {
                "stream-start:warnings=0",
                "response-metadata:chatcmpl-96aZqmeDpA9IPD6tACY8djkMsJCMP|gpt-3.5-turbo-0613|2023-12-15T16:17:00.000Z",
                "text-start:0",
                "text-delta:0:",
                "text-delta:0:Hello",
                "text-delta:0:, ",
                "text-delta:0:World!",
                "text-end:0",
                "finish:Stop|raw=stop|metadata=<logprobs>|input(total=17,noCache=17,cacheRead=0,cacheWrite=)|output(total=227,text=227,reasoning=0)|raw={\"prompt_tokens\":17,\"total_tokens\":244,\"completion_tokens\":227}",
            },
            lines
        );
    }

    [Fact]
    [UpstreamTest(
        TextAndUsagePrefix + "should forward error stream parts after output has started",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_forward_error_stream_parts_after_output_has_started()
    {
        var (parts, _) = await OpenAIChatStreamSnapshot.Run(
            new[]
            {
                "{\"id\":\"chatcmpl-error-after-output\",\"object\":\"chat.completion.chunk\",\"created\":1702657020,\"model\":\"gpt-3.5-turbo-0613\",\"system_fingerprint\":null,\"choices\":[{\"index\":0,\"delta\":{\"role\":\"assistant\",\"content\":\"Hello\"},\"finish_reason\":null}]}",
                "{\"error\":{\"message\":\"stream failed after output\",\"type\":\"server_error\",\"param\":null,\"code\":null}}",
            }
        );

        Assert.Equal(
            new[]
            {
                "stream-start:warnings=0",
                "response-metadata:chatcmpl-error-after-output|gpt-3.5-turbo-0613|2023-12-15T16:17:00.000Z",
                "text-start:0",
                "text-delta:0:Hello",
                "error:stream failed after output|type=server_error|code=|status=500|retryable=True|data={\"message\":\"stream failed after output\",\"type\":\"server_error\",\"param\":null,\"code\":null}",
                "text-end:0",
                "finish:Error|raw=|metadata={\"openai\":{}}|input(total=,noCache=,cacheRead=,cacheWrite=)|output(total=,text=,reasoning=)|raw=",
            },
            OpenAIChatStreamSnapshot.Describe(parts)
        );
    }

    [Fact]
    [UpstreamTest(
        TextAndUsagePrefix + "should handle unparsable stream parts",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_handle_unparsable_stream_parts()
    {
        var (parts, _) = await OpenAIChatStreamSnapshot.Run(new[] { "{unparsable}" });

        Assert.Equal(3, parts.Count);
        Assert.Empty(Assert.IsType<StreamStartStreamPart>(parts[0]).Warnings);
        var error = Assert.IsType<ErrorStreamPart>(parts[1]);
        var exception = Assert.IsType<JsonParseException>(error.Exception);
        Assert.Equal("{unparsable}", exception.Text);
        Assert.StartsWith("JSON parsing failed: Text: {unparsable}.", exception.Message);
        Assert.Contains("Error message:", exception.Message);
        Assert.Equal(
            "finish:Error|raw=|metadata={\"openai\":{}}|input(total=,noCache=,cacheRead=,cacheWrite=)|output(total=,text=,reasoning=)|raw=",
            OpenAIChatStreamSnapshot.Describe(parts[2])
        );
    }

    [Fact]
    [UpstreamTest(TextAndUsagePrefix + "should pass headers", Coverage = UpstreamCoverage.Covered)]
    public async Task Should_pass_headers()
    {
        var capture = new OpenAICapture
        {
            ServerSentEvents =
                string.Concat(
                    FixtureChunks("openai-chat-text.chunks.txt")
                        .Select(line => "data: " + line + "\n\n")
                ) + "data: [DONE]\n\n",
        };
        var provider = OpenAITestSupport.Provider(capture, options =>
        {
            options.Organization = "test-organization";
            options.Project = "test-project";
            options.Headers["Custom-Provider-Header"] = "provider-header-value";
        });
        var call = OpenAITestSupport.Hello();
        call.Headers = new Dictionary<string, string?>
        {
            ["Custom-Request-Header"] = "request-header-value",
        };

        await OpenAITestSupport.Read(
            await provider.ChatModel("gpt-3.5-turbo").DoStreamAsync(call, CancellationToken.None)
        );

        OpenAITestSupport.AssertStandardHeaders(capture);
    }

    [Fact]
    [UpstreamTest(
        TextAndUsagePrefix
            + "should return accepted_prediction_tokens and rejected_prediction_tokens in providerMetadata",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_return_accepted_prediction_tokens_and_rejected_prediction_tokens_in_providerMetadata()
    {
        var (parts, capture) = await OpenAIChatStreamSnapshot.Run(
            new[]
            {
                TextChunk(
                    "[{\"index\":0,\"delta\":{\"role\":\"assistant\",\"content\":\"\"},\"finish_reason\":null}]"
                ),
                TextChunk(
                    "[{\"index\":0,\"delta\":{},\"finish_reason\":\"stop\",\"logprobs\":null}]"
                ),
                "{\"id\":\"chatcmpl-96aZqmeDpA9IPD6tACY8djkMsJCMP\",\"object\":\"chat.completion.chunk\",\"created\":1702657020,\"model\":\"gpt-3.5-turbo-0613\",\"system_fingerprint\":\"fp_3bc1b5746c\",\"choices\":[],\"usage\":{\"prompt_tokens\":15,\"completion_tokens\":20,\"total_tokens\":35,\"completion_tokens_details\":{\"accepted_prediction_tokens\":123,\"rejected_prediction_tokens\":456}}}",
            }
        );

        OpenAITestSupport.Equal(
            System.Text.Json.Nodes.JsonNode.Parse(capture.Body),
            "{\"stream\":true,\"stream_options\":{\"include_usage\":true},\"model\":\"gpt-3.5-turbo\",\"messages\":[{\"role\":\"user\",\"content\":\"Hello\"}]}"
        );
        Assert.Equal(
            "finish:Stop|raw=stop|metadata={\"openai\":{\"acceptedPredictionTokens\":123,\"rejectedPredictionTokens\":456}}|input(total=15,noCache=15,cacheRead=0,cacheWrite=)|output(total=20,text=20,reasoning=0)|raw={\"prompt_tokens\":15,\"completion_tokens\":20,\"total_tokens\":35,\"completion_tokens_details\":{\"accepted_prediction_tokens\":123,\"rejected_prediction_tokens\":456}}",
            OpenAIChatStreamSnapshot.Describe(parts[^1])
        );
    }

    [Fact]
    [UpstreamTest(
        TextAndUsagePrefix + "should set .modelId for model-router request",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_set_modelId_for_model_router_request()
    {
        var (parts, _) = await OpenAIChatStreamSnapshot.Run(
            FixtureChunks("openai-chat-azure-model-router.1.chunks.txt"),
            "test-azure-model-router"
        );

        var lines = OpenAIChatStreamSnapshot.Describe(parts);
        Assert.Equal(
            new[]
            {
                "stream-start:warnings=0",
                "response-metadata:chatcmpl-CYPS1lijGoK8gd9lYzY3r9Sx50nbt|gpt-5-nano-2025-08-07|2025-11-05T04:30:21.000Z",
                "text-start:0",
                "text-delta:0:",
                "text-delta:0:Capital",
                "text-delta:0: of",
                "text-delta:0: Denmark",
                "text-delta:0:.",
                "text-end:0",
            },
            lines.Take(lines.Length - 1)
        );
        var finish = Assert.IsType<FinishStreamPart>(parts[^1]);
        Assert.Equal(FinishReason.Stop, finish.FinishReason);
        Assert.Equal("stop", finish.RawFinishReason);
        Assert.Equal(
            "{\"openai\":{\"acceptedPredictionTokens\":0,\"rejectedPredictionTokens\":0}}",
            finish.ProviderMetadata!.Value.GetRawText()
        );
        Assert.Equal(15, finish.Usage.InputTokens);
        Assert.Equal(15, finish.Usage.NoCacheInputTokens);
        Assert.Equal(0, finish.Usage.CacheReadTokens);
        Assert.Null(finish.Usage.CacheWriteTokens);
        Assert.Equal(78, finish.Usage.OutputTokens);
        Assert.Equal(14, finish.Usage.TextTokens);
        Assert.Equal(64, finish.Usage.ReasoningTokens);
        JsonAssert.Equal(
            finish.Usage.Raw!.Value,
            "{\"completion_tokens\":78,\"completion_tokens_details\":{\"accepted_prediction_tokens\":0,\"reasoning_tokens\":64,\"rejected_prediction_tokens\":0},\"prompt_tokens\":15,\"prompt_tokens_details\":{\"cached_tokens\":0},\"total_tokens\":93}"
        );
    }
}
