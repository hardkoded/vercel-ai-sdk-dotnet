// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Runtime.CompilerServices;
using Vercel.AI.Deepgram;
using Vercel.AI.Operations;

if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("DEEPGRAM_API_KEY")))
{
    Console.WriteLine("Set DEEPGRAM_API_KEY to run this example.");
    return;
}

#region stream-speech-deepgram-basic
var result = StreamSpeech.Start(
    new StreamSpeechRequest
    {
        Model = (IStreamingSpeechCaller)DeepgramProvider.Create().SpeechModel("flux"),
        TextStream = TextDeltas(),
        Voice = "haley",
        // Flux TTS streams raw audio: 16-bit PCM, μ-law, or A-law.
        OutputFormat = new SpeechAudioFormat("audio/pcm", 24000),
    }
);

var chunks = new List<byte[]>();
await foreach (var chunk in result.AudioStream)
{
    chunks.Add(chunk);
    Console.WriteLine("audio chunk: " + chunk.Length + " bytes");
}

// Raw 24 kHz, 16-bit mono PCM. Play it with e.g.
// ffplay -f s16le -ar 24000 -ch_layout mono <file>
Directory.CreateDirectory("output");
var path = "output/stream-speech-" + DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() + ".pcm";
await File.WriteAllBytesAsync(path, chunks.SelectMany(chunk => chunk).ToArray());
Console.WriteLine("saved: " + path);
Console.WriteLine("usage: " + (await result.Usage).InputCharacters + " characters");
Console.WriteLine("provider metadata: " + await result.ProviderMetadata);

static async IAsyncEnumerable<SpeechTextPart> TextDeltas(
    [EnumeratorCancellation] CancellationToken cancellationToken = default
)
{
    foreach (
        var delta in new[]
        {
            "Hello from the AI SDK! ",
            "This sentence is streamed to Deepgram Flux ",
            "in small pieces, as a language model would produce it. ",
        }
    )
    {
        yield return delta;
        await Task.Yield();
    }
}
#endregion
