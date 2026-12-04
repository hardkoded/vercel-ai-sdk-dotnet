// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI;
using Vercel.AI.Subquadratic;

if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("SUBQUADRATIC_API_KEY")))
{
    Console.WriteLine("Set SUBQUADRATIC_API_KEY to run this example.");
    return;
}

// stream-text/subquadratic/tool-call.ts
var stream = Ai.StreamTextAsync(
    new StreamTextOptions
    {
        Model = SubquadraticProvider.Create().LanguageModel("subq-savant-1.4"),
        Reasoning = "low",
        Tools =
        [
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
            ),
        ],
        StopWhen = StopWhen.IsStepCount(3),
        Prompt = "What is the weather in San Francisco? Use the weather tool.",
    }
);

await foreach (var part in stream.Stream())
{
    switch (part)
    {
        case ToolInputStartPart or ToolCallPart or ToolResultPart:
            Console.WriteLine(part.Type);
            break;
        case TextDeltaPart delta:
            Console.Write(delta.Text);
            break;
    }
}

Console.WriteLine();
Console.WriteLine("Finish reason: " + await stream.FinishReason);
