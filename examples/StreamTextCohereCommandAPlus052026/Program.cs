// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI;
using Vercel.AI.Cohere;

if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("COHERE_API_KEY")))
{
    Console.WriteLine("Set COHERE_API_KEY to run this example.");
    return;
}

static Tool WeatherTool() =>
    Tool.Function(
        "weather",
        "Get the weather in a location",
        """{ "type": "object", "properties": { "location": { "type": "string", "description": "The location to get the weather for" } }, "required": ["location"] }""",
        (arguments, cancellationToken) =>
            Task.FromResult(
                JsonSerializer.Serialize(
                    new
                    {
                        location = arguments.GetProperty("location").GetString(),
                        temperature = 72 + Random.Shared.Next(21) - 10,
                    }
                )
            )
    );

// stream-text/cohere/command-a-plus-05-2026.ts
var result = Ai.StreamTextAsync(
    new StreamTextOptions
    {
        Model = CohereProvider.Create().LanguageModel("command-a-plus-05-2026"),
        Reasoning = "low",
        Tools = [WeatherTool()],
        StopWhen = StopWhen.IsStepCount(3),
        Prompt = "What is the weather in San Francisco?",
    }
);

await foreach (var part in result.Stream())
{
    switch (part)
    {
        case ReasoningDeltaPart reasoning:
            Console.Write(reasoning.Text);
            break;
        case TextDeltaPart delta:
            Console.Write(delta.Text);
            break;
        case ToolCallPart call:
            Console.WriteLine(
                $"\nTool call: {call.ToolCall.ToolName} {call.ToolCall.ArgumentsJson}"
            );
            break;
        case ToolResultPart toolResult:
            Console.WriteLine($"Tool result: {toolResult.Result.OutputJson}\n");
            break;
    }
}

Console.WriteLine();
var usage = await result.Usage;
Console.WriteLine($"Token usage: {usage.InputTokens} in, {usage.OutputTokens} out");
Console.WriteLine("Finish reason: " + await result.FinishReason);
