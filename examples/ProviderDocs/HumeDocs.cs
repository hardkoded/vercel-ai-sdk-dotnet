// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI;
using Vercel.AI.Hume;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Util;

namespace ProviderDocs;

internal static class HumeDocs
{
    public static async Task Example1(string key)
    {
        #region models-hume-1
        var model = HumeProvider.Create().Speech();
        var result = await model.GenerateAsync(
            new HumeSpeechRequest("Hello from the Vercel AI SDK for .NET."),
            CancellationToken.None
        );

        await File.WriteAllBytesAsync("speech.mp3", result.Audio);
        #endregion
    }
}
