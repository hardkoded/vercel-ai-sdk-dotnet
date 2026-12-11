// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI;
using Vercel.AI.Inworld;
using Vercel.AI.Operations;
using Vercel.AI.Provider;

namespace ProviderDocs;

internal static class InworldDocs
{
    public static async Task Example1()
    {
        #region models-inworld-1
        var model = InworldProvider.Create().Speech("inworld-tts-2");
        var result = await GenerateSpeech.GenerateSpeechAsync(
            new GenerateSpeechRequest
            {
                Model = model,
                Text = "Hello from Inworld!",
                Voice = "Ashley",
            }
        );

        await File.WriteAllBytesAsync("speech.mp3", result.Audio.Data);
        #endregion
    }

    public static async Task Example2()
    {
        #region models-inworld-2
        var model = (ITranscriptionCaller)InworldProvider.Create().Transcription();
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
