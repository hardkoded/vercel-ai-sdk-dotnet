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

// generate-text/cohere/strict-tools.ts
var result = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = CohereProvider.Create().LanguageModel("command-a-03-2025"),
        Tools = [WeatherTool()],
        Prompt = "What is the weather in San Francisco?",
        ProviderOptions = new Dictionary<string, JsonElement>
        {
            ["cohere"] = JsonDocument.Parse("""{"strictTools":true}""").RootElement.Clone(),
        },
    }
);

Console.WriteLine(
    "Tool calls: "
        + string.Join(
            ", ",
            result.ToolCalls.Select(call => call.ToolName + " " + call.ArgumentsJson)
        )
);
Console.WriteLine(
    "Tool results: "
        + string.Join(", ", result.ToolResults.Select(toolResult => toolResult.OutputJson))
);
