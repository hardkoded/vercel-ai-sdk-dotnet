// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI;
using Vercel.AI.Meta;

if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("META_API_KEY")))
{
    Console.WriteLine("Set META_API_KEY to run this example.");
    return;
}

// generate-text/meta/basic.ts
var result = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = MetaProvider.Create().LanguageModel("muse-spark-1.3"),
        Prompt = "What is notable about Sonoran food? Answer in a few sentences.",
        // Meta requires an end-user identifier for some accounts.
        ProviderOptions = new MetaLanguageModelResponsesOptions
        {
            SafetyIdentifier = "ai-sdk-example",
        }.ToProviderOptions(),
    }
);

Console.WriteLine("Reasoning summary: " + result.ReasoningText);
Console.WriteLine();
Console.WriteLine(result.Text);
Console.WriteLine();
Console.WriteLine("Token usage: " + result.Usage);
Console.WriteLine("Finish reason: " + result.FinishReason);
