// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Replicate;
using Vercel.AI.Util;

namespace ProviderDocs;

internal static class ReplicateDocs
{
    public static async Task Example1(string key)
    {
        #region models-replicate-1
        var model = (IImageCaller)
            ReplicateProvider.Create().ImageModel("black-forest-labs/flux-schnell");
        var result = await GenerateImage.GenerateImageAsync(
            new GenerateImageRequest { Model = model, Text = "A red apple sticker" }
        );

        await File.WriteAllBytesAsync("image.png", result.Image.Data!);
        #endregion
    }
}
