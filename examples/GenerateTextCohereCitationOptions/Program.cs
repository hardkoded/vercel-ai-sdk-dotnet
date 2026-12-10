// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI;
using Vercel.AI.Cohere;
using Vercel.AI.Provider;

if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("COHERE_API_KEY")))
{
    Console.WriteLine("Set COHERE_API_KEY to run this example.");
    return;
}

// generate-text/cohere/citation-options.ts
foreach (var mode in new[] { "ENABLED", "DISABLED" })
{
    var result = await Ai.GenerateTextAsync(
        new GenerateTextOptions
        {
            Model = CohereProvider.Create().LanguageModel("command-a-03-2025"),
            Messages =
            [
                new UserModelMessage(
                    [
                        new TextContentPart("Which penguins are the tallest?"),
                        FileContentPart.FromText(
                            "text/plain",
                            "Emperor penguins are the tallest penguins, growing up to 122 cm.",
                            "tallest-penguins.txt"
                        ),
                    ]
                ),
            ],
            ProviderOptions = new Dictionary<string, JsonElement>
            {
                ["cohere"] = JsonDocument.Parse($$$"""{"citationOptions":{"mode":"{{{mode}}}"}}""").RootElement.Clone(),
            },
        }
    );

    Console.WriteLine($"{mode}:");
    Console.WriteLine(result.Text);
    Console.WriteLine("Sources: " + result.Sources.Count);
    Console.WriteLine();
}
