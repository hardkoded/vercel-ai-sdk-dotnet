// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Diagnostics;
using Vercel.AI;
using Vercel.AI.Anthropic;
using Vercel.AI.Gateway;

if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("AI_GATEWAY_API_KEY")))
{
    Console.WriteLine("Set AI_GATEWAY_API_KEY to run this example.");
    return;
}

var clock = Stopwatch.StartNew();

#region async-tools-define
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
#endregion

#region async-tools-generate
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
#endregion

Console.WriteLine($"[generate finished after {clock.Elapsed.TotalSeconds:F1} s]");
Console.WriteLine();
clock.Restart();

#region async-tools-stream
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
#endregion

Console.WriteLine();
Console.WriteLine($"[stream finished after {clock.Elapsed.TotalSeconds:F1} s]");

#region async-tools-inputs
sealed record RunTestsInput(string Package);

sealed record NoInput;
#endregion
