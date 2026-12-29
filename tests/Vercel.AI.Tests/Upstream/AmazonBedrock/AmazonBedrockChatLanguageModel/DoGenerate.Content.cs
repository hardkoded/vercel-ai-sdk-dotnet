// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.AmazonBedrock;
using Vercel.AI.Provider;

namespace Vercel.AI.Tests.Upstream.AmazonBedrock.AmazonBedrockChatLanguageModel;

public sealed partial class DoGenerateTests
{
    private const string ContentPrefix =
        "packages/amazon-bedrock/src/amazon-bedrock-chat-language-model.test.ts::doGenerate::";

    internal static string ResponseWith(
        string contentJson,
        string stopReason = "stop_sequence",
        string? extraFields = null,
        string usageJson = "{\"inputTokens\":4,\"outputTokens\":34,\"totalTokens\":38}"
    ) =>
        "{\"output\":{\"message\":{\"role\":\"assistant\",\"content\":"
        + contentJson
        + "}},\"usage\":"
        + usageJson
        + ",\"stopReason\":\""
        + stopReason
        + "\""
        + (extraFields is null ? string.Empty : "," + extraFields)
        + "}";

    // Like upstream's test model, which is built with generateId: () => 'test-id'.
    internal static async Task<LanguageModelGenerateResult> GenerateWithId(
        string response,
        LanguageModelCallOptions? options = null,
        string modelId = HaikuModelId,
        BedrockRecordingHandler? recorder = null
    )
    {
        var handler = recorder ?? new BedrockRecordingHandler(response);
        var provider = global::Vercel.AI.AmazonBedrock.AmazonBedrockProvider.Create(
            new AmazonBedrockOptions
            {
                Region = "us-east-1",
                AccessKeyId = "test-access-key",
                SecretAccessKey = "test-secret",
                GenerateId = () => "test-id",
                UtcNow = () => new DateTimeOffset(2020, 1, 1, 0, 0, 0, TimeSpan.Zero),
            },
            handler
        );
        return await provider
            .LanguageModel(modelId)
            .DoGenerateAsync(
                options ?? new LanguageModelCallOptions { Prompt = TestPrompt },
                CancellationToken.None
            );
    }

