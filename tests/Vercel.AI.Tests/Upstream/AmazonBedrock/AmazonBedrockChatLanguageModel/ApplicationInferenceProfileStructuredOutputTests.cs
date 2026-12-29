// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.AmazonBedrock;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.Upstream.AmazonBedrock.AmazonBedrockChatLanguageModel.DoGenerateTests;

namespace Vercel.AI.Tests.Upstream.AmazonBedrock.AmazonBedrockChatLanguageModel;

/// <summary>Port of <c>amazon-bedrock-chat-language-model.test.ts</c> &gt; <c>application inference profile structured output</c>.</summary>
public sealed class ApplicationInferenceProfileStructuredOutputTests
{
    private const string ApplicationProfileArn =
        "arn:aws:bedrock:us-east-1:123456789012:application-inference-profile/custom-profile";

    [Theory]
    [InlineData("outputFormat")]
    [InlineData("auto")]
    [UpstreamTest(
        "packages/amazon-bedrock/src/amazon-bedrock-chat-language-model.test.ts::application inference profile structured output::uses native structured output in %s mode when the Anthropic family is declared",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Uses_native_structured_output_in_mode_when_the_Anthropic_family_is_declared(
        string structuredOutputMode
    )
    {
        var handler = new BedrockRecordingHandler(
            """{"output":{"message":{"role":"assistant","content":[{"text":"{\"name\":\"Test\"}"}]}},"stopReason":"end_turn","usage":{"inputTokens":1,"outputTokens":1,"totalTokens":2}}"""
        );
        var provider = global::Vercel.AI.AmazonBedrock.AmazonBedrockProvider.Create(
            new AmazonBedrockOptions
            {
                Region = "us-east-1",
                AccessKeyId = "test-access-key",
                SecretAccessKey = "test-secret",
                UtcNow = () => new DateTimeOffset(2020, 1, 1, 0, 0, 0, TimeSpan.Zero),
            },
            handler
        );
        var model = provider.LanguageModel(
            ApplicationProfileArn,
            new AmazonBedrockChatModelSettings
            {
                ModelFamily = AmazonBedrockChatModelFamily.Anthropic,
            }
        );
        using var schema = JsonDocument.Parse(
            """{"type":"object","properties":{"name":{"type":"string"}},"required":["name"]}"""
        );

        await model.DoGenerateAsync(
            new LanguageModelCallOptions
            {
                Prompt = TestPrompt,
                JsonSchema = schema.RootElement.Clone(),
                ProviderOptions = Options(
                    "{\"amazonBedrock\":{\"structuredOutputMode\":\""
                        + structuredOutputMode
                        + "\"}}"
                ),
            },
            CancellationToken.None
        );

        using var body = JsonDocument.Parse(handler.Body);
        Assert.False(body.RootElement.TryGetProperty("toolConfig", out _));
        AssertEqual(
            """{"type":"json_schema","schema":{"type":"object","additionalProperties":false,"properties":{"name":{"type":"string"}},"required":["name"]}}""",
            body.RootElement.GetProperty("additionalModelRequestFields")
                .GetProperty("output_config")
                .GetProperty("format")
        );
    }
}
