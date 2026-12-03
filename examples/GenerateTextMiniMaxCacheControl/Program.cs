// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI;
using Vercel.AI.MiniMax;
using Vercel.AI.Operations;
using Vercel.AI.Provider;

if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable(MiniMaxProvider.ApiKeyVariable)))
{
    Console.WriteLine("Set MINIMAX_API_KEY to run this example.");
    return;
}

var model = MiniMaxProvider.Create().Chat("minimax-m3.1-flash");

// generate-text/minimax/cache-control.ts
var reference = File.ReadAllText("data/error-message.txt");

foreach (
    var question in new[]
    {
        "Explain this error message.",
        "What should I check first to fix this error?",
    }
)
{
    var result = await Ai.GenerateTextAsync(
        new GenerateTextOptions
        {
            Model = model,
            Reasoning = "low",
            MaxOutputTokens = 16384,
            Include = new GenerateTextInclude { RequestBody = true },
            Messages =
            [
                new UserModelMessage([
                    new TextContentPart(
                        $"You are a JavaScript expert. Analyze this error:\n{reference}"
                    )
                    {
                        ProviderOptions = new MiniMaxCacheControlOptions
                        {
                            CacheControl = true,
                        }.ToProviderOptions(),
                    },
                    new TextContentPart(question),
                ]),
            ],
        }
    );

    Console.WriteLine("Question: " + question);
    Console.WriteLine("Request body: " + JsonSerializer.Serialize(result.Request.Body));
    Console.WriteLine("Answer: " + result.Text);
    Console.WriteLine("Warnings: " + JsonSerializer.Serialize(result.Warnings));
    // A marker does not guarantee a cache hit on the second request.
    Console.WriteLine("Cache read tokens: " + result.Usage.CacheReadTokens);
    Console.WriteLine("Cache write tokens: " + result.Usage.CacheWriteTokens);
}
