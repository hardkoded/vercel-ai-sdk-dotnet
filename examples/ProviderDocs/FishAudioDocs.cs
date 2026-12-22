// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI;
using Vercel.AI.FishAudio;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Util;

namespace ProviderDocs;

internal static class FishAudioDocs
{
    public static async Task Example1(string key)
    {
        #region models-fish-audio-1
        var model = FishAudioProvider.Create().Speech("s1");
        var result = await GenerateSpeech.GenerateSpeechAsync(
            new GenerateSpeechRequest
            {
                Model = model,
                Text = "Hello from the Vercel AI SDK for .NET.",
            }
        );

        await File.WriteAllBytesAsync("speech.mp3", result.Audio.Data);
        #endregion
    }

    public static async Task Example2()
    {
        #region models-fish-audio-2
        var result = await Transcribe.TranscribeAsync(
            new TranscribeRequest
            {
                Model = (ITranscriptionCaller)
                    FishAudioProvider.Create().TranscriptionModel("transcribe-2-pro"),
                Audio = await File.ReadAllBytesAsync("audio.mp3"),
            }
        );

        Console.WriteLine(result.Text);
        #endregion
    }
}
