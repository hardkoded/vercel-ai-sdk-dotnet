// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Anthropic;

namespace Vercel.AI.Tests.Bash20250124Tests;

/// <summary>Port of <c>bash_20250124.test.ts</c> &gt; <c>bash_20250124 tool</c>.</summary>
[Collection("AnthropicParity")]
public sealed class Bash20250124ToolTests
{
    [Fact]
    [UpstreamTest(
        "packages/anthropic/src/tool/bash_20250124.test.ts::bash_20250124 tool::passes abort signal to sandbox command execution",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task PassesAbortSignalToSandboxCommandExecution()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic/src/tool/bash_20250124.test.ts::bash_20250124 tool::passes abort signal to sandbox command execution"
            )
            .ConfigureAwait(false);
    }
}
