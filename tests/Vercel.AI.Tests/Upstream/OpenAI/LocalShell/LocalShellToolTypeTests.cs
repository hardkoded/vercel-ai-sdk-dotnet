// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.GenerateText;
using Vercel.AI.OpenAI;
using Vercel.AI.Tests.Upstream;

namespace Vercel.AI.Tests.Upstream.OpenAI.LocalShell;

/// <summary>
/// Port of <c>local-shell.test-d.ts</c> &gt; <c>local-shell tool type</c>. Upstream checks the TypeScript types with
/// <c>expectTypeOf</c>. The test checks the tool the C# factory builds, with a typed executor.
/// </summary>
public sealed class LocalShellToolTypeTests
{
    [Fact]
    [UpstreamTest(
        "packages/openai/src/tool/local-shell.test-d.ts::local-shell tool type::should have Tool type",
        Coverage = UpstreamCoverage.Covered,
        Commit = "731e76e439cce73d988f1bfee2e9ceea47f5e802"
    )]
    public async Task Should_have_Tool_type()
    {
        // The typed callback is the C# form of the input and output types of the upstream <c>Tool</c>.
        var tool = OpenAITools.LocalShell(
            new OpenAILocalShellToolOptions
            {
                Execute = (OpenAILocalShellInput input, ToolExecutionOptions _) =>
                    Task.FromResult(
                        new OpenAILocalShellOutput { Output = input.Action.Command[0] }
                    ),
            }
        );

        Assert.IsType<Tool>(tool);
        Assert.Equal("openai.local_shell", tool.ProviderToolId);
        Assert.False(tool.IsProviderExecuted);
        Assert.Equal(JsonValueKind.Object, tool.InputSchema.ValueKind);
        Assert.NotNull(tool.OutputSchema);

        using var input = JsonDocument.Parse("""{"action":{"type":"exec","command":["ls"]}}""");
        var output = await tool.ExecuteWithOptions!(
            input.RootElement,
            new ToolExecutionOptions("call_1", [], CancellationToken.None)
        );
        Assert.Equal("""{"output":"ls"}""", output);
    }
}
