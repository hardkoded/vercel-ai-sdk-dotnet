// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI;
using Vercel.AI.Cohere;
using Vercel.AI.Provider;

if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("COHERE_API_KEY")))
{
    Console.WriteLine("Set COHERE_API_KEY to run this example.");
    return;
}

// generate-text/cohere/command-a-plus-05-2026.ts
var result = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = CohereProvider.Create().LanguageModel("command-a-plus-05-2026"),
        Reasoning = "low",
        Messages =
        [
            new UserModelMessage([
                new TextContentPart("Which animal is in the image, and what is it doing?"),
                new FileContentPart(
                    "image/png",
                    null,
                    File.ReadAllBytes("data/comic-cat.png"),
                    null
                ),
            ]),
        ],
    }
);

Console.WriteLine("Reasoning:");
Console.WriteLine(result.ReasoningText);
Console.WriteLine();

Console.WriteLine("Text:");
Console.WriteLine(result.Text);
Console.WriteLine();

Console.WriteLine($"Token usage: {result.Usage.InputTokens} in, {result.Usage.OutputTokens} out");
Console.WriteLine("Finish reason: " + result.FinishReason);
