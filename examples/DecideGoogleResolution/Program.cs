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

// decide/google/resolution.ts
var result = await Decide.DecideAsync(
    new DecideRequest
    {
        Model = GoogleProvider.Create().DecisionModel("gemini-decision-1"),
        State = DecisionState.From([
            new DecisionFilePart(
                "image/png",
                FilePartInput.FromBytes(File.ReadAllBytes("data/comic-cat.png"))
            )
            {
                ProviderOptions = new GoogleDecisionFileOptions
                {
                    Resolution = "ultra_high",
                }.ToProviderOptions(),
            },
            new DecisionFilePart(
                "application/pdf",
                FilePartInput.FromBytes(File.ReadAllBytes("data/ai.pdf"))
            ),
        ]),
        Questions = new Dictionary<string, DecisionQuestion>
        {
            ["cat"] = new("boolean", "Does the image show a cat?"),
            ["aboutAi"] = new("boolean", "Is the document about artificial intelligence?"),
        },
        ProviderOptions = JsonSerializer.SerializeToElement(
            new GoogleDecisionModelOptions { MediaResolution = "low" }.ToProviderOptions()
        ),
    }
);

Console.WriteLine("Answers: " + JsonSerializer.Serialize(result.Answers));
Console.WriteLine("Provider metadata: " + result.ProviderMetadata);
