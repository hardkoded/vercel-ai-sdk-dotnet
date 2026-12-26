// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.GenerateText;
using Vercel.AI.OpenAI;
using Vercel.AI.Tests.Upstream;

namespace Vercel.AI.Tests.Upstream.OpenAI.Computer;

/// <summary>
/// Port of <c>computer.test-d.ts</c> &gt; <c>computer tool type</c>. Upstream checks the TypeScript types with
/// <c>expectTypeOf</c>. The test checks the tool the C# factory builds, with a typed executor.
/// </summary>
public sealed class ComputerToolTypeTests
{
    [Fact]
    [UpstreamTest(
        "packages/openai/src/tool/computer.test-d.ts::computer tool type::should have Tool type",
        Coverage = UpstreamCoverage.Covered,
        Commit = "731e76e439cce73d988f1bfee2e9ceea47f5e802"
    )]
    public async Task Should_have_Tool_type()
    {
        // The typed callback is the C# form of the input and output types of the upstream <c>Tool</c>.
        var tool = OpenAITools.Computer(
            new OpenAIComputerToolOptions
            {
                Execute = (OpenAIComputerInput input, ToolExecutionOptions _) =>
                    Task.FromResult(
                        new OpenAIComputerOutput
                        {
                            Output = new() { FileId = input.Actions[0].Type },
                        }
                    ),
            }
        );

        Assert.IsType<Tool>(tool);
        Assert.Equal("openai.computer", tool.ProviderToolId);
        Assert.False(tool.IsProviderExecuted);
        Assert.Equal(JsonValueKind.Object, tool.InputSchema.ValueKind);
        Assert.NotNull(tool.OutputSchema);

        using var input = JsonDocument.Parse(
            """{"actions":[{"type":"screenshot"}],"pendingSafetyChecks":[],"status":"completed"}"""
        );
        var output = await tool.ExecuteWithOptions!(
            input.RootElement,
            new ToolExecutionOptions("call_1", [], CancellationToken.None)
        );
        Assert.Equal("""{"output":{"type":"computer_screenshot","fileId":"screenshot"}}""", output);
    }
}
