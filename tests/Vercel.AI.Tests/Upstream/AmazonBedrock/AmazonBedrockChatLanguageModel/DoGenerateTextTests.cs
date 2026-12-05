// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;
using static Vercel.AI.Tests.Upstream.AmazonBedrock.AmazonBedrockChatLanguageModel.DoGenerateTests;

namespace Vercel.AI.Tests.Upstream.AmazonBedrock.AmazonBedrockChatLanguageModel;

public sealed class DoGenerateTextTests
{
    private const string Prefix =
        "packages/amazon-bedrock/src/amazon-bedrock-chat-language-model.test.ts::doGenerate > text::";

    private const string Usage = "{\"inputTokens\":1,\"outputTokens\":2,\"totalTokens\":3}";

    [Theory]
    [InlineData("undefined")]
    [InlineData("null")]
    [UpstreamTest(
        Prefix + "should ignore citation content when generated content is %s",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_ignore_citation_content_when_generated_content_is_undefined_or_null(
        string generatedContent
    )
    {
        // undefined is a missing property in JSON, null is an explicit null.
        var content =
            generatedContent == "null" ? "\"content\":null,\"citations\":[]" : "\"citations\":[]";
        var result = await GenerateWithId(
            ResponseWith("[{\"citationsContent\":{" + content + "}}]", "end_turn", usageJson: Usage)
        );

        Assert.Empty(result.Content);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should ignore citation generated content without text",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_ignore_citation_generated_content_without_text()
    {
        var result = await GenerateWithId(
            ResponseWith(
                "[{\"citationsContent\":{\"content\":[{},{\"text\":null},{\"text\":\"Response\"}],\"citations\":[]}}]",
                "end_turn",
                usageJson: Usage
            )
        );

        Assert.Equal("Response", Assert.IsType<GeneratedText>(Assert.Single(result.Content)).Text);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "should prefer regular text when citation content is also present",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_prefer_regular_text_when_citation_content_is_also_present()
    {
        var result = await GenerateWithId(
            ResponseWith(
                "[{\"text\":\"Canonical response\",\"citationsContent\":{\"content\":[{\"text\":\"Duplicate response\"}],\"citations\":[]}}]",
                "end_turn",
                usageJson: Usage
            )
        );

        Assert.Equal(
            "Canonical response",
            Assert.IsType<GeneratedText>(Assert.Single(result.Content)).Text
        );
    }
}
