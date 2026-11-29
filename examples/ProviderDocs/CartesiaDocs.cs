// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI;
using Vercel.AI.Cartesia;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Util;

namespace ProviderDocs;

internal static class CartesiaDocs
{
    public static async Task Example1(string key)
    {
        #region models-cartesia-1
        var model = (ITranscriptionCaller)CartesiaProvider.Create().TranscriptionModel("ink-2");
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
