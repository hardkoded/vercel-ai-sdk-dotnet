// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI;
using Vercel.AI.Provider;
using Vercel.AI.Subquadratic;

if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("SUBQUADRATIC_API_KEY")))
{
    Console.WriteLine("Set SUBQUADRATIC_API_KEY to run this example.");
    return;
}

var model = SubquadraticProvider.Create().LanguageModel("subq-savant-1.4");
var messages = new List<ModelMessage>
{
    new UserModelMessage(
        "Silently choose a random 6-digit secret number in your private reasoning. Do not write it in your reply. Reply with only the word: ready"
    ),
};

// generate-text/subquadratic/encrypted-reasoning.ts
var first = await Ai.GenerateTextAsync(
    new GenerateTextOptions { Model = model, Messages = messages }
);
Console.WriteLine("Turn 1: " + first.Text);
Console.WriteLine("Turn 1 reasoning tokens: " + first.Usage.ReasoningTokens);
foreach (var part in first.Reasoning.OfType<GeneratedReasoning>())
{
    Console.WriteLine("Encrypted reasoning: " + part.ProviderMetadata?.GetProperty("subquadratic"));
}

// Sending the response messages back returns the encrypted trace to SubQ,
// which decrypts it so the model can recall its earlier reasoning.
messages.AddRange(first.ResponseMessages);
messages.Add(
    new UserModelMessage("What was the secret number you chose? Reply with only the number.")
);

var second = await Ai.GenerateTextAsync(
    new GenerateTextOptions { Model = model, Messages = messages }
);
Console.WriteLine("Turn 2: " + second.Text);
Console.WriteLine("Turn 2 input tokens: " + second.Usage.InputTokens);
