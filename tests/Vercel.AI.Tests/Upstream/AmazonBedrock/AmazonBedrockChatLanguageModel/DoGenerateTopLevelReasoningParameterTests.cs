// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.Upstream.AmazonBedrock.AmazonBedrockChatLanguageModel.DoGenerateTests;

namespace Vercel.AI.Tests.Upstream.AmazonBedrock.AmazonBedrockChatLanguageModel;

public sealed class DoGenerateTopLevelReasoningParameterTests
{
    private const string Prefix =
        "packages/amazon-bedrock/src/amazon-bedrock-chat-language-model.test.ts::doGenerate > top-level reasoning parameter::";
    private const string NovaModelId = "us.amazon.nova-2-lite-v1:0";
    private const string OpenAiModelId = "openai.gpt-oss-120b-1:0";
    private const string NovaMicroModelId = "us.amazon.nova-micro-v1:0";
    private const string ErgoModelId = "global.amazon.ergo-1.0";

    [Fact]
    [UpstreamTest(
        Prefix
            + "should not set reasoning config when reasoning is \"provider-default\" for newer Anthropic models",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_not_set_reasoning_config_when_reasoning_is_provider_default_for_newer_Anthropic_models()
    {
        var (_, body) = await Generate(NewerAnthropicModelId, "provider-default");

        Assert.Null(Field(body, "thinking"));
        Assert.Null(Field(body, "output_config"));
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should map reasoning to adaptive thinking with effort for newer Anthropic models",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_map_reasoning_to_adaptive_thinking_with_effort_for_newer_Anthropic_models()
    {
        var (_, body) = await Generate(NewerAnthropicModelId, "high");

        AssertEqual("{\"type\":\"adaptive\"}", Field(body, "thinking")!.Value);
        Assert.Equal("high", Field(body, "output_config")!.Value.GetProperty("effort").GetString());
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should map reasoning \"xhigh\" to effort \"high\" for newer Anthropic models without xhigh effort",
        Coverage = UpstreamCoverage.Covered,
        Commit = "61a315e3331c0a147294fc1a391feba2631b3fa2"
    )]
    public async Task Should_map_reasoning_xhigh_to_effort_high_for_newer_Anthropic_models_without_xhigh_effort()
    {
        var (result, body) = await Generate(NewerAnthropicModelId, "xhigh");

        AssertEqual("{\"type\":\"adaptive\"}", Field(body, "thinking")!.Value);
        Assert.Equal("high", Field(body, "output_config")!.Value.GetProperty("effort").GetString());
        Assert.Contains(result.Warnings, warning =>
            warning.Type == "compatibility"
            && warning.Feature == "reasoning"
            && warning.Message
                == "reasoning \"xhigh\" is not directly supported by this model. mapped to effort \"high\"."
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should map reasoning \"max\" directly for newer Anthropic models",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_map_reasoning_max_directly_for_newer_Anthropic_models()
    {
        var (result, body) = await Generate(NewerAnthropicModelId, "max");

        Assert.Equal("max", Field(body, "output_config")!.Value.GetProperty("effort").GetString());
        Assert.Empty(result.Warnings);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should warn when reasoning \"minimal\" is mapped for newer Anthropic models",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_warn_when_reasoning_minimal_is_mapped_for_newer_Anthropic_models()
    {
        var (result, body) = await Generate(NewerAnthropicModelId, "minimal");

        Assert.Contains(result.Warnings, warning =>
            warning.Type == "compatibility"
            && warning.Feature == "reasoning"
            && warning.Message
                == "reasoning \"minimal\" is not directly supported by this model. mapped to effort \"low\"."
        );
        Assert.Equal("low", Field(body, "output_config")!.Value.GetProperty("effort").GetString());
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should map reasoning to budget-based thinking for older Anthropic models",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_map_reasoning_to_budget_based_thinking_for_older_Anthropic_models()
    {
        var (_, body) = await Generate(HaikuModelId, "high");

        AssertEqual(
            "{\"type\":\"enabled\",\"budget_tokens\":"
                + Math.Max(1024, (int)Math.Round(4096 * 0.6))
                + "}",
            Field(body, "thinking")!.Value
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should map reasoning to budget with minimum of 1024 tokens for older Anthropic models",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_map_reasoning_to_budget_with_minimum_of_1024_tokens_for_older_Anthropic_models()
    {
        var (_, body) = await Generate(HaikuModelId, "minimal");

        Assert.Equal(1024, Field(body, "thinking")!.Value.GetProperty("budget_tokens").GetInt32());
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should map reasoning \"max\" to reasoning_effort \"high\" for OpenAI gpt-oss models",
        Coverage = UpstreamCoverage.Covered,
        Commit = "61a315e3331c0a147294fc1a391feba2631b3fa2"
    )]
    public async Task Should_map_reasoning_max_to_reasoning_effort_high_for_OpenAI_gpt_oss_models()
    {
        var (result, body) = await Generate(OpenAiModelId, "max");

        Assert.Equal("high", Field(body, "reasoning_effort")!.Value.GetString());
        var warning = Assert.Single(result.Warnings);
        Assert.Equal("compatibility", warning.Type);
        Assert.Equal("reasoning", warning.Feature);
        Assert.Equal(
            "reasoning \"max\" is not directly supported by this model. mapped to effort \"high\".",
            warning.Message
        );
    }

    [Theory]
    [InlineData("medium")]
    [UpstreamTest(
        Prefix
            + "should map reasoning \"%s\" directly to reasoning_effort for OpenAI gpt-oss models",
        Coverage = UpstreamCoverage.Covered,
        Commit = "61a315e3331c0a147294fc1a391feba2631b3fa2"
    )]
    public async Task Should_map_reasoning_directly_to_reasoning_effort_for_OpenAI_gpt_oss_models(
        string reasoning
    )
    {
        var (result, body) = await Generate(OpenAiModelId, reasoning);

        Assert.Equal(reasoning, Field(body, "reasoning_effort")!.Value.GetString());
        Assert.Null(Field(body, "thinking"));
        Assert.Null(Field(body, "reasoningConfig"));
        Assert.Empty(result.Warnings);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should map portable reasoning for Nova 2",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_map_portable_reasoning_for_Nova_2()
    {
        var (_, body) = await Generate(NovaModelId, "high");

        AssertEqual(
            "{\"type\":\"enabled\",\"maxReasoningEffort\":\"high\"}",
            Field(body, "reasoningConfig")!.Value
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should let explicit reasoningConfig fields win over derived reasoning values",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_let_explicit_reasoningConfig_fields_win_over_derived_reasoning_values()
    {
        var (_, body) = await Generate(
            HaikuModelId,
            "high",
            "{\"bedrock\":{\"reasoningConfig\":{\"type\":\"enabled\",\"budgetTokens\":5000}}}"
        );

        AssertEqual(
            "{\"type\":\"enabled\",\"budget_tokens\":5000}",
            Field(body, "thinking")!.Value
        );
    }

    [Theory]
    [InlineData("amazonBedrock")]
    [InlineData("bedrock")]
    [UpstreamTest(
        Prefix
            + "should derive portable effort with display-only %s reasoningConfig for newer Anthropic models",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_derive_portable_effort_with_display_only_reasoningConfig_for_newer_Anthropic_models(
        string providerKey
    )
    {
        var (result, body) = await Generate(
            NewerAnthropicModelId,
            "high",
            "{\"" + providerKey + "\":{\"reasoningConfig\":{\"display\":\"summarized\"}}}"
        );

        AssertEqual(
            "{\"type\":\"adaptive\",\"display\":\"summarized\"}",
            Field(body, "thinking")!.Value
        );
        Assert.Equal("high", Field(body, "output_config")!.Value.GetProperty("effort").GetString());
        Assert.Empty(result.Warnings);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should honor reasoning \"none\" with display-only reasoningConfig",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_honor_reasoning_none_with_display_only_reasoningConfig()
    {
        var (result, body) = await Generate(
            NewerAnthropicModelId,
            "none",
            "{\"bedrock\":{\"reasoningConfig\":{\"display\":\"summarized\"}}}"
        );

        AssertEqual("{\"type\":\"disabled\"}", Field(body, "thinking")!.Value);
        Assert.Null(Field(body, "output_config"));
        Assert.Empty(result.Warnings);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should preserve an explicit thinking budget alongside portable effort for adaptive-capable models",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_preserve_an_explicit_thinking_budget_alongside_portable_effort_for_adaptive_capable_models()
    {
        var (_, body) = await Generate(
            NewerAnthropicModelId,
            "high",
            "{\"bedrock\":{\"reasoningConfig\":{\"type\":\"enabled\",\"budgetTokens\":3000}}}"
        );

        AssertEqual(
            "{\"type\":\"enabled\",\"budget_tokens\":3000}",
            Field(body, "thinking")!.Value
        );
        Assert.Equal("high", Field(body, "output_config")!.Value.GetProperty("effort").GetString());
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should omit maxOutputTokens for Nova 2 high reasoning",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_omit_maxOutputTokens_for_Nova_2_high_reasoning()
    {
        var (result, body) = await Run(NovaModelId, TextResponse, NovaOptions("high"));

        Assert.False(
            body.TryGetProperty("inferenceConfig", out var inference)
                && inference.TryGetProperty("maxTokens", out _)
        );
        AssertEqual(
            "{\"type\":\"enabled\",\"maxReasoningEffort\":\"high\"}",
            Field(body, "reasoningConfig")!.Value
        );
        Assert.Contains(result.Warnings, warning =>
            warning.Type == "unsupported"
            && warning.Feature == "maxOutputTokens"
            && warning.Message
                == "maxOutputTokens is not supported by "
                    + NovaModelId
                    + " when high reasoning is enabled and will be ignored"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should preserve maxOutputTokens for Nova 2 medium reasoning",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_preserve_maxOutputTokens_for_Nova_2_medium_reasoning()
    {
        var (result, body) = await Run(NovaModelId, TextResponse, NovaOptions("medium"));

        Assert.Equal(1024, body.GetProperty("inferenceConfig").GetProperty("maxTokens").GetInt32());
        AssertEqual(
            "{\"type\":\"enabled\",\"maxReasoningEffort\":\"medium\"}",
            Field(body, "reasoningConfig")!.Value
        );
        Assert.DoesNotContain(result.Warnings, warning => warning.Feature == "maxOutputTokens");
    }

    [Theory]
    [InlineData("xhigh")]
    [InlineData("max")]
    [UpstreamTest(
        Prefix + "should omit maxOutputTokens for Nova 2 portable reasoning \"%s\" coerced to high",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_omit_maxOutputTokens_for_Nova_2_portable_reasoning_coerced_to_high(
        string reasoning
    )
    {
        var (result, body) = await Run(NovaModelId, TextResponse, NovaOptions(reasoning));

        Assert.False(
            body.TryGetProperty("inferenceConfig", out var inference)
                && inference.TryGetProperty("maxTokens", out _)
        );
        AssertEqual(
            "{\"type\":\"enabled\",\"maxReasoningEffort\":\"high\"}",
            Field(body, "reasoningConfig")!.Value
        );
        Assert.Contains(result.Warnings, warning => warning.Feature == "maxOutputTokens");
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should omit maxOutputTokens for Nova 2 explicit max reasoning effort",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_omit_maxOutputTokens_for_Nova_2_explicit_max_reasoning_effort()
    {
        var (result, body) = await Run(
            NovaModelId,
            TextResponse,
            new LanguageModelCallOptions
            {
                Prompt = TestPrompt,
                MaxOutputTokens = 1024,
                ProviderOptions = Options(
                    "{\"amazonBedrock\":{\"reasoningConfig\":{\"type\":\"enabled\",\"maxReasoningEffort\":\"max\"}}}"
                ),
            }
        );

        Assert.False(
            body.TryGetProperty("inferenceConfig", out var inference)
                && inference.TryGetProperty("maxTokens", out _)
        );
        AssertEqual(
            "{\"type\":\"enabled\",\"maxReasoningEffort\":\"max\"}",
            Field(body, "reasoningConfig")!.Value
        );
        Assert.Contains(result.Warnings, warning => warning.Feature == "maxOutputTokens");
    }

    [Theory]
    [InlineData("amazonBedrock")]
    [InlineData("bedrock")]
    [UpstreamTest(
        Prefix + "should ignore portable max without warnings when %s reasoning effort is explicit",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_ignore_portable_max_without_warnings_when_reasoning_effort_is_explicit(
        string providerKey
    )
    {
        var (result, body) = await Run(
            NovaModelId,
            TextResponse,
            new LanguageModelCallOptions
            {
                Prompt = TestPrompt,
                Reasoning = "max",
                MaxOutputTokens = 1024,
                ProviderOptions = Options(
                    "{\""
                        + providerKey
                        + "\":{\"reasoningConfig\":{\"type\":\"enabled\",\"maxReasoningEffort\":\"low\"}}}"
                ),
            }
        );

        AssertEqual(
            "{\"type\":\"enabled\",\"maxReasoningEffort\":\"low\"}",
            Field(body, "reasoningConfig")!.Value
        );
        Assert.Equal(1024, body.GetProperty("inferenceConfig").GetProperty("maxTokens").GetInt32());
        Assert.Empty(result.Warnings);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should strip temperature, topP, topK for Anthropic models when reasoning enables thinking",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_strip_temperature_topP_topK_for_Anthropic_models_when_reasoning_enables_thinking()
    {
        var (result, body) = await Run(
            HaikuModelId,
            TextResponse,
            new LanguageModelCallOptions
            {
                Prompt = TestPrompt,
                Reasoning = "high",
                Temperature = 0.7,
                TopP = 0.9,
                TopK = 5,
            }
        );

        var inference = body.GetProperty("inferenceConfig");
        Assert.False(inference.TryGetProperty("temperature", out _));
        Assert.False(inference.TryGetProperty("topP", out _));
        Assert.False(inference.TryGetProperty("topK", out _));
        var warnings = result
            .Warnings.Select(warning => (warning.Type, warning.Feature, warning.Message))
            .ToArray();
        Assert.Contains(
            ("unsupported", "temperature", "temperature is not supported when thinking is enabled"),
            warnings
        );
        Assert.Contains(
            ("unsupported", "topP", "topP is not supported when thinking is enabled"),
            warnings
        );
        Assert.Contains(
            ("unsupported", "topK", "topK is not supported when thinking is enabled"),
            warnings
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should omit thinking for reasoning \"none\" on Claude 3",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_omit_thinking_for_reasoning_none_on_Claude_3()
    {
        var (_, body) = await Generate(HaikuModelId, "none");

        Assert.Null(Field(body, "thinking"));
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should send reasoning \"none\" directly for OpenAI models with unknown reasoning efforts",
        Coverage = UpstreamCoverage.Covered,
        Commit = "61a315e3331c0a147294fc1a391feba2631b3fa2"
    )]
    public async Task Should_send_reasoning_none_directly_for_OpenAI_models_with_unknown_reasoning_efforts()
    {
        var (result, body) = await Generate("us.openai.gpt-5.6-luna", "none");

        AssertEqual("{\"effort\":\"none\"}", Field(body, "reasoning")!.Value);
        Assert.Empty(result.Warnings);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should disable reasoning for Nova 2 models with reasoning \"none\"",
        Coverage = UpstreamCoverage.Covered,
        Commit = "61a315e3331c0a147294fc1a391feba2631b3fa2"
    )]
    public async Task Should_disable_reasoning_for_Nova_2_models_with_reasoning_none()
    {
        var (result, body) = await Generate(NovaModelId, "none");

        // Nova 2 reasoning is disabled unless a reasoning effort is sent.
        Assert.Null(Field(body, "reasoningConfig"));
        Assert.Empty(result.Warnings);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should warn for reasoning \"none\" on models without reasoning configuration",
        Coverage = UpstreamCoverage.Covered,
        Commit = "61a315e3331c0a147294fc1a391feba2631b3fa2"
    )]
    public async Task Should_warn_for_reasoning_none_on_models_without_reasoning_configuration()
    {
        var (result, _) = await Generate("us.amazon.nova-micro-v1:0", "none");

        Assert.Contains(result.Warnings, warning =>
            warning.Type == "unsupported" && warning.Feature == "reasoning"
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should map reasoning \"none\" to the lowest effort for OpenAI models",
        Coverage = UpstreamCoverage.Covered,
        Commit = "61a315e3331c0a147294fc1a391feba2631b3fa2"
    )]
    public async Task Should_map_reasoning_none_to_the_lowest_effort_for_OpenAI_models()
    {
        var (result, body) = await Generate(OpenAiModelId, "none");

        Assert.Equal("low", Field(body, "reasoning_effort")!.Value.GetString());
        Assert.Contains(result.Warnings, warning =>
            warning.Type == "compatibility"
            && warning.Feature == "reasoning"
            && warning.Message
                == "reasoning \"none\" is not directly supported by this model. mapped to effort \"low\"."
        );
    }

    [Theory]
    [InlineData("low")]
    [InlineData("medium")]
    [InlineData("high")]
    [InlineData("xhigh")]
    [InlineData("max")]
    [UpstreamTest(
        Prefix + "should map reasoning \"%s\" directly to nested reasoning.effort for Amazon Ergo",
        Coverage = UpstreamCoverage.Covered,
        Commit = "f82fe83ff7ace86424d07315aa63afca8932ea91"
    )]
    public async Task Should_map_reasoning_directly_to_nested_reasoning_effort_for_Amazon_Ergo(
        string reasoning
    )
    {
        var (result, body) = await Generate(ErgoModelId, reasoning);

        AssertEqual(
            "{\"reasoning\":{\"effort\":\"" + reasoning + "\"}}",
            body.GetProperty("additionalModelRequestFields")
        );
        Assert.Empty(result.Warnings);
    }

    [Theory]
    [InlineData("none")]
    [InlineData("minimal")]
    [UpstreamTest(
        Prefix + "should map reasoning \"%s\" to the lowest effort for Amazon Ergo",
        Coverage = UpstreamCoverage.Covered,
        Commit = "f82fe83ff7ace86424d07315aa63afca8932ea91"
    )]
    public async Task Should_map_reasoning_to_the_lowest_effort_for_Amazon_Ergo(string reasoning)
    {
        var (result, body) = await Generate(ErgoModelId, reasoning);

        AssertEqual(
            "{\"reasoning\":{\"effort\":\"low\"}}",
            body.GetProperty("additionalModelRequestFields")
        );
        var warning = Assert.Single(result.Warnings);
        Assert.Equal("compatibility", warning.Type);
        Assert.Equal("reasoning", warning.Feature);
        Assert.Equal(
            "reasoning \""
                + reasoning
                + "\" is not directly supported by this model. mapped to effort \"low\".",
            warning.Message
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should keep a requested reasoning summary when mapping reasoning for Amazon Ergo",
        Coverage = UpstreamCoverage.Covered,
        Commit = "f82fe83ff7ace86424d07315aa63afca8932ea91"
    )]
    public async Task Should_keep_a_requested_reasoning_summary_when_mapping_reasoning_for_Amazon_Ergo()
    {
        var (result, body) = await Generate(
            ErgoModelId,
            "high",
            "{\"amazonBedrock\":{\"additionalModelRequestFields\":{\"reasoning\":{\"summary\":\"auto\"}}}}"
        );

        AssertEqual(
            "{\"reasoning\":{\"summary\":\"auto\",\"effort\":\"high\"}}",
            body.GetProperty("additionalModelRequestFields")
        );
        Assert.Empty(result.Warnings);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should not send a reasoning effort for Amazon Ergo without a reasoning setting",
        Coverage = UpstreamCoverage.Covered,
        Commit = "f82fe83ff7ace86424d07315aa63afca8932ea91"
    )]
    public async Task Should_not_send_a_reasoning_effort_for_Amazon_Ergo_without_a_reasoning_setting()
    {
        var (result, body) = await Run(
            ErgoModelId,
            TextResponse,
            new LanguageModelCallOptions { Prompt = TestPrompt }
        );

        Assert.False(body.TryGetProperty("additionalModelRequestFields", out _));
        Assert.Empty(result.Warnings);
    }

    [Theory]
    [InlineData("xhigh")]
    [InlineData("max")]
    [UpstreamTest(
        Prefix + "should coerce portable reasoning \"%s\" to high for Nova 2 with a warning",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_coerce_portable_reasoning_to_high_for_Nova_2_with_a_warning(
        string reasoning
    )
    {
        var (result, body) = await Generate(NovaModelId, reasoning);

        AssertEqual(
            "{\"type\":\"enabled\",\"maxReasoningEffort\":\"high\"}",
            Field(body, "reasoningConfig")!.Value
        );
        AssertWarnings(
            result,
            (
                "compatibility",
                "reasoning",
                "reasoning \""
                    + reasoning
                    + "\" is not directly supported by this model. mapped to effort \"high\"."
            )
        );
    }

    // Upstream cases 5 and 6 pass undefined fields, which serialize to the same options as {} and { type: 'enabled' }.
    [Theory]
    [InlineData("high", "{\"type\":\"enabled\"}")]
    [InlineData("high", "{}")]
    [InlineData("max", "{\"type\":\"enabled\"}")]
    [InlineData("max", "{}")]
    [UpstreamTest(
        Prefix + "should derive portable %s effort with partial Nova 2 reasoningConfig %j",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_derive_portable_effort_with_partial_Nova_2_reasoningConfig(
        string reasoning,
        string reasoningConfig
    )
    {
        var (result, body) = await Generate(
            NovaModelId,
            reasoning,
            "{\"amazonBedrock\":{\"reasoningConfig\":" + reasoningConfig + "}}"
        );

        AssertEqual(
            "{\"type\":\"enabled\",\"maxReasoningEffort\":\"high\"}",
            Field(body, "reasoningConfig")!.Value
        );
        if (reasoning == "max")
        {
            AssertWarnings(
                result,
                (
                    "compatibility",
                    "reasoning",
                    "reasoning \"max\" is not directly supported by this model. mapped to effort \"high\"."
                )
            );
        }
        else
        {
            Assert.Empty(result.Warnings);
        }
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should ignore portable reasoning for models without known reasoning support",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_ignore_portable_reasoning_for_models_without_known_reasoning_support()
    {
        var (result, body) = await Generate(NovaMicroModelId, "high");

        Assert.Null(Field(body, "reasoningConfig"));
        AssertWarnings(
            result,
            (
                "unsupported",
                "reasoning",
                "Portable reasoning is not supported for this model and will be ignored. If the model supports a provider-specific reasoning configuration, use providerOptions.amazonBedrock.reasoningConfig."
            )
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should forward explicit reasoningConfig for models without known reasoning support",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_forward_explicit_reasoningConfig_for_models_without_known_reasoning_support()
    {
        var (_, body) = await Run(
            NovaMicroModelId,
            TextResponse,
            new LanguageModelCallOptions
            {
                Prompt = TestPrompt,
                ProviderOptions = Options(
                    "{\"amazonBedrock\":{\"reasoningConfig\":{\"type\":\"enabled\",\"maxReasoningEffort\":\"high\"}}}"
                ),
            }
        );

        AssertEqual(
            "{\"type\":\"enabled\",\"maxReasoningEffort\":\"high\"}",
            Field(body, "reasoningConfig")!.Value
        );
    }

    [Theory]
    [InlineData("minimal", "amazonBedrock")]
    [InlineData("high", "amazonBedrock")]
    [InlineData("high", "bedrock")]
    [InlineData("max", "amazonBedrock")]
    [InlineData("max", "bedrock")]
    [UpstreamTest(
        Prefix
            + "should preserve an explicit budget and derive enabled thinking with portable %s reasoning under %s",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_preserve_an_explicit_budget_and_derive_enabled_thinking_with_portable_reasoning(
        string reasoning,
        string providerKey
    )
    {
        var (result, body) = await Run(
            HaikuModelId,
            TextResponse,
            new LanguageModelCallOptions
            {
                Prompt = TestPrompt,
                Reasoning = reasoning,
                MaxOutputTokens = 1024,
                ProviderOptions = Options(
                    "{\"" + providerKey + "\":{\"reasoningConfig\":{\"budgetTokens\":5000}}}"
                ),
            }
        );

        AssertEqual(
            "{\"type\":\"enabled\",\"budget_tokens\":5000}",
            Field(body, "thinking")!.Value
        );
        Assert.Equal(6024, body.GetProperty("inferenceConfig").GetProperty("maxTokens").GetInt32());
        Assert.Null(Field(body, "output_config"));
        Assert.Empty(result.Warnings);
    }

    [Theory]
    [InlineData("minimal")]
    [InlineData("max")]
    [UpstreamTest(
        Prefix + "should fill adaptive thinking type without mapping overridden %s effort",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_fill_adaptive_thinking_type_without_mapping_overridden_effort(
        string reasoning
    )
    {
        var (result, body) = await Generate(
            NewerAnthropicModelId,
            reasoning,
            "{\"amazonBedrock\":{\"reasoningConfig\":{\"maxReasoningEffort\":\"low\"}}}"
        );

        AssertEqual("{\"type\":\"adaptive\"}", Field(body, "thinking")!.Value);
        Assert.Equal("low", Field(body, "output_config")!.Value.GetProperty("effort").GetString());
        Assert.Empty(result.Warnings);
    }

    [Fact]
    [UpstreamTest(
        Prefix
            + "should fill enabled Nova thinking without mapping an explicit effort-only override",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_fill_enabled_Nova_thinking_without_mapping_an_explicit_effort_only_override()
    {
        var (result, body) = await Generate(
            NovaModelId,
            "max",
            "{\"amazonBedrock\":{\"reasoningConfig\":{\"maxReasoningEffort\":\"low\"}}}"
        );

        AssertEqual(
            "{\"type\":\"enabled\",\"maxReasoningEffort\":\"low\"}",
            Field(body, "reasoningConfig")!.Value
        );
        Assert.Empty(result.Warnings);
    }

    [Theory]
    [InlineData("none")]
    [InlineData("high")]
    [InlineData("max")]
    [UpstreamTest(
        Prefix + "should preserve disabled thinking with portable %s and explicit budget/effort",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_preserve_disabled_thinking_with_portable_reasoning_and_explicit_budget_effort(
        string reasoning
    )
    {
        var (result, body) = await Generate(
            NewerAnthropicModelId,
            reasoning,
            "{\"amazonBedrock\":{\"reasoningConfig\":{\"type\":\"disabled\",\"budgetTokens\":5000,\"maxReasoningEffort\":\"low\"}}}"
        );

        AssertEqual("{\"type\":\"disabled\"}", Field(body, "thinking")!.Value);
        Assert.Null(Field(body, "output_config"));
        Assert.Empty(result.Warnings);
    }

    [Theory]
    [InlineData("amazonBedrock")]
    [InlineData("bedrock")]
    [UpstreamTest(
        Prefix
            + "should derive a portable budget with type-only %s reasoningConfig for older Anthropic models",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_derive_a_portable_budget_with_type_only_reasoningConfig_for_older_Anthropic_models(
        string providerKey
    )
    {
        var (result, body) = await Generate(
            HaikuModelId,
            "high",
            "{\"" + providerKey + "\":{\"reasoningConfig\":{\"type\":\"enabled\"}}}"
        );

        AssertEqual(
            "{\"type\":\"enabled\",\"budget_tokens\":" + (int)Math.Round(4096 * 0.6) + "}",
            Field(body, "thinking")!.Value
        );
        Assert.Empty(result.Warnings);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should not map or warn about portable max when reasoningConfig disables thinking",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_not_map_or_warn_about_portable_max_when_reasoningConfig_disables_thinking()
    {
        var (result, body) = await Run(
            NovaModelId,
            TextResponse,
            new LanguageModelCallOptions
            {
                Prompt = TestPrompt,
                Reasoning = "max",
                MaxOutputTokens = 1024,
                ProviderOptions = Options(
                    "{\"amazonBedrock\":{\"reasoningConfig\":{\"type\":\"disabled\"}}}"
                ),
            }
        );

        Assert.Null(Field(body, "reasoningConfig"));
        Assert.Equal(1024, body.GetProperty("inferenceConfig").GetProperty("maxTokens").GetInt32());
        Assert.Empty(result.Warnings);
    }

    private static LanguageModelCallOptions NovaOptions(string reasoning) =>
        new()
        {
            Prompt = TestPrompt,
            Reasoning = reasoning,
            MaxOutputTokens = 1024,
        };

    private static Task<(LanguageModelGenerateResult Result, JsonElement Body)> Generate(
        string modelId,
        string reasoning,
        string? providerOptions = null
    )
    {
        return Run(
            modelId,
            TextResponse,
            new LanguageModelCallOptions
            {
                Prompt = TestPrompt,
                Reasoning = reasoning,
                ProviderOptions = providerOptions == null ? null : Options(providerOptions),
            }
        );
    }

    // Reads requestBody.additionalModelRequestFields?.<name>, which is undefined when either level is missing.
    private static JsonElement? Field(JsonElement body, string name)
    {
        return
            body.TryGetProperty("additionalModelRequestFields", out var fields)
            && fields.TryGetProperty(name, out var value)
            ? value
            : null;
    }
}
