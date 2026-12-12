// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.OpenAI;

namespace Vercel.AI.Tests.Upstream.OpenAI.OpenAICapabilities;

/// <summary>Port of <c>openai-language-model-capabilities.test.ts</c> &gt; <c>getOpenAILanguageModelCapabilities &gt; discontinued models</c>.</summary>
public sealed class DiscontinuedModelsTests
{
    [Theory]
    [InlineData("gpt-4.1-nano")]
    [InlineData("gpt-image-1-mini")]
    [InlineData("gpt-image-1.5")]
    [InlineData("gpt-5.3-chat-latest")]
    [InlineData("gpt-5.2-chat-latest")]
    [InlineData("gpt-5.1-codex-mini")]
    [InlineData("gpt-5.1-codex")]
    [InlineData("gpt-5.1-chat-latest")]
    [InlineData("gpt-5-codex")]
    [InlineData("gpt-5-chat-latest")]
    [InlineData("gpt-image-1")]
    [InlineData("dall-e-3")]
    [InlineData("dall-e-2")]
    [UpstreamTest(
        "packages/openai/src/openai-language-model-capabilities.test.ts::getOpenAILanguageModelCapabilities > discontinued models::%s stays listed with its discontinued flag",
        Coverage = UpstreamCoverage.Covered,
        Commit = "90191020fcd1a076735b64009e2c9b02893e43df"
    )]
    public void Stays_listed_with_its_discontinued_flag(string modelId)
    {
        Assert.True(OpenAIModelCatalog.Catalog[modelId].Discontinued);
    }
}
