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

// FLUX 3.1 reference-to-video: the prompt cites each reference by its order
// within its type (image 1, image 2, audio 1).
#region generate-video-black-forest-labs-flux-3-1-video-references
var result = await GenerateVideo.GenerateVideoAsync(
    new GenerateVideoRequest
    {
        Model = BlackForestLabsProvider.Create().Video("flux-3.1-video"),
        Prompt =
            "The comic cat from image 1 pads into the sunlit lounge from image 2 "
            + "and curls up on the sofa. Slow push-in; use audio 1 as the voiceover.",
        InputReferences =
        [
            new VideoReference(File.ReadAllBytes("data/comic-cat.png"), "image/png"),
            new VideoReference(File.ReadAllBytes("data/sunlit_lounge.png"), "image/png"),
            new VideoReference(File.ReadAllBytes("data/galileo.mp3"), "audio/mpeg"),
        ],
        Duration = 8,
        Download = Download.CreateDownload(),
        ProviderOptions = new Dictionary<string, JsonElement>
        {
            ["blackForestLabs"] = JsonSerializer.SerializeToElement(
                new { pollTimeoutMillis = 600000 }
            ),
        },
    }
);
#endregion

Console.WriteLine($"Warnings: {result.Warnings.Count}");
await File.WriteAllBytesAsync("video.mp4", result.Video.Data);
Console.WriteLine("Saved video.mp4");
