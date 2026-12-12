// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI;
using Vercel.AI.Meta;

if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("META_API_KEY")))
{
    Console.WriteLine("Set META_API_KEY to run this example.");
    return;
}

// stream-text/meta/tool-call.ts
var stream = Ai.StreamTextAsync(
    new StreamTextOptions
    {
        Model = MetaProvider.Create().LanguageModel("muse-ember-1.1"),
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
        StopWhen = StopWhen.IsStepCount(5),
        Prompt =
            "Say what you are about to do, then check the weather in San Francisco and in New York with the weather tool, and compare them.",
        ProviderOptions = new MetaLanguageModelResponsesOptions
        {
            SafetyIdentifier = "ai-sdk-example",
        }.ToProviderOptions(),
    }
);

await foreach (var part in stream.Stream())
{
    switch (part)
    {
        case ToolCallPart or ToolResultPart:
            Console.WriteLine(part.Type);
            break;
        case TextDeltaPart delta:
            Console.Write(delta.Text);
            break;
    }
}

Console.WriteLine();
Console.WriteLine("Token usage: " + await stream.Usage);
Console.WriteLine("Finish reason: " + await stream.FinishReason);
