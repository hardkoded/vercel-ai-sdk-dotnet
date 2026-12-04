// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI;
using Vercel.AI.Subquadratic;

if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("SUBQUADRATIC_API_KEY")))
{
    Console.WriteLine("Set SUBQUADRATIC_API_KEY to run this example.");
    return;
}

// stream-text/subquadratic/basic.ts
var stream = Ai.StreamTextAsync(
    new StreamTextOptions
    {
        Model = SubquadraticProvider.Create().LanguageModel("subq-savant-1.4"),
        Prompt = "Invent a new holiday and describe its traditions.",
    }
);

await foreach (var delta in stream.TextStream())
{
    Console.Write(delta);
}

Console.WriteLine();
var usage = await stream.Usage;
Console.WriteLine($"Token usage: {usage.InputTokens} in, {usage.OutputTokens} out");
Console.WriteLine("Finish reason: " + await stream.FinishReason);
