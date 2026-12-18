// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.OpenAI;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream;
using static Vercel.AI.Tests.OpenAIResponsesTestSupport;

namespace Vercel.AI.Tests.OpenAIResponsesLanguageModelTests;

/// <summary>Port of <c>openai-responses-language-model.test.ts</c> &gt; <c>OpenAIResponsesLanguageModel &gt; doGenerate &gt; basic text response</c>.</summary>
public sealed class DoGenerateBasicTextResponseTests
{
    private const string PrewarmResponse = """
        {
          "id": "resp_prewarm",
          "object": "response",
          "created_at": 1741257730,
          "status": "completed",
          "error": null,
          "incomplete_details": null,
          "model": "gpt-6.1-sol",
          "output": [],
          "usage": {
            "input_tokens": 2048,
            "input_tokens_details": {
              "cached_tokens": 0,
              "cache_write_tokens": 2048,
              "cache_write_tokens_details": { "ttl_30m_tokens": 0, "ttl_12h_tokens": 2048 }
            },
            "output_tokens": 0,
            "output_tokens_details": { "reasoning_tokens": 0 },
            "total_tokens": 2048
          }
        }
        """;

    [Theory]
    [InlineData("gpt-5.5", "minimal", "low")]
    [InlineData("gpt-5.1", "xhigh", "high")]
    [InlineData("gpt-5-nano", "none", "minimal")]
    [UpstreamTest(
        "packages/openai/src/responses/openai-responses-language-model.test.ts::OpenAIResponsesLanguageModel > doGenerate > basic text response::should map unsupported reasoning for %s from %s to %s",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_map_unsupported_reasoning_for_model(
        string modelId,
        string reasoning,
        string expectedEffort
    )
    {
        var prepared = OpenAIResponsesLanguageModel.Prepare(
            modelId,
            new LanguageModelCallOptions
            {
                Prompt = OpenAITestSupport.Hello().Prompt,
                Reasoning = reasoning,
            },
            false
        );

        Assert.Equal(expectedEffort, prepared.Body["reasoning"]!["effort"]!.GetValue<string>());
        AssertMappedWarning(prepared, reasoning, expectedEffort);
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/responses/openai-responses-language-model.test.ts::OpenAIResponsesLanguageModel > doGenerate > basic text response::should send max reasoning for GPT-5.6 models",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_send_max_reasoning_for_GPT_5_6_models()
    {
        var prepared = OpenAIResponsesLanguageModel.Prepare(
            "gpt-5.6-luna",
            new LanguageModelCallOptions
            {
                Prompt = OpenAITestSupport.Hello().Prompt,
                Reasoning = "max",
            },
            false
        );

        Assert.Equal("max", prepared.Body["reasoning"]!["effort"]!.GetValue<string>());
        Assert.Empty(prepared.Warnings);
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/responses/openai-responses-language-model.test.ts::OpenAIResponsesLanguageModel > doGenerate > basic text response::should omit prompt cache breakpoints for models without support",
        Coverage = UpstreamCoverage.Covered,
        Commit = "8f41a5189c83a5eda00f3a7795dc5fce1c356513"
    )]
    public void Should_omit_prompt_cache_breakpoints_for_models_without_support()
    {
        var prepared = OpenAIResponsesLanguageModel.Prepare(
            "gpt-5.5",
            new LanguageModelCallOptions
            {
                Prompt = new ModelMessage[]
                {
                    new UserModelMessage([
                        new TextContentPart("Hello")
                        {
                            ProviderOptions = new Dictionary<string, JsonElement>
                            {
                                ["openai"] = JsonDocument
                                    .Parse("{\"promptCacheBreakpoint\":{\"mode\":\"explicit\"}}")
                                    .RootElement.Clone(),
                            },
                        },
                    ]),
                },
            },
            false
        );

        OpenAITestSupport.Equal(
            prepared.Body["input"],
            "[{\"role\":\"user\",\"content\":[{\"type\":\"input_text\",\"text\":\"Hello\"}]}]"
        );
        var warning = Assert.Single(prepared.Warnings);
        Assert.Equal("unsupported", warning.Type);
        Assert.Equal("promptCacheBreakpoint", warning.Feature);
        Assert.Equal(
            "This model does not support prompt cache breakpoints, so they were not sent.",
            warning.Details
        );
    }

    [Theory]
    [InlineData("gpt-5.6")]
    [InlineData("custom-model")]
    [UpstreamTest(
        "packages/openai/src/responses/openai-responses-language-model.test.ts::OpenAIResponsesLanguageModel > doGenerate > basic text response::should send prompt cache breakpoints for %s",
        Coverage = UpstreamCoverage.Covered,
        Commit = "8f41a5189c83a5eda00f3a7795dc5fce1c356513"
    )]
    public void Should_send_prompt_cache_breakpoints_for(string modelId)
    {
        var prepared = OpenAIResponsesLanguageModel.Prepare(
            modelId,
            new LanguageModelCallOptions
            {
                Prompt = new ModelMessage[]
                {
                    new UserModelMessage([
                        new TextContentPart("Hello")
                        {
                            ProviderOptions = new Dictionary<string, JsonElement>
                            {
                                ["openai"] = JsonDocument
                                    .Parse("{\"promptCacheBreakpoint\":{\"mode\":\"explicit\"}}")
                                    .RootElement.Clone(),
                            },
                        },
                    ]),
                },
            },
            false
        );

        OpenAITestSupport.Equal(
            prepared.Body["input"],
            "[{\"role\":\"user\",\"content\":[{\"type\":\"input_text\",\"text\":\"Hello\",\"prompt_cache_breakpoint\":{\"mode\":\"explicit\"}}]}]"
        );
        Assert.Empty(prepared.Warnings);
    }

    private static void AssertMappedWarning(
        OpenAIResponsesPreparedRequest prepared,
        string reasoning,
        string effort
    )
    {
        var warning = Assert.Single(prepared.Warnings);
        Assert.Equal("compatibility", warning.Type);
        Assert.Equal("reasoning", warning.Feature);
        Assert.Equal(
            "reasoning \""
                + reasoning
                + "\" is not directly supported by this model. mapped to effort \""
                + effort
                + "\".",
            warning.Details
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/responses/openai-responses-language-model.test.ts::OpenAIResponsesLanguageModel > doGenerate > basic text response::should omit reasoning effort updates for models without configuration updates",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_omit_reasoning_effort_updates_for_models_without_configuration_updates()
    {
        var prepared = OpenAIResponsesLanguageModel.Prepare(
            "gpt-5.5",
            new LanguageModelCallOptions
            {
                Prompt = OpenAITestSupport.Hello().Prompt,
                ProviderOptions = OpenAITestSupport.OpenAIOptionsJson(
                    """{"reasoningEffortUpdate":"high"}"""
                ),
            },
            false
        );

        OpenAITestSupport.Equal(
            prepared.Body["input"],
            """[{ "role": "user", "content": [{ "type": "input_text", "text": "Hello" }] }]"""
        );
        var warning = Assert.Single(prepared.Warnings);
        Assert.Equal("unsupported", warning.Type);
        Assert.Equal("reasoningEffortUpdate", warning.Feature);
        Assert.Equal(
            "Configuration updates are only supported by GPT-6 and later models",
            warning.Details
        );
    }

    [Theory]
    [InlineData("none")]
    [InlineData("minimal")]
    [UpstreamTest(
        "packages/openai/src/responses/openai-responses-language-model.test.ts::OpenAIResponsesLanguageModel > doGenerate > basic text response::should send provider reasoning effort %s unchanged for GPT-6 models",
        Coverage = UpstreamCoverage.Covered,
        Commit = "61a315e3331c0a147294fc1a391feba2631b3fa2"
    )]
    public void Should_send_provider_reasoning_effort_unchanged_for_GPT_6_models(string effort)
    {
        var prepared = OpenAIResponsesLanguageModel.Prepare(
            "gpt-6-astra",
            new LanguageModelCallOptions
            {
                Prompt = OpenAITestSupport.Hello().Prompt,
                ProviderOptions = OpenAITestSupport.OpenAIOptionsJson(
                    "{\"reasoningEffort\":\"" + effort + "\"}"
                ),
            },
            false
        );

        Assert.Equal("gpt-6-astra", prepared.Body["model"]!.GetValue<string>());
        Assert.Equal(effort, prepared.Body["reasoning"]!["effort"]!.GetValue<string>());
        Assert.Empty(prepared.Warnings);
    }

    [Theory]
    [InlineData("none")]
    [InlineData("minimal")]
    [UpstreamTest(
        "packages/openai/src/responses/openai-responses-language-model.test.ts::OpenAIResponsesLanguageModel > doGenerate > basic text response::should map unsupported GPT-6 reasoning %s to the lowest supported effort",
        Coverage = UpstreamCoverage.Covered,
        Commit = "61a315e3331c0a147294fc1a391feba2631b3fa2"
    )]
    public void Should_map_unsupported_GPT_6_reasoning_to_the_lowest_supported_effort(
        string reasoning
    )
    {
        var prepared = OpenAIResponsesLanguageModel.Prepare(
            "gpt-6-astra",
            new LanguageModelCallOptions
            {
                Prompt = OpenAITestSupport.Hello().Prompt,
                Reasoning = reasoning,
            },
            false
        );

        Assert.Equal("gpt-6-astra", prepared.Body["model"]!.GetValue<string>());
        Assert.Equal("low", prepared.Body["reasoning"]!["effort"]!.GetValue<string>());
        var warning = Assert.Single(prepared.Warnings);
        Assert.Equal("compatibility", warning.Type);
        Assert.Equal("reasoning", warning.Feature);
        Assert.Equal(
            "reasoning \""
                + reasoning
                + "\" is not directly supported by this model. mapped to effort \"low\".",
            warning.Details
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/responses/openai-responses-language-model.test.ts::OpenAIResponsesLanguageModel > doGenerate > basic text response::should omit reasoning effort updates with incompatible automatic context management",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_omit_reasoning_effort_updates_with_incompatible_automatic_context_management()
    {
        var prepared = OpenAIResponsesLanguageModel.Prepare(
            "gpt-6-astra",
            new LanguageModelCallOptions
            {
                Prompt = OpenAITestSupport.Hello().Prompt,
                ProviderOptions = OpenAITestSupport.OpenAIOptionsJson(
                    """{"reasoningEffortUpdate":"high","contextManagement":[{"type":"compaction","compactThreshold":1000}]}"""
                ),
            },
            false
        );

        OpenAITestSupport.Equal(
            prepared.Body["input"],
            """[{ "role": "user", "content": [{ "type": "input_text", "text": "Hello" }] }]"""
        );
        var warning = Assert.Single(prepared.Warnings);
        Assert.Equal("unsupported", warning.Type);
        Assert.Equal("reasoningEffortUpdate", warning.Feature);
        Assert.Equal(
            "Configuration updates require standard reasoning mode without automatic compaction or automatic truncation",
            warning.Details
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/responses/openai-responses-language-model.test.ts::OpenAIResponsesLanguageModel > doGenerate > basic text response::should send a 12h promptCacheOptions ttl and prewarm",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_send_a_12h_promptCacheOptions_ttl_and_prewarm()
    {
        var prepared = OpenAIResponsesLanguageModel.Prepare(
            "gpt-6.1-sol",
            new LanguageModelCallOptions
            {
                Prompt = OpenAITestSupport.Hello().Prompt,
                ProviderOptions = OpenAITestSupport.OpenAIOptionsJson(
                    """{"promptCacheOptions":{"mode":"implicit","ttl":"12h","prewarm":true}}"""
                ),
            },
            false
        );

        OpenAITestSupport.Equal(
            prepared.Body,
            """
            {
              "model": "gpt-6.1-sol",
              "input": [{ "role": "user", "content": [{ "type": "input_text", "text": "Hello" }] }],
              "prompt_cache_options": { "mode": "implicit", "ttl": "12h", "prewarm": true }
            }
            """
        );
        Assert.Empty(prepared.Warnings);
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/responses/openai-responses-language-model.test.ts::OpenAIResponsesLanguageModel > doGenerate > basic text response::should send a 12h ttl on a prompt cache breakpoint",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_send_a_12h_ttl_on_a_prompt_cache_breakpoint()
    {
        var prepared = OpenAIResponsesLanguageModel.Prepare(
            "gpt-6.1-sol",
            new LanguageModelCallOptions
            {
                Prompt = new ModelMessage[]
                {
                    new UserModelMessage(
                        new UserContentPart[]
                        {
                            new TextContentPart("Stable prefix")
                            {
                                ProviderOptions = OpenAITestSupport.OpenAIOptionsJson(
                                    """{"promptCacheBreakpoint":{"mode":"explicit","ttl":"12h"}}"""
                                ),
                            },
                        }
                    ),
                },
            },
            false
        );

        var part = prepared.Body["input"]![0]!["content"]![0]!;
        Assert.Equal("input_text", part["type"]!.GetValue<string>());
        Assert.Equal("Stable prefix", part["text"]!.GetValue<string>());
        OpenAITestSupport.Equal(
            part["prompt_cache_breakpoint"],
            """{ "mode": "explicit", "ttl": "12h" }"""
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/responses/openai-responses-language-model.test.ts::OpenAIResponsesLanguageModel > doGenerate > basic text response::should reject an unsupported promptCacheOptions ttl",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_reject_an_unsupported_promptCacheOptions_ttl()
    {
        var capture = new OpenAICapture { ResponseJson = OpenAITestSupport.ResponsesEmpty };
        await Assert.ThrowsAsync<InvalidArgumentException>(() =>
            OpenAITestSupport
                .Provider(capture)
                .ResponsesModel("gpt-6.1-sol")
                .DoGenerateAsync(
                    new LanguageModelCallOptions
                    {
                        Prompt = OpenAITestSupport.Hello().Prompt,
                        ProviderOptions = OpenAITestSupport.OpenAIOptionsJson(
                            """{"promptCacheOptions":{"ttl":"24h"}}"""
                        ),
                    },
                    CancellationToken.None
                )
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/responses/openai-responses-language-model.test.ts::OpenAIResponsesLanguageModel > doGenerate > basic text response::should return empty content for a prewarm response",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_return_empty_content_for_a_prewarm_response()
    {
        var capture = new OpenAICapture { ResponseJson = PrewarmResponse };
        var result = await OpenAITestSupport
            .Provider(capture)
            .ResponsesModel("gpt-6.1-sol")
            .DoGenerateAsync(
                new LanguageModelCallOptions
                {
                    Prompt = OpenAITestSupport.Hello().Prompt,
                    ProviderOptions = OpenAITestSupport.OpenAIOptionsJson(
                        """{"promptCacheOptions":{"ttl":"12h","prewarm":true}}"""
                    ),
                },
                CancellationToken.None
            );

        Assert.Empty(result.Content);
        Assert.Empty(result.Warnings);
        Assert.Equal(2048, result.Usage.InputTokens);
        Assert.Equal(0, result.Usage.NoCacheInputTokens);
        Assert.Equal(0, result.Usage.CacheReadTokens);
        Assert.Equal(2048, result.Usage.CacheWriteTokens);
        Assert.Equal(0, result.Usage.OutputTokens);
    }

    private const string P =
        "packages/openai/src/responses/openai-responses-language-model.test.ts::OpenAIResponsesLanguageModel > doGenerate > basic text response::";

    private const string BasicResponse = """
        {
          "id": "resp_67c97c0203188190a025beb4a75242bc",
          "object": "response",
          "created_at": 1741257730,
          "status": "completed",
          "error": null,
          "incomplete_details": null,
          "input": [],
          "instructions": null,
          "max_output_tokens": null,
          "model": "gpt-4o-2024-07-18",
          "output": [
            {
              "id": "msg_67c97c02656c81908e080dfdf4a03cd1",
              "type": "message",
              "status": "completed",
              "role": "assistant",
              "content": [{ "type": "output_text", "text": "answer text", "annotations": [] }]
            }
          ],
          "parallel_tool_calls": true,
          "previous_response_id": null,
          "reasoning": { "effort": null, "summary": null, "context": "current_turn" },
          "store": true,
          "temperature": 1,
          "text": { "format": { "type": "text" } },
          "tool_choice": "auto",
          "tools": [],
          "top_p": 1,
          "truncation": "disabled",
          "usage": {
            "input_tokens": 345,
            "input_tokens_details": {
              "cached_tokens": 234,
              "cache_write_tokens": 45,
              "cache_write_tokens_details": { "ttl_30m_tokens": 15, "ttl_12h_tokens": 30 },
              "future_input_detail": { "tokens": 7 }
            },
            "output_tokens": 538,
            "output_tokens_details": {
              "reasoning_tokens": 123,
              "future_output_detail": ["preserved"]
            },
            "total_tokens": 572,
            "future_usage_field": { "value": true }
          },
          "user": null,
          "metadata": {}
        }
        """;

    private const string HelloInput =
        """[{ "role": "user", "content": [{ "type": "input_text", "text": "Hello" }] }]""";

    private static readonly string[] ReasoningModelIds =
    [
        "o1",
        "o1-2024-12-17",
        "o3",
        "o3-2025-04-16",
        "o3-mini",
        "o3-mini-2025-01-31",
        "o4-mini",
        "o4-mini-2025-04-16",
        "gpt-5",
        "gpt-5-2025-08-07",
        "gpt-5-codex",
        "gpt-5-mini",
        "gpt-5-mini-2025-08-07",
        "gpt-5-nano",
        "gpt-5-nano-2025-08-07",
        "gpt-5-pro",
        "gpt-5-pro-2025-10-06",
        "gpt-5.1",
        "gpt-5.1-chat-latest",
        "gpt-5.1-codex-mini",
        "gpt-5.1-codex",
        "gpt-5.1-codex-max",
        "gpt-5.2",
        "gpt-5.2-chat-latest",
        "gpt-5.2-pro",
        "gpt-5.2-codex",
        "gpt-5.3-chat-latest",
        "gpt-5.3-codex",
        "gpt-5.4",
        "gpt-5.4-2026-03-05",
        "gpt-5.4-mini",
        "gpt-5.4-mini-2026-03-17",
        "gpt-5.4-nano",
        "gpt-5.4-nano-2026-03-17",
        "gpt-5.4-pro",
        "gpt-5.4-pro-2026-03-05",
        "gpt-5.5",
        "gpt-5.5-2026-04-23",
        "gpt-5.6",
        "gpt-5.6-luna",
        "gpt-5.6-sol",
        "gpt-5.6-terra",
        "gpt-6-astra",
        "gpt-6.1-sol",
        "gpt-6.1-terra",
        "gpt-6.3-astra",
        "gpt-6.2-astra",
        "gpt-6.2-sol",
        "gpt-6-luna",
        "gpt-6-sol",
    ];

    private static readonly string[] NonReasoningModelIds =
    [
        "gpt-4.1",
        "gpt-4.1-2025-04-14",
        "gpt-4.1-mini",
        "gpt-4.1-mini-2025-04-14",
        "gpt-4.1-nano",
        "gpt-4.1-nano-2025-04-14",
        "gpt-4o",
        "gpt-4o-2024-05-13",
        "gpt-4o-2024-08-06",
        "gpt-4o-2024-11-20",
        "gpt-4o-audio-preview",
        "gpt-4o-audio-preview-2024-12-17",
        "gpt-4o-search-preview",
        "gpt-4o-search-preview-2025-03-11",
        "gpt-4o-mini-search-preview",
        "gpt-4o-mini-search-preview-2025-03-11",
        "gpt-4o-mini",
        "gpt-4o-mini-2024-07-18",
        "gpt-3.5-turbo-0125",
        "gpt-3.5-turbo",
        "gpt-3.5-turbo-1106",
        "gpt-5-chat-latest",
    ];

    public static TheoryData<string> ReasoningModels =>
        [.. ReasoningModelIds, "global.openai.gpt-5.6-sol"];

    public static TheoryData<string> NonReasoningModels => [.. NonReasoningModelIds];

    private static OpenAIResponsesPreparedRequest Request(
        string modelId,
        string? openai = null,
        Action<LanguageModelCallOptions>? configure = null
    )
    {
        var options = new LanguageModelCallOptions { Prompt = OpenAITestSupport.Hello().Prompt };
        if (openai != null)
        {
            options.ProviderOptions = OpenAITestSupport.OpenAIOptionsJson(openai);
        }

        configure?.Invoke(options);
        return OpenAIResponsesLanguageModel.Prepare(modelId, options, false);
    }

    private static void AssertBody(OpenAIResponsesPreparedRequest prepared, string expected) =>
        OpenAITestSupport.Equal(prepared.Body, expected);

    private static void AssertWarnings(
        OpenAIResponsesPreparedRequest prepared,
        params (string Type, string Feature, string? Details)[] expected
    )
    {
        Assert.Equal(expected.Length, prepared.Warnings.Count);
        for (var index = 0; index < expected.Length; index++)
        {
            Assert.Equal(expected[index].Type, prepared.Warnings[index].Type);
            Assert.Equal(expected[index].Feature, prepared.Warnings[index].Feature);
            Assert.Equal(expected[index].Details, prepared.Warnings[index].Details);
        }
    }

    private static string Basic(string model, string extra = "") =>
        "{\"model\":\"" + model + "\",\"input\":" + HelloInput + extra + "}";

    private static IReadOnlyDictionary<string, JsonElement> ItemId(string id) =>
        OpenAITestSupport.OpenAIOptionsJson("{\"itemId\":\"" + id + "\"}");

    [Fact]
    [UpstreamTest(P + "should generate text", Coverage = UpstreamCoverage.Covered)]
    public void Should_generate_text()
    {
        var result = OpenAIResponsesSupport.Generate(JsonNode.Parse(BasicResponse)!);

        OpenAIResponsesSupport.AssertContent(
            result.Content,
            JsonNode
                .Parse(
                    """[{"type":"text","text":"answer text","providerMetadata":{"openai":{"itemId":"msg_67c97c02656c81908e080dfdf4a03cd1"}}}]"""
                )!
                .AsArray()
        );
    }

    [Fact]
    [UpstreamTest(P + "should extract response id metadata", Coverage = UpstreamCoverage.Covered)]
    public void Should_extract_response_id_metadata()
    {
        var result = OpenAIResponsesSupport.Generate(JsonNode.Parse(BasicResponse)!);

        JsonAssert.Equal(
            result.ProviderMetadata!.Value,
            """{"openai":{"reasoningContext":"current_turn","responseId":"resp_67c97c0203188190a025beb4a75242bc"}}"""
        );
    }

    [Theory]
    [MemberData(nameof(ReasoningModels))]
    [UpstreamTest(
        P + "should remove and warn about unsupported settings for reasoning model %s",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_remove_and_warn_about_unsupported_settings_for_reasoning_model(
        string modelId
    )
    {
        var prepared = Request(modelId, configure: options =>
        {
            options.Prompt = new ModelMessage[]
            {
                new SystemModelMessage("You are a helpful assistant."),
                new UserModelMessage("Hello"),
            };
            options.Temperature = 0.5;
            options.TopP = 0.3;
        });

        AssertBody(
            prepared,
            "{\"model\":\""
                + modelId
                + "\",\"input\":[{\"role\":\"developer\",\"content\":\"You are a helpful assistant.\"},{\"role\":\"user\",\"content\":[{\"type\":\"input_text\",\"text\":\"Hello\"}]}]}"
        );
        AssertWarnings(
            prepared,
            ("unsupported", "temperature", "temperature is not supported for reasoning models"),
            ("unsupported", "topP", "topP is not supported for reasoning models")
        );
    }

    [Fact]
    [UpstreamTest(
        P + "should send response format json schema",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_send_response_format_json_schema()
    {
        var prepared = Request("gpt-4o", configure: options =>
        {
            options.JsonResponse = true;
            options.JsonSchemaName = "response";
            options.JsonSchemaDescription = "A response";
            options.JsonSchema = OpenAITestSupport.Json(
                """{"type":"object","properties":{"value":{"type":"string"}},"required":["value"],"additionalProperties":false,"$schema":"http://json-schema.org/draft-07/schema#"}"""
            );
        });

        AssertBody(
            prepared,
            Basic(
                "gpt-4o",
                ",\"text\":{\"format\":{\"description\":\"A response\",\"name\":\"response\",\"schema\":{\"$schema\":\"http://json-schema.org/draft-07/schema#\",\"additionalProperties\":false,\"properties\":{\"value\":{\"type\":\"string\"}},\"required\":[\"value\"],\"type\":\"object\"},\"strict\":true,\"type\":\"json_schema\"}}"
            )
        );
        Assert.Empty(prepared.Warnings);
    }

    [Fact]
    [UpstreamTest(
        P + "should send response format json object",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_send_response_format_json_object()
    {
        var prepared = Request("gpt-4o", configure: options => options.JsonResponse = true);

        AssertBody(prepared, Basic("gpt-4o", ",\"text\":{\"format\":{\"type\":\"json_object\"}}"));
        Assert.Empty(prepared.Warnings);
    }

    [Fact]
    [UpstreamTest(
        P + "should send parallelToolCalls provider option",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_send_parallelToolCalls_provider_option()
    {
        var prepared = Request("gpt-4o", """{"parallelToolCalls":false}""");

        AssertBody(prepared, Basic("gpt-4o", ",\"parallel_tool_calls\":false"));
        Assert.Empty(prepared.Warnings);
    }

    [Fact]
    [UpstreamTest(
        P
            + "should send store = false provider option and opt into reasoning.encrypted_content for reasoning models",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_send_store_false_provider_option_and_opt_into_reasoning_encrypted_content_for_reasoning_models()
    {
        var prepared = Request("gpt-5-mini", """{"store":false}""");

        AssertBody(
            prepared,
            Basic("gpt-5-mini", ",\"include\":[\"reasoning.encrypted_content\"],\"store\":false")
        );
        Assert.Empty(prepared.Warnings);
    }

    [Fact]
    [UpstreamTest(
        P
            + "should send store = false provider option and not opt into reasoning.encrypted_content for non-reasoning models",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_send_store_false_provider_option_and_not_opt_into_reasoning_encrypted_content_for_non_reasoning_models()
    {
        var prepared = Request("gpt-4o", """{"store":false}""");

        AssertBody(prepared, Basic("gpt-4o", ",\"store\":false"));
        Assert.Empty(prepared.Warnings);
    }

    [Fact]
    [UpstreamTest(
        P + "should opt into reasoning.encrypted_content with store = false and previousResponseId",
        Coverage = UpstreamCoverage.Covered,
        Commit = "d3ac4a7ada6e3f30ba7f3305a05507e2b12914c1"
    )]
    public async Task Should_opt_into_reasoning_encrypted_content_with_store_false_and_previousResponseId()
    {
        var capture = new OpenAICapture { ResponseJson = OpenAITestSupport.ResponsesEmpty };

        await OpenAITestSupport
            .Provider(capture)
            .ResponsesModel("gpt-5-mini")
            .DoGenerateAsync(
                SendOptions("""{"store":false,"previousResponseId":"resp_123"}"""),
                CancellationToken.None
            );

        var body = JsonNode.Parse(capture.Body)!.AsObject();
        OpenAITestSupport.Equal(body["include"], """["reasoning.encrypted_content"]""");
        Assert.Equal("resp_123", body["previous_response_id"]!.GetValue<string>());
        Assert.False(body["store"]!.GetValue<bool>());
    }

    [Fact]
    [UpstreamTest(
        P
            + "should not opt into reasoning.encrypted_content with previousResponseId when the provider does not support the combination",
        Coverage = UpstreamCoverage.Covered,
        Commit = "d3ac4a7ada6e3f30ba7f3305a05507e2b12914c1"
    )]
    public async Task Should_not_opt_into_reasoning_encrypted_content_with_previousResponseId_when_the_provider_does_not_support_the_combination()
    {
        var capture = new OpenAICapture { ResponseJson = OpenAITestSupport.ResponsesEmpty };
        var model = CustomModel(
            capture,
            "gpt-5-mini",
            supportsEncryptedReasoningWithPreviousResponseId: false
        );

        await model.DoGenerateAsync(
            SendOptions("""{"store":false,"previousResponseId":"resp_123"}"""),
            CancellationToken.None
        );

        var body = JsonNode.Parse(capture.Body)!.AsObject();
        Assert.Equal("resp_123", body["previous_response_id"]!.GetValue<string>());
        Assert.False(body["store"]!.GetValue<bool>());
        Assert.False(body.ContainsKey("include"));
    }

    [Fact]
    [UpstreamTest(
        P
            + "should still opt into reasoning.encrypted_content without previousResponseId when the provider does not support the combination",
        Coverage = UpstreamCoverage.Covered,
        Commit = "d3ac4a7ada6e3f30ba7f3305a05507e2b12914c1"
    )]
    public async Task Should_still_opt_into_reasoning_encrypted_content_without_previousResponseId_when_the_provider_does_not_support_the_combination()
    {
        var capture = new OpenAICapture { ResponseJson = OpenAITestSupport.ResponsesEmpty };

        await CustomModel(
                capture,
                "gpt-5-mini",
                supportsEncryptedReasoningWithPreviousResponseId: false
            )
            .DoGenerateAsync(SendOptions("""{"store":false}"""), CancellationToken.None);

        OpenAITestSupport.Equal(
            JsonNode.Parse(capture.Body)!["include"],
            """["reasoning.encrypted_content"]"""
        );
    }

    [Fact]
    [UpstreamTest(
        P
            + "should keep an explicit reasoning.encrypted_content include with previousResponseId when the provider does not support the combination",
        Coverage = UpstreamCoverage.Covered,
        Commit = "d3ac4a7ada6e3f30ba7f3305a05507e2b12914c1"
    )]
    public async Task Should_keep_an_explicit_reasoning_encrypted_content_include_with_previousResponseId_when_the_provider_does_not_support_the_combination()
    {
        var capture = new OpenAICapture { ResponseJson = OpenAITestSupport.ResponsesEmpty };

        await CustomModel(
                capture,
                "gpt-5-mini",
                supportsEncryptedReasoningWithPreviousResponseId: false
            )
            .DoGenerateAsync(
                SendOptions(
                    """{"include":["reasoning.encrypted_content"],"previousResponseId":"resp_123","store":false}"""
                ),
                CancellationToken.None
            );

        OpenAITestSupport.Equal(
            JsonNode.Parse(capture.Body)!["include"],
            """["reasoning.encrypted_content"]"""
        );
    }

    private static LanguageModelCallOptions SendOptions(string openai) =>
        new()
        {
            Prompt = OpenAITestSupport.Hello().Prompt,
            ProviderOptions = OpenAITestSupport.OpenAIOptionsJson(openai),
        };

    [Fact]
    [UpstreamTest(
        P + "should send store = true provider option without reasoning.encrypted_content",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_send_store_true_provider_option_without_reasoning_encrypted_content()
    {
        var prepared = Request("gpt-4o", """{"store":true}""");

        AssertBody(prepared, Basic("gpt-4o", ",\"store\":true"));
        Assert.Empty(prepared.Warnings);
    }

    [Fact]
    [UpstreamTest(P + "should send user provider option", Coverage = UpstreamCoverage.Covered)]
    public void Should_send_user_provider_option()
    {
        var prepared = Request("gpt-4o", """{"user":"user_123"}""");

        AssertBody(prepared, Basic("gpt-4o", ",\"user\":\"user_123\""));
        Assert.Empty(prepared.Warnings);
    }

    [Fact]
    [UpstreamTest(
        P + "should send conversation provider option",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_send_conversation_provider_option()
    {
        var prepared = Request("gpt-4o", """{"conversation":"conv_123"}""");

        AssertBody(prepared, Basic("gpt-4o", ",\"conversation\":\"conv_123\""));
        Assert.Empty(prepared.Warnings);
    }

    [Fact]
    [UpstreamTest(
        P + "should warn when both conversation and previousResponseId are provided",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_warn_when_both_conversation_and_previousResponseId_are_provided()
    {
        var prepared = Request(
            "gpt-4o",
            """{"conversation":"conv_123","previousResponseId":"resp_123"}"""
        );

        AssertBody(
            prepared,
            Basic("gpt-4o", ",\"conversation\":\"conv_123\",\"previous_response_id\":\"resp_123\"")
        );
        AssertWarnings(
            prepared,
            (
                "unsupported",
                "conversation",
                "conversation and previousResponseId cannot be used together"
            )
        );
    }

    [Fact]
    [UpstreamTest(
        P + "should send previous response id provider option",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_send_previous_response_id_provider_option()
    {
        var prepared = Request("gpt-4o", """{"previousResponseId":"resp_123"}""");

        AssertBody(prepared, Basic("gpt-4o", ",\"previous_response_id\":\"resp_123\""));
        Assert.Empty(prepared.Warnings);
    }

    [Fact]
    [UpstreamTest(
        P + "should not send item references for reasoning items when previousResponseId is set",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_not_send_item_references_for_reasoning_items_when_previousResponseId_is_set()
    {
        var prepared = Request(
            "gpt-4o",
            """{"previousResponseId":"resp_123","store":true}""",
            options =>
                options.Prompt = new ModelMessage[]
                {
                    new UserModelMessage("Hello"),
                    new AssistantModelMessage(
                        new AssistantContentPart[]
                        {
                            new AssistantReasoningPart(
                                "Let me think...",
                                ItemId("rs_existing_123")
                            ),
                        }
                    ),
                }
        );

        AssertBody(
            prepared,
            Basic("gpt-4o", ",\"previous_response_id\":\"resp_123\",\"store\":true")
        );
        Assert.Empty(prepared.Warnings);
    }

    [Fact]
    [UpstreamTest(
        P + "should send client-executed function calls in full when previousResponseId is set",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_send_client_executed_function_calls_in_full_when_previousResponseId_is_set()
    {
        var prepared = Request(
            "gpt-4o",
            """{"previousResponseId":"resp_123","store":true}""",
            options =>
                options.Prompt = new ModelMessage[]
                {
                    new UserModelMessage("What is the weather?"),
                    new AssistantModelMessage(
                        new AssistantContentPart[]
                        {
                            new AssistantToolCallPart(
                                new GeneratedToolCall(
                                    "call_123",
                                    "weather",
                                    "{\"location\":\"San Francisco\"}"
                                ),
                                ItemId("fc_existing_123")
                            ),
                        }
                    ),
                    new ToolModelMessage("call_123", "weather", "{\"temp\":72}", false),
                }
        );

        AssertBody(
            prepared,
            """
            {
              "model": "gpt-4o",
              "input": [
                { "role": "user", "content": [{ "type": "input_text", "text": "What is the weather?" }] },
                { "type": "function_call", "call_id": "call_123", "name": "weather", "arguments": "{\"location\":\"San Francisco\"}" },
                { "type": "function_call_output", "call_id": "call_123", "output": "{\"temp\":72}" }
              ],
              "previous_response_id": "resp_123",
              "store": true
            }
            """
        );
        Assert.Empty(prepared.Warnings);
    }

    [Fact]
    [UpstreamTest(
        P + "should replay a regular function named tool_search as a function call",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_replay_a_regular_function_named_tool_search_as_a_function_call()
    {
        var prepared = Request("gpt-4o", configure: options =>
        {
            options.Prompt = new ModelMessage[]
            {
                new UserModelMessage("Search the synthetic records."),
                new AssistantModelMessage(
                    new AssistantContentPart[]
                    {
                        new AssistantToolCallPart(
                            new GeneratedToolCall(
                                "call_123",
                                "tool_search",
                                "{\"query\":\"synthetic query\",\"limit\":10}"
                            )
                        ),
                    }
                ),
                new ToolModelMessage("call_123", "tool_search", "{\"tools\":[]}", false),
            };
            options.Tools =
            [
                new LanguageModelTool(
                    "tool_search",
                    "Search synthetic records",
                    OpenAITestSupport.Json(
                        """{"type":"object","properties":{"query":{"type":"string"},"limit":{"type":"number"}},"required":["query","limit"],"additionalProperties":false}"""
                    )
                ),
            ];
        });

        var tools = prepared.Body["tools"]!.AsArray();
        Assert.Single(tools);
        Assert.Equal("function", tools[0]!["type"]!.GetValue<string>());
        Assert.Equal("tool_search", tools[0]!["name"]!.GetValue<string>());
        var input = prepared.Body["input"]!.AsArray();
        OpenAITestSupport.Equal(
            new JsonArray(input.Skip(1).Select(item => item!.DeepClone()).ToArray()),
            """
            [
              { "type": "function_call", "call_id": "call_123", "name": "tool_search", "arguments": "{\"query\":\"synthetic query\",\"limit\":10}" },
              { "type": "function_call_output", "call_id": "call_123", "output": "{\"tools\":[]}" }
            ]
            """
        );
    }

    [Fact]
    [UpstreamTest(P + "should send metadata provider option", Coverage = UpstreamCoverage.Covered)]
    public void Should_send_metadata_provider_option()
    {
        var prepared = Request("gpt-4o", """{"user":"user_123"}""");

        AssertBody(prepared, Basic("gpt-4o", ",\"user\":\"user_123\""));
        Assert.Empty(prepared.Warnings);
    }

    [Theory]
    [MemberData(nameof(ReasoningModels))]
    [UpstreamTest(
        P + "should send reasoningEffort and reasoningSummary provider options for %s",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_send_reasoningEffort_and_reasoningSummary_provider_options(string modelId)
    {
        var prepared = Request(modelId, """{"reasoningEffort":"low","reasoningSummary":"auto"}""");

        AssertBody(
            prepared,
            Basic(modelId, ",\"reasoning\":{\"effort\":\"low\",\"summary\":\"auto\"}")
        );
        Assert.Empty(prepared.Warnings);
    }

    [Fact]
    [UpstreamTest(
        P + "should allow forcing reasoning mode for unrecognized model IDs via providerOptions",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_allow_forcing_reasoning_mode_for_unrecognized_model_IDs_via_providerOptions()
    {
        var prepared = Request(
            "stealth-reasoning-model",
            """{"forceReasoning":true,"reasoningEffort":"low","reasoningSummary":"auto"}"""
        );

        AssertBody(
            prepared,
            Basic(
                "stealth-reasoning-model",
                ",\"reasoning\":{\"effort\":\"low\",\"summary\":\"auto\"}"
            )
        );
        Assert.Empty(prepared.Warnings);
    }

    [Fact]
    [UpstreamTest(
        P + "should send xhigh reasoningEffort for codex-max model",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_send_xhigh_reasoningEffort_for_codex_max_model()
    {
        var prepared = Request("gpt-5.1-codex-max", """{"reasoningEffort":"xhigh"}""");

        AssertBody(
            prepared,
            Basic(
                "gpt-5.1-codex-max",
                ",\"reasoning\":{\"effort\":\"xhigh\",\"summary\":\"detailed\"}"
            )
        );
        Assert.Empty(prepared.Warnings);
    }

    [Fact]
    [UpstreamTest(
        P + "should send GPT-5.6 reasoning effort, mode, and context",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_send_GPT_5_6_reasoning_effort_mode_and_context()
    {
        var prepared = Request(
            "gpt-5.6",
            """{"reasoningEffort":"max","reasoningMode":"pro","reasoningContext":"all_turns"}"""
        );

        AssertBody(
            prepared,
            Basic(
                "gpt-5.6",
                ",\"reasoning\":{\"effort\":\"max\",\"summary\":\"detailed\",\"mode\":\"pro\",\"context\":\"all_turns\"}"
            )
        );
        Assert.Empty(prepared.Warnings);
    }

    [Fact]
    [UpstreamTest(
        P + "should strip sampling and logprob settings for GPT-6 models",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_strip_sampling_and_logprob_settings_for_GPT_6_models()
    {
        var prepared = Request(
            "gpt-6-astra",
            """{"reasoningEffort":"low","logprobs":5,"include":["message.output_text.logprobs"]}""",
            options =>
            {
                options.Temperature = 0.5;
                options.TopP = 0.7;
            }
        );

        AssertBody(
            prepared,
            Basic("gpt-6-astra", ",\"reasoning\":{\"effort\":\"low\",\"summary\":\"detailed\"}")
        );
        AssertWarnings(
            prepared,
            ("unsupported", "temperature", "temperature is not supported for reasoning models"),
            ("unsupported", "topP", "topP is not supported for reasoning models"),
            ("unsupported", "logprobs", "logprobs is not supported for reasoning models")
        );
    }

    [Fact]
    [UpstreamTest(
        P + "should let GPT-5.6 use its default effort with pro mode",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_let_GPT_5_6_use_its_default_effort_with_pro_mode()
    {
        var prepared = Request("gpt-5.6", """{"reasoningMode":"pro","reasoningContext":"auto"}""");

        AssertBody(
            prepared,
            Basic("gpt-5.6", ",\"reasoning\":{\"mode\":\"pro\",\"context\":\"auto\"}")
        );
        Assert.Empty(prepared.Warnings);
    }

    [Fact]
    [UpstreamTest(
        P + "should warn about GPT-5.6 reasoning controls on non-reasoning models",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_warn_about_GPT_5_6_reasoning_controls_on_non_reasoning_models()
    {
        var prepared = Request(
            "gpt-4o",
            """{"reasoningMode":"pro","reasoningContext":"all_turns"}"""
        );

        AssertBody(prepared, Basic("gpt-4o"));
        AssertWarnings(
            prepared,
            (
                "unsupported",
                "reasoningMode",
                "reasoningMode is not supported for non-reasoning models"
            ),
            (
                "unsupported",
                "reasoningContext",
                "reasoningContext is not supported for non-reasoning models"
            )
        );
    }

    [Theory]
    [MemberData(nameof(NonReasoningModels))]
    [UpstreamTest(
        P
            + "should not send and warn about unsupported reasoningEffort and reasoningSummary provider options for %s",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_not_send_and_warn_about_unsupported_reasoningEffort_and_reasoningSummary_provider_options(
        string modelId
    )
    {
        var prepared = Request(modelId, """{"reasoningEffort":"low"}""");

        AssertBody(prepared, Basic(modelId));
        AssertWarnings(
            prepared,
            (
                "unsupported",
                "reasoningEffort",
                "reasoningEffort is not supported for non-reasoning models"
            )
        );
    }

    [Fact]
    [UpstreamTest(
        P + "should send instructions provider option",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_send_instructions_provider_option()
    {
        var prepared = Request("gpt-4o", """{"instructions":"You are a friendly assistant."}""");

        AssertBody(
            prepared,
            Basic("gpt-4o", ",\"instructions\":\"You are a friendly assistant.\"")
        );
        Assert.Empty(prepared.Warnings);
    }

    [Fact]
    [UpstreamTest(P + "should send include provider option", Coverage = UpstreamCoverage.Covered)]
    public void Should_send_include_provider_option()
    {
        var prepared = Request("o3-mini", """{"include":["reasoning.encrypted_content"]}""");

        AssertBody(prepared, Basic("o3-mini", ",\"include\":[\"reasoning.encrypted_content\"]"));
        Assert.Empty(prepared.Warnings);
    }

    [Fact]
    [UpstreamTest(
        P + "should send include provider option with multiple values",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_send_include_provider_option_with_multiple_values()
    {
        var prepared = Request(
            "o3-mini",
            """{"include":["reasoning.encrypted_content","file_search_call.results","web_search_call.results"]}"""
        );

        AssertBody(
            prepared,
            Basic(
                "o3-mini",
                ",\"include\":[\"reasoning.encrypted_content\",\"file_search_call.results\",\"web_search_call.results\"]"
            )
        );
        Assert.Empty(prepared.Warnings);
    }

    [Fact]
    [UpstreamTest(
        P + "should send textVerbosity provider option",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_send_textVerbosity_provider_option()
    {
        var prepared = Request("gpt-5", """{"textVerbosity":"low"}""");

        AssertBody(prepared, Basic("gpt-5", ",\"text\":{\"verbosity\":\"low\"}"));
        Assert.Empty(prepared.Warnings);
    }

    [Fact]
    [UpstreamTest(
        P + "should send textVerbosity provider option #2",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_send_textVerbosity_provider_option_2()
    {
        var prepared = Request("gpt-5", """{"textVerbosity":"medium"}""");

        AssertBody(prepared, Basic("gpt-5", ",\"text\":{\"verbosity\":\"medium\"}"));
        Assert.Empty(prepared.Warnings);
    }

    [Fact]
    [UpstreamTest(
        P + "should send textVerbosity provider option #3",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_send_textVerbosity_provider_option_3()
    {
        var prepared = Request("gpt-5", """{"textVerbosity":"high"}""");

        AssertBody(prepared, Basic("gpt-5", ",\"text\":{\"verbosity\":\"high\"}"));
        Assert.Empty(prepared.Warnings);
    }

    [Fact]
    [UpstreamTest(
        P + "should send promptCacheKey provider option",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_send_promptCacheKey_provider_option()
    {
        var prepared = Request("gpt-5", """{"promptCacheKey":"test-cache-key-123"}""");

        AssertBody(prepared, Basic("gpt-5", ",\"prompt_cache_key\":\"test-cache-key-123\""));
        Assert.Empty(prepared.Warnings);
    }

    [Fact]
    [UpstreamTest(
        P + "should send promptCacheRetention provider option",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_send_promptCacheRetention_provider_option()
    {
        var prepared = Request("gpt-5", """{"promptCacheRetention":"24h"}""");

        AssertBody(prepared, Basic("gpt-5", ",\"prompt_cache_retention\":\"24h\""));
        Assert.Empty(prepared.Warnings);
    }

    [Fact]
    [UpstreamTest(
        P + "should send promptCacheOptions provider option",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_send_promptCacheOptions_provider_option()
    {
        var prepared = Request(
            "gpt-5.6",
            """{"promptCacheOptions":{"mode":"explicit","ttl":"30m"}}"""
        );

        AssertBody(
            prepared,
            Basic("gpt-5.6", ",\"prompt_cache_options\":{\"mode\":\"explicit\",\"ttl\":\"30m\"}")
        );
        Assert.Empty(prepared.Warnings);
    }

    [Fact]
    [UpstreamTest(
        P + "should insert a reasoning effort configuration update before the prompt",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_insert_a_reasoning_effort_configuration_update_before_the_prompt()
    {
        var prepared = Request(
            "gpt-6-astra",
            """{"previousResponseId":"resp_123","reasoningEffort":"low","reasoningEffortUpdate":"high"}"""
        );

        AssertBody(
            prepared,
            """
            {
              "model": "gpt-6-astra",
              "input": [
                { "type": "configuration_update", "reasoning": { "effort": "high" } },
                { "role": "user", "content": [{ "type": "input_text", "text": "Hello" }] }
              ],
              "previous_response_id": "resp_123",
              "reasoning": { "effort": "low", "summary": "detailed" }
            }
            """
        );
        Assert.Empty(prepared.Warnings);
    }

    [Fact]
    [UpstreamTest(
        P + "should omit legacy prompt cache retention for GPT-6 models",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_omit_legacy_prompt_cache_retention_for_GPT_6_models()
    {
        var prepared = Request("gpt-6-astra", """{"promptCacheRetention":"24h"}""");

        AssertBody(prepared, Basic("gpt-6-astra"));
        AssertWarnings(
            prepared,
            (
                "unsupported",
                "promptCacheRetention",
                "promptCacheRetention is not supported by GPT-6 and later models; use promptCacheOptions instead"
            )
        );
    }

    [Fact]
    [UpstreamTest(
        P + "should send safetyIdentifier provider option",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_send_safetyIdentifier_provider_option()
    {
        var prepared = Request("gpt-5", """{"safetyIdentifier":"test-safety-identifier-123"}""");

        AssertBody(
            prepared,
            Basic("gpt-5", ",\"safety_identifier\":\"test-safety-identifier-123\"")
        );
        Assert.Empty(prepared.Warnings);
    }

    [Fact]
    [UpstreamTest(
        P + "should send serviceTier fast provider option",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_send_serviceTier_fast_provider_option()
    {
        var prepared = Request("gpt-5", """{"serviceTier":"fast"}""");

        AssertBody(prepared, Basic("gpt-5", ",\"service_tier\":\"fast\""));
        Assert.Empty(prepared.Warnings);
    }

    [Fact]
    [UpstreamTest(
        P + "should warn and drop serviceTier fast for a model without priority processing",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_warn_and_drop_serviceTier_fast_for_a_model_without_priority_processing()
    {
        var prepared = Request("gpt-3.5-turbo", """{"serviceTier":"fast"}""");

        Assert.Null(prepared.Body["service_tier"]);
        AssertWarnings(
            prepared,
            (
                "unsupported",
                "serviceTier",
                "priority processing is only available for supported models (gpt-4, gpt-5, gpt-5-mini, o3, o4-mini) and requires Enterprise access. gpt-5-nano is not supported"
            )
        );
    }

    [Theory]
    [InlineData("gpt-5")]
    [InlineData("gpt-5-mini")]
    [InlineData("gpt-5-nano")]
    [InlineData("gpt-5-pro")]
    [InlineData("gpt-5.1")]
    [InlineData("gpt-5.2")]
    [InlineData("gpt-5.2-pro")]
    [InlineData("gpt-5.4")]
    [InlineData("gpt-5.4-mini")]
    [InlineData("gpt-5.4-nano")]
    [InlineData("gpt-5.4-pro")]
    [InlineData("gpt-5.5")]
    [InlineData("gpt-5.6")]
    [InlineData("gpt-5.6-luna")]
    [InlineData("gpt-5.6-sol")]
    [InlineData("gpt-5.6-terra")]
    [UpstreamTest(
        "packages/openai/src/responses/openai-responses-language-model.test.ts::OpenAIResponsesLanguageModel > doGenerate > basic text response::should strip logprob settings while reasoning for %s",
        Coverage = UpstreamCoverage.Covered,
        Commit = "968673e6c4b7b486a9668c5e855a88aadf631796"
    )]
    public void Should_strip_logprob_settings_while_reasoning_for_model(string modelId)
    {
        var prepared = Request(
            modelId,
            """{"reasoningEffort":"high","logprobs":5,"include":["message.output_text.logprobs","reasoning.encrypted_content"]}"""
        );

        Assert.DoesNotContain("top_logprobs", prepared.Body.ToJsonString());
        Assert.Equal("[\"reasoning.encrypted_content\"]", prepared.Body["include"]!.ToJsonString());
        AssertWarnings(
            prepared,
            ("unsupported", "logprobs", "logprobs is not supported for reasoning models")
        );
    }

    [Theory]
    [InlineData("gpt-5.1")]
    [InlineData("gpt-5.2")]
    [InlineData("gpt-5.4")]
    [InlineData("gpt-5.4-mini")]
    [InlineData("gpt-5.4-nano")]
    [InlineData("gpt-5.5")]
    [InlineData("gpt-5.6")]
    [InlineData("gpt-5.6-luna")]
    [InlineData("gpt-5.6-sol")]
    [InlineData("gpt-5.6-terra")]
    [UpstreamTest(
        "packages/openai/src/responses/openai-responses-language-model.test.ts::OpenAIResponsesLanguageModel > doGenerate > basic text response::should keep logprob settings at effort none for %s",
        Coverage = UpstreamCoverage.Covered,
        Commit = "968673e6c4b7b486a9668c5e855a88aadf631796"
    )]
    public void Should_keep_logprob_settings_at_effort_none_for_model(string modelId)
    {
        var prepared = Request(modelId, """{"reasoningEffort":"none","logprobs":5}""");

        Assert.Equal(5, prepared.Body["top_logprobs"]!.GetValue<int>());
        Assert.Equal(
            "[\"message.output_text.logprobs\"]",
            prepared.Body["include"]!.ToJsonString()
        );
        Assert.Empty(prepared.Warnings);
    }

    [Theory]
    [InlineData("gpt-5-pro")]
    [InlineData("gpt-5.4-pro")]
    [UpstreamTest(
        "packages/openai/src/responses/openai-responses-language-model.test.ts::OpenAIResponsesLanguageModel > doGenerate > basic text response::should omit unsupported flex processing for %s",
        Coverage = UpstreamCoverage.Covered,
        Commit = "968673e6c4b7b486a9668c5e855a88aadf631796"
    )]
    public void Should_omit_unsupported_flex_processing_for_model(string modelId)
    {
        var prepared = Request(modelId, """{"serviceTier":"flex"}""");

        Assert.Null(prepared.Body["service_tier"]);
        Assert.Contains(prepared.Warnings, warning =>
            warning.Type == "unsupported" && warning.Feature == "serviceTier"
        );
    }

    [Fact]
    [UpstreamTest(
        P + "should send serviceTier ultrafast provider option",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_send_serviceTier_ultrafast_provider_option()
    {
        var prepared = Request("gpt-6.2-sol", """{"serviceTier":"ultrafast"}""");

        AssertBody(prepared, Basic("gpt-6.2-sol", ",\"service_tier\":\"ultrafast\""));
        Assert.Empty(prepared.Warnings);
    }

    [Fact]
    [UpstreamTest(
        P + "should send truncation auto provider option",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_send_truncation_auto_provider_option()
    {
        var prepared = Request("gpt-5", """{"truncation":"auto"}""");

        AssertBody(prepared, Basic("gpt-5", ",\"truncation\":\"auto\""));
        Assert.Empty(prepared.Warnings);
    }

    [Fact]
    [UpstreamTest(
        P + "should send truncation disabled provider option",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_send_truncation_disabled_provider_option()
    {
        var prepared = Request("gpt-5", """{"truncation":"disabled"}""");

        AssertBody(prepared, Basic("gpt-5", ",\"truncation\":\"disabled\""));
        Assert.Empty(prepared.Warnings);
    }

    [Fact]
    [UpstreamTest(
        P + "should not send truncation when not specified",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_not_send_truncation_when_not_specified()
    {
        var prepared = Request("gpt-5");

        AssertBody(prepared, Basic("gpt-5"));
        Assert.Empty(prepared.Warnings);
    }

    [Fact]
    [UpstreamTest(P + "should send logprobs provider option", Coverage = UpstreamCoverage.Covered)]
    public void Should_send_logprobs_provider_option()
    {
        var prepared = Request("gpt-4o", """{"logprobs":5}""");

        AssertBody(
            prepared,
            Basic("gpt-4o", ",\"top_logprobs\":5,\"include\":[\"message.output_text.logprobs\"]")
        );
        Assert.Empty(prepared.Warnings);
    }

    [Fact]
    [UpstreamTest(
        P + "should send responseFormat json format",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_send_responseFormat_json_format()
    {
        var prepared = Request("gpt-4o", configure: options => options.JsonResponse = true);

        AssertBody(prepared, Basic("gpt-4o", ",\"text\":{\"format\":{\"type\":\"json_object\"}}"));
        Assert.Empty(prepared.Warnings);
    }

    [Fact]
    [UpstreamTest(
        P + "should send responseFormat json_schema format",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_send_responseFormat_json_schema_format()
    {
        var prepared = Request("gpt-4o", configure: options =>
        {
            options.JsonResponse = true;
            options.JsonSchemaName = "response";
            options.JsonSchemaDescription = "A response";
            options.JsonSchema = OpenAITestSupport.Json(
                """{"type":"object","properties":{"value":{"type":"string"}},"required":["value"],"additionalProperties":false,"$schema":"http://json-schema.org/draft-07/schema#"}"""
            );
        });

        AssertBody(
            prepared,
            Basic(
                "gpt-4o",
                ",\"text\":{\"format\":{\"description\":\"A response\",\"name\":\"response\",\"schema\":{\"$schema\":\"http://json-schema.org/draft-07/schema#\",\"additionalProperties\":false,\"properties\":{\"value\":{\"type\":\"string\"}},\"required\":[\"value\"],\"type\":\"object\"},\"strict\":true,\"type\":\"json_schema\"}}"
            )
        );
        Assert.Empty(prepared.Warnings);
    }

    [Fact]
    [UpstreamTest(
        P + "should remove string propertyNames from response schemas and warn",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_remove_string_propertyNames_from_response_schemas_and_warn()
    {
        var prepared = Request("gpt-4o", configure: options =>
        {
            options.JsonResponse = true;
            options.JsonSchema = OpenAITestSupport.Json(
                """{"type":"object","properties":{"variables":{"type":"object","propertyNames":{"type":"string","pattern":"^[A-Z_]+$"},"additionalProperties":{"type":"string"}}},"required":["variables"],"additionalProperties":false}"""
            );
        });

        AssertBody(
            prepared,
            Basic(
                "gpt-4o",
                ",\"text\":{\"format\":{\"type\":\"json_schema\",\"strict\":true,\"name\":\"response\",\"schema\":{\"type\":\"object\",\"properties\":{\"variables\":{\"type\":\"object\",\"additionalProperties\":{\"type\":\"string\"}}},\"required\":[\"variables\"],\"additionalProperties\":false}}}"
            )
        );
        AssertWarnings(
            prepared,
            (
                "compatibility",
                "JSON Schema propertyNames",
                "OpenAI does not support JSON Schema propertyNames. It was removed before sending the schema, so OpenAI will not enforce property-name constraints."
            )
        );
    }

    [Fact]
    [UpstreamTest(
        P + "should send responseFormat json_schema format with strictJsonSchema false",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_send_responseFormat_json_schema_format_with_strictJsonSchema_false()
    {
        var prepared = Request("gpt-4o", """{"strictJsonSchema":false}""", options =>
        {
            options.JsonResponse = true;
            options.JsonSchemaName = "response";
            options.JsonSchemaDescription = "A response";
            options.JsonSchema = OpenAITestSupport.Json(
                """{"type":"object","properties":{"value":{"type":"string"}},"required":["value"],"additionalProperties":false,"$schema":"http://json-schema.org/draft-07/schema#"}"""
            );
        });

        AssertBody(
            prepared,
            Basic(
                "gpt-4o",
                ",\"text\":{\"format\":{\"type\":\"json_schema\",\"strict\":false,\"name\":\"response\",\"description\":\"A response\",\"schema\":{\"type\":\"object\",\"properties\":{\"value\":{\"type\":\"string\"}},\"required\":[\"value\"],\"additionalProperties\":false,\"$schema\":\"http://json-schema.org/draft-07/schema#\"}}}"
            )
        );
        Assert.Empty(prepared.Warnings);
    }

    [Fact]
    [UpstreamTest(
        P + "should warn about unsupported settings",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_warn_about_unsupported_settings()
    {
        var prepared = Request("gpt-4o", configure: options =>
        {
            options.StopSequences = ["\n\n"];
            options.TopK = 0;
            options.PresencePenalty = 0;
            options.FrequencyPenalty = 0;
            options.Seed = 42;
        });

        AssertWarnings(
            prepared,
            ("unsupported", "topK", null),
            ("unsupported", "seed", null),
            ("unsupported", "presencePenalty", null),
            ("unsupported", "frequencyPenalty", null),
            ("unsupported", "stopSequences", null)
        );
    }

    [Fact]
    [UpstreamTest(
        P + "should extract logprobs in providerMetadata",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_extract_logprobs_in_providerMetadata()
    {
        var body = JsonNode.Parse(BasicResponse)!;
        body["output"]![0]!["content"]![0]!["logprobs"] = JsonNode.Parse(
            """
            [
              {
                "token": "Hello",
                "logprob": -0.0009994634,
                "top_logprobs": [
                  { "token": "Hello", "logprob": -0.0009994634 },
                  { "token": "Hi", "logprob": -0.2 }
                ]
              },
              {
                "token": "!",
                "logprob": -0.13410144,
                "top_logprobs": [{ "token": "!", "logprob": -0.13410144 }]
              }
            ]
            """
        );
        var capture = new OpenAICapture { ResponseJson = body.ToJsonString() };

        var result = await OpenAITestSupport
            .Provider(capture)
            .ResponsesModel("gpt-4o")
            .DoGenerateAsync(
                new LanguageModelCallOptions
                {
                    Prompt = OpenAITestSupport.Hello().Prompt,
                    ProviderOptions = OpenAITestSupport.OpenAIOptionsJson("""{"logprobs":2}"""),
                },
                CancellationToken.None
            );

        JsonAssert.Equal(
            result.ProviderMetadata!.Value.GetProperty("openai").GetProperty("logprobs"),
            """
            [
              [
                {
                  "logprob": -0.0009994634,
                  "token": "Hello",
                  "top_logprobs": [
                    { "logprob": -0.0009994634, "token": "Hello" },
                    { "logprob": -0.2, "token": "Hi" }
                  ]
                },
                {
                  "logprob": -0.13410144,
                  "token": "!",
                  "top_logprobs": [{ "logprob": -0.13410144, "token": "!" }]
                }
              ]
            ]
            """
        );
    }

    [Fact]
    [UpstreamTest(
        Generate + "should remove unsupported settings for o1",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task RemovesUnsupportedO1Settings()
    {
        var capture = new OpenAICapture { ResponseJson = OpenAITestSupport.ResponsesEmpty };
        var result = await OpenAITestSupport
            .Provider(capture)
            .ResponsesModel("o1")
            .DoGenerateAsync(
                new LanguageModelCallOptions
                {
                    Prompt = new ModelMessage[]
                    {
                        new SystemModelMessage("You are a helpful assistant."),
                        new UserModelMessage("Hello"),
                    },
                    Temperature = 0.5,
                    TopP = 0.3,
                },
                CancellationToken.None
            );
        OpenAITestSupport.Equal(
            JsonNode.Parse(capture.Body),
            "{\"model\":\"o1\",\"input\":[{\"role\":\"developer\",\"content\":\"You are a helpful assistant.\"},{\"role\":\"user\",\"content\":[{\"type\":\"input_text\",\"text\":\"Hello\"}]}]}"
        );
        Assert.Equal(
            "temperature is not supported for reasoning models",
            result.Warnings[0].Message
        );
        Assert.Equal("topP is not supported for reasoning models", result.Warnings[1].Message);
        Assert.DoesNotContain("stream", capture.Body, StringComparison.Ordinal);
    }

    [Fact]
    [UpstreamTest(
        Generate
            + "should keep temperature and topP for gpt-5.1 models when reasoning effort is none",
        Coverage = UpstreamCoverage.Covered
    )]
    public void KeepsSamplingForGpt51None()
    {
        var prepared = OpenAIResponsesLanguageModel.Prepare(
            "gpt-5.1",
            new LanguageModelCallOptions
            {
                Prompt = OpenAITestSupport.Hello().Prompt,
                Temperature = 0.5,
                TopP = 0.3,
                Reasoning = "none",
            },
            false
        );
        Assert.Equal(0.5, prepared.Body["temperature"]!.GetValue<double>());
        Assert.Equal(0.3, prepared.Body["top_p"]!.GetValue<double>());
        Assert.Equal("none", prepared.Body["reasoning"]!["effort"]!.GetValue<string>());
        Assert.Empty(prepared.Warnings);
        Assert.Null(prepared.Body["stream"]);
    }

    [Fact]
    [UpstreamTest(
        Generate + "should preserve sampling parameters when reasoning is disabled for %s",
        Coverage = UpstreamCoverage.Covered
    )]
    public void PreservesSamplingParametersWhenReasoningIsDisabledForSolAndLuna()
    {
        foreach (var modelId in new[] { "gpt-6-sol", "gpt-6-luna" })
        {
            var prepared = OpenAIResponsesLanguageModel.Prepare(
                modelId,
                new LanguageModelCallOptions
                {
                    Prompt = OpenAITestSupport.Hello().Prompt,
                    Temperature = 0,
                    TopP = 0.9,
                    Reasoning = "none",
                },
                false
            );
            Assert.Equal("none", prepared.Body["reasoning"]!["effort"]!.GetValue<string>());
            Assert.Equal(0, prepared.Body["temperature"]!.GetValue<double>());
            Assert.Equal(0.9, prepared.Body["top_p"]!.GetValue<double>());
            Assert.Empty(prepared.Warnings);
        }
    }

    [Fact]
    [UpstreamTest(
        Generate + "should send model id, settings, and input",
        Coverage = UpstreamCoverage.Covered
    )]
    public void SendsModelSettingsAndInput()
    {
        var prepared = OpenAIResponsesLanguageModel.Prepare(
            "gpt-4o",
            new LanguageModelCallOptions
            {
                Prompt = new ModelMessage[]
                {
                    new SystemModelMessage("You are a helpful assistant."),
                    new UserModelMessage("Hello"),
                },
                Temperature = 0.5,
                TopP = 0.3,
                ProviderOptions = OpenAITestSupport.OpenAIOptionsJson("{\"maxToolCalls\":10}"),
            },
            false
        );
        OpenAITestSupport.Equal(
            prepared.Body,
            "{\"model\":\"gpt-4o\",\"input\":[{\"role\":\"system\",\"content\":\"You are a helpful assistant.\"},{\"role\":\"user\",\"content\":[{\"type\":\"input_text\",\"text\":\"Hello\"}]}],\"temperature\":0.5,\"top_p\":0.3,\"max_tool_calls\":10}"
        );
        Assert.Empty(prepared.Warnings);
    }

    [Fact]
    [UpstreamTest(Generate + "should extract usage", Coverage = UpstreamCoverage.Covered)]
    public async Task ExtractsUsage()
    {
        var usage = (
            await GenerateFromJson(
                "{\"id\":\"resp_test\",\"output\":[],\"usage\":{\"future_usage_field\":{\"value\":true},\"input_tokens\":345,\"input_tokens_details\":{\"cache_write_tokens\":45,\"cache_write_tokens_details\":{\"ttl_30m_tokens\":15,\"ttl_12h_tokens\":30},\"cached_tokens\":234,\"future_input_detail\":{\"tokens\":7}},\"output_tokens\":538,\"output_tokens_details\":{\"future_output_detail\":[\"preserved\"],\"reasoning_tokens\":123},\"total_tokens\":572}}"
            )
        ).Usage;
        Assert.Equal(345, usage.InputTokens);
        Assert.Equal(234, usage.CacheReadTokens);
        Assert.Equal(45, usage.CacheWriteTokens);
        Assert.Equal(66, usage.NoCacheInputTokens);
        Assert.Equal(538, usage.OutputTokens);
        Assert.Equal(123, usage.ReasoningTokens);
        Assert.Equal(415, usage.TextTokens);
        Assert.Equal(572, usage.TotalTokens);
        Assert.Equal(
            15,
            usage
                .Raw!.Value.GetProperty("input_tokens_details")
                .GetProperty("cache_write_tokens_details")
                .GetProperty("ttl_30m_tokens")
                .GetInt32()
        );
        Assert.Equal(
            30,
            usage
                .Raw.Value.GetProperty("input_tokens_details")
                .GetProperty("cache_write_tokens_details")
                .GetProperty("ttl_12h_tokens")
                .GetInt32()
        );
        Assert.Equal(
            7,
            usage
                .Raw.Value.GetProperty("input_tokens_details")
                .GetProperty("future_input_detail")
                .GetProperty("tokens")
                .GetInt32()
        );
        Assert.Equal(
            "preserved",
            usage
                .Raw.Value.GetProperty("output_tokens_details")
                .GetProperty("future_output_detail")[0]
                .GetString()
        );
    }

    [Fact]
    [UpstreamTest(
        Generate + "should preserve orchestration usage fields in raw",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task PreservesOrchestrationUsage()
    {
        var usage = (
            await GenerateFromJson(
                "{\"id\":\"resp_test\",\"output\":[],\"usage\":{\"input_tokens\":120,\"input_tokens_details\":{\"cached_tokens\":0,\"orchestration_input_tokens\":40,\"orchestration_input_cached_tokens\":10},\"output_tokens\":80,\"output_tokens_details\":{\"reasoning_tokens\":0,\"orchestration_output_tokens\":25},\"total_tokens\":265}}"
            )
        ).Usage;
        Assert.Equal(
            40,
            usage
                .Raw!.Value.GetProperty("input_tokens_details")
                .GetProperty("orchestration_input_tokens")
                .GetInt32()
        );
        Assert.Equal(
            10,
            usage
                .Raw.Value.GetProperty("input_tokens_details")
                .GetProperty("orchestration_input_cached_tokens")
                .GetInt32()
        );
        Assert.Equal(
            25,
            usage
                .Raw.Value.GetProperty("output_tokens_details")
                .GetProperty("orchestration_output_tokens")
                .GetInt32()
        );
    }
}
