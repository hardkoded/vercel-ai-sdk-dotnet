// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI;
using Vercel.AI.Anthropic;
using Vercel.AI.Operations;
using Vercel.AI.Provider;

if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("ANTHROPIC_API_KEY")))
{
    Console.WriteLine("Set ANTHROPIC_API_KEY to run this example.");
    return;
}

// agent/anthropic/compaction-token-usage-cache-hit.ts
var referenceContext = await File.ReadAllTextAsync(
    Path.Combine(AppContext.BaseDirectory, "data", "error-message.txt")
);
var usage = Ai.TokenUsage();

var agent = new Agent(
    new AgentOptions
    {
        Model = AnthropicProvider.Create().LanguageModel("claude-sonnet-5-5"),
        // Large enough (> 2k tokens) with ephemeral cacheControl so Anthropic writes
        // to the prompt cache on step 0 and hits the cache on later steps + turn 2:
        Instructions = new SystemModelMessage(
            string.Join(
                "\n\n",
                "Look up weather for Tokyo and London one at a time, then summarize.",
                "Reference notes (ignore unless asked):",
                referenceContext,
                referenceContext
            ),
            new Dictionary<string, JsonElement>
            {
                ["anthropic"] = OperationJson.Parse(
                    """{ "cacheControl": { "type": "ephemeral" } }"""
                ),
            }
        ),
        StopWhen = StopWhen.IsStepCount(5),
        Tools =
        [
            Tool.Function(
                "getWeather",
                "Get weather for a city.",
                """{ "type": "object", "properties": { "city": { "type": "string" } }, "required": ["city"] }""",
                (arguments, cancellationToken) =>
                {
                    var city = arguments.GetProperty("city").GetString();
                    return Task.FromResult(
                        JsonSerializer.Serialize(
                            new
                            {
                                city,
                                forecast = city == "Tokyo" ? "22C, sunny" : "14C, light rain",
                            }
                        )
                    );
                }
            ),
        ],

        // Aggregate actual provider-reported token usage from every step:
        OnStepEnd = usage.OnStepEnd,
        PrepareStep = context =>
        {
            Print(
                $"Before step {context.StepNumber} — last step usage:",
                new
                {
                    LastInputTokens = usage.Last?.InputTokens ?? 0,
                    LastCachedInputTokens = usage.Last?.CachedInputTokens ?? 0,
                    LastCacheWriteTokens = usage.Last?.CacheWriteTokens ?? 0,
                    CumulativeTotalTokens = usage.Totals.TotalTokens,
                }
            );
            return null;
        },
    }
);

var turn1Messages = new List<ModelMessage>
{
    new UserModelMessage("Compare the weather in Tokyo and London."),
};

var turn1 = await agent.GenerateAsync(turn1Messages);
Print("Turn 1 answer:", turn1.Text);

// Second turn: pass the full message history back and ask a follow-up.
var turn2Messages = new List<ModelMessage>(turn1Messages);
turn2Messages.AddRange(turn1.ResponseMessages);
turn2Messages.Add(new UserModelMessage("Which city should I pack an umbrella for?"));

var turn2 = await agent.GenerateAsync(turn2Messages);
Print("Turn 2 answer:", turn2.Text);

Print("Per-request token usage:", usage.Records);
Print("Total token usage:", usage.Totals);

static void Print(string label, object? value) =>
    Console.WriteLine(
        label
            + " "
            + JsonSerializer.Serialize(value, new JsonSerializerOptions { WriteIndented = true })
    );
