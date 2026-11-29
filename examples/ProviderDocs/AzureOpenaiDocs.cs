// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI;
using Vercel.AI.Azure;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Util;

namespace ProviderDocs;

internal static class AzureOpenaiDocs
{
    public static async Task Example1(string key)
    {
        #region models-azure-openai-1
        var model = (ITranscriptionCaller)
            AzureOpenAIProvider.Create().TranscriptionModel("mai-transcribe-2");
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
