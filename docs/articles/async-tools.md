# Async tools

Some tools are slow: a test run, a build, a long query. With async tools, Claude doesn't sit idle while they run. The tool starts in the background, Claude gets a `running` result at once and keeps working, and it collects the final result in a later step.

Async tools work on models whose capabilities report `Tools.Async`, such as Claude Opus 5.6 and Sonnet 5.6, with the Anthropic provider or through the AI Gateway. This guide needs v0.11.0 or later. The code is the `GatewayAsyncToolCalling` example, which calls Claude Sonnet 5.6 through the AI Gateway:

```bash
dotnet run -f net10.0 --project examples/GatewayAsyncToolCalling
```

## Define the tools

Two things turn on background execution:

- The slow tool sets `Async = true` in its `AnthropicToolOptions`.
- `AnthropicTools.Wait20261101()` is in `Tools`. It is Claude's wait tool: Claude calls it to ask for the results of the tools still running. `maxWaitSeconds` is optional, from 1 to 86400.

<!-- snippet: async-tools-define -->
<a id='snippet-async-tools-define'></a>
```cs
var runTests = Tool.Function(
    "run_tests",
    "Run a package test suite. A run takes minutes.",
    async (RunTestsInput input, CancellationToken cancellationToken) =>
    {
        // Stands in for a slow job: a CI run, a build, a long query.
        await Task.Delay(TimeSpan.FromSeconds(10), cancellationToken);
        return $"{input.Package}: 227 passed, 1 failed (test_login)";
    }
);

// Run this tool in the background. Claude gets a "running" result at once.
runTests.ProviderOptions = new AnthropicToolOptions { Async = true };

var listPackages = Tool.Function(
    "list_packages",
    "List the packages in the repository.",
    (NoInput _, CancellationToken _) => Task.FromResult(new[] { "api", "web" })
);

// The wait tool lets Claude ask for the results of the tools still running.
Tool[] tools = [runTests, listPackages, AnthropicTools.Wait20261101(maxWaitSeconds: 600)];
```
<sup><a href='/examples/GatewayAsyncToolCalling/Program.cs#L18-L41' title='Snippet source file'>snippet source</a> | <a href='#snippet-async-tools-define' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

The input types:

<!-- snippet: async-tools-inputs -->
<a id='snippet-async-tools-inputs'></a>
```cs
sealed record RunTestsInput(string Package);

sealed record NoInput;
```
<sup><a href='/examples/GatewayAsyncToolCalling/Program.cs#L124-L128' title='Snippet source file'>snippet source</a> | <a href='#snippet-async-tools-inputs' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

A request with an async tool and no wait tool throws `InvalidArgumentException`. A model without async tools, such as Claude Opus 4.7, throws `UnsupportedFunctionalityException` before the request is sent.

## Run them with `GenerateTextAsync`

`GenerateTextAsync`, `StreamTextAsync`, `Agent.GenerateAsync`, and `Agent.Stream` run the tool loop for you:

<!-- snippet: async-tools-generate -->
<a id='snippet-async-tools-generate'></a>
```cs
var model = GatewayProvider.Create().LanguageModel(GatewayModelId.AnthropicClaudeSonnet56);

var result = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = model,
        Tools = tools,
        Prompt =
            "Run the tests of the api package and tell me what failed. While they run, list the packages.",
        StopWhen = StopWhen.IsStepCount(10),
    }
);

for (var i = 0; i < result.Steps.Count; i++)
{
    var step = result.Steps[i];
    foreach (var call in step.ToolCalls)
    {
        Console.WriteLine($"step {i + 1}: call {call.ToolName} {call.ArgumentsJson}");
    }

    foreach (var toolResult in step.ToolResults)
    {
        Console.WriteLine($"step {i + 1}: result {toolResult.ToolCallId} {toolResult.OutputJson}");
    }
}

Console.WriteLine(result.Text);
```
<sup><a href='/examples/GatewayAsyncToolCalling/Program.cs#L43-L72' title='Snippet source file'>snippet source</a> | <a href='#snippet-async-tools-generate' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

This is what a run printed:

```text
step 1: call run_tests {"package":"api"}
step 1: call list_packages {}
step 1: result toolu_01XPM… ["api","web"]
step 2: call wait {}
step 2: result toolu_01YS4… "A result arrived."
step 2: result toolu_01Fkf… "api: 227 passed, 1 failed (test_login)"
The `api` run finished with 227 tests passing and 1 failing: **`test_login`**. …
```

