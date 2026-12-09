// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Cohere;
using Vercel.AI.Operations;
using Vercel.AI.Provider;

var audioPath = args.Length > 0 ? args[0] : "data/galileo.mp3";
if (
    string.IsNullOrEmpty(Environment.GetEnvironmentVariable("COHERE_API_KEY"))
    || !File.Exists(audioPath)
)
{
    Console.WriteLine(
        "Set COHERE_API_KEY and pass the path of an audio file (default data/galileo.mp3) to run this example."
    );
    return;
}

#region transcribe-cohere-basic
var model = (ITranscriptionCaller)
    CohereProvider.Create().TranscriptionModel("cohere-transcribe-2.0");
var result = await Transcribe.TranscribeAsync(
    new TranscribeRequest { Model = model, Audio = await File.ReadAllBytesAsync(audioPath) }
);

Console.WriteLine("Text: " + result.Text);
Console.WriteLine("Duration: " + result.DurationInSeconds);
Console.WriteLine("Language: " + result.Language);
Console.WriteLine("Warnings: " + result.Warnings.Count);
Console.WriteLine("Responses: " + result.Responses.Count);
#endregion
