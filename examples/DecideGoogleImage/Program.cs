// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Google;
using Vercel.AI.Operations;
using Vercel.AI.Prompt;

if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("GOOGLE_GENERATIVE_AI_API_KEY")))
{
    Console.WriteLine("Set GOOGLE_GENERATIVE_AI_API_KEY to run this example.");
    return;
}

// decide/google/image.ts
var result = await Decide.DecideAsync(
    new DecideRequest
    {
        Model = GoogleProvider.Create().DecisionModel("gemini-decision-2"),
        State = DecisionState.From([
            new DecisionTextPart("Inspect the animal in this picture."),
            new DecisionFilePart(
                "image/png",
                FilePartInput.FromBytes(
                    File.ReadAllBytes(
                        Path.Combine(AppContext.BaseDirectory, "data", "comic-cat.png")
                    )
                )
            ),
        ]),
        Questions = new Dictionary<string, DecisionQuestion>
        {
            ["cat"] = new("boolean", "Does the image show a cat?"),
            ["dog"] = new("boolean", "Does the image show a dog?"),
        },
    }
);

Console.WriteLine("Answers: " + JsonSerializer.Serialize(result.Answers));
Console.WriteLine("Provider metadata: " + result.ProviderMetadata);
Console.WriteLine(
    $"Usage: input={result.Usage?.InputTokens}, output={result.Usage?.OutputTokens}, total={result.Usage?.TotalTokens}"
);
