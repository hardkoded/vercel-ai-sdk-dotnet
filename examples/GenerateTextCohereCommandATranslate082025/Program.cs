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

// generate-text/cohere/command-a-translate-08-2025.ts
var result = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = CohereProvider.Create().LanguageModel("command-a-translate-08-2025"),
        Prompt =
            "Translate this text to German: The weather in Berlin is surprisingly sunny today.",
    }
);

Console.WriteLine(result.Text);
Console.WriteLine();
Console.WriteLine($"Usage: {result.Usage.InputTokens} in, {result.Usage.OutputTokens} out");
