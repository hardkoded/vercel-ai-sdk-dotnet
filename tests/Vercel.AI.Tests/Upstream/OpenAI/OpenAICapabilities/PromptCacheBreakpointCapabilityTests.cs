// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.OpenAI;
using Vercel.AI.Provider;

namespace Vercel.AI.Tests.Upstream.OpenAI.OpenAICapabilities;

/// <summary>Port of <c>openai-language-model-capabilities.test.ts</c> &gt; <c>getOpenAILanguageModelCapabilities &gt; prompt cache breakpoint capability</c>.</summary>
public sealed class PromptCacheBreakpointCapabilityTests
{
    [Theory]
    [InlineData("gpt-6.3-astra", "true")]
    [InlineData("gpt-6-sol", "true")]
    [InlineData("gpt-6-sol-2026-09-01", "true")]
    [InlineData("gpt-5.6", "true")]
    [InlineData("gpt-5.6-luna", "true")]
    [InlineData("gpt-5.5", "false")]
    [InlineData("gpt-5.5-2026-04-23", "false")]
    [InlineData("gpt-5", "false")]
    [InlineData("gpt-4.1-mini", "false")]
    [InlineData("gpt-4o", "false")]
    [InlineData("o4-mini", "false")]
    [InlineData("gpt-99", "true")]
    [InlineData("custom-model", "unknown")]
    [InlineData("ft:gpt-4o-mini-2024-07-18:my-org::abc123", "unknown")]
    [UpstreamTest(
        "packages/openai/src/openai-language-model-capabilities.test.ts::getOpenAILanguageModelCapabilities > prompt cache breakpoint capability::%s: %s",
        Coverage = UpstreamCoverage.Covered,
        Commit = "8f41a5189c83a5eda00f3a7795dc5fce1c356513"
    )]
    public void Declares_breakpoint_support(string modelId, string expected)
    {
        var expectedCapability = expected switch
        {
            "true" => ModelCapability.Supported,
            "false" => ModelCapability.Unsupported,
            _ => ModelCapability.Unknown,
        };

        Assert.Same(
            expectedCapability,
            OpenAIModelCatalog.GetOpenAILanguageModelEntry(modelId).Row.PromptCacheBreakpoints
        );
    }

    [Fact]
    [UpstreamTest(
        "packages/openai/src/openai-language-model-capabilities.test.ts::getOpenAILanguageModelCapabilities > prompt cache breakpoint capability::exposes breakpoint support in the public capabilities",
        Coverage = UpstreamCoverage.Covered,
        Commit = "8f41a5189c83a5eda00f3a7795dc5fce1c356513"
    )]
    public void Exposes_breakpoint_support_in_the_public_capabilities()
    {
        var responses = (OpenAILanguageCapabilities)
            OpenAIModelCapabilitiesLookup
                .Get("gpt-5.6")!
                .Endpoints["responses"]
                .Capabilities.Language!;
        var chat = (OpenAILanguageCapabilities)
            OpenAIModelCapabilitiesLookup.Get("gpt-5.5")!.Endpoints["chat"].Capabilities.Language!;

        Assert.Same(ModelCapability.Supported, responses.PromptCache.Breakpoints);
        Assert.Same(ModelCapability.Unsupported, chat.PromptCache.Breakpoints);
    }
}
