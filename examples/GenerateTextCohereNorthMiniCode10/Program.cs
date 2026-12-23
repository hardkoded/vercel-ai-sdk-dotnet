// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.ComponentModel;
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
        (LocationInput input, CancellationToken cancellationToken) =>
            Task.FromResult(
                new { location = input.Location, temperature = 72 + Random.Shared.Next(21) - 10 }
            )
    );

// generate-text/cohere/north-mini-code-1-0.ts
var result = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = CohereProvider.Create().LanguageModel("north-mini-code-1.0"),
        Reasoning = "low",
        Tools = [WeatherTool()],
        StopWhen = StopWhen.IsStepCount(3),
        Prompt = "What is the weather in San Francisco?",
    }
);

Console.WriteLine(
    "Tool calls: "
        + string.Join(
            ", ",
            result.Steps[0].ToolCalls.Select(call => call.ToolName + " " + call.ArgumentsJson)
        )
);
Console.WriteLine(
    "Tool results: "
        + string.Join(", ", result.Steps[0].ToolResults.Select(toolResult => toolResult.OutputJson))
);
Console.WriteLine();

Console.WriteLine("Text:");
Console.WriteLine(result.Text);
Console.WriteLine();

Console.WriteLine($"Token usage: {result.Usage.InputTokens} in, {result.Usage.OutputTokens} out");
Console.WriteLine("Finish reason: " + result.FinishReason);

sealed record LocationInput([Description("The location to get the weather for")] string Location);
