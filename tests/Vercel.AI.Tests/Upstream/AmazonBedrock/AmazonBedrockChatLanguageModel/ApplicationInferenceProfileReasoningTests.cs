// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;
using static Vercel.AI.Tests.Upstream.AmazonBedrock.AmazonBedrockChatLanguageModel.DoGenerateTests;

namespace Vercel.AI.Tests.Upstream.AmazonBedrock.AmazonBedrockChatLanguageModel;

/// <summary>Port of <c>amazon-bedrock-chat-language-model.test.ts</c> &gt; <c>application inference profile reasoning</c>.</summary>
public sealed class ApplicationInferenceProfileReasoningTests
{
    private const string ApplicationProfileArn =
        "arn:aws:bedrock:us-east-1:123456789012:application-inference-profile/custom-profile";

    private const string ReasoningResponse =
        """{"output":{"message":{"role":"assistant","content":[{"reasoningContent":{"reasoningText":{"text":"The response should be OK.","signature":"test-signature"}}},{"text":"OK"}]}},"stopReason":"end_turn","usage":{"inputTokens":1,"outputTokens":1,"totalTokens":2}}""";

    [Fact]
    [UpstreamTest(
        "packages/amazon-bedrock/src/amazon-bedrock-chat-language-model.test.ts::application inference profile reasoning::returns reasoning for an Anthropic application inference profile ARN when budgetTokens is configured",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Returns_reasoning_for_an_Anthropic_application_inference_profile_ARN_when_budgetTokens_is_configured()
    {
        var (result, body) = await Run(
            ApplicationProfileArn,
            ReasoningResponse,
            new LanguageModelCallOptions
            {
                Prompt = TestPrompt,
                MaxOutputTokens = 1100,
                ProviderOptions = Options(
                    """{"bedrock":{"reasoningConfig":{"type":"enabled","budgetTokens":1024}}}"""
                ),
            }
        );

        var reasoning = Assert.Single(result.Content.OfType<GeneratedReasoning>());
        Assert.Equal("The response should be OK.", reasoning.Text);
        AssertMatches(
            """{"amazonBedrock":{"signature":"test-signature"}}""",
            reasoning.ProviderMetadata!.Value
        );
        AssertEqual(
            """{"type":"enabled","budget_tokens":1024}""",
            body.GetProperty("additionalModelRequestFields").GetProperty("thinking")
        );
        Assert.DoesNotContain(result.Warnings, warning =>
            warning.Type == "unsupported" && warning.Feature == "budgetTokens"
        );
    }
}
