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

// decide/google/pdf.ts
var result = await Decide.DecideAsync(
    new DecideRequest
    {
        Model = GoogleProvider.Create().DecisionModel("gemini-decision-2"),
        State = DecisionState.From([
            new DecisionFilePart(
                "application/pdf",
                FilePartInput.FromBytes(
                    File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, "data", "ai.pdf"))
                )
            ),
        ]),
        Questions = new Dictionary<string, DecisionQuestion>
        {
            ["aboutAi"] = new("boolean", "Is this document about artificial intelligence?"),
            ["kind"] = new(
                "choice",
                "What kind of document is this?",
                new DecisionChoiceCriteria(
                    new Dictionary<string, DecisionInput?>
                    {
                        ["article"] = "Encyclopedia or news article",
                        ["invoice"] = "Invoice or receipt",
                        ["code"] = "Source code",
                    }
                )
            ),
        },
    }
);

Console.WriteLine("Answers: " + JsonSerializer.Serialize(result.Answers));
Console.WriteLine("Provider metadata: " + result.ProviderMetadata);
Console.WriteLine(
    $"Usage: input={result.Usage?.InputTokens}, output={result.Usage?.OutputTokens}, total={result.Usage?.TotalTokens}"
);
