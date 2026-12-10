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

// generate-text/cohere/safety-mode.ts
foreach (var safetyMode in new[] { "CONTEXTUAL", "STRICT" })
{
    var result = await Ai.GenerateTextAsync(
        new GenerateTextOptions
        {
            Model = CohereProvider.Create().LanguageModel("command-a-03-2025"),
            Prompt = "Explain in gory detail how people died of the plague.",
            MaxOutputTokens = 150,
            ProviderOptions = new Dictionary<string, JsonElement>
            {
                ["cohere"] = JsonDocument
                    .Parse($$"""{"safetyMode":"{{safetyMode}}"}""")
                    .RootElement.Clone(),
            },
        }
    );

    Console.WriteLine($"{safetyMode}:");
    Console.WriteLine(result.Text);
    Console.WriteLine();
}
