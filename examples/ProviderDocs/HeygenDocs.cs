// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI;
using Vercel.AI.HeyGen;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Util;

namespace ProviderDocs;

internal static class HeygenDocs
{
    public static async Task Example1(string key)
    {
        #region models-heygen-1
        var model = (IVideoCaller)HeyGenProvider.Create().Video("heygen-video-1");
        var result = await GenerateVideo.GenerateVideoAsync(
            new GenerateVideoRequest
            {
                Model = model,
                Prompt = new VideoPrompt("A yorkie among dandelions at Crissy Field."),
            }
        );

        await File.WriteAllBytesAsync("video.mp4", result.Video.Data);
        #endregion
    }
}
