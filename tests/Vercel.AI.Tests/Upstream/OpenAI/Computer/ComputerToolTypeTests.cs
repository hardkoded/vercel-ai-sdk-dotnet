// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.OpenAI;
using Vercel.AI.Tests.Upstream;

namespace Vercel.AI.Tests.Upstream.OpenAI.Computer;

/// <summary>
/// Port of <c>computer.test-d.ts</c> &gt; <c>computer tool type</c>. Upstream checks the TypeScript types with
/// <c>expectTypeOf</c>. The test checks the tool the C# factory builds.
/// </summary>
public sealed class ComputerToolTypeTests
{
    [Fact]
    [UpstreamTest(
        "packages/openai/src/tool/computer.test-d.ts::computer tool type::should have Tool type",
        Coverage = UpstreamCoverage.Covered,
        Commit = "731e76e439cce73d988f1bfee2e9ceea47f5e802"
    )]
    public void Should_have_Tool_type()
    {
        var tool = OpenAITools.Computer();

        Assert.IsType<Tool>(tool);
        Assert.Equal("openai.computer", tool.ProviderToolId);
        Assert.False(tool.IsProviderExecuted);
        Assert.Equal(System.Text.Json.JsonValueKind.Object, tool.InputSchema.ValueKind);
        Assert.NotNull(tool.OutputSchema);
    }
}
