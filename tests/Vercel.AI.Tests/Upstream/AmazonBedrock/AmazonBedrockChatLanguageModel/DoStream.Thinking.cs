// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;
using static Vercel.AI.Tests.Upstream.AmazonBedrock.BedrockStreamSupport;

namespace Vercel.AI.Tests.Upstream.AmazonBedrock.AmazonBedrockChatLanguageModel;

public sealed partial class DoStreamTests
{
    [Theory]
    [InlineData("portable")]
    [InlineData("explicit")]
    [UpstreamTest(
        Suite + "should omit disabled thinking on Claude 3 in streams for %s configuration",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task Should_omit_disabled_thinking_on_Claude_3_in_streams_for_configuration(
        string source
    )
    {
        var handler = Chunks(StopOnly);
        var parts = await Stream(
            handler,
            source == "portable"
                ? new LanguageModelCallOptions { Prompt = TestPrompt, Reasoning = "none" }
                : new LanguageModelCallOptions
                {
                    Prompt = TestPrompt,
                    ProviderOptions = Options(
                        """{"amazonBedrock":{"reasoningConfig":{"type":"disabled"}}}"""
                    ),
                }
        );

        Assert.False(handler.BodyJson.TryGetProperty("additionalModelRequestFields", out _));
        Assert.Equal("stream-start warnings=0", Render(parts[0]));
    }
}
