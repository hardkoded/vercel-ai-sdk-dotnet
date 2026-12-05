// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Deepgram;

if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("DEEPGRAM_API_KEY")))
{
    Console.WriteLine("Set DEEPGRAM_API_KEY to run this example.");
    return;
}

#region generate-speech-deepgram-flux-multilingual
// Flux TTS in another language: the language selects the composed voice
// suffix (flux-carmen-es).
var model = (DeepgramProvider.DeepgramSpeechModel)DeepgramProvider.Create().SpeechModel("flux");
var result = await model.GenerateAsync(
    new DeepgramSpeechRequest(
        "¡Hola! Bienvenido a Deepgram. Esta es una prueba de Flux de texto a voz."
    )
    {
        Voice = "carmen",
        Language = "es",
    },
    CancellationToken.None
);

Console.WriteLine("Audio bytes: " + result.Audio.Length);
Console.WriteLine("Warnings: " + result.Warnings.Count);
Console.WriteLine("Provider Metadata: " + result.ProviderMetadata);
await File.WriteAllBytesAsync("speech.mp3", result.Audio);
#endregion
