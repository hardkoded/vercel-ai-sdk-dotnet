// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI;
using Vercel.AI.ElevenLabs;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.Util;

namespace ProviderDocs;

internal static class ElevenlabsDocs
{
    public static async Task Example1(string key)
    {
        #region models-elevenlabs-1
        var model = (ISpeechCaller)
            ElevenLabsProvider.Create().SpeechModel("eleven_multilingual_v2");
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

    public static async Task Example2(string key)
    {
        #region models-elevenlabs-2
        var model = (ElevenLabsProvider.ElevenLabsTranscriptionModel)
            ElevenLabsProvider.Create().TranscriptionModel("scribe_v1");
        var result = await model.TranscribeAsync(
            new AudioInput(await File.ReadAllBytesAsync("audio.mp3"), "audio/mpeg", null),
            new ElevenLabsTranscriptionRequest(),
            CancellationToken.None
        );

        Console.WriteLine(result.Text);
        #endregion
    }
}
