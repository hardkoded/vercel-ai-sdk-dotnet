// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Runtime.CompilerServices;
using System.Text.Json;
using Vercel.AI.Gateway;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using static Vercel.AI.Tests.Upstream.GenerateText.MockAsyncWaitTool;

namespace Vercel.AI.Tests.Upstream.GenerateText.StreamText;

/// <summary>Port of <c>stream-text.test.ts</c> &gt; <c>async tools</c>.</summary>
public sealed class AsyncToolsTests
{
    private const string Prefix =
        "packages/ai/src/generate-text/stream-text.test.ts::async tools::";

    private const string Commit = "18f20c1da5161f0f85cd0bb7ef5af7acb06e7a20";

    private const string EmptySchema = "{\"type\":\"object\"}";

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    [UpstreamTest(
        Prefix + "returns the build output before stopping (%s)",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Returns_the_build_output_before_stopping(bool hasToolCall)
    {
        var result = Client()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = new ScriptedStreamModel(ToolStep(Call("build"))),
                    Prompt = "Build",
                    StopWhen = hasToolCall ? StopWhen.HasToolCall("build") : null,
                    Tools = [Wait(), Function("build", () => "built")],
                }
            );

        var toolResult = Assert.Single(await result.ToolResults);
        Assert.Equal("build", toolResult.ToolName);
        Assert.Equal("\"built\"", toolResult.OutputJson);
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
        var model = new ScriptedStreamModel(
            ToolStep(Call("build", "a"), Call("build", "b")),
            ToolStep(Call("list", "c"))
        );
        var build = Tool.Function("build", null, EmptySchema, null);
        build.ExecuteWithOptions = async (_, options) =>
        {
            Add(events, options.ToolCallId + ":start");
            await release.Task;
            Add(events, options.ToolCallId + ":end");
            return "\"built\"";
        };

        var result = Client()
            .StreamTextAsync(
                new StreamTextOptions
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
        var outputs = result.ToolResults;
        // The model can take another step while the first build holds the slot.
        await WaitForCallsAsync(model, 2);
        release.SetResult(true);

        Assert.Equal(["c", "a", "b"], (await outputs).Select(part => part.ToolCallId));
        Assert.Equal(["a:start", "a:end", "b:start", "b:end", "list"], events);
    }

    [Fact]
    [UpstreamTest(
        Prefix + "reports a context error once and runs the next queued tool",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Reports_a_context_error_once_and_runs_the_next_queued_tool()
    {
        var errors = new List<Exception>();
        var invalid = Function("invalid", () => "invalid");
        invalid.ContextSchema = _ => throw new InvalidOperationException("label is too short");

        var result = Client()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = new ScriptedStreamModel(ToolStep(Call("invalid"), Call("list"))),
                    Prompt = "Run both",
                    ToolCallConcurrency = 1,
                    ToolsContext = new Dictionary<string, JsonElement>
                    {
                        ["invalid"] = JsonSerializer.SerializeToElement(new { label = "" }),
                    },
                    Tools = [invalid, Function("list", () => "listed")],
                    OnError = (error, _) =>
                    {
                        errors.Add(error);
                        return Task.CompletedTask;
                    },
                }
            );
        await result.ConsumeStreamAsync();

        Assert.IsType<Vercel.AI.GenerateText.TypeValidationException>(Assert.Single(errors));
        var toolResult = Assert.Single(await result.ToolResults);
        Assert.Equal("list", toolResult.ToolName);
        Assert.Equal("\"listed\"", toolResult.OutputJson);
    }

    [Theory]
    [InlineData("tool choice none")]
    [InlineData("no active tools")]
    [InlineData("partial selection")]
    [UpstreamTest(
        Prefix + "drains pending results when the next step disables tools: %o",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Drains_pending_results_when_the_next_step_disables_tools(string disabled)
    {
        var callsWait = disabled == "partial selection";
        var model = new ScriptedStreamModel(
            ToolStep(Call("build")),
            callsWait ? ToolStep(Call("wait")) : TextStep("Working"),
            TextStep("Done")
        );

        var result = Client()
            .StreamTextAsync(
                new StreamTextOptions
                {
                    Model = model,
                    Prompt = "Build",
                    Tools =
                    [
                        Wait(),
                        Function("list", () => "listed"),
                        Function("build", () => "built"),
                    ],
                    StopWhen = StopWhen.IsStepCount(3),
                    PrepareStep = context =>
                        context.StepNumber != 1
                            ? null
                            : disabled switch
                            {
                                "tool choice none" => new PrepareStepUpdate
                                {
                                    ToolChoice = ToolChoice.None,
                                },
                                "no active tools" => new PrepareStepUpdate { ActiveTools = [] },
                                _ => new PrepareStepUpdate { ActiveTools = ["list"] },
                            },
                }
            );
        await result.ConsumeStreamAsync();

        Assert.Equal(callsWait ? "auto" : "none", model.Calls[1].ToolChoice!.Type);
        Assert.Contains(model.Calls[1].Tools!, tool => tool.Name == "wait");
        var delivered = LastToolResults(model.Calls[2])
            .Select(part => (part.ToolCallId, part.OutputJson));
        Assert.Equal(
            callsWait ? [("wait", "\"ready\""), ("build", "\"built\"")] : [("build", "\"built\"")],
            delivered
        );
    }

    [Fact]
    [UpstreamTest(
        Prefix + "streams a late tool failure once and resumes the agent",
        Coverage = UpstreamCoverage.Covered,
        Commit = Commit
    )]
    public async Task Streams_a_late_tool_failure_once_and_resumes_the_agent()
    {
        var job = new TaskCompletionSource<string>(
            TaskCreationOptions.RunContinuationsAsynchronously
        );
        var model = new ScriptedStreamModel(
            ToolStep(Call("build")),
            ToolStep(Call("wait")),
            TextStep("Done")
        );
        var agent = new Agent(
            new AgentOptions
            {
                Model = model,
                Tools = [Tool.Function("build", null, EmptySchema, (_, _) => job.Task), Wait()],
            },
            Client()
        );

        // Without the running acknowledgement the build never settles: fail instead of hanging.
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));
        var result = agent.Stream("Build", timeout.Token);
        var errors = new List<string>();
        await foreach (var part in result.Stream(timeout.Token))
        {
            if (part is StepFinishPart { RunningToolResults.Count: > 0 })
            {
                job.SetException(new JsError("build failed"));
            }

            if (part is ToolErrorPart error)
            {
                errors.Add(error.Result.ToolCallId);
            }
        }

        Assert.Equal(["build"], errors);
        var delivered = LastToolResults(model.Calls[2]);
        Assert.Equal(["wait", "build"], delivered.Select(part => part.ToolCallId));
        Assert.True(delivered[1].IsError);
        Assert.Equal("error-text", delivered[1].OutputType);
        Assert.Equal("Error: build failed", delivered[1].OutputJson);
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

    private static async Task WaitForCallsAsync(ScriptedStreamModel model, int count)
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));
        while (model.Calls.Count < count)
        {
            await Task.Delay(10, timeout.Token);
        }
    }

    private static Tool Function(string name, Func<string> execute) =>
        Tool.Function(name, null, EmptySchema, (_, _) =>
            Task.FromResult(JsonSerializer.Serialize(execute()))
        );

    private static LanguageModelStreamPart Call(string toolName, string? toolCallId = null) =>
        new ToolCallStreamPart(toolCallId ?? toolName, toolName, "{}");

    private static LanguageModelStreamPart[] ToolStep(params LanguageModelStreamPart[] calls) =>
        [
            .. calls,
            new FinishStreamPart(
                FinishReason.ToolCalls,
                new LanguageModelUsage(3, 10, 13),
                "tool_use"
            ),
        ];

    private static LanguageModelStreamPart[] TextStep(string text) =>
        [
            new TextStartStreamPart("1"),
            new TextDeltaStreamPart("1", text),
            new TextEndStreamPart("1"),
            new FinishStreamPart(FinishReason.Stop, new LanguageModelUsage(3, 10, 13), "end_turn"),
        ];

    private static AiClient Client() =>
        new(GatewayProvider.Create(new GatewayOptions { ApiKey = "test" }));

    // Maps to `MockLanguageModelV4` with a `doStream` list. The last entry repeats.
    private sealed class ScriptedStreamModel(params LanguageModelStreamPart[][] steps)
        : ILanguageModel
    {
        public List<LanguageModelCallOptions> Calls { get; } = [];

        public IReadOnlyDictionary<string, string> SupportedUrls => UrlSupport.None;

        public string SpecificationVersion => "V4";

        public string Provider => "test";

        public string ModelId => "mock-model-id";

        public Task<LanguageModelGenerateResult> DoGenerateAsync(
            LanguageModelCallOptions options,
            CancellationToken cancellationToken
        ) => throw new NotSupportedException();

        public Task<LanguageModelStreamResult> DoStreamAsync(
            LanguageModelCallOptions options,
            CancellationToken cancellationToken
        )
        {
            Calls.Add(options);
            var parts = steps[Math.Min(Calls.Count, steps.Length) - 1];
            return Task.FromResult(new LanguageModelStreamResult(Read(parts, cancellationToken)));
        }

        private static async IAsyncEnumerable<LanguageModelStreamPart> Read(
            LanguageModelStreamPart[] parts,
            [EnumeratorCancellation] CancellationToken cancellationToken
        )
        {
            foreach (var part in parts)
            {
                cancellationToken.ThrowIfCancellationRequested();
                await Task.Yield();
                yield return part;
            }
        }
    }
}
