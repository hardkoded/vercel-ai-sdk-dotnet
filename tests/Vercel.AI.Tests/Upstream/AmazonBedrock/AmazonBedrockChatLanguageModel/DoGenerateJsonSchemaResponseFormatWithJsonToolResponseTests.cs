// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;

namespace Vercel.AI.Tests.Upstream.AmazonBedrock.AmazonBedrockChatLanguageModel;

public sealed class DoGenerateJsonSchemaResponseFormatWithJsonToolResponseTests
{
    [Fact]
    [UpstreamTest(
        "packages/amazon-bedrock/src/amazon-bedrock-chat-language-model.test.ts::doGenerate > json schema response format with json tool response::should set isJsonResponseFromTool in provider metadata",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_set_isJsonResponseFromTool_in_provider_metadata()
    {
        var (result, _) = await DoGenerateTests.Run(
            DoGenerateTests.HaikuModelId,
            "{\"output\":{\"message\":{\"role\":\"assistant\",\"content\":[{\"toolUse\":{\"toolUseId\":\"json-tool-id\",\"name\":\"json\",\"input\":{\"elements\":[{\"location\":\"San Francisco\",\"temperature\":-5,\"condition\":\"snowy\"},{\"location\":\"London\",\"temperature\":0,\"condition\":\"snowy\"}]}}}]}},\"usage\":{\"inputTokens\":15,\"outputTokens\":42,\"totalTokens\":57},\"stopReason\":\"tool_use\"}",
            new LanguageModelCallOptions
            {
                Prompt = new ModelMessage[] { new UserModelMessage("Test") },
                JsonSchema = DoGenerateTests.Json(
                    "{\"type\":\"object\",\"properties\":{\"elements\":{\"type\":\"array\",\"items\":{\"type\":\"object\",\"properties\":{\"location\":{\"type\":\"string\"},\"temperature\":{\"type\":\"number\"},\"condition\":{\"type\":\"string\"}},\"required\":[\"location\",\"temperature\",\"condition\"]}}},\"required\":[\"elements\"],\"additionalProperties\":false,\"$schema\":\"http://json-schema.org/draft-07/schema#\"}"
                ),
            }
        );

        Assert.True(
            result
                .ProviderMetadata!.Value.GetProperty("bedrock")
                .GetProperty("isJsonResponseFromTool")
                .GetBoolean()
        );
    }
}
