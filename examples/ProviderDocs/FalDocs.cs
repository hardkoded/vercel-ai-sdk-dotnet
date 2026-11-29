// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI;
using Vercel.AI.Fal;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Util;

namespace ProviderDocs;

internal static class FalDocs
{
    public static async Task Example1(string key)
    {
        #region models-fal-1
        var model = (IImageCaller)FalProvider.Create().ImageModel("fal-ai/flux/dev");
        var result = await GenerateImage.GenerateImageAsync(
            new GenerateImageRequest { Model = model, Text = "A red apple sticker" }
        );

        await File.WriteAllBytesAsync("image.png", result.Image.Data!);
        #endregion
    }

    public static async Task Example2(string key)
    {
        #region models-fal-2
        using var guardedFetch = new GuardedFetch(["https://fal.run"]);
        var provider = new FalProvider(
            guardedFetch.Client,
            new OpenAICompatibleOptions { ApiKey = key, DownloadFetch = guardedFetch }
        );
        #endregion
    }
}
