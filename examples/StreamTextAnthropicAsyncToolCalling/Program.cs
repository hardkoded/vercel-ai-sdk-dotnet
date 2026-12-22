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

var result = Ai.StreamTextAsync(
    new StreamTextOptions
    {
        Model = AnthropicProvider.Create().LanguageModel("claude-opus-5-5"),
        Tools = AnthropicAsyncTools.Create(),
        Prompt = AnthropicAsyncTools.Prompt,
        StopWhen = StopWhen.IsStepCount(10),
    }
);

await foreach (var part in result.Stream())
{
    switch (part)
    {
        case TextDeltaPart delta:
            Console.Write(delta.Text);
            break;
        case ToolCallPart call:
            Console.WriteLine($"call {call.ToolCall.ToolName} {call.ToolCall.ToolCallId}");
            break;
        case Vercel.AI.ToolResultPart toolResult:
            Console.WriteLine(
                $"result {toolResult.Result.ToolCallId} {toolResult.Result.OutputJson}"
            );
            break;
        case ToolErrorPart toolError:
            Console.WriteLine($"error {toolError.Result.ToolCallId} {toolError.Result.OutputJson}");
            break;
        case ErrorPart error:
            Console.WriteLine($"error {error.Message}");
            break;
        case StepFinishPart { RunningToolResults: { } running }:
            Console.WriteLine(
                $"running {string.Join(", ", running.Select(item => item.ToolCallId))}"
            );
            break;
    }
}
