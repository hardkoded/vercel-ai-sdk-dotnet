// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Meta;
using Vercel.AI.Operations;

if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("META_API_KEY")))
{
    Console.WriteLine("Set META_API_KEY to run this example.");
    return;
}

// generate-image/meta/basic.ts
var result = await GenerateImage.GenerateImageAsync(
    new GenerateImageRequest
    {
        Model = MetaProvider.Create().Image("muse-image-1.0"),
        Text = "A salamander at dusk in a forest pond surrounded by fireflies.",
        // Meta requires an end-user identifier for some accounts.
        ProviderOptions = new Dictionary<string, JsonElement>
        {
            ["meta"] = JsonSerializer.SerializeToElement(new { user = "ai-sdk-example" }),
        },
    }
);

var path = Path.Combine(Path.GetTempPath(), "generate-image-meta-basic.webp");
await File.WriteAllBytesAsync(path, result.Image.Data!);
Console.WriteLine("Saved " + path);
