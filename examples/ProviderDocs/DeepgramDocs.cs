// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI;
using Vercel.AI.Deepgram;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Util;

namespace ProviderDocs;

internal static class DeepgramDocs
{
    public static async Task Example1(string key)
    {
        #region models-deepgram-1
        var model = (ITranscriptionCaller)DeepgramProvider.Create().TranscriptionModel("nova-3");
        var result = await Transcribe.TranscribeAsync(
            new TranscribeRequest
            {
                Model = model,
                Audio = await File.ReadAllBytesAsync("audio.mp3"),
            }
        );

        Console.WriteLine(result.Text);
        #endregion
    }
}
