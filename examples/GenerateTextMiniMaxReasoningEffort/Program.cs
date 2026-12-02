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

var model = MiniMaxProvider.Create().Chat("minimax-m3.1-flash");

// generate-text/minimax/reasoning-effort.ts
var options = new MiniMaxLanguageModelOptions
{
    // Try "low", "medium", "high", "xhigh", or "max".
    Effort = "xhigh",
};

var result = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = model,
        MaxOutputTokens = 16384,
        ProviderOptions = options.ToProviderOptions(),
        Prompt = "What is the smallest positive integer divisible by every integer from 1 to 10?",
    }
);

Console.WriteLine("Effort: " + options.Effort);
Console.WriteLine("Reasoning: " + result.ReasoningText);
Console.WriteLine("Answer: " + result.Text);
Console.WriteLine($"Token usage: {result.Usage.InputTokens} in, {result.Usage.OutputTokens} out");
Console.WriteLine("Finish reason: " + result.FinishReason);
