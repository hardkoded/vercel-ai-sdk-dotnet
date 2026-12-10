// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI;
using Vercel.AI.Google;
using Vercel.AI.Provider;

var apiKey = Environment.GetEnvironmentVariable("GOOGLE_GENERATIVE_AI_API_KEY");
if (string.IsNullOrEmpty(apiKey))
{
    Console.WriteLine("Set GOOGLE_GENERATIVE_AI_API_KEY to run this example.");
    return;
}

var google = GoogleProvider.Create(new GoogleOptions { ApiKey = apiKey });

// generate-text/google/interactions-image-svg-layering.ts
var result = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = google.Interactions("gemini-nano-banana-3"),
        Prompt =
            "A minimalist mid-century modern poster for a jazz festival in Paris, bold geometric saxophone silhouette, warm terracotta, navy, and cream palette, clean title 'PARIS JAZZ'.",
        ProviderOptions = new Dictionary<string, JsonElement>
        {
            ["google"] = JsonSerializer.SerializeToElement(
                new
                {
                    imageTask = "svg_layering",
                    responseFormat = new[]
                    {
                        new
                        {
                            type = "image",
                            aspectRatio = "3:4",
                            imageSize = "1K",
                        },
                    },
                }
            ),
        },
    }
);

// A layered SVG (image/svg+xml) followed by a flattened PNG preview.

var index = 0;
foreach (var image in result.Files.Where(file => file.MediaType.StartsWith("image/")))
{
    var extension = image.MediaType == "image/svg+xml" ? "svg" : image.MediaType.Split('/')[1];
    var path = Path.Combine(
        Path.GetTempPath(),
        $"interactions-image-svg-layering-{index++}.{extension}"
    );
    await File.WriteAllBytesAsync(path, image.Data);
    Console.WriteLine($"Saved {image.MediaType} to {path}");
}
