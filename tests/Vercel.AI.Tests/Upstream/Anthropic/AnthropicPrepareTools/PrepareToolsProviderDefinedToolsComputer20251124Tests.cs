// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Anthropic;

namespace Vercel.AI.Tests.Upstream.Anthropic.AnthropicPrepareTools;

/// <summary>Port of <c>anthropic-prepare-tools.test.ts</c> &gt; <c>prepareTools</c> &gt; <c>provider-defined tools</c> &gt; <c>computer_20251124</c>.</summary>
[Collection("AnthropicParity")]
public sealed class PrepareToolsProviderDefinedToolsComputer20251124Tests
{
    [Fact]
    [UpstreamTest(
        "packages/anthropic/src/anthropic-prepare-tools.test.ts::prepareTools > provider-defined tools > computer_20251124::should correctly prepare computer_20251124 tool with enableZoom",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task ShouldCorrectlyPrepareComputer20251124ToolWithEnableZoom()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic/src/anthropic-prepare-tools.test.ts::prepareTools > provider-defined tools > computer_20251124::should correctly prepare computer_20251124 tool with enableZoom"
            )
            .ConfigureAwait(false);
    }
}
