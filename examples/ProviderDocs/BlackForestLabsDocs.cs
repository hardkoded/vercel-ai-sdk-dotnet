// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI;
using Vercel.AI.BlackForestLabs;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Util;

namespace ProviderDocs;

internal static class BlackForestLabsDocs
{
    public static async Task Example1(string key)
    {
        #region models-black-forest-labs-1
        var model = (IImageCaller)BlackForestLabsProvider.Create().ImageModel("flux-pro-1.1");
        var result = await GenerateImage.GenerateImageAsync(
            new GenerateImageRequest { Model = model, Text = "A red apple sticker" }
        );

        await File.WriteAllBytesAsync("image.png", result.Image.Data!);
        #endregion
    }
}
