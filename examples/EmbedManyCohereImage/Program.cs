// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI;
using Vercel.AI.Cohere;
using Vercel.AI.Operations;

if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("COHERE_API_KEY")))
{
    Console.WriteLine("Set COHERE_API_KEY to run this example.");
    return;
}

// examples/ai-functions/src/embed-many/cohere/image.ts
#region embed-many-cohere-image
var image = Convert.ToBase64String(File.ReadAllBytes("data/comic-cat.png"));

var result = await EmbedMany.EmbedManyAsync(
    new EmbedManyRequest
    {
        Model = (IEmbeddingCaller)CohereProvider.Create().EmbeddingModel("embed-v4.0"),
        Values = ["", "A drawing of a cat", "A photo of a rainy city"],
        ProviderOptions = OperationJson.ToProviderOptions(JsonSerializer.SerializeToElement(
            new
            {
                cohere = new
                {
                    inputType = "search_document",
                    content = new object?[]
                    {
                        // image only, pairs with the first value:
                        new[]
                        {
                            new
                            {
                                type = "image_url",
                                image_url = new { url = $"data:image/png;base64,{image}" },
                            },
                        },
                        // text only:
                        null,
                        null,
                    },
                },
            }
        )),
    }
);

var imageEmbedding = ToFloats(result.Embeddings[0]);
var catEmbedding = ToFloats(result.Embeddings[1]);
var cityEmbedding = ToFloats(result.Embeddings[2]);

Console.WriteLine(
    $"image vs \"A drawing of a cat\": {Ai.CosineSimilarity(imageEmbedding, catEmbedding)}"
);
Console.WriteLine(
    $"image vs \"A photo of a rainy city\": {Ai.CosineSimilarity(imageEmbedding, cityEmbedding)}"
);
Console.WriteLine(result.Usage.Tokens);
#endregion

static float[] ToFloats(double[] values) => values.Select(v => (float)v).ToArray();
