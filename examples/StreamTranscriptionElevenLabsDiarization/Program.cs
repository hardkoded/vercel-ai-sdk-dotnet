// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI;
using Vercel.AI.ElevenLabs;
using Vercel.AI.OpenAI;
using Vercel.AI.Operations;

if (
    string.IsNullOrEmpty(Environment.GetEnvironmentVariable("ELEVENLABS_API_KEY"))
    || string.IsNullOrEmpty(Environment.GetEnvironmentVariable("OPENAI_API_KEY"))
)
{
    Console.WriteLine("Set ELEVENLABS_API_KEY and OPENAI_API_KEY to run this example.");
    return;
}

#region stream-transcription-elevenlabs-diarization
// OpenAI generates the test audio: raw 24 kHz, 16-bit, mono PCM.
var turns = new List<byte[]>();
foreach (
    var (voice, text) in new[]
    {
        ("alloy", "Hi, did the probe data arrive yet?"),
        ("onyx", "Yes, it came in this morning. I will send it."),
    }
)
{
    var speech = await GenerateSpeech.GenerateSpeechAsync(
        new GenerateSpeechRequest
        {
            Model = OpenAIProvider.Create().SpeechModel("gpt-4o-mini-tts"),
            Voice = voice,
            Text = text,
            OutputFormat = "pcm",
        },
        CancellationToken.None
    );
    turns.Add(speech.Audio.Data);
}

// At 24 kHz, 4800 bytes are 100ms of audio. The chunks are paced like microphone input.
const int chunkSize = 4800;
var audio = new AudioChunkStream();
var feed = Task.Run(async () =>
{
    for (var turn = 0; turn < turns.Count; turn++)
    {
        var bytes = turns[turn];
        if (turn > 0)
        {
            bytes = [.. new byte[chunkSize * 10], .. bytes];
        }

        for (var offset = 0; offset < bytes.Length; offset += chunkSize)
        {
            audio.Write(bytes.AsSpan(offset, Math.Min(chunkSize, bytes.Length - offset)).ToArray());
            await Task.Delay(100);
        }
    }

    audio.Complete();
});

using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(120));
var result = StreamTranscription.Start(
    new StreamTranscriptionRequest
    {
        Model = (ITranscriptionCaller)
            ElevenLabsProvider.Create().TranscriptionModel("scribe_v3_live"),
        Audio = audio,
        InputAudioFormat = new AudioFormat("audio/pcm", 24000),
        ProviderOptions = new ElevenLabsTranscriptionModelOptions
        {
            Streaming = new ElevenLabsTranscriptionStreamingOptions { Diarize = true },
        },
        CancellationToken = timeout.Token,
    }
);

await foreach (var part in result.FullStream)
{
    if (part.Type == "error")
    {
        throw part.Error!;
    }

    if (part.Type == "transcript-final")
    {
        Console.WriteLine("final: " + part.Text);
    }
}

await feed;

// ElevenLabs sends speaker labels after each committed transcript. They are returned once the stream has finished.
var metadata = ElevenLabsStreamingTranscriptionProviderMetadata.From(await result.ProviderMetadata);
foreach (var transcript in metadata?.DiarizedTranscripts ?? [])
{
    // One line for each run of words by the same speaker.
    string? speaker = null;
    var text = string.Empty;
    foreach (var word in transcript.Words)
    {
        if (word.SpeakerId != speaker && text.Trim().Length > 0)
        {
            Console.WriteLine((speaker ?? "unknown") + ": " + text.Trim());
            text = string.Empty;
        }

        speaker = word.SpeakerId;
        text += word.Text;
    }

    Console.WriteLine((speaker ?? "unknown") + ": " + text.Trim());
}
#endregion
