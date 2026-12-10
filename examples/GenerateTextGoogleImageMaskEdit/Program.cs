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

// generate-text/google/image-mask-edit.ts
// Only the white pixels of the mask (here, the pool) may change.
var result = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = google.LanguageModel("gemini-nano-banana-3"),
        Messages =
        [
            new UserModelMessage([
                new FileContentPart(
                    "image/png",
                    null,
                    File.ReadAllBytes("data/sunlit_lounge.png"),
                    null
                )
                {
                    ProviderOptions = new Dictionary<string, JsonElement>
                    {
                        ["google"] = JsonSerializer.SerializeToElement(
                            new { imageMetadata = new { referenceType = "BASE_IMAGE" } }
                        ),
                    },
                },
                new FileContentPart(
                    "image/png",
                    null,
                    File.ReadAllBytes("data/sunlit_lounge_mask_black_white.png"),
                    null
                )
                {
                    ProviderOptions = new Dictionary<string, JsonElement>
                    {
                        ["google"] = JsonSerializer.SerializeToElement(
                            new { imageMetadata = new { referenceType = "MASK" } }
                        ),
                    },
                },
                new TextContentPart(
                    "Add a pink flamingo floating in the pool, matching the soft daylight."
                ),
            ]),
        ],
        ProviderOptions = new Dictionary<string, JsonElement>
        {
            ["google"] = JsonSerializer.SerializeToElement(
                new
                {
                    responseModalities = new[] { "TEXT", "IMAGE" },
                    imageConfig = new { imageSize = "1K" },
                }
            ),
        },
    }
);

var index = 0;
foreach (var image in result.Files.Where(file => file.MediaType.StartsWith("image/")))
{
    var extension = image.MediaType == "image/svg+xml" ? "svg" : image.MediaType.Split('/')[1];
    var path = Path.Combine(Path.GetTempPath(), $"image-mask-edit-{index++}.{extension}");
    await File.WriteAllBytesAsync(path, image.Data);
    Console.WriteLine($"Saved {image.MediaType} to {path}");
}
