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

// generate-video/meta/basic.ts
var result = await GenerateVideo.GenerateVideoAsync(
    new GenerateVideoRequest
    {
        Model = MetaProvider.Create().Video("muse-video-2.0"),
        Prompt =
            "A paper boat floats gently down a calm forest stream in warm morning sunlight. Static camera, soft water sounds.",
        Duration = 4,
        AspectRatio = "16:9",
        // Meta recommends an end-user identifier and requires one for some accounts.
        ProviderOptions = new Dictionary<string, JsonElement>
        {
            ["meta"] = JsonSerializer.SerializeToElement(
                new { safetyIdentifier = "ai-sdk-example" }
            ),
        },
    }
);

Console.WriteLine("Meta video metadata: " + result.ProviderMetadata.GetProperty("meta"));
var path = Path.Combine(
    Path.GetTempPath(),
    "generate-video-meta-basic-"
        + DateTime.UtcNow.ToString("yyyyMMddHHmmssfff")
        + "-"
        + Guid.NewGuid().ToString("N")
        + ".mp4"
);
var staging = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
await File.WriteAllBytesAsync(staging, result.Video.Data);
File.Move(staging, path);
Console.WriteLine("Saved " + path);
