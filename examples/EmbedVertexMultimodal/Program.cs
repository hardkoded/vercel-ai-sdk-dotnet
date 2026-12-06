// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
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

// examples/ai-functions/src/embed/google/vertex-multimodal.ts
#region embed-vertex-multimodal
var vertex = GoogleVertexProvider.Create(
    new VertexOptions
    {
        Project = Environment.GetEnvironmentVariable("GOOGLE_VERTEX_PROJECT")!,
        Region = "global",
        GenerateAuthToken = _ =>
            Task.FromResult(Environment.GetEnvironmentVariable("GOOGLE_VERTEX_ACCESS_TOKEN")!),
    }
);

var imageData = Convert.ToBase64String(File.ReadAllBytes("data/comic-cat.png"));

var result = await Ai.EmbedManyAsync(
    new EmbedOptions
    {
        Model = vertex.EmbeddingModel("gemini-embedding-2"),
        Values = new[] { "a comic cat" },
        ProviderOptions = new Dictionary<string, JsonElement>
        {
            ["googleVertex"] = JsonSerializer.SerializeToElement(
                new
                {
                    content = new[]
                    {
                        new[]
                        {
                            new { inlineData = new { mimeType = "image/png", data = imageData } },
                        },
                    },
                }
            ),
        },
    }
);

Console.WriteLine($"embedding length: {result.Embeddings[0].Length}");
Console.WriteLine($"tokens: {result.Tokens}");
Console.WriteLine(result.ProviderMetadata);
Console.WriteLine(result.Warnings.Count);
#endregion
