// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI;
using Vercel.AI.Gladia;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Util;

namespace ProviderDocs;

internal static class GladiaDocs
{
    public static async Task Example1(string key)
    {
        #region models-gladia-1
        var model = (GladiaProvider.GladiaTranscriptionModel)
            GladiaProvider.Create().TranscriptionModel("solaria-3");
        var result = await model.TranscribeAsync(
            new AudioInput(await File.ReadAllBytesAsync("audio.mp3"), "audio/mpeg", null),
            new GladiaTranscriptionRequest(),
            CancellationToken.None
        );

        Console.WriteLine(result.Text);
        #endregion
    }
}
