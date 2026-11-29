// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.RevAI;
using Vercel.AI.Util;

namespace ProviderDocs;

internal static class RevAiDocs
{
    public static async Task Example1(string key)
    {
        #region models-rev-ai-1
        var model = (RevAIProvider.RevAITranscriptionModel)
            RevAIProvider.Create().TranscriptionModel("machine");
        var result = await model.TranscribeAsync(
            new AudioInput(await File.ReadAllBytesAsync("audio.mp3"), "audio/mpeg", null),
            new RevAITranscriptionRequest(),
            CancellationToken.None
        );

        Console.WriteLine(result.Text);
        #endregion
    }
}
