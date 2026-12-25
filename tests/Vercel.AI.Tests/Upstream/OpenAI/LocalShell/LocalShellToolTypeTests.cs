// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.OpenAI;
using Vercel.AI.Tests.Upstream;

namespace Vercel.AI.Tests.Upstream.OpenAI.LocalShell;

/// <summary>
/// Port of <c>local-shell.test-d.ts</c> &gt; <c>local-shell tool type</c>. Upstream checks the TypeScript types with
/// <c>expectTypeOf</c>. The test checks the tool the C# factory builds.
/// </summary>
public sealed class LocalShellToolTypeTests
{
    [Fact]
    [UpstreamTest(
        "packages/openai/src/tool/local-shell.test-d.ts::local-shell tool type::should have Tool type",
        Coverage = UpstreamCoverage.Covered,
        Commit = "731e76e439cce73d988f1bfee2e9ceea47f5e802"
    )]
    public void Should_have_Tool_type()
    {
        var tool = OpenAITools.LocalShell();

        Assert.IsType<Tool>(tool);
        Assert.Equal("openai.local_shell", tool.ProviderToolId);
        Assert.False(tool.IsProviderExecuted);
        Assert.Equal(System.Text.Json.JsonValueKind.Object, tool.InputSchema.ValueKind);
        Assert.NotNull(tool.OutputSchema);
    }
}
