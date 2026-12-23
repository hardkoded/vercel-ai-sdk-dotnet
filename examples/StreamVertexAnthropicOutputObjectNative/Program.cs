// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI;
using Vercel.AI.Google;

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

// stream-text/google/vertex-anthropic-output-object-native.ts
#region stream-vertex-anthropic-output-object-native
// Configure Google Cloud's structured_outputs policy for this model first.
var vertexAnthropic = GoogleVertexAnthropicProvider.Create(
    new GoogleVertexAnthropicOptions
    {
        Project = Environment.GetEnvironmentVariable("GOOGLE_VERTEX_PROJECT"),
        Location = Environment.GetEnvironmentVariable("GOOGLE_VERTEX_LOCATION") ?? "global",
        GenerateAuthToken = _ =>
            Task.FromResult<string?>(
                Environment.GetEnvironmentVariable("GOOGLE_VERTEX_ACCESS_TOKEN")!
            ),
        SupportsNativeStructuredOutput = true,
    }
);

var result = Ai.StreamTextAsync(
    new StreamTextOptions
    {
        Model = vertexAnthropic.LanguageModel("claude-sonnet-4-6"),
        Output = OutputSpec.Object<Recipe>(),
        Prompt = "Create a vegetarian lasagna recipe.",
    }
);

await foreach (var partialObject in result.PartialOutputStream())
{
    Console.WriteLine(partialObject);
}

Console.WriteLine("Recipe: " + await result.Output);

sealed record Recipe(string Name, IReadOnlyList<string> Ingredients, IReadOnlyList<string> Steps);
#endregion