    [Fact]
    [UpstreamTest(
        ContentPrefix + "should generate an ID when toolUseId is empty",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_generate_an_ID_when_toolUseId_is_empty()
    {
        var result = await GenerateWithId(
            "{\"output\":{\"message\":{\"role\":\"assistant\",\"content\":[{\"toolUse\":{\"toolUseId\":\"\",\"name\":\"test-tool\",\"input\":{\"value\":\"test\"}}}]}},\"stopReason\":\"tool_use\",\"usage\":{\"inputTokens\":1,\"outputTokens\":1,\"totalTokens\":2}}"
        );

        var call = Assert.IsType<GeneratedToolCall>(Assert.Single(result.Content));
        Assert.Equal("test-id", call.ToolCallId);
        Assert.Equal("test-tool", call.ToolName);
        Assert.Equal("{\"value\":\"test\"}", call.ArgumentsJson);
        Assert.Null(call.ProviderMetadata);
    }

    [Fact]
    [UpstreamTest(
        ContentPrefix + "should handle stop_sequence: null when stopReason is tool_use",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_handle_stop_sequence_null_when_stopReason_is_tool_use()
    {
        using var schema = JsonDocument.Parse(
            "{\"type\":\"object\",\"properties\":{\"query\":{\"type\":\"string\"}},\"required\":[\"query\"],\"additionalProperties\":false}"
        );
        var result = await GenerateWithId(
            ResponseWith(
                "[{\"text\":\"I'll query your Salesforce...\"},{\"toolUse\":{\"toolUseId\":\"tool-use-id\",\"name\":\"querySalesforce\",\"input\":{\"query\":\"SELECT Id FROM Account\"}}}]",
                "tool_use",
                "\"additionalModelResponseFields\":{\"delta\":{\"stop_sequence\":null}}",
                "{\"inputTokens\":10,\"outputTokens\":20,\"totalTokens\":30}"
            ),
            new LanguageModelCallOptions
            {
                Prompt = TestPrompt,
                Tools = new[]
                {
                    new LanguageModelTool(
                        "querySalesforce",
                        "Query Salesforce",
                        schema.RootElement.Clone()
                    ),
                },
            }
        );

        Assert.Equal(FinishReason.ToolCalls, result.FinishReason);
        Assert.Equal("tool_use", result.RawFinishReason);
        Assert.Equal(2, result.Content.Count);
        Assert.Equal(
            "I'll query your Salesforce...",
            Assert.IsType<GeneratedText>(result.Content[0]).Text
        );
        var call = Assert.IsType<GeneratedToolCall>(result.Content[1]);
        Assert.Equal("tool-use-id", call.ToolCallId);
        Assert.Equal("querySalesforce", call.ToolName);
        Assert.Equal("{\"query\":\"SELECT Id FROM Account\"}", call.ArgumentsJson);
        AssertEqual(
            "{\"amazonBedrock\":{\"stopSequence\":null},\"bedrock\":{\"stopSequence\":null}}",
            result.ProviderMetadata!.Value
        );
    }

    [Fact]
    [UpstreamTest(
        ContentPrefix
            + "should correctly parse delta.stop_sequence structure from additionalModelResponseFields",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_correctly_parse_delta_stop_sequence_structure_from_additionalModelResponseFields()
    {
        var result = await GenerateWithId(
            ResponseWith(
                "[{\"text\":\"Response text\"}]",
                "stop_sequence",
                "\"additionalModelResponseFields\":{\"delta\":{\"stop_sequence\":\"CUSTOM_STOP\"},\"otherField\":\"value\"}",
                "{\"inputTokens\":10,\"outputTokens\":20,\"totalTokens\":30}"
            ),
            new LanguageModelCallOptions
            {
                Prompt = TestPrompt,
                StopSequences = new[] { "CUSTOM_STOP" },
            }
        );

        Assert.Equal(
            "CUSTOM_STOP",
            result
                .ProviderMetadata!.Value.GetProperty("bedrock")
                .GetProperty("stopSequence")
                .GetString()
        );
        Assert.Equal(FinishReason.Stop, result.FinishReason);
        Assert.Equal("stop_sequence", result.RawFinishReason);
    }

    [Fact]
    [UpstreamTest(
        ContentPrefix + "should extract reasoning text with signature",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_extract_reasoning_text_with_signature()
    {
        var result = await GenerateWithId(
            ResponseWith(
                "[{\"reasoningContent\":{\"reasoningText\":{\"text\":\"I need to think about this problem carefully...\",\"signature\":\"abc123signature\"}}},{\"type\":\"text\",\"text\":\"The answer is 42.\"}]"
            )
        );

        Assert.Equal(2, result.Content.Count);
        var reasoning = Assert.IsType<GeneratedReasoning>(result.Content[0]);
        Assert.Equal("I need to think about this problem carefully...", reasoning.Text);
        AssertEqual(
            "{\"amazonBedrock\":{\"signature\":\"abc123signature\"},\"bedrock\":{\"signature\":\"abc123signature\"}}",
            reasoning.ProviderMetadata!.Value
        );
        Assert.Equal("The answer is 42.", Assert.IsType<GeneratedText>(result.Content[1]).Text);
    }

    [Fact]
    [UpstreamTest(
        ContentPrefix + "should preserve empty text blocks between reasoning blocks",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_preserve_empty_text_blocks_between_reasoning_blocks()
    {
        var result = await GenerateWithId(
            ResponseWith(
                "[{\"reasoningContent\":{\"reasoningText\":{\"text\":\"thinking...\",\"signature\":\"sig-1\"}}},{\"text\":\"\"},{\"reasoningContent\":{\"reasoningText\":{\"text\":\"more thinking...\",\"signature\":\"sig-2\"}}},{\"text\":\"The answer is 42.\"}]"
            )
        );

        Assert.Equal(4, result.Content.Count);
        var first = Assert.IsType<GeneratedReasoning>(result.Content[0]);
        Assert.Equal("thinking...", first.Text);
        AssertEqual(
            "{\"amazonBedrock\":{\"signature\":\"sig-1\"},\"bedrock\":{\"signature\":\"sig-1\"}}",
            first.ProviderMetadata!.Value
        );
        Assert.Equal("", Assert.IsType<GeneratedText>(result.Content[1]).Text);
        var second = Assert.IsType<GeneratedReasoning>(result.Content[2]);
        Assert.Equal("more thinking...", second.Text);
        AssertEqual(
            "{\"amazonBedrock\":{\"signature\":\"sig-2\"},\"bedrock\":{\"signature\":\"sig-2\"}}",
            second.ProviderMetadata!.Value
        );
        Assert.Equal("The answer is 42.", Assert.IsType<GeneratedText>(result.Content[3]).Text);
    }

    [Fact]
    [UpstreamTest(
        ContentPrefix + "should extract redacted reasoning",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_extract_redacted_reasoning()
    {
        var result = await GenerateWithId(
            ResponseWith(
                "[{\"reasoningContent\":{\"redactedReasoning\":{\"data\":\"redacted-reasoning-data\"}}},{\"type\":\"text\",\"text\":\"The answer is 42.\"}]"
            )
        );

        Assert.Equal(2, result.Content.Count);
        var reasoning = Assert.IsType<GeneratedReasoning>(result.Content[0]);
        Assert.Equal("", reasoning.Text);
        AssertEqual(
            "{\"amazonBedrock\":{\"redactedData\":\"redacted-reasoning-data\"},\"bedrock\":{\"redactedData\":\"redacted-reasoning-data\"}}",
            reasoning.ProviderMetadata!.Value
        );
        Assert.Equal("The answer is 42.", Assert.IsType<GeneratedText>(result.Content[1]).Text);
    }

    [Fact]
    [UpstreamTest(
        ContentPrefix + "should expose reasoning redacted as `redactedContent` for replay",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_expose_reasoning_redacted_as_redactedContent_for_replay()
    {
        var result = await GenerateWithId(
            ResponseWith(
                "[{\"reasoningContent\":{\"redactedContent\":\"encrypted-reasoning-payload\"}},{\"type\":\"text\",\"text\":\"The answer is 42.\"}]"
            )
        );

        Assert.Equal(2, result.Content.Count);
        var reasoning = Assert.IsType<GeneratedReasoning>(result.Content[0]);
        Assert.Equal("", reasoning.Text);
        AssertEqual(
            "{\"amazonBedrock\":{\"redactedContent\":\"encrypted-reasoning-payload\"},\"bedrock\":{\"redactedContent\":\"encrypted-reasoning-payload\"}}",
            reasoning.ProviderMetadata!.Value
        );
        Assert.Equal("The answer is 42.", Assert.IsType<GeneratedText>(result.Content[1]).Text);
    }
}
