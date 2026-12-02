// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Anthropic;

namespace Vercel.AI.Tests.Bash20241022Tests;

/// <summary>Port of <c>bash_20241022.test.ts</c> &gt; <c>bash_20241022 tool</c>.</summary>
[Collection("AnthropicParity")]
public sealed class Bash20241022ToolTests
{
    [Fact]
    [UpstreamTest(
        "packages/anthropic/src/tool/bash_20241022.test.ts::bash_20241022 tool::passes abort signal to sandbox command execution",
        Coverage = UpstreamCoverage.Covered
    )]
    public async Task PassesAbortSignalToSandboxCommandExecution()
    {
        await AnthropicCases
            .Run(
                "packages/anthropic/src/tool/bash_20241022.test.ts::bash_20241022 tool::passes abort signal to sandbox command execution"
            )
            .ConfigureAwait(false);
    }
}
