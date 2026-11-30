// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI;
using Vercel.AI.AssemblyAI;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Util;

namespace ProviderDocs;

internal static class AssemblyaiDocs
{
    public static async Task Example1(string key)
    {
        #region models-assemblyai-1
        var model = AssemblyAIProvider.Create().Speech("assemblyai-tts-1");
        var result = await model.GenerateAsync(
            new AssemblyAISpeechRequest("Hello from the Vercel AI SDK for .NET.")
            {
                Voice = "aai-kyla",
            },
            CancellationToken.None
        );

        await File.WriteAllBytesAsync("speech.mp3", result.Audio);
        #endregion
    }
}
