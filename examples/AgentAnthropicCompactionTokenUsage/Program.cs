// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI;
using Vercel.AI.Anthropic;

if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("ANTHROPIC_API_KEY")))
{
    Console.WriteLine("Set ANTHROPIC_API_KEY to run this example.");
    return;
}

// agent/anthropic/compaction-token-usage.ts
var usage = Ai.TokenUsage();

var agent = new Agent(
    new AgentOptions
    {
        Model = AnthropicProvider.Create().LanguageModel("claude-sonnet-5-5"),
        Instructions = "Look up weather for Tokyo and London one at a time, then summarize.",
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
                $"Before step {context.StepNumber} — last step input tokens:",
                new
                {
                    LastInputTokens = usage.Last?.InputTokens ?? 0,
                    CumulativeTotalTokens = usage.Totals.TotalTokens,
                }
            );
            return null;
        },
    }
);

var result = await agent.GenerateAsync("Compare the weather in Tokyo and London.");

Print("Final answer:", result.Text);
Print("Per-request token usage:", usage.Records);
Print("Total token usage:", usage.Totals);

static void Print(string label, object? value) =>
    Console.WriteLine(
        label
            + " "
            + JsonSerializer.Serialize(value, new JsonSerializerOptions { WriteIndented = true })
    );
