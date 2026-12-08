// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Topaz;
using Vercel.AI.Util;

namespace ProviderDocs;

internal static class TopazDocs
{
    public static async Task Example1(string key)
    {
        #region models-topaz-1
        var model = (IImageCaller)TopazProvider.Create().ImageModel("wonder-3.5");
        var result = await GenerateImage.GenerateImageAsync(
            new GenerateImageRequest
            {
                Model = model,
                Prompt = new ImagePrompt(
                    null,
                    new object?[] { await File.ReadAllBytesAsync("input.png") }
                ),
                Size = "4096x4096",
            }
        );

        await File.WriteAllBytesAsync("image.png", result.Image.Data!);
        #endregion
    }
}
