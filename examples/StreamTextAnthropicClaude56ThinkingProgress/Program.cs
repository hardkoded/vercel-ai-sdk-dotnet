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

var result = Ai.StreamTextAsync(
    new StreamTextOptions
    {
        Model = AnthropicProvider.Create().LanguageModel("claude-sonnet-5-6"),
        ProviderOptions = new AnthropicLanguageModelOptions
        {
            Thinking = new AnthropicAdaptiveThinking { Display = AnthropicThinkingDisplay.Titles },
            IncludePings = true,
        }.ToProviderOptions(),
        Prompt = "Plan a three-day walking tour of Kyoto with a rain alternative for each day.",
    }
);

var estimatedTokens = 0d;
await foreach (var part in result.Stream())
{
    if (part is ReasoningStartPart)
    {
        estimatedTokens = 0;
    }
    else if (part is ReasoningDeltaPart reasoning)
    {
        Console.Write(reasoning.Text);
        if (
            reasoning.ProviderMetadata is JsonElement metadata
            && metadata.TryGetProperty("anthropic", out var anthropic)
            && anthropic.TryGetProperty("estimatedTokens", out var increment)
        )
        {
            estimatedTokens += increment.GetDouble();
            Console.WriteLine($"Thinking (~{estimatedTokens} tokens)");
        }
    }
    else if (part is TextDeltaPart text)
    {
        Console.Write(text.Text);
    }
}
