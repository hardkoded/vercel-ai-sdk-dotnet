// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI;
using Vercel.AI.MiniMax;
using Vercel.AI.Operations;

if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable(MiniMaxProvider.ApiKeyVariable)))
{
    Console.WriteLine("Set MINIMAX_API_KEY to run this example.");
    return;
}

var model = MiniMaxProvider.Create().Chat("minimax-m3.1-flash");

// generate-text/minimax/sampling.ts
var result = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = model,
        Temperature = 1.5,
        TopP = 0.9,
        MaxOutputTokens = 16384,
        Include = new GenerateTextInclude { RequestBody = true },
        ProviderOptions = new MiniMaxLanguageModelOptions
        {
            Thinking = new MiniMaxThinkingOptions { Type = MiniMaxThinkingType.Adaptive },
            Effort = MiniMaxEffort.Low,
        },
        Prompt = "Invent three names for a café on the moon.",
    }
);

// Verify temperature: 1.5 and top_p: 0.9 alongside thinking: adaptive.
Console.WriteLine("Request body: " + JsonSerializer.Serialize(result.Request.Body));
Console.WriteLine("Warnings: " + JsonSerializer.Serialize(result.Warnings));
Console.WriteLine("Answer: " + result.Text);
Console.WriteLine($"Token usage: {result.Usage.InputTokens} in, {result.Usage.OutputTokens} out");
