// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Cohere;
using Vercel.AI.Operations;

if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("COHERE_API_KEY")))
{
    Console.WriteLine("Set COHERE_API_KEY to run this example.");
    return;
}

// examples/ai-functions/src/embed/cohere/embed-v3-image.ts
#region embed-cohere-embed-v3-image
var image = Convert.ToBase64String(File.ReadAllBytes("data/comic-cat.png"));

var result = await Embed.EmbedAsync(
    new EmbedRequest
    {
        Model = (IEmbeddingCaller)CohereProvider.Create().EmbeddingModel("embed-english-v3.0"),
        // Embed v3.0 models embed a single image without text:
        Value = "",
        ProviderOptions = OperationJson.ToProviderOptions(JsonSerializer.SerializeToElement(
            new
            {
                cohere = new
                {
                    inputType = "image",
                    content = new[]
                    {
                        new[]
                        {
                            new
                            {
                                type = "image_url",
                                image_url = new { url = $"data:image/png;base64,{image}" },
                            },
                        },
                    },
                },
            }
        )),
    }
);

Console.WriteLine($"embedding length: {result.Embedding.Length}");
Console.WriteLine(string.Join(", ", result.Embedding.Take(5)));
Console.WriteLine(result.Usage.Tokens);
Console.WriteLine(result.Warnings.Count);
#endregion
