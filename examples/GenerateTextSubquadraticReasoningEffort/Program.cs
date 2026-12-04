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

// generate-text/subquadratic/reasoning-effort.ts
var result = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = SubquadraticProvider.Create().LanguageModel("subq-savant-1.4"),
        Prompt = "How many prime numbers are there between 100 and 200?",
        ProviderOptions = new Dictionary<string, JsonElement>
        {
            ["subquadratic"] = JsonDocument
                .Parse("""{"reasoningEffort":"max"}""")
                .RootElement.Clone(),
        },
    }
);

Console.WriteLine(result.Text);
Console.WriteLine();
Console.WriteLine($"Token usage: {result.Usage.InputTokens} in, {result.Usage.OutputTokens} out");
