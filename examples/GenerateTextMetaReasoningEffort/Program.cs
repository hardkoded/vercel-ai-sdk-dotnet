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

// generate-text/meta/reasoning-effort.ts
var result = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = MetaProvider.Create().LanguageModel("muse-spark-1.3"),
        Prompt = "How many prime numbers are there between 100 and 200?",
        ProviderOptions = new MetaLanguageModelResponsesOptions
        {
            ReasoningEffort = "max",
            SafetyIdentifier = "ai-sdk-example",
        }.ToProviderOptions(),
    }
);

Console.WriteLine(result.Text);
Console.WriteLine();
Console.WriteLine("Token usage: " + result.Usage);
