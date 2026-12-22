// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Examples.Lib;
using Vercel.AI;
using Vercel.AI.Anthropic;

if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("ANTHROPIC_API_KEY")))
{
    Console.WriteLine("Set ANTHROPIC_API_KEY to run this example.");
    return;
}

var result = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = AnthropicProvider.Create().LanguageModel("claude-opus-5-5"),
        Tools = AnthropicAsyncTools.Create(),
        Prompt = AnthropicAsyncTools.Prompt,
        StopWhen = StopWhen.IsStepCount(10),
    }
);

foreach (var step in result.Steps)
{
    foreach (var call in step.ToolCalls)
    {
        Console.WriteLine($"call {call.ToolName} {call.ToolCallId} {call.ArgumentsJson}");
    }

    foreach (var toolResult in step.ToolResults)
    {
        Console.WriteLine($"result {toolResult.ToolCallId} {toolResult.OutputJson}");
    }
}

Console.WriteLine(result.Text);
