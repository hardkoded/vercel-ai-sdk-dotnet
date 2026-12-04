// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Subquadratic;
using static Vercel.AI.Tests.Upstream.Subquadratic.SubquadraticChatLanguageModel.SubquadraticChatLanguageModelSupport;
using SubquadraticChatLanguageModelType = Vercel.AI.Subquadratic.SubquadraticChatLanguageModel;
using SubquadraticProviderType = Vercel.AI.Subquadratic.SubquadraticProvider;

namespace Vercel.AI.Tests.Upstream.Subquadratic.SubquadraticChatLanguageModel;

/// <summary>Port of <c>subquadratic-chat-language-model.test.ts</c> &gt; <c>response</c>.</summary>
public sealed class ResponseTests
{
    private const string Prefix =
        "packages/subquadratic/src/subquadratic-chat-language-model.test.ts::response::";
    private const string Commit = "5af5999435bfe5fbfc84931e92533c67854df99e";

    public static TheoryData<string> EncryptedStreams =>
        new() { "in one chunk", "split across chunks" };

    [Fact]
    [UpstreamTest(
        Prefix + "returns content, reasoning, and usage from a generate response",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Returns_content_reasoning_and_usage_from_a_generate_response()
    {
        var result = await CreateModel().Model.DoGenerateAsync(Options(), CancellationToken.None);
        Assert.Collection(
            result.Content,
            part =>
            {
                var reasoning = Assert.IsType<GeneratedReasoning>(part);
                Assert.Equal("17*23 = 391.", reasoning.Text);
                Assert.Null(reasoning.ProviderMetadata);
            },
            part => Assert.Equal("391", Assert.IsType<GeneratedText>(part).Text)
        );
        Assert.Equal(FinishReason.Stop, result.FinishReason);
        Assert.Equal(114, result.Usage.InputTokens);
        Assert.Equal(114, result.Usage.NoCacheInputTokens);
        Assert.Equal(0, result.Usage.CacheReadTokens);
        Assert.Null(result.Usage.CacheWriteTokens);
        Assert.Equal(10, result.Usage.OutputTokens);
        Assert.Equal(7, result.Usage.ReasoningTokens);
        JsonAssert.Equal(result.Usage.Raw!.Value, ChatFixture()["usage"]!.ToJsonString());
    }

    [Fact]
    [UpstreamTest(
        Prefix + "counts cached tokens as part of the prompt tokens",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Counts_cached_tokens_as_part_of_the_prompt_tokens()
    {
        var body = ChatFixture();
        body["usage"] = new JsonObject
        {
            ["prompt_tokens"] = 7242,
            ["completion_tokens"] = 25,
            ["total_tokens"] = 7267,
            ["prompt_tokens_details"] = new JsonObject { ["cached_tokens"] = 7168 },
            ["completion_tokens_details"] = new JsonObject { ["reasoning_tokens"] = 22 },
        };
        var result = await CreateModel(body.ToJsonString())
            .Model.DoGenerateAsync(Options(), CancellationToken.None);
        Assert.Equal(7242, result.Usage.InputTokens);
        Assert.Equal(74, result.Usage.NoCacheInputTokens);
        Assert.Equal(7168, result.Usage.CacheReadTokens);
        Assert.Equal(25, result.Usage.OutputTokens);
        Assert.Equal(22, result.Usage.ReasoningTokens);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "streams reasoning, text, and usage and requests stream usage",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Streams_reasoning_text_and_usage_and_requests_stream_usage()
    {
        var (model, capture) = CreateModel(StreamFixture(), "text/event-stream");
        var parts = await ChatTestSupport.Read(
            await model.DoStreamAsync(Options(), CancellationToken.None)
        );
        var body = ChatTestSupport.Body(capture);
        Assert.True(body["stream"]!.GetValue<bool>());
        Assert.True(body["stream_options"]!["include_usage"]!.GetValue<bool>());
        Assert.Equal(
            new[] { "reasoning-delta:17*23 = 391.", "text-delta:391" },
            parts
                .Select(part =>
                    part switch
                    {
                        ReasoningDeltaStreamPart delta => "reasoning-delta:" + delta.Delta,
                        TextDeltaStreamPart delta => "text-delta:" + delta.Delta,
                        _ => null,
                    }
                )
                .Where(entry => entry != null)
                .ToArray()
        );
        var finish = parts.OfType<FinishStreamPart>().Single();
        Assert.Equal(FinishReason.Stop, finish.FinishReason);
        Assert.Equal(113, finish.Usage.InputTokens);
        Assert.Equal(113, finish.Usage.NoCacheInputTokens);
        Assert.Equal(0, finish.Usage.CacheReadTokens);
        Assert.Equal(10, finish.Usage.OutputTokens);
        Assert.Equal(7, finish.Usage.ReasoningTokens);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "returns an encrypted reasoning trace as provider metadata",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Returns_an_encrypted_reasoning_trace_as_provider_metadata()
    {
        var fixture = EncryptedChatFixture();
        var result = await CreateModel(fixture.ToJsonString())
            .Model.DoGenerateAsync(Options(), CancellationToken.None);
        Assert.Collection(
            result.Content,
            part =>
            {
                var reasoning = Assert.IsType<GeneratedReasoning>(part);
                Assert.Equal(string.Empty, reasoning.Text);
                JsonAssert.Equal(
                    reasoning.ProviderMetadata!.Value,
                    new JsonObject
                    {
                        ["subquadratic"] = new JsonObject
                        {
                            ["encryptedContent"] = fixture["choices"]![0]!["message"]![
                                "reasoning"
                            ]!.DeepClone(),
                        },
                    }.ToJsonString()
                );
            },
            part => Assert.Equal("391", Assert.IsType<GeneratedText>(part).Text)
        );
        Assert.Equal(10, result.Usage.OutputTokens);
        Assert.Equal(3, result.Usage.OutputTokens - result.Usage.ReasoningTokens);
        Assert.Equal(7, result.Usage.ReasoningTokens);
    }

    [Theory]
    [MemberData(nameof(EncryptedStreams))]
    [UpstreamTest(
        Prefix + "streams an encrypted reasoning trace %s as provider metadata",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Streams_an_encrypted_reasoning_trace_as_provider_metadata(string layout)
    {
        var fixture = EncryptedStreamFixture();
        var trace = Regex.Match(fixture, "\"reasoning\":\"(rt1\\.[^\"]+)\"").Groups[1].Value;
        var body = fixture;
        var reasoningChunks = 1;
        if (layout == "split across chunks")
        {
            reasoningChunks = 2;
            body = fixture.Replace(
                "\"delta\":{\"content\":\"391\",\"reasoning\":\""
                    + trace
                    + "\"},\"finish_reason\":\"stop\"",
                "\"delta\":{\"reasoning\":\""
                    + trace.Substring(0, 9)
                    + "\"},\"finish_reason\":null,\"logprobs\":null}]}\n\ndata: {\"id\":\"chatcmpl-split\",\"object\":\"chat.completion.chunk\",\"created\":1796072231,\"model\":\"subq-savant-1.4\",\"choices\":[{\"index\":0,\"delta\":{\"content\":\"391\",\"reasoning\":\""
                    + trace.Substring(9)
                    + "\"},\"finish_reason\":\"stop\""
            );
        }

        Assert.Equal(reasoningChunks, Regex.Matches(body, "\"reasoning\":\"").Count);
        var (model, _) = CreateModel(body, "text/event-stream");
        var parts = await ChatTestSupport.Read(
            await model.DoStreamAsync(Options(), CancellationToken.None)
        );

        var reasoning = parts
            .Where(part => part.Type.StartsWith("reasoning", StringComparison.Ordinal))
            .ToList();
        Assert.Equal(2, reasoning.Count);
        Assert.Equal("reasoning-0", Assert.IsType<ReasoningStartStreamPart>(reasoning[0]).Id);
        var end = Assert.IsType<ReasoningEndStreamPart>(reasoning[1]);
        Assert.Equal("reasoning-0", end.Id);
        JsonAssert.Equal(
            end.ProviderMetadata!.Value,
            new JsonObject
            {
                ["subquadratic"] = new JsonObject { ["encryptedContent"] = trace },
            }.ToJsonString()
        );
        Assert.Equal(
            new[] { "391" },
            parts.OfType<TextDeltaStreamPart>().Select(part => part.Delta).ToArray()
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "sends an encrypted reasoning trace back as reasoning_content",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Sends_an_encrypted_reasoning_trace_back_as_reasoning_content()
    {
        var encryptedContent = EncryptedChatFixture()["choices"]![0]!["message"]![
            "reasoning"
        ]!.GetValue<string>();
        var prepared = await Prepare(
            prompt:
            [
                .. SubquadraticChatLanguageModelSupport.Prompt,
                new AssistantModelMessage([
                    new AssistantReasoningPart(
                        string.Empty,
                        ChatTestSupport.Bag(
                            "subquadratic",
                            new JsonObject
                            {
                                ["encryptedContent"] = encryptedContent,
                            }.ToJsonString()
                        )
                    ),
                    new AssistantTextPart("391"),
                ]),
                new UserModelMessage("And 17*24?"),
            ]
        );
        JsonAssert.Equal(
            prepared.Body["messages"]![1],
            new JsonObject
            {
                ["role"] = "assistant",
                ["content"] = "391",
                ["reasoning_content"] = encryptedContent,
            }.ToJsonString()
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "restores the endpoint, authentication, and request transforms across workflow serialization",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Restores_the_endpoint_authentication_and_request_transforms_across_workflow_serialization()
    {
        var (model, _) = CreateModel();
        var serialized = Assert.IsType<SubquadraticChatLanguageModelType>(model).Serialize();
        Assert.False(serialized.Config.ContainsKey("fetch"));
        Assert.False(serialized.Config.ContainsKey("httpClient"));
        var capture = new RequestCaptureHandler { ResponseBody = ChatFixture().ToJsonString() };
        var restored = SubquadraticChatLanguageModelType.Deserialize(
            serialized,
            new HttpClient(capture)
        );

        var result = await restored.DoGenerateAsync(
            Options(options =>
            {
                options.Temperature = 0.2;
                options.Reasoning = "medium";
            }),
            CancellationToken.None
        );

        Assert.Equal("subquadratic.chat", restored.Provider);
        Assert.Equal("subq-savant-1.4", restored.ModelId);
        var request = Assert.Single(capture.Requests);
        Assert.Equal("https://api.subq.ai/v1/chat/completions", request.Uri!.AbsoluteUri);
        Assert.Equal("Bearer test-key", request.Headers["Authorization"]);
        var body = ChatTestSupport.Body(capture);
        Assert.False(body.ContainsKey("temperature"));
        Assert.Equal("high", body["reasoning_effort"]!.GetValue<string>());
        Assert.Equal(114, result.Usage.InputTokens);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "surfaces OpenAI-style error messages",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Surfaces_OpenAI_style_error_messages()
    {
        var capture = new RequestCaptureHandler
        {
            Status = HttpStatusCode.BadRequest,
            ResponseBody = new JsonObject
            {
                ["error"] = new JsonObject
                {
                    ["message"] = "'temperature' must be 1.",
                    ["type"] = "invalid_request_error",
                    ["code"] = "unsupported_value",
                    ["param"] = "temperature",
                },
            }.ToJsonString(),
        };
        var model = SubquadraticProviderType
            .Create(new OpenAICompatibleOptions { ApiKey = "test-key" }, capture)
            .LanguageModel("subq-savant-1.4");
        var exception = await Assert.ThrowsAnyAsync<ApiException>(() =>
            model.DoGenerateAsync(Options(), CancellationToken.None)
        );
        Assert.Equal("'temperature' must be 1.", exception.Message);
        Assert.Equal(400, exception.StatusCode);
    }
}
