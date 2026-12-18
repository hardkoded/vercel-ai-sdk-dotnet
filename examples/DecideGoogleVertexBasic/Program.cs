// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Google;
using Vercel.AI.Operations;

if (
    string.IsNullOrEmpty(Environment.GetEnvironmentVariable("GOOGLE_VERTEX_PROJECT"))
    || string.IsNullOrEmpty(Environment.GetEnvironmentVariable("GOOGLE_VERTEX_ACCESS_TOKEN"))
)
{
    Console.WriteLine(
        "Set GOOGLE_VERTEX_PROJECT and GOOGLE_VERTEX_ACCESS_TOKEN to run this example."
    );
    return;
}

// decide/google-vertex/basic.ts
// Gemini Decisions on Vertex AI is available in `global`, `us`, and `eu`.
var googleVertex = GoogleVertexProvider.Create(
    new VertexOptions
    {
        Project = Environment.GetEnvironmentVariable("GOOGLE_VERTEX_PROJECT")!,
        Region = "global",
        UpstreamRoutes = true,
        GenerateAuthToken = _ =>
            Task.FromResult(Environment.GetEnvironmentVariable("GOOGLE_VERTEX_ACCESS_TOKEN")!),
    }
);

var result = await Decide.DecideAsync(
    new DecideRequest
    {
        Model = googleVertex.DecisionModel("gemini-decision-2"),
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
                        ["support"] = "Other requests",
                    }
                )
            ),
            ["severity"] = new(
                "score",
                "How severe is the issue?",
                new DecisionScoreCriteria(["Cosmetic", "Workaround exists", "Blocking"])
            ),
            ["requestsRefund"] = new("boolean", "Is the customer requesting money back?"),
        },
    }
);

Console.WriteLine("Answers: " + JsonSerializer.Serialize(result.Answers));
Console.WriteLine("Provider metadata: " + result.ProviderMetadata);
Console.WriteLine(
    $"Usage: input={result.Usage?.InputTokens}, output={result.Usage?.OutputTokens}, total={result.Usage?.TotalTokens}"
);
