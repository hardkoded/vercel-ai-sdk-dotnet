// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI;
using Vercel.AI.Anthropic;
using Vercel.AI.Compaction;
using Vercel.AI.Provider;

if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("ANTHROPIC_API_KEY")))
{
    Console.WriteLine("Set ANTHROPIC_API_KEY to run this example.");
    return;
}

// agent/anthropic/compaction-split-messages.ts
var agent = new Agent(
    new AgentOptions
    {
        Model = AnthropicProvider.Create().LanguageModel("claude-sonnet-5-5"),
        Instructions =
            "You are a concise weather assistant. Use getWeather to look up any requested city.",
        StopWhen = StopWhen.IsStepCount(4),
        Tools =
        [
            Tool.Function(
                "getWeather",
                "Get current weather for a city.",
                """{ "type": "object", "properties": { "city": { "type": "string" } }, "required": ["city"] }""",
                (arguments, cancellationToken) =>
                {
                    var city = arguments.GetProperty("city").GetString();
                    var temperatureC =
                        city == "Tokyo" ? 22
                        : city == "London" ? 14
                        : 18;
                    return Task.FromResult(JsonSerializer.Serialize(new { city, temperatureC }));
                }
            ),
        ],

        // Zero-LLM sliding-window compaction:
        // Keeps the active user turn intact (KeepCurrentTurn = true) and drops
        // earlier turns along atomic exchange boundaries so tool calls and tool
        // results are never split apart, and Recent always starts with a user
        // message
        PrepareStep = context =>
        {
            var split = Ai.SplitMessages(
                new SplitMessagesOptions
                {
                    Messages = context.Messages,
                    KeepRecentExchanges = 1,
                    KeepCurrentTurn = true,
                }
            );

            Print(
                $"Step {context.StepNumber} sliding window:",
                new
                {
                    DroppedCount = split.Older.Count,
                    DroppedRoles = split.Older.Select(message => message.Role),
                    KeptCount = split.Recent.Count,
                    KeptRoles = split.Recent.Select(message => message.Role),
                }
            );

            Print("older:", split.Older);
            Print("recent:", split.Recent);
            Print("system:", split.System);
            Print("custom:", split.Custom);

            if (split.Older.Count == 0)
            {
                return null;
            }

            return new PrepareStepUpdate
            {
                Messages = split.System.Concat(split.Custom).Concat(split.Recent).ToList(),
            };
        },
    }
);

var history = new List<ModelMessage>();

foreach (
    var prompt in new[]
    {
        "What is the weather in Tokyo?",
        "What is the weather in London?",
        "What is the weather in NYC?",
    }
)
{
    Print($"\n--- Turn: {prompt} ---", "");
    history.Add(new UserModelMessage(prompt));

    var result = await agent.GenerateAsync(history);
    Print("Answer:", result.Text);

    // Keep full history across turns so PrepareStep demonstrates dropping
    // earlier completed turns (with their tool exchanges) on the next turn.
    history.AddRange(result.ResponseMessages);
}

static void Print(string label, object? value) =>
    Console.WriteLine(
        label
            + " "
            + JsonSerializer.Serialize(value, new JsonSerializerOptions { WriteIndented = true })
    );
