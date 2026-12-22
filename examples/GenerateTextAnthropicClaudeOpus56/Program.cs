// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI;
using Vercel.AI.Anthropic;

if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("ANTHROPIC_API_KEY")))
{
    Console.WriteLine("Set ANTHROPIC_API_KEY to run this example.");
    return;
}

var result = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = AnthropicProvider.Create().LanguageModel("claude-opus-5-6"),
        Reasoning = "medium",
        Prompt = "Explain how to migrate a busy database without downtime.",
    }
);

Console.WriteLine(result.ReasoningText);
Console.WriteLine(result.Text);
