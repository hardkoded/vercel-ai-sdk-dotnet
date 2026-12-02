// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net;
using System.Text.Json.Nodes;
using Vercel.AI.Fireworks;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Tests.Upstream;
using static Vercel.AI.Tests.FireworksTestSupport;

namespace Vercel.AI.Tests.FireworksProviderTests;

/// <summary>Port of <c>fireworks-provider.test.ts</c> &gt; <c>FireworksProvider &gt; chatModel</c>.</summary>
public sealed class ChatModelTests
{
    private const string Prefix =
        "packages/fireworks/src/fireworks-provider.test.ts::FireworksProvider > chatModel::";

    [Theory]
    [InlineData("test-model", "none", "none", false)]
    [InlineData("test-model", "minimal", "minimal", false)]
    [InlineData("test-model", "xhigh", "xhigh", false)]
    [InlineData("test-model", "max", "max", false)]
    [InlineData("accounts/fireworks/models/kimi-k3", "max", "max", false)]
    [InlineData("accounts/fireworks/models/gpt-oss-120b", "none", "minimal", true)]
    [InlineData("accounts/fireworks/models/glm-5p3", "none", "minimal", true)]
    [InlineData("accounts/fireworks/routers/glm-5p3-fast", "none", "minimal", true)]
    [InlineData("accounts/fireworks/models/muse-spark-open", "none", "minimal", true)]
    [InlineData("accounts/fireworks/models/nemotron-3-ultra-nvfp4", "minimal", "low", true)]
    [InlineData("accounts/fireworks/models/inkling", "minimal", "low", true)]
    [UpstreamTest(
        Prefix + "should map top-level reasoning for %s from %s to reasoning_effort %s",
        Coverage = UpstreamCoverage.Covered,
        Commit = "c9c6402cbdfce3f82b36b4073236043b1946dd06"
    )]
    public void Should_map_top_level_reasoning_to_reasoning_effort(
        string modelId,
        string reasoning,
        string effort,
        bool hasWarning
    )
    {
        var provider = Vercel.AI.Fireworks.FireworksProvider.Create(
            new OpenAICompatibleOptions { ApiKey = "secret" }
        );
        var warnings = new List<CallWarning>();

        var mapped = provider.Options.MapReasoning!(modelId, reasoning, warnings);

        Assert.Equal(effort, mapped);
        if (hasWarning)
        {
            var warning = Assert.Single(warnings);
            Assert.Equal("compatibility", warning.Type);
            Assert.Equal("reasoning", warning.Feature);
            Assert.Equal(
                "reasoning \""
                    + reasoning
                    + "\" is not directly supported by this model. mapped to effort \""
                    + effort
                    + "\".",
                warning.Message
            );
        }
        else
        {
            Assert.Empty(warnings);
        }
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should pass through provider reasoning_effort values unchanged",
        Coverage = UpstreamCoverage.Covered,
        Commit = "c9c6402cbdfce3f82b36b4073236043b1946dd06"
    )]
    public void Should_pass_through_provider_reasoning_effort_values_unchanged()
    {
        var body = new JsonObject
        {
            ["model"] = "test-model",
            ["messages"] = new JsonArray(),
            ["reasoning_effort"] = "max",
        };

        var provider = Vercel.AI.Fireworks.FireworksProvider.Create(
            new OpenAICompatibleOptions { ApiKey = "secret" }
        );

        var transformed = provider.Options.TransformRequestBody!(body, new List<CallWarning>());

        Assert.Equal(
            "{\"model\":\"test-model\",\"messages\":[],\"reasoning_effort\":\"max\"}",
            transformed.ToJsonString()
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/fireworks/src/fireworks-provider.test.ts::FireworksProvider > chatModel::should set supportsStructuredOutputs so response_format json_schema is forwarded",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Chat_structured_outputs_send_json_schema()
    {
        var capture = new RequestCaptureHandler();
        var options = ChatTestSupport.Prompt();
        options.JsonSchema = ChatTestSupport.Json("{\"type\":\"object\"}");
        var providerOptions = ChatTestSupport.Bag("fireworks", "{\"responseFormat\":\"json\"}");
        var model = (OpenAICompatibleLanguageModel)
            FireworksProvider
                .Create(new OpenAICompatibleOptions { ApiKey = "secret" }, capture)
                .LanguageModel("m");
        await model.DoGenerateAsync(options, CancellationToken.None);
        Assert.True(model.SupportsStructuredOutputs);
        Assert.Equal(
            "json_schema",
            ChatTestSupport.Body(capture)["response_format"]!["type"]!.GetValue<string>()
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/fireworks/src/fireworks-provider.test.ts::FireworksProvider > chatModel::should pass transformRequestBody that converts thinking options",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Thinking_budget_tokens_are_renamed()
    {
        var body = Transform(
            "{\"model\":\"test-model\",\"messages\":[],\"thinking\":{\"type\":\"enabled\",\"budgetTokens\":2048},\"reasoningHistory\":\"interleaved\"}"
        );
        Assert.Equal("enabled", body["thinking"]!["type"]!.GetValue<string>());
        Assert.Equal(2048, body["thinking"]!["budget_tokens"]!.GetValue<int>());
        Assert.Equal("interleaved", body["reasoning_history"]!.GetValue<string>());
        Assert.Null(body["reasoningHistory"]);
    }

    [Fact]
    [UpstreamTest(
        "packages/fireworks/src/fireworks-provider.test.ts::FireworksProvider > chatModel::should map promptCacheKey to prompt_cache_key",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Prompt_cache_key_is_renamed()
    {
        var body = Transform(
            "{\"model\":\"test-model\",\"messages\":[],\"promptCacheKey\":\"session-123\"}"
        );
        Assert.Equal("session-123", body["prompt_cache_key"]!.GetValue<string>());
        Assert.Null(body["promptCacheKey"]);
    }

    [Fact]
    [UpstreamTest(
        "packages/fireworks/src/fireworks-provider.test.ts::FireworksProvider > chatModel::should prefer promptCacheKey over raw prompt_cache_key",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Camel_case_prompt_cache_key_wins()
    {
        var body = Transform(
            "{\"model\":\"test-model\",\"messages\":[],\"prompt_cache_key\":\"raw-session\",\"promptCacheKey\":\"typed-session\"}"
        );
        Assert.Equal("typed-session", body["prompt_cache_key"]!.GetValue<string>());
    }

    [Fact]
    [UpstreamTest(
        "packages/fireworks/src/fireworks-provider.test.ts::FireworksProvider > chatModel::should map serviceTier to service_tier",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Service_tier_is_renamed()
    {
        var body = Transform(
            "{\"model\":\"test-model\",\"messages\":[],\"serviceTier\":\"priority\"}"
        );
        Assert.Equal("priority", body["service_tier"]!.GetValue<string>());
        Assert.Null(body["serviceTier"]);
    }

    [Fact]
    [UpstreamTest(
        "packages/fireworks/src/fireworks-provider.test.ts::FireworksProvider > chatModel::should pass through supported reasoning_effort values unchanged",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Medium_reasoning_is_unchanged()
    {
        Assert.Equal(
            "medium",
            Transform("{\"reasoning_effort\":\"medium\"}")["reasoning_effort"]!.GetValue<string>()
        );
    }

    [Fact]
    [UpstreamTest(
        ProviderTests + "chatModel::should construct a chat model with correct configuration",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Chat_model_uses_the_fireworks_chat_provider()
    {
        var model = FireworksProvider
            .Create(new OpenAICompatibleOptions { ApiKey = "secret" })
            .CreateChatModel("fireworks-chat-model");
        Assert.Equal("fireworks.chat", model.Provider);
        Assert.Equal("fireworks-chat-model", model.ModelId);
    }

    [Fact]
    [UpstreamTest(
        ProviderTests
            + "chatModel::should set includeUsage so streaming responses report token usage",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Chat_streams_request_usage()
    {
        var capture = Stream(
            "{\"choices\":[{\"delta\":{\"content\":\"Hi\"},\"finish_reason\":\"stop\"}]}"
        );
        await ChatTestSupport.Read(
            (await Chat(capture).DoStreamAsync(ChatTestSupport.Prompt(), CancellationToken.None))
        );
        Assert.True(
            ChatTestSupport.Body(capture)["stream_options"]!["include_usage"]!.GetValue<bool>()
        );
    }

    [Fact]
    [UpstreamTest(
        ProviderTests + "chatModel::should handle thinking without budgetTokens",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Thinking_without_budget_keeps_only_the_type()
    {
        JsonAssert.Equal(
            Transform(
                "{\"model\":\"test-model\",\"messages\":[],\"thinking\":{\"type\":\"enabled\"}}"
            ),
            "{\"model\":\"test-model\",\"messages\":[],\"thinking\":{\"type\":\"enabled\"}}"
        );
    }

    [Fact]
    [UpstreamTest(
        ProviderTests + "chatModel::should prefer serviceTier over raw service_tier",
        Coverage = UpstreamCoverage.Covered
    )]
    public void Camel_case_service_tier_wins()
    {
        JsonAssert.Equal(
            Transform(
                "{\"model\":\"test-model\",\"messages\":[],\"service_tier\":\"standard\",\"serviceTier\":\"priority\"}"
            ),
            "{\"model\":\"test-model\",\"messages\":[],\"service_tier\":\"priority\"}"
        );
    }

    [Fact]
    [UpstreamTest(
        ProviderTests + "chatModel::should handle request without thinking options",
        Coverage = UpstreamCoverage.Covered
    )]
    public void A_body_without_thinking_is_unchanged()
    {
        JsonAssert.Equal(
            Transform("{\"model\":\"test-model\",\"messages\":[]}"),
            "{\"model\":\"test-model\",\"messages\":[]}"
        );
    }
}
