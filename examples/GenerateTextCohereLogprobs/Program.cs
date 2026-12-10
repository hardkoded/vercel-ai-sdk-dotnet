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

// generate-text/cohere/logprobs.ts
var result = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = CohereProvider.Create().LanguageModel("command-r-08-2024"),
        Prompt = "Write one short sentence about San Francisco.",
        ProviderOptions = new Dictionary<string, JsonElement>
        {
            ["cohere"] = JsonDocument.Parse("""{"logprobs":true}""").RootElement.Clone(),
        },
    }
);

Console.WriteLine(result.Text);
Console.WriteLine();
Console.WriteLine(
    "Logprobs: " + result.ProviderMetadata?.GetProperty("cohere").GetProperty("logprobs")
);
