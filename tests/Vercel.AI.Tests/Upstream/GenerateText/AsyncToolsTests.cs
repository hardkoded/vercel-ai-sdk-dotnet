// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Gateway;
using Vercel.AI.GenerateText;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Testing;

namespace Vercel.AI.Tests.Upstream.GenerateText;

/// <summary>Port of <c>generate-text.test.ts</c> &gt; <c>async tools</c>.</summary>
public sealed class AsyncToolsTests
{
    private const string Prefix =
        "packages/ai/src/generate-text/generate-text.test.ts::async tools::";

    private const string Commit = "9bd9af3701410788495157702f13f1dc21184c9e";

    private const string EmptySchema = "{\"type\":\"object\"}";

    [Fact]
    [UpstreamTest(
        Prefix + "returns the actual tool output at the default step limit",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Returns_the_actual_tool_output_at_the_default_step_limit()
    {
        var model = Model(Turn(Call("build")));

        var result = await Client()
            .GenerateTextAsync(
                new GenerateTextOptions
                {
                    Model = model,
                    Prompt = "Build",
                    Tools = [Wait(), Function("build", () => "built")],
                }
            );

        var toolResult = Assert.Single(result.ToolResults);
        Assert.Equal("build", toolResult.ToolName);
        Assert.Equal("\"built\"", toolResult.OutputJson);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "stops queued calls and propagates background failures before waiting",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Stops_queued_calls_and_propagates_background_failures_before_waiting()
    {
        var validations = 0;
        var build = Function("build", () => "built");
        build.ContextSchema = _ =>
        {
            validations++;
            throw new InvalidOperationException("invalid context");
        };

        var error = await Assert.ThrowsAnyAsync<Exception>(() =>
            Client()
                .GenerateTextAsync(
                    new GenerateTextOptions
                    {
                        Model = Model(
                            Turn(Call("build", "a"), Call("build", "b")),
                            Turn(Call("wait"))
                        ),
                        Prompt = "Build",
                        StopWhen = StopWhen.IsStepCount(2),
                        ToolCallConcurrency = 1,
                        ToolsContext = new Dictionary<string, JsonElement>
                        {
                            ["build"] = JsonSerializer.SerializeToElement(new { label = "" }),
                        },
                        Tools = [Wait(), build],
                    }
                )
        );

        Assert.Contains("Type validation failed", error.Message);
        Assert.Equal(1, validations);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    [UpstreamTest(
        Prefix + "returns the build result before pausing for approval (previous step: %s)",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Returns_the_build_result_before_pausing_for_approval(bool previous)
    {
        var deploy = Function("deploy", () => "deployed");
        deploy.NeedsApproval = true;

        var result = await Client()
            .GenerateTextAsync(
                new GenerateTextOptions
                {
                    Model = previous
                        ? Model(Turn(Call("build")), Turn(Call("deploy")))
                        : Model(Turn(Call("build"), Call("deploy"))),
                    Prompt = "Build and deploy",
                    StopWhen = StopWhen.IsStepCount(3),
                    Tools = [Wait(), Function("build", () => "built"), deploy],
                }
            );

        Assert.Equal(Vercel.AI.GenerateText.StoppedBy.Approval, result.StoppedBy);
        var toolResult = Assert.Single(result.ToolResults);
        Assert.Equal("build", toolResult.ToolName);
        Assert.Equal("\"built\"", toolResult.OutputJson);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "aborts foreground work queued behind an unresponsive background tool",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Aborts_foreground_work_queued_behind_an_unresponsive_background_tool()
    {
        using var controller = new CancellationTokenSource();
        var listed = false;
        var never = new TaskCompletionSource<string>();
        var model = Model(Turn(Call("build")), Turn(Call("list")));

        var done = Client()
            .GenerateTextAsync(
                new GenerateTextOptions
                {
                    Model = model,
                    Prompt = "Build",
                    ToolCallConcurrency = 1,
                    StopWhen = StopWhen.IsStepCount(2),
                    Tools =
                    [
                        Wait(),
                        Tool.Function("build", null, EmptySchema, (_, _) => never.Task),
                        Function("list", () =>
                        {
                            listed = true;
                            return "listed";
                        }),
                    ],
                },
                controller.Token
            );
        await WaitForCallsAsync(model, 2);
        controller.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => done);
        Assert.False(listed);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "keeps async calls and subsequent foreground work within toolCallConcurrency",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Keeps_async_calls_and_subsequent_foreground_work_within_toolCallConcurrency()
    {
        var events = new List<string>();
        var release = new TaskCompletionSource<bool>(
            TaskCreationOptions.RunContinuationsAsynchronously
        );
        var model = Model(Turn(Call("build", "a"), Call("build", "b")), Turn(Call("list", "c")));
        var build = Tool.Function("build", null, EmptySchema, null);
        build.ExecuteWithOptions = async (_, options) =>
        {
            Add(events, options.ToolCallId + ":start");
            await release.Task;
            Add(events, options.ToolCallId + ":end");
            return "\"built\"";
        };

        var done = Client()
            .GenerateTextAsync(
                new GenerateTextOptions
                {
                    Model = model,
                    Prompt = "Build",
                    ToolCallConcurrency = 1,
                    StopWhen = StopWhen.IsStepCount(2),
                    Tools = [Wait(), build, Function("list", () =>
                        {
                            Add(events, "list");
                            return "listed";
                        })],
                }
            );
        // The model can take another step while the first build holds the slot.
        await WaitForCallsAsync(model, 2);
        release.SetResult(true);
        var result = await done;

        Assert.Equal(["c", "a", "b"], result.ToolResults.Select(part => part.ToolCallId));
        Assert.Equal(["a:start", "a:end", "b:start", "b:end", "list"], events);
    }

    [Theory]
    [InlineData("wait")]
    [InlineData("end turn")]
    [InlineData("tools disabled")]
    [InlineData("no active tools")]
    [InlineData("partial selection")]
    [UpstreamTest(
        Prefix + "delivers a late result after %s",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Delivers_a_late_result_after(string mode)
    {
        var callsWait = mode is "wait" or "partial selection";
        var job = new TaskCompletionSource<string>(
            TaskCreationOptions.RunContinuationsAsynchronously
        );
        var model = Model(
            Turn(Call("build")),
            callsWait ? Turn(Call("wait")) : Turn(new GeneratedText("Working")),
            Turn(new GeneratedText("Done"))
        );

        var result = await Client()
            .GenerateTextAsync(
                new GenerateTextOptions
                {
                    Model = model,
                    Prompt = "Build",
                    StopWhen = StopWhen.IsStepCount(4),
                    // The build cannot finish until the model gets a second step.
                    PrepareStep = context =>
                    {
                        if (context.StepNumber != 1)
                        {
                            return null;
                        }

                        job.SetResult("\"success\"");
                        return mode switch
                        {
                            "tools disabled" => new PrepareStepUpdate
                            {
                                ToolChoice = ToolChoice.None,
                            },
                            "no active tools" => new PrepareStepUpdate { ActiveTools = [] },
                            "partial selection" => new PrepareStepUpdate { ActiveTools = ["list"] },
                            _ => null,
                        };
                    },
                    Tools =
                    [
                        Tool.Function("build", null, EmptySchema, (_, _) => job.Task),
                        Function("list", () => "listed"),
                        Wait(),
                    ],
                }
            );

        if (mode == "partial selection")
        {
            Assert.Equal(["wait", "build", "list"], model.Calls[1].Tools!.Select(t => t.Name));
        }

        if (mode == "no active tools")
        {
            Assert.Equal(["wait", "build"], model.Calls[1].Tools!.Select(t => t.Name));
            Assert.Equal("none", model.Calls[1].ToolChoice!.Type);
        }

        var running = Assert.Single(LastToolResults(model.Calls[1]));
        Assert.Equal("build", running.ToolCallId);
        Assert.Equal("running", running.OutputJson);
        var delivered = LastToolResults(model.Calls[2])
            .Select(part => (part.ToolCallId, part.OutputJson));
        Assert.Equal(
            callsWait
                ? [("wait", "\"ready\""), ("build", "\"success\"")]
                : [("build", "\"success\"")],
            delivered
        );
        Assert.Equal("Done", result.Text);
    }

    private static IReadOnlyList<ToolModelMessage> LastToolResults(LanguageModelCallOptions call) =>
        Assert
            .IsType<ToolModelMessage>(call.Prompt[call.Prompt.Count - 1], exactMatch: false)
            .Results;

    private static void Add(List<string> events, string value)
    {
        lock (events)
        {
            events.Add(value);
        }
    }

    private static async Task WaitForCallsAsync(TestLanguageModel model, int count)
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));
        while (model.Calls.Count < count)
        {
            await Task.Delay(10, timeout.Token);
        }
    }

    private static Tool Wait()
    {
        var tool = Tool.ProviderDefined(
            "test.wait",
            "wait",
            JsonSerializer.SerializeToElement(new { }),
            JsonSerializer.SerializeToElement(new { type = "object" })
        );
        tool.AsyncToolExecution = new MockAsyncWaitTool();
        return tool;
    }

    private static Tool Function(string name, Func<string> execute) =>
        Tool.Function(name, null, EmptySchema, (_, _) =>
            Task.FromResult(JsonSerializer.Serialize(execute()))
        );

    private static GeneratedContent Call(string toolName, string? toolCallId = null) =>
        new GeneratedToolCall(toolCallId ?? toolName, toolName, "{}");

    private static LanguageModelGenerateResult Turn(params GeneratedContent[] content) =>
        new(content, FinishReason.Stop, new LanguageModelUsage(3, 10, 13), rawFinishReason: "stop");

    private static TestLanguageModel Model(params LanguageModelGenerateResult[] turns)
    {
        var model = new TestLanguageModel();
        model.OnGenerate = _ => turns[Math.Min(model.Calls.Count, turns.Length) - 1];
        return model;
    }

    private static AiClient Client() =>
        new(GatewayProvider.Create(new GatewayOptions { ApiKey = "test" }));

    // Maps to `mockAsyncWaitTool` in `test/mock-async-wait-tool.ts`.
    private sealed class MockAsyncWaitTool : IAsyncToolExecutionProtocol
    {
        public RunningToolResult? GetRunningResult(
            string toolCallId,
            string toolName,
            IReadOnlyDictionary<string, JsonElement>? providerOptions,
            JsonElement? providerMetadata
        ) =>
            toolName == "build"
                ? new RunningToolResult("running", new Dictionary<string, JsonElement>())
                : null;

        public double? GetWaitTimeoutMs(JsonElement input) => null;

        public string GetWaitResult(bool hasResults, bool hasRunningCalls, double elapsedMs) =>
            hasResults ? "ready" : "waiting";

        public bool CanSendResults(string? rawFinishReason) => true;
    }
}
