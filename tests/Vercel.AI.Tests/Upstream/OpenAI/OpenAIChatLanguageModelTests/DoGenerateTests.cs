// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.OpenAI;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream;
using static Vercel.AI.Tests.OpenAIChatSettingsTestSupport;

namespace Vercel.AI.Tests.OpenAIChatLanguageModelTests;

/// <summary>Port of <c>openai-chat-language-model.test.ts</c> &gt; <c>doGenerate</c> (refusals).</summary>
public sealed class DoGenerateTests
{
    private const string Prefix =
        "packages/openai/src/chat/openai-chat-language-model.test.ts::doGenerate::";

    private static Task<LanguageModelGenerateResult> Generate(string json)
    {
        var capture = new OpenAICapture { ResponseJson = json };
        return OpenAITestSupport
            .Provider(capture)
            .ChatModel("gpt-4o-2024-08-06")
            .DoGenerateAsync(OpenAITestSupport.Hello(), CancellationToken.None);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should extract a refusal as text content",
        Coverage = UpstreamCoverage.Covered,
        Commit = "f6dbf04b5dd06561ce8c6cf223e86a287cd7c4d3"
    )]
    public async Task Should_extract_a_refusal_as_text_content()
    {
        var result = await Generate(
            "{\"id\":\"chatcmpl-refusal\",\"object\":\"chat.completion\",\"created\":1711115037,\"model\":\"gpt-4o-2024-08-06\",\"choices\":[{\"index\":0,\"message\":{\"role\":\"assistant\",\"content\":null,\"refusal\":\"I'm sorry, I can't assist with that request.\"},\"finish_reason\":\"stop\"}]}"
        );

        var text = Assert.IsType<GeneratedText>(Assert.Single(result.Content));
        Assert.Equal("I'm sorry, I can't assist with that request.", text.Text);
        Assert.Equal(FinishReason.ContentFilter, result.FinishReason);
        Assert.Equal("stop", result.RawFinishReason);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should extract a refusal from a real response as text content",
        Coverage = UpstreamCoverage.Covered,
        Commit = "f6dbf04b5dd06561ce8c6cf223e86a287cd7c4d3"
    )]
    public async Task Should_extract_a_refusal_from_a_real_response_as_text_content()
    {
        var result = await Generate(
            File.ReadAllText(
                Path.Combine(AppContext.BaseDirectory, "Fixtures", "openai-chat-refusal.json")
            )
        );

        var text = Assert.IsType<GeneratedText>(Assert.Single(result.Content));
        Assert.Equal("I'm very sorry, but I can't assist with that request.", text.Text);
        Assert.Equal(FinishReason.ContentFilter, result.FinishReason);
        Assert.Equal("stop", result.RawFinishReason);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should extract content and refusal as text content",
        Coverage = UpstreamCoverage.Covered,
        Commit = "f6dbf04b5dd06561ce8c6cf223e86a287cd7c4d3"
    )]
    public async Task Should_extract_content_and_refusal_as_text_content()
    {
        var result = await Generate(
            "{\"id\":\"chatcmpl-content-and-refusal\",\"object\":\"chat.completion\",\"created\":1711115037,\"model\":\"gpt-4o-2024-08-06\",\"choices\":[{\"index\":0,\"message\":{\"role\":\"assistant\",\"content\":\"Here is the first part. \",\"refusal\":\"I cannot continue with the rest.\"},\"finish_reason\":\"stop\"}]}"
        );

        Assert.Collection(
            result.Content,
            first =>
                Assert.Equal("Here is the first part. ", Assert.IsType<GeneratedText>(first).Text),
            second =>
                Assert.Equal(
                    "I cannot continue with the rest.",
                    Assert.IsType<GeneratedText>(second).Text
                )
        );
        Assert.Equal(FinishReason.ContentFilter, result.FinishReason);
        Assert.Equal("stop", result.RawFinishReason);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should keep the tool call finish reason when a refusal is present",
        Coverage = UpstreamCoverage.Covered,
        Commit = "f6dbf04b5dd06561ce8c6cf223e86a287cd7c4d3"
    )]
    public async Task Should_keep_the_tool_call_finish_reason_when_a_refusal_is_present()
    {
        var result = await Generate(
            "{\"id\":\"chatcmpl-refusal-tool-call\",\"object\":\"chat.completion\",\"created\":1711115037,\"model\":\"gpt-4o-2024-08-06\",\"choices\":[{\"index\":0,\"message\":{\"role\":\"assistant\",\"content\":null,\"refusal\":\"Let me look that up.\",\"tool_calls\":[{\"id\":\"call-1\",\"type\":\"function\",\"function\":{\"name\":\"test-tool\",\"arguments\":\"{\\\"value\\\":\\\"Spark\\\"}\"}}]},\"finish_reason\":\"tool_calls\"}]}"
        );

        Assert.Collection(
            result.Content,
            first => Assert.Equal("Let me look that up.", Assert.IsType<GeneratedText>(first).Text),
            second =>
            {
                var call = Assert.IsType<GeneratedToolCall>(second);
                Assert.Equal("call-1", call.ToolCallId);
                Assert.Equal("test-tool", call.ToolName);
                Assert.Equal("{\"value\":\"Spark\"}", call.ArgumentsJson);
            }
        );
        Assert.Equal(FinishReason.ToolCalls, result.FinishReason);
        Assert.Equal("tool_calls", result.RawFinishReason);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should warn that reasoningSummary is not supported by the chat API",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_warn_that_reasoningSummary_is_not_supported_by_the_chat_API()
    {
        var capture = new OpenAICapture { ResponseJson = OpenAITestSupport.ChatOk };
        var options = OpenAITestSupport.Hello();
        options.ProviderOptions = OpenAITestSupport.OpenAIOptionsJson(
            "{\"reasoningSummary\":\"detailed\"}"
        );

        var result = await OpenAITestSupport
            .Provider(capture)
            .ChatModel("o3")
            .DoGenerateAsync(options, CancellationToken.None);

        var warning = Assert.Single(result.Warnings);
        Assert.Equal("unsupported", warning.Type);
        Assert.Equal("reasoningSummary", warning.Feature);
        Assert.Equal(
            "reasoningSummary is only supported by the Responses API, not the Chat Completions API",
            warning.Message
        );
    }

    [Fact]
    [UpstreamTest(
        OpenAIChatSettingsTestSupport.Generate
            + "should pass reasoningEffort setting from provider metadata",
        Coverage = UpstreamCoverage.Covered
    )]
    public void PassesReasoningEffortFromProviderOptions()
    {
        var prepared = OpenAIChatLanguageModel.Prepare(
            "o4-mini",
            Call("{\"reasoningEffort\":\"low\"}")
        );
        OpenAITestSupport.Equal(
            prepared.Body,
            "{\"model\":\"o4-mini\",\"messages\":[{\"role\":\"user\",\"content\":\"Hello\"}],\"reasoning_effort\":\"low\"}"
        );
    }

    [Fact]
    [UpstreamTest(
        OpenAIChatSettingsTestSupport.Generate
            + "should pass reasoningEffort setting from settings",
        Coverage = UpstreamCoverage.Covered
    )]
    public void PassesReasoningEffortHigh()
    {
        var prepared = OpenAIChatLanguageModel.Prepare(
            "o4-mini",
            Call("{\"reasoningEffort\":\"high\"}")
        );
        Assert.Equal("high", prepared.Body["reasoning_effort"]!.GetValue<string>());
    }

    [Fact]
    [UpstreamTest(
        OpenAIChatSettingsTestSupport.Generate + "should pass reasoningEffort xhigh setting",
        Coverage = UpstreamCoverage.Covered
    )]
    public void PassesReasoningEffortXhigh()
    {
        var prepared = OpenAIChatLanguageModel.Prepare(
            "gpt-5.1-codex-max",
            Call("{\"reasoningEffort\":\"xhigh\"}")
        );
        OpenAITestSupport.Equal(
            prepared.Body,
            "{\"model\":\"gpt-5.1-codex-max\",\"messages\":[{\"role\":\"user\",\"content\":\"Hello\"}],\"reasoning_effort\":\"xhigh\"}"
        );
    }

    [Fact]
    [UpstreamTest(
        OpenAIChatSettingsTestSupport.Generate + "should pass reasoningEffort max setting",
        Coverage = UpstreamCoverage.Covered
    )]
    public void PassesReasoningEffortMax()
    {
        var prepared = OpenAIChatLanguageModel.Prepare(
            "gpt-5.6",
            Call("{\"reasoningEffort\":\"max\"}")
        );
        OpenAITestSupport.Equal(
            prepared.Body,
            "{\"model\":\"gpt-5.6\",\"messages\":[{\"role\":\"user\",\"content\":\"Hello\"}],\"reasoning_effort\":\"max\"}"
        );
    }

    [Fact]
    [UpstreamTest(
        OpenAIChatSettingsTestSupport.Generate + "should parse tool results",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ParsesToolResults()
    {
        var result = await GenerateWithTool("gpt-3.5-turbo", null);
        var call = Assert.IsType<GeneratedToolCall>(Assert.Single(result.Content));
        Assert.Equal("call_O17Uplv4lJvD6DVdIvFFeRMw", call.ToolCallId);
        Assert.Equal("test-tool", call.ToolName);
        Assert.Equal("{\"value\":\"Spark\"}", call.ArgumentsJson);
    }

    [Fact]
    [UpstreamTest(
        OpenAIChatSettingsTestSupport.Generate + "should parse annotations/citations",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ParsesAnnotations()
    {
        const string json =
            "{\"choices\":[{\"index\":0,\"message\":{\"role\":\"assistant\",\"content\":\"Based on the search results [doc1], I found information.\",\"annotations\":[{\"type\":\"url_citation\",\"url_citation\":{\"start_index\":0,\"end_index\":5,\"url\":\"https://example.com/doc1.pdf\",\"title\":\"Document 1\"}}]},\"finish_reason\":\"stop\"}]}";
        var result = await SendResult("gpt-3.5-turbo", OpenAITestSupport.Hello(), json);
        var text = Assert.IsType<GeneratedText>(result.Content[0]);
        var source = Assert.IsType<GeneratedSource>(result.Content[1]);
        Assert.Equal("Based on the search results [doc1], I found information.", text.Text);
        Assert.Equal("https://example.com/doc1.pdf", source.Url);
        Assert.Equal("Document 1", source.Title);
        Assert.False(string.IsNullOrEmpty(source.Id));
    }

    [Fact]
    [UpstreamTest(
        OpenAIChatSettingsTestSupport.Generate + "should set strict for tool usage",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task OmitsUnsetToolStrict()
    {
        var options = new LanguageModelCallOptions
        {
            Prompt = OpenAITestSupport.Hello().Prompt,
            Tools = new[] { OpenAITestSupport.Tool("test-tool", null, schema: ToolSchema) },
            ToolChoice = ToolChoice.Tool("test-tool"),
        };
        var prepared = OpenAIChatLanguageModel.Prepare("gpt-4o-2024-08-06", options);
        Assert.Null(prepared.Body["tools"]![0]!["function"]!["strict"]);
        Assert.Null(prepared.Body["tools"]![0]!["function"]!["description"]);
        Assert.Equal(
            "test-tool",
            prepared.Body["tool_choice"]!["function"]!["name"]!.GetValue<string>()
        );
        var call = Assert.IsType<GeneratedToolCall>(
            Assert.Single((await GenerateWithTool("gpt-4o-2024-08-06", options)).Content)
        );
        Assert.Equal("{\"value\":\"Spark\"}", call.ArgumentsJson);
    }

    [Fact]
    [UpstreamTest(
        OpenAIChatSettingsTestSupport.Generate
            + "should return accepted_prediction_tokens and rejected_prediction_tokens in completion_details_tokens",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ReturnsPredictionTokens()
    {
        const string json =
            "{\"choices\":[{\"index\":0,\"message\":{\"role\":\"assistant\",\"content\":\"\"},\"finish_reason\":\"stop\"}],\"usage\":{\"prompt_tokens\":15,\"completion_tokens\":20,\"total_tokens\":35,\"completion_tokens_details\":{\"accepted_prediction_tokens\":123,\"rejected_prediction_tokens\":456}}}";
        var result = await SendResult("gpt-4o-mini", OpenAITestSupport.Hello(), json);
        var openai = result.ProviderMetadata!.Value.GetProperty("openai");
        Assert.Equal(123, openai.GetProperty("acceptedPredictionTokens").GetInt32());
        Assert.Equal(456, openai.GetProperty("rejectedPredictionTokens").GetInt32());
    }

    [Fact]
    [UpstreamTest(
        OpenAIChatSettingsTestSupport.Generate
            + "should map unsupported top-level reasoning for GPT-5 models",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_map_unsupported_top_level_reasoning_for_GPT_5_models()
    {
        var prepared = OpenAIChatLanguageModel.Prepare(
            "gpt-5.5",
            new LanguageModelCallOptions
            {
                Prompt = OpenAITestSupport.Hello().Prompt,
                Reasoning = "minimal",
            }
        );
        Assert.Equal("low", prepared.Body["reasoning_effort"]!.GetValue<string>());
        var warning = Assert.Single(prepared.Warnings);
        Assert.Equal("compatibility", warning.Type);
        Assert.Equal("reasoning", warning.Feature);
        Assert.Equal(
            "reasoning \"minimal\" is not directly supported by this model. mapped to effort \"low\".",
            warning.Details
        );
    }

    [Fact]
    [UpstreamTest(
        OpenAIChatSettingsTestSupport.Generate
            + "should map max reasoning to xhigh for GPT-6 models",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Should_map_max_reasoning_to_xhigh_for_GPT_6_models()
    {
        var prepared = OpenAIChatLanguageModel.Prepare(
            "gpt-6-sol",
            new LanguageModelCallOptions
            {
                Prompt = OpenAITestSupport.Hello().Prompt,
                Reasoning = "max",
            }
        );
        Assert.Equal("xhigh", prepared.Body["reasoning_effort"]!.GetValue<string>());
        var warning = Assert.Single(prepared.Warnings);
        Assert.Equal("compatibility", warning.Type);
        Assert.Equal("reasoning", warning.Feature);
        Assert.Equal(
            "reasoning \"max\" is not directly supported by this model. mapped to effort \"xhigh\".",
            warning.Details
        );
    }

    [Fact]
    [UpstreamTest(
        OpenAIChatSettingsTestSupport.Generate
            + "should allow forcing reasoning behavior for unrecognized model IDs via providerOptions",
        Coverage = UpstreamCoverage.Covered
    )]
    public void ForcesReasoningForUnknownModels()
    {
        var prepared = OpenAIChatLanguageModel.Prepare(
            "stealth-reasoning-model",
            new LanguageModelCallOptions
            {
                Prompt = OpenAITestSupport.Hello().Prompt,
                Temperature = 0.5,
                TopP = 0.7,
                ProviderOptions = OpenAITestSupport.OpenAIOptionsJson("{\"forceReasoning\":true}"),
            }
        );
        OpenAITestSupport.Equal(
            prepared.Body,
            "{\"model\":\"stealth-reasoning-model\",\"messages\":[{\"role\":\"user\",\"content\":\"Hello\"}]}"
        );
        Assert.Equal("temperature", prepared.Warnings[0].Feature);
        Assert.Equal("topP", prepared.Warnings[1].Feature);
    }

    [Fact]
    [UpstreamTest(
        OpenAIChatSettingsTestSupport.Generate
            + "should default systemMessageMode to developer when forcing reasoning",
        Coverage = UpstreamCoverage.Covered
    )]
    public void DefaultsDeveloperRoleWhenForcingReasoning()
    {
        var prepared = OpenAIChatLanguageModel.Prepare(
            "stealth-reasoning-model",
            new LanguageModelCallOptions
            {
                Prompt = new ModelMessage[]
                {
                    new SystemModelMessage("You are a helpful assistant."),
                    new UserModelMessage("Hello"),
                },
                ProviderOptions = OpenAITestSupport.OpenAIOptionsJson("{\"forceReasoning\":true}"),
            }
        );
        OpenAITestSupport.Equal(
            prepared.Body,
            "{\"model\":\"stealth-reasoning-model\",\"messages\":[{\"role\":\"developer\",\"content\":\"You are a helpful assistant.\"},{\"role\":\"user\",\"content\":\"Hello\"}]}"
        );
        Assert.Empty(prepared.Warnings);
    }

    [Fact]
    [UpstreamTest(
        OpenAIChatSettingsTestSupport.Generate
            + "should allow overriding systemMessageMode via providerOptions",
        Coverage = UpstreamCoverage.Covered
    )]
    public void OverridesSystemMessageMode()
    {
        var prepared = OpenAIChatLanguageModel.Prepare(
            "gpt-4o",
            new LanguageModelCallOptions
            {
                Prompt = new ModelMessage[]
                {
                    new SystemModelMessage("You are a helpful assistant."),
                    new UserModelMessage("Hello"),
                },
                ProviderOptions = OpenAITestSupport.OpenAIOptionsJson(
                    "{\"systemMessageMode\":\"developer\"}"
                ),
            }
        );
        Assert.Equal("developer", prepared.Body["messages"]![0]!["role"]!.GetValue<string>());
        Assert.Empty(prepared.Warnings);
    }

    [Fact]
    [UpstreamTest(
        OpenAIChatSettingsTestSupport.Generate
            + "should use default systemMessageMode when not overridden",
        Coverage = UpstreamCoverage.Covered
    )]
    public void UsesDefaultSystemMessageMode()
    {
        var prepared = OpenAIChatLanguageModel.Prepare(
            "gpt-4o",
            new LanguageModelCallOptions
            {
                Prompt = new ModelMessage[]
                {
                    new SystemModelMessage("You are a helpful assistant."),
                    new UserModelMessage("Hello"),
                },
            }
        );
        Assert.Equal("system", prepared.Body["messages"]![0]!["role"]!.GetValue<string>());
        Assert.Empty(prepared.Warnings);
    }

    [Fact]
    [UpstreamTest(
        OpenAIChatSettingsTestSupport.Generate
            + "should return the reasoning tokens in the provider metadata",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ReturnsReasoningTokens()
    {
        const string json =
            "{\"choices\":[{\"index\":0,\"message\":{\"role\":\"assistant\",\"content\":\"\"},\"finish_reason\":\"stop\"}],\"usage\":{\"prompt_tokens\":15,\"completion_tokens\":20,\"total_tokens\":35,\"completion_tokens_details\":{\"reasoning_tokens\":10}}}";
        var usage = (await SendResult("o4-mini", OpenAITestSupport.Hello(), json)).Usage;
        Assert.Equal(15, usage.InputTokens);
        Assert.Equal(15, usage.NoCacheInputTokens);
        Assert.Equal(0, usage.CacheReadTokens);
        Assert.Null(usage.CacheWriteTokens);
        Assert.Equal(20, usage.OutputTokens);
        Assert.Equal(10, usage.ReasoningTokens);
        Assert.Equal(10, usage.TextTokens);
        Assert.Equal(
            "{\"prompt_tokens\":15,\"completion_tokens\":20,\"total_tokens\":35,\"completion_tokens_details\":{\"reasoning_tokens\":10}}",
            usage.Raw!.Value.GetRawText()
        );
    }

    [Fact]
    [UpstreamTest(
        OpenAIChatSettingsTestSupport.Generate
            + "should send max_completion_tokens extension setting",
        Coverage = UpstreamCoverage.Covered
    )]
    public void SendsMaxCompletionTokens()
    {
        var prepared = OpenAIChatLanguageModel.Prepare(
            "o4-mini",
            Call("{\"maxCompletionTokens\":255}")
        );
        Assert.Equal(255, prepared.Body["max_completion_tokens"]!.GetValue<int>());
        Assert.Null(prepared.Body["max_tokens"]);
    }

    [Fact]
    [UpstreamTest(
        OpenAIChatSettingsTestSupport.Generate + "should send prediction extension setting",
        Coverage = UpstreamCoverage.Covered
    )]
    public void SendsPrediction()
    {
        var prepared = OpenAIChatLanguageModel.Prepare(
            "gpt-3.5-turbo",
            Call("{\"prediction\":{\"type\":\"content\",\"content\":\"Hello, World!\"}}")
        );
        OpenAITestSupport.Equal(
            prepared.Body["prediction"],
            "{\"type\":\"content\",\"content\":\"Hello, World!\"}"
        );
    }

    [Fact]
    [UpstreamTest(
        OpenAIChatSettingsTestSupport.Generate + "should send store extension setting",
        Coverage = UpstreamCoverage.Covered
    )]
    public void SendsStore()
    {
        Assert.True(
            OpenAIChatLanguageModel.Prepare("gpt-3.5-turbo", Call("{\"store\":true}")).Body[
                "store"
            ]!.GetValue<bool>()
        );
    }

    [Fact]
    [UpstreamTest(
        OpenAIChatSettingsTestSupport.Generate + "should send metadata extension values",
        Coverage = UpstreamCoverage.Covered
    )]
    public void SendsMetadata()
    {
        OpenAITestSupport.Equal(
            OpenAIChatLanguageModel
                .Prepare("gpt-3.5-turbo", Call("{\"metadata\":{\"custom\":\"value\"}}"))
                .Body["metadata"],
            "{\"custom\":\"value\"}"
        );
    }

    [Fact]
    [UpstreamTest(
        OpenAIChatSettingsTestSupport.Generate + "should send promptCacheKey extension value",
        Coverage = UpstreamCoverage.Covered
    )]
    public void SendsPromptCacheKey()
    {
        Assert.Equal(
            "test-cache-key-123",
            OpenAIChatLanguageModel
                .Prepare("gpt-3.5-turbo", Call("{\"promptCacheKey\":\"test-cache-key-123\"}"))
                .Body["prompt_cache_key"]!.GetValue<string>()
        );
    }

    [Fact]
    [UpstreamTest(
        OpenAIChatSettingsTestSupport.Generate + "should send promptCacheRetention extension value",
        Coverage = UpstreamCoverage.Covered
    )]
    public void SendsPromptCacheRetention()
    {
        Assert.Equal(
            "24h",
            OpenAIChatLanguageModel
                .Prepare("gpt-3.5-turbo", Call("{\"promptCacheRetention\":\"24h\"}"))
                .Body["prompt_cache_retention"]!.GetValue<string>()
        );
    }

    [Fact]
    [UpstreamTest(
        OpenAIChatSettingsTestSupport.Generate + "should send promptCacheOptions extension value",
        Coverage = UpstreamCoverage.Covered
    )]
    public void SendsPromptCacheOptions()
    {
        OpenAITestSupport.Equal(
            OpenAIChatLanguageModel
                .Prepare(
                    "gpt-5.6",
                    Call("{\"promptCacheOptions\":{\"mode\":\"explicit\",\"ttl\":\"30m\"}}")
                )
                .Body["prompt_cache_options"],
            "{\"mode\":\"explicit\",\"ttl\":\"30m\"}"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should omit prompt cache breakpoints for models without support",
        Coverage = UpstreamCoverage.Covered,
        Commit = "8f41a5189c83a5eda00f3a7795dc5fce1c356513"
    )]
    public void Should_omit_prompt_cache_breakpoints_for_models_without_support()
    {
        var prepared = OpenAIChatLanguageModel.Prepare(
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
            }
        );

        OpenAITestSupport.Equal(
            prepared.Body["messages"],
            "[{\"role\":\"user\",\"content\":\"Hello\"}]"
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
        Prefix + "should send prompt cache breakpoints for %s",
        Coverage = UpstreamCoverage.Covered,
        Commit = "8f41a5189c83a5eda00f3a7795dc5fce1c356513"
    )]
    public void Should_send_prompt_cache_breakpoints_for(string modelId)
    {
        var prepared = OpenAIChatLanguageModel.Prepare(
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
            }
        );

        OpenAITestSupport.Equal(
            prepared.Body["messages"],
            "[{\"role\":\"user\",\"content\":[{\"type\":\"text\",\"text\":\"Hello\",\"prompt_cache_breakpoint\":{\"mode\":\"explicit\"}}]}]"
        );
        Assert.Empty(prepared.Warnings);
    }

    [Fact]
    [UpstreamTest(
        OpenAIChatSettingsTestSupport.Generate + "should send safetyIdentifier extension value",
        Coverage = UpstreamCoverage.Covered
    )]
    public void SendsSafetyIdentifier()
    {
        Assert.Equal(
            "test-safety-identifier-123",
            OpenAIChatLanguageModel
                .Prepare(
                    "gpt-3.5-turbo",
                    Call("{\"safetyIdentifier\":\"test-safety-identifier-123\"}")
                )
                .Body["safety_identifier"]!.GetValue<string>()
        );
    }

    [Fact]
    [UpstreamTest(
        OpenAIChatSettingsTestSupport.Generate + "should send serviceTier flex processing setting",
        Coverage = UpstreamCoverage.Covered
    )]
    public void SendsFlexServiceTier()
    {
        Assert.Equal(
            "flex",
            OpenAIChatLanguageModel.Prepare("o4-mini", Call("{\"serviceTier\":\"flex\"}")).Body[
                "service_tier"
            ]!.GetValue<string>()
        );
    }

    [Fact]
    [UpstreamTest(
        OpenAIChatSettingsTestSupport.Generate
            + "should allow flex processing with o4-mini model without warnings",
        Coverage = UpstreamCoverage.Covered
    )]
    public void AllowsFlexOnO4Mini()
    {
        var prepared = OpenAIChatLanguageModel.Prepare(
            "o4-mini",
            Call("{\"serviceTier\":\"flex\"}")
        );
        Assert.Equal("flex", prepared.Body["service_tier"]!.GetValue<string>());
        Assert.Empty(prepared.Warnings);
    }

    [Fact]
    [UpstreamTest(
        OpenAIChatSettingsTestSupport.Generate
            + "should send serviceTier priority processing setting",
        Coverage = UpstreamCoverage.Covered
    )]
    public void SendsPriorityServiceTier()
    {
        Assert.Equal(
            "priority",
            OpenAIChatLanguageModel
                .Prepare("gpt-4o-mini", Call("{\"serviceTier\":\"priority\"}"))
                .Body["service_tier"]!.GetValue<string>()
        );
    }

    [Fact]
    [UpstreamTest(
        OpenAIChatSettingsTestSupport.Generate
            + "should show warning when using priority processing with unsupported model",
        Coverage = UpstreamCoverage.Covered
    )]
    public void WarnsForUnsupportedPriority()
    {
        var prepared = OpenAIChatLanguageModel.Prepare(
            "gpt-3.5-turbo",
            Call("{\"serviceTier\":\"priority\"}")
        );
        Assert.Null(prepared.Body["service_tier"]);
        Assert.Equal(
            "priority processing is only available for supported models (gpt-4, gpt-5, gpt-5-mini, o3, o4-mini) and requires Enterprise access. gpt-5-nano is not supported",
            prepared.Warnings[0].Details
        );
    }

    [Fact]
    [UpstreamTest(
        OpenAIChatSettingsTestSupport.Generate
            + "should allow priority processing with gpt-4o model without warnings",
        Coverage = UpstreamCoverage.Covered
    )]
    public void AllowsPriorityOnGpt4o()
    {
        var prepared = OpenAIChatLanguageModel.Prepare(
            "gpt-4o",
            Call("{\"serviceTier\":\"priority\"}")
        );
        Assert.Equal("priority", prepared.Body["service_tier"]!.GetValue<string>());
        Assert.Empty(prepared.Warnings);
    }

    [Fact]
    [UpstreamTest(
        OpenAIChatSettingsTestSupport.Generate
            + "should allow priority processing with o3 model without warnings",
        Coverage = UpstreamCoverage.Covered
    )]
    public void AllowsPriorityOnO3()
    {
        var prepared = OpenAIChatLanguageModel.Prepare(
            "o3",
            Call("{\"serviceTier\":\"priority\"}")
        );
        Assert.Equal("priority", prepared.Body["service_tier"]!.GetValue<string>());
        Assert.Empty(prepared.Warnings);
    }

    [Fact]
    [UpstreamTest(
        OpenAIChatSettingsTestSupport.Generate + "should send serviceTier fast processing setting",
        Coverage = UpstreamCoverage.Covered
    )]
    public void SendsFastServiceTier()
    {
        Assert.Equal(
            "fast",
            OpenAIChatLanguageModel.Prepare("gpt-4o-mini", Call("{\"serviceTier\":\"fast\"}")).Body[
                "service_tier"
            ]!.GetValue<string>()
        );
    }

    [Fact]
    [UpstreamTest(
        OpenAIChatSettingsTestSupport.Generate
            + "should show warning when using fast processing with unsupported model",
        Coverage = UpstreamCoverage.Covered
    )]
    public void WarnsForUnsupportedFast()
    {
        var prepared = OpenAIChatLanguageModel.Prepare(
            "gpt-3.5-turbo",
            Call("{\"serviceTier\":\"fast\"}")
        );
        Assert.Null(prepared.Body["service_tier"]);
        Assert.Equal("serviceTier", prepared.Warnings[0].Feature);
        Assert.Equal(
            "priority processing is only available for supported models (gpt-4, gpt-5, gpt-5-mini, o3, o4-mini) and requires Enterprise access. gpt-5-nano is not supported",
            prepared.Warnings[0].Details
        );
    }

    [Fact]
    [UpstreamTest(
        OpenAIChatSettingsTestSupport.Generate
            + "should allow fast processing with gpt-4o model without warnings",
        Coverage = UpstreamCoverage.Covered
    )]
    public void AllowsFastOnGpt4o()
    {
        var prepared = OpenAIChatLanguageModel.Prepare(
            "gpt-4o",
            Call("{\"serviceTier\":\"fast\"}")
        );
        Assert.Equal("fast", prepared.Body["service_tier"]!.GetValue<string>());
        Assert.Empty(prepared.Warnings);
    }
}
