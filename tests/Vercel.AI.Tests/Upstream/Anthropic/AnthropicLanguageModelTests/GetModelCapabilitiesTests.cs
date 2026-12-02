// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Anthropic;

namespace Vercel.AI.Tests.AnthropicLanguageModelTests;

/// <summary>Port of <c>anthropic-language-model.test.ts</c> &gt; <c>getModelCapabilities</c>.</summary>
[Collection("AnthropicParity")]
public sealed class GetModelCapabilitiesTests
{
    [Fact]
    [UpstreamTest(
        "packages/anthropic/src/anthropic-language-model.test.ts::getModelCapabilities::should return correct capabilities for claude-opus-4-8",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldReturnCorrectCapabilitiesForClaudeOpus48()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic/src/anthropic-language-model.test.ts::getModelCapabilities::should return correct capabilities for claude-opus-4-8"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic/src/anthropic-language-model.test.ts::getModelCapabilities::should return correct capabilities for claude-fable-5",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldReturnCorrectCapabilitiesForClaudeFable5()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic/src/anthropic-language-model.test.ts::getModelCapabilities::should return correct capabilities for claude-fable-5"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic/src/anthropic-language-model.test.ts::getModelCapabilities::should return correct capabilities for claude-fable-5-1",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldReturnCorrectCapabilitiesForClaudeFable51()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic/src/anthropic-language-model.test.ts::getModelCapabilities::should return correct capabilities for claude-fable-5-1"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic/src/anthropic-language-model.test.ts::getModelCapabilities::should return correct capabilities for claude-fable-5-2",
        Coverage = UpstreamCoverage.Covered,
        Commit = "84208104a4eac2dcc84ef0973ac47d4f9c84088c"
    )]
    public async Task ShouldReturnCorrectCapabilitiesForClaudeFable52()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic/src/anthropic-language-model.test.ts::getModelCapabilities::should return correct capabilities for claude-fable-5-2"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic/src/anthropic-language-model.test.ts::getModelCapabilities::should return correct capabilities for claude-opus-4-7",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldReturnCorrectCapabilitiesForClaudeOpus47()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic/src/anthropic-language-model.test.ts::getModelCapabilities::should return correct capabilities for claude-opus-4-7"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic/src/anthropic-language-model.test.ts::getModelCapabilities::should return correct capabilities for claude-sonnet-5",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldReturnCorrectCapabilitiesForClaudeSonnet5()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic/src/anthropic-language-model.test.ts::getModelCapabilities::should return correct capabilities for claude-sonnet-5"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic/src/anthropic-language-model.test.ts::getModelCapabilities::should return correct capabilities for claude-opus-4-6",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldReturnCorrectCapabilitiesForClaudeOpus46()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic/src/anthropic-language-model.test.ts::getModelCapabilities::should return correct capabilities for claude-opus-4-6"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic/src/anthropic-language-model.test.ts::getModelCapabilities::should return correct capabilities for claude-sonnet-4-6",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldReturnCorrectCapabilitiesForClaudeSonnet46()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic/src/anthropic-language-model.test.ts::getModelCapabilities::should return correct capabilities for claude-sonnet-4-6"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic/src/anthropic-language-model.test.ts::getModelCapabilities::should return correct capabilities for claude-opus-5",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldReturnCorrectCapabilitiesForClaudeOpus5()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic/src/anthropic-language-model.test.ts::getModelCapabilities::should return correct capabilities for claude-opus-5"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic/src/anthropic-language-model.test.ts::getModelCapabilities::should return current-generation capabilities for an unknown Claude model",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldReturnCurrentGenerationCapabilitiesForAnUnknownClaudeModel()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic/src/anthropic-language-model.test.ts::getModelCapabilities::should return current-generation capabilities for an unknown Claude model"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic/src/anthropic-language-model.test.ts::getModelCapabilities::should recognize an unknown platform-prefixed Claude model",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldRecognizeAnUnknownPlatformPrefixedClaudeModel()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic/src/anthropic-language-model.test.ts::getModelCapabilities::should recognize an unknown platform-prefixed Claude model"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic/src/anthropic-language-model.test.ts::getModelCapabilities::should retain conservative capabilities for legacy Claude model %s",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldRetainConservativeCapabilitiesForLegacyClaudeModelS()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic/src/anthropic-language-model.test.ts::getModelCapabilities::should retain conservative capabilities for legacy Claude model %s"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic/src/anthropic-language-model.test.ts::getModelCapabilities::should match a known model before the forward-compatible fallback",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldMatchAKnownModelBeforeTheForwardCompatibleFallback()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic/src/anthropic-language-model.test.ts::getModelCapabilities::should match a known model before the forward-compatible fallback"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic/src/anthropic-language-model.test.ts::getModelCapabilities::should recognize the Vertex model ID %s",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldRecognizeTheVertexModelIDS()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic/src/anthropic-language-model.test.ts::getModelCapabilities::should recognize the Vertex model ID %s"
            )
            .ConfigureAwait(false);
    }

    [Fact]
    [UpstreamTest(
        "packages/anthropic/src/anthropic-language-model.test.ts::getModelCapabilities::should return conservative capabilities for an unknown non-Claude model",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldReturnConservativeCapabilitiesForAnUnknownNonClaudeModel()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic/src/anthropic-language-model.test.ts::getModelCapabilities::should return conservative capabilities for an unknown non-Claude model"
            )
            .ConfigureAwait(false);
    }
}
