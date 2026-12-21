// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Operations;
using Vercel.AI.Xai;

// generate-image/xai/storage-options.ts
if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("XAI_API_KEY")))
{
    Console.WriteLine("Set XAI_API_KEY to run this example.");
    return;
}

var xai = XaiProvider.Create();

#region generate-image-xai-storage-options
var result = await GenerateImage.GenerateImageAsync(
    new GenerateImageRequest
    {
        Model = xai.ImageModel("grok-imagine-image"),
        Text = "A salamander at dusk in a forest pond surrounded by fireflies.",
        ProviderOptions = new Dictionary<string, JsonElement>
        {
            ["xai"] = JsonSerializer.SerializeToElement(
                new
                {
                    storageOptions = new
                    {
                        filename = "salamander.jpg",
                        expiresAfter = 86400,
                        publicUrl = new { expiresAfter = 3600 },
                    },
                }
            ),
        },
    }
);
#endregion

Console.WriteLine("xAI metadata: " + result.ProviderMetadata.GetProperty("xai"));

var path = Path.Combine(Path.GetTempPath(), "generate-image-xai-storage-options.png");
await File.WriteAllBytesAsync(path, result.Image.Data!);
Console.WriteLine("Saved " + path);
