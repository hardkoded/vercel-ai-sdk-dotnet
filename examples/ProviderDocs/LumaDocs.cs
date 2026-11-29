// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI;
using Vercel.AI.Luma;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Util;

namespace ProviderDocs;

internal static class LumaDocs
{
    public static async Task Example1(string key)
    {
        #region models-luma-1
        var model = (LumaImageModel)LumaProvider.Create().ImageModel("luma-v1");
        var result = await model.GenerateAsync(
            new LumaImageRequest("A red apple sticker") { AspectRatio = "16:9" },
            CancellationToken.None
        );

        await File.WriteAllBytesAsync("image.png", result.Images[0].Data!);
        #endregion
    }
}
