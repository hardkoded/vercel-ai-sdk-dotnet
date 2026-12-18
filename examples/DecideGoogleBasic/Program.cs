// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Google;
using Vercel.AI.Operations;

if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("GOOGLE_GENERATIVE_AI_API_KEY")))
{
    Console.WriteLine("Set GOOGLE_GENERATIVE_AI_API_KEY to run this example.");
    return;
}

// decide/google/basic.ts
var result = await Decide.DecideAsync(
    new DecideRequest
    {
        Model = GoogleProvider.Create().DecisionModel("gemini-decision-2"),
        State = DecisionState.FromJson(
            JsonSerializer.SerializeToElement(
                new { message = "I was charged twice. A refund is pending, so I can keep working." }
            )
        ),
        Questions = new Dictionary<string, DecisionQuestion>
        {
            ["department"] = new(
                "choice",
                "Which team should handle this?",
                new DecisionChoiceCriteria(
                    new Dictionary<string, DecisionInput?>
                    {
                        ["billing"] = "Charges and refunds",
                        ["technical"] = "Bugs and outages",
                        ["other"] = null,
                    }
                )
            ),
            ["requestsRefund"] = new("boolean", "Is the customer requesting money back?"),
            ["severity"] = new(
                "score",
                "How severe is the issue?",
                new DecisionScoreCriteria([
                    "Cosmetic",
                    "Workaround exists",
                    "Blocking; no workaround",
                ])
            ),
        },
    }
);

Console.WriteLine("Answers: " + JsonSerializer.Serialize(result.Answers));
Console.WriteLine("Provider metadata: " + result.ProviderMetadata);
Console.WriteLine(
    $"Usage: input={result.Usage?.InputTokens}, output={result.Usage?.OutputTokens}, total={result.Usage?.TotalTokens}"
);
Console.WriteLine("Model: " + result.Response?.ModelId);
