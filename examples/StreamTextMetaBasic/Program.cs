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

// stream-text/meta/basic.ts
var stream = Ai.StreamTextAsync(
    new StreamTextOptions
    {
        Model = MetaProvider.Create().LanguageModel("muse-spark-1.3"),
        Prompt = "Invent a new holiday and describe its traditions.",
        // Meta requires an end-user identifier for some accounts.
        ProviderOptions = new MetaLanguageModelResponsesOptions
        {
            SafetyIdentifier = "ai-sdk-example",
        }.ToProviderOptions(),
    }
);

await foreach (var delta in stream.TextStream())
{
    Console.Write(delta);
}

Console.WriteLine();
Console.WriteLine("Token usage: " + await stream.Usage);
Console.WriteLine("Finish reason: " + await stream.FinishReason);
