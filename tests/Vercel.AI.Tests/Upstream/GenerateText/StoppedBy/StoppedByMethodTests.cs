// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.GenerateText;
using Vercel.AI.Provider;
using static Vercel.AI.Tests.Upstream.GenerateText.StoppedBy.StoppedBySupport;
using Stopped = Vercel.AI.GenerateText.StoppedBy;

namespace Vercel.AI.Tests.Upstream.GenerateText.StoppedBy;

/// <summary>Port of <c>stopped-by.test.ts</c> &gt; <c>stoppedBy (%s)</c>.</summary>
public sealed class StoppedByMethodTests
{
    private const string Id =
        "packages/ai/src/generate-text/stopped-by.test.ts::stoppedBy (%s)::reports $name";

    // Maps to the cases of describe.each: name, responses, tools, stopWhen, expected.
    private static (
        IReadOnlyList<Response> Responses,
        IReadOnlyList<Tool>? Tools,
        StopCondition? StopWhen,
        Stopped Expected
    ) Case(string name) =>
        name switch
        {
            "model when the model gives a final answer" => (
                [Text("It is sunny.")],
                null,
                null,
                Stopped.Model
            ),
            "model when the model answers after tool results" => (
                [ToolCall(), Text("It is sunny.")],
                [Weather()],
                StopWhen.IsStepCount(5),
                Stopped.Model
            ),
            "stop-condition when a stop condition ends a tool loop" => (
                [ToolCall(), ToolCall(), ToolCall()],
                [Weather()],
                StopWhen.IsStepCount(2),
                Stopped.StopCondition
            ),
            "tool-without-execute when a tool has no execute function" => (
                [ToolCall()],
                [Weather(execute: false)],
                StopWhen.IsStepCount(5),
                Stopped.ToolWithoutExecute
            ),
            "approval when a tool call needs an approval" => (
                [ToolCall()],
                [Weather(needsApproval: true)],
                StopWhen.IsStepCount(5),
                Stopped.Approval
            ),
            "approval when a provider-executed tool needs an approval" => (
                [
                    new Response(
                        [
                            new GeneratedToolCall(
                                "mcp-call-1",
                                "mcp_tool",
                                "{ \"query\": \"test\" }"
                            )
                            {
                                ProviderExecuted = true,
                            },
                            new GeneratedToolApprovalRequest("mcp-approval-1", "mcp-call-1"),
                        ],
                        FinishReason.ToolCalls
                    ),
                ],
                [
                    Tool.ProviderExecuted(
                        "test.mcp_tool",
                        "mcp_tool",
                        JsonDocument.Parse("{}").RootElement.Clone()
                    ),
                ],
                StopWhen.IsStepCount(3),
                Stopped.Approval
            ),
            "model when the output limit cuts off a tool call" => (
                [ToolCall(FinishReason.Length)],
                [Weather()],
                StopWhen.IsStepCount(5),
                Stopped.Model
            ),
            "model when the model call is interrupted" => (
                [Text("It is", FinishReason.Interrupted)],
                null,
                null,
                Stopped.Model
            ),
            _ => throw new ArgumentOutOfRangeException(nameof(name), name, null),
        };

    public static TheoryData<string, string> Cases()
    {
        var data = new TheoryData<string, string>();
        foreach (var method in new[] { "generate", "stream" })
        {
            foreach (
                var name in new[]
                {
                    "model when the model gives a final answer",
                    "model when the model answers after tool results",
                    "stop-condition when a stop condition ends a tool loop",
                    "tool-without-execute when a tool has no execute function",
                    "approval when a tool call needs an approval",
                    "approval when a provider-executed tool needs an approval",
                    "model when the output limit cuts off a tool call",
                    "model when the model call is interrupted",
                }
            )
            {
                data.Add(method, name);
            }
        }

        return data;
    }

    [Theory]
    [MemberData(nameof(Cases))]
    [UpstreamTest(Id, Coverage = UpstreamCoverage.Covered)]
    public async Task Reports(string method, string name)
    {
        var (responses, tools, stopWhen, expected) = Case(name);
        GenerateTextEndEvent? onEndResult = null;
        StreamTextResult? stream = null;
        Stopped? result;
        Stopped? onEnd;
        Stopped? finishPart;
        if (method == "generate")
        {
            var generated = await Client()
                .GenerateTextAsync(
                    new GenerateTextOptions
                    {
                        Model = CreateModel(responses),
                        Prompt = "What is the weather in Paris?",
                        Tools = tools,
                        StopWhen = stopWhen,
                        OnEnd = (end, _) =>
                        {
                            onEndResult = end;
                            return Task.CompletedTask;
                        },
                    }
                );
            result = generated.StoppedBy;
            finishPart = generated.StoppedBy;
        }
        else
        {
            stream = Client()
                .StreamTextAsync(
                    new StreamTextOptions
                    {
                        Model = CreateModel(responses),
                        Prompt = "What is the weather in Paris?",
                        Tools = tools,
                        StopWhen = stopWhen,
                        OnEnd = (end, _) =>
                        {
                            onEndResult = end;
                            return Task.CompletedTask;
                        },
                    }
                );
            var parts = new List<TextStreamPart>();
            await foreach (var part in stream.Stream())
            {
                parts.Add(part);
            }

            finishPart = parts.OfType<FinishPart>().FirstOrDefault()?.StoppedBy;
            result = await stream.StoppedBy;
        }

        onEnd = onEndResult?.StoppedBy;
        Assert.Equal(expected, result);
        Assert.Equal(expected, onEnd);
        Assert.Equal(expected, finishPart);
    }
}
