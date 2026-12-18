// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Google;
using Vercel.AI.Operations;
using Vercel.AI.Prompt;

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

// decide/google-vertex/image.ts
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
        State = DecisionState.From([
            new DecisionFilePart(
                "image/png",
                FilePartInput.FromBytes(
                    File.ReadAllBytes(
                        Path.Combine(AppContext.BaseDirectory, "data", "comic-cat.png")
                    )
                )
            )
            {
                ProviderOptions = new Dictionary<string, JsonElement>
                {
                    ["googleVertex"] = JsonSerializer.SerializeToElement(
                        new { resolution = "low" }
                    ),
                },
            },
        ]),
        Questions = new Dictionary<string, DecisionQuestion>
        {
            ["cat"] = new("boolean", "Does the image show a cat?"),
            ["dog"] = new("boolean", "Does the image show a dog?"),
        },
    }
);

Console.WriteLine("Answers: " + JsonSerializer.Serialize(result.Answers));
Console.WriteLine(
    "Usage: "
        + (
            result.ProviderMetadata is { } m && m.TryGetProperty("google", out var g)
                ? g.GetRawText()
                : ""
        )
);
