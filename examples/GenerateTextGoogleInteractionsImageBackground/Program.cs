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

// generate-text/google/interactions-image-background.ts
var result = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = google.Interactions("gemini-nano-banana-3"),
        Prompt =
            "A brass steampunk compass game icon with crisp silhouette edges, isolated on a transparent background.",
        ProviderOptions = new Dictionary<string, JsonElement>
        {
            ["google"] = JsonSerializer.SerializeToElement(
                new
                {
                    responseFormat = new[]
                    {
                        new
                        {
                            type = "image",
                            background = "transparent",
                            imageSize = "1K",
                        },
                    },
                }
            ),
        },
    }
);

var index = 0;
foreach (var image in result.Files.Where(file => file.MediaType.StartsWith("image/")))
{
    var extension = image.MediaType == "image/svg+xml" ? "svg" : image.MediaType.Split('/')[1];
    var path = Path.Combine(
        Path.GetTempPath(),
        $"interactions-image-background-{index++}.{extension}"
    );
    await File.WriteAllBytesAsync(path, image.Data);
    Console.WriteLine($"Saved {image.MediaType} to {path}");
}
