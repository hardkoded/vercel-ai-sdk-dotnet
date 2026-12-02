// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI;
using Vercel.AI.MiniMax;
using Vercel.AI.Operations;

if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable(MiniMaxProvider.ApiKeyVariable)))
{
    Console.WriteLine("Set MINIMAX_API_KEY to run this example.");
    return;
}

// generate-text/minimax/thinking.ts
var result = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = MiniMaxProvider.Create().Chat("minimax-m3"),
        Prompt = "How many \"r\"s are in the word \"strawberry\"?",
        ProviderOptions = new MiniMaxLanguageModelOptions
        {
            Thinking = new MiniMaxThinkingOptions { Type = "adaptive" },
        }.ToProviderOptions(),
    }
);

Console.WriteLine(result.ReasoningText);
Console.WriteLine();
Console.WriteLine(result.Text);
Console.WriteLine();
Console.WriteLine($"Token usage: {result.Usage.InputTokens} in, {result.Usage.OutputTokens} out");
Console.WriteLine("Finish reason: " + result.FinishReason);
