// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.BlackForestLabs;
using Vercel.AI.Operations;
using Vercel.AI.Util;

if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("BFL_API_KEY")))
{
    Console.WriteLine("Set BFL_API_KEY to run this example.");
    return;
}

// FLUX 3.1 text-to-video in fast mode, which returns sooner than the default quality mode.
#region generate-video-black-forest-labs-flux-3-1-video
var result = await GenerateVideo.GenerateVideoAsync(
    new GenerateVideoRequest
    {
        Model = BlackForestLabsProvider.Create().Video("flux-3.1-video"),
        Prompt =
            "A brass clockwork fox spins playfully on a felt miniature stage "
            + "under a warm tungsten spotlight, stop-motion on twos.",
        AspectRatio = "16:9",
        Duration = 5,
        Download = Download.CreateDownload(),
        ProviderOptions = new Dictionary<string, JsonElement>
        {
            ["blackForestLabs"] = JsonSerializer.SerializeToElement(
                new
                {
                    mode = "fast",
                    resolution = "hd",
                    pollTimeoutMillis = 600000,
                }
            ),
        },
    }
);
#endregion

Console.WriteLine($"Warnings: {result.Warnings.Count}");
Console.WriteLine($"Provider metadata: {result.ProviderMetadata}");
await File.WriteAllBytesAsync("video.mp4", result.Video.Data);
Console.WriteLine("Saved video.mp4");
