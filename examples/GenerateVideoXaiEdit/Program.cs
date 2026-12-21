// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Operations;
using Vercel.AI.Xai;

if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("XAI_API_KEY")))
{
    Console.WriteLine("Set XAI_API_KEY to run this example.");
    return;
}

var xai = XaiProvider.Create();

#region generate-video-xai-edit
var result = await GenerateVideo.GenerateVideoAsync(
    new GenerateVideoRequest
    {
        Model = xai.Video("grok-imagine-video-1.5"),
        Prompt = "Render this cat as a dog in the style of 90s anime.",
        ProviderOptions = new Dictionary<string, JsonElement>
        {
            ["xai"] = JsonSerializer.SerializeToElement(
                new
                {
                    mode = "edit-video",
                    videoUrl = "https://raw.githubusercontent.com/vercel/ai/refs/heads/main/examples/ai-functions/data/prudence.mp4",
                    pollTimeoutMs = 600000,
                }
            ),
        },
    }
);
#endregion

await File.WriteAllBytesAsync("video.mp4", result.Video.Data);
Console.WriteLine("Saved video.mp4");
