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

// generate-text/subquadratic/image-input.ts
var result = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = SubquadraticProvider.Create().LanguageModel("subq-savant-1.4"),
        Reasoning = "low",
        Messages =
        [
            new UserModelMessage([
                new TextContentPart("Describe the image in one sentence."),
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

Console.WriteLine(result.Text);
Console.WriteLine();
Console.WriteLine($"Token usage: {result.Usage.InputTokens} in, {result.Usage.OutputTokens} out");
