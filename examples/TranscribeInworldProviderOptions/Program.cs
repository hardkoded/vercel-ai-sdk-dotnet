// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Inworld;
using Vercel.AI.Operations;
using Vercel.AI.Provider;

var audioPath = args.Length > 0 ? args[0] : "data/galileo.mp3";
if (
    string.IsNullOrEmpty(Environment.GetEnvironmentVariable("INWORLD_API_KEY"))
    || !File.Exists(audioPath)
)
{
    Console.WriteLine(
        "Set INWORLD_API_KEY and pass the path of an audio file (default data/galileo.mp3) to run this example."
    );
    return;
}

#region transcribe-inworld-provider-options
var model = (ITranscriptionCaller)InworldProvider.Create().Transcription("inworld/inworld-stt-1");
var result = await Transcribe.TranscribeAsync(
    new TranscribeRequest
    {
        Model = model,
        Audio = await File.ReadAllBytesAsync(audioPath),
        ProviderOptions = new Dictionary<string, JsonElement>
        {
            ["inworld"] = JsonSerializer.SerializeToElement(
                new
                {
                    language = "en",
                    prompts = new[] { "Galileo", "Jupiter" },
                    includeWordTimestamps = true,
                    voiceProfile = new { enableVoiceProfile = true, topN = 5 },
                }
            ),
        },
    }
);

Console.WriteLine("Text: " + result.Text);
Console.WriteLine("Duration: " + result.DurationInSeconds);
Console.WriteLine("Segments: " + result.Segments.Count);
Console.WriteLine("Warnings: " + result.Warnings.Count);
#endregion
