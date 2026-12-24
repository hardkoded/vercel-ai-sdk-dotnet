// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.ElevenLabs;
using Vercel.AI.Operations;
using Vercel.AI.Provider;

var audioPath = args.Length > 0 ? args[0] : "data/galileo.mp3";
if (
    string.IsNullOrEmpty(Environment.GetEnvironmentVariable("ELEVENLABS_API_KEY"))
    || !File.Exists(audioPath)
)
{
    Console.WriteLine(
        "Set ELEVENLABS_API_KEY and pass the path of an audio file (default data/galileo.mp3) to run this example."
    );
    return;
}

#region transcribe-elevenlabs-number-format
var result = await Transcribe.TranscribeAsync(
    new TranscribeRequest
    {
        Model = (ITranscriptionCaller)ElevenLabsProvider.Create().TranscriptionModel("scribe_v3"),
        Audio = await File.ReadAllBytesAsync(audioPath),
        ProviderOptions = new ElevenLabsTranscriptionModelOptions
        {
            LanguageCode = "en",
            // Write numbers as words, for example "forty-two" instead of "42".
            NumbersFormat = ElevenLabsNumbersFormat.Words,
            // Other languages that may be spoken in the audio.
            SecondaryLanguageCodes = ["it"],
        },
    },
    CancellationToken.None
);

Console.WriteLine("Text: " + result.Text);
Console.WriteLine("Language: " + result.Language);
Console.WriteLine("Warnings: " + result.Warnings.Count);
#endregion