In step 1, Claude called both tools. `list_packages` answered right away, and `run_tests` went to the background. Claude got a `running` result for it, so it didn't wait the ten seconds before it could act. In step 2, Claude called `wait`, and the late `run_tests` result arrived in that step, under its original tool call id.

## Stream them with `StreamTextAsync`

In a stream, `StepFinishPart.RunningToolResults` lists the tools still running when a step ends. Their `ToolResultPart` (or `ToolErrorPart`) is streamed once, in the step where the result arrives:

<!-- snippet: async-tools-stream -->
<a id='snippet-async-tools-stream'></a>
```cs
var stream = Ai.StreamTextAsync(
    new StreamTextOptions
    {
        Model = model,
        Tools = tools,
        Prompt = "Run the tests of the web package. While they run, list the packages.",
        StopWhen = StopWhen.IsStepCount(10),
    }
);

await foreach (var part in stream.Stream())
{
    switch (part)
    {
        case TextDeltaPart delta:
            Console.Write(delta.Text);
            break;
        case TextEndPart:
            Console.WriteLine();
            break;
        case ToolCallPart call:
            Console.WriteLine($"call {call.ToolCall.ToolName} {call.ToolCall.ToolCallId}");
            break;
        case StepFinishPart { RunningToolResults: { Count: > 0 } running }:
            // These tools are still running in the background.
            Console.WriteLine(
                $"running {string.Join(", ", running.Select(item => item.ToolCallId))}"
            );
            break;
        case ToolResultPart toolResult:
            // A late result arrives once, in the step where Claude collects it.
            Console.WriteLine(
                $"result {toolResult.Result.ToolCallId} {toolResult.Result.OutputJson}"
            );
            break;
        case ToolErrorPart toolError:
            Console.WriteLine($"error {toolError.Result.ToolCallId} {toolError.Result.OutputJson}");
            break;
    }
}
```
<sup><a href='/examples/GatewayAsyncToolCalling/Program.cs#L78-L119' title='Snippet source file'>snippet source</a> | <a href='#snippet-async-tools-stream' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

A run printed:

```text
call run_tests toolu_01TWz…
call list_packages toolu_01TKH…
result toolu_01TKH… ["api","web"]
running toolu_01TWz…
The repository has two packages, `api` and `web`. The `web` tests are still running, so I'll wait for them.
call wait toolu_01NLe…
result toolu_01NLe… "A result arrived."
result toolu_01TWz… "web: 227 passed, 1 failed (test_login)"
The `web` test run finished with **227 passed and 1 failed**. …
```

Claude answered the part it could ("two packages, `api` and `web`") while the tests ran.

## How the loop behaves

- A wait is held until a result arrives, the model's timeout or `maxWaitSeconds` passes, or you send a steering message with `SteerAsync`.
- The loop never leaves a call behind. At the last step of `StopWhen.IsStepCount`, before a tool approval, and before a tool without `Execute`, it waits for the running calls first.
- `HasToolCall` and a custom `StopCondition` can't announce their last step, so with them the tools run inline, not in the background.
- Running calls keep their `ToolCallConcurrency` slot. They are cancelled when the call is cancelled or ends.
- The wait tool stays active when `ActiveTools` of a later step leaves it out, so results can still be collected.
- Async execution applies to tools that Claude calls directly. Keep approval checks in your app, because Claude can call other tools before a pending check finishes. Treat tool output as untrusted, late results included.

## In a chat UI

A UI message keeps the history that the model saw, while its tool part shows the latest output. The `finish-step` chunk carries `runningToolResults` and `lateToolCallIds`, which the message keeps on `StepStartUIPart`, and a late result updates the original tool part. `Ai.ConvertToModelMessages` replays the `running` result at its original step and the final result at the step where it arrived.

The `UIMessageStreamAnthropicAsyncToolCalling` example has a Blazor chat page that shows the step each call ran in and the step its late result arrived in. See [Background tools in UI messages](models/anthropic.md#background-tools-in-ui-messages).

## Your own tool loop

To run the loop yourself, answer an unfinished call with a tool result whose `AnthropicToolResultProviderOptions.Status` is `AnthropicToolResultStatus.Running`, and send the final output later as another result with the same tool call id. See [Wait tool and tool result status](models/anthropic.md#wait-tool-and-tool-result-status). To build a wait tool for another provider, implement `IAsyncToolExecutionProtocol`, see [Tools](tools.md).
