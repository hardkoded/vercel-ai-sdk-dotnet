# ElevenLabs

`ElevenLabsProvider` in the `Vercel.AI.ElevenLabs` namespace creates the ElevenLabs models that this port implements. The API reference lists every option: [ElevenLabsProvider](/api/Vercel.AI.ElevenLabs/ElevenLabsProvider/).

Browse the upstream catalog of ElevenLabs models and their pricing on the [Vercel AI Gateway models page](https://vercel.com/ai-gateway/models).

## Models

| Kind | Factory method | Model ids in this port's tests and docs |
| --- | --- | --- |
| Speech | `SpeechModel` | `eleven_multilingual_v2` |
| Transcription | `TranscriptionModel` | `scribe_v1`, `scribe_v3` |
| Streaming transcription | `TranscriptionModel` | `scribe_v2_realtime`, `scribe_v3_live` |

A model id in the table is one that the tests or docs use. It is not the complete list of ids the provider accepts. Pass any id that the provider documents.

## Example

Speech model:

<!-- snippet: models-elevenlabs-1 -->
<a id='snippet-models-elevenlabs-1'></a>
```cs
var model = ElevenLabsProvider.Create().SpeechModel("eleven_multilingual_v2");
var result = await GenerateSpeech.GenerateSpeechAsync(
    new GenerateSpeechRequest
    {
        Model = model,
        Text = "Hello from the Vercel AI SDK for .NET.",
    }
);

await File.WriteAllBytesAsync("speech.mp3", result.Audio.Data);
```
<sup><a href='/examples/ProviderDocs/ElevenlabsDocs.cs#L18-L29' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-elevenlabs-1' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

Transcription model:

<!-- snippet: models-elevenlabs-2 -->
<a id='snippet-models-elevenlabs-2'></a>
```cs
var model = (ElevenLabsProvider.ElevenLabsTranscriptionModel)
    ElevenLabsProvider.Create().TranscriptionModel("scribe_v1");
var result = await model.TranscribeAsync(
    new AudioInput(await File.ReadAllBytesAsync("audio.mp3"), "audio/mpeg", null),
    new ElevenLabsTranscriptionRequest(),
    CancellationToken.None
);

Console.WriteLine(result.Text);
```
<sup><a href='/examples/ProviderDocs/ElevenlabsDocs.cs#L34-L44' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-elevenlabs-2' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

Streaming transcription with Scribe v3 Live and Scribe v2 Realtime:

`ElevenLabsTranscriptionModel` implements `ITranscriptionCaller`, so `scribe_v3_live` and `scribe_v2_realtime` work with `StreamTranscription`. The model streams over the WebSocket `/v1/speech-to-text/realtime` and takes raw `audio/pcm` at 8000, 16000 (the default), 22050, 24000, 44100 or 48000 Hz, or `audio/pcmu` at 8000 Hz. Calling `DoGenerateAsync` or `TranscribeAsync` on a realtime model, or `DoStreamAsync` on a batch model, throws `UnsupportedFunctionalityException`.

The stream emits `transcript-partial` parts, a `transcript-final` for each committed transcript, and one `finish`. Set `ElevenLabsTranscriptionModelOptions.Streaming.IncludeTimestamps` (an `ElevenLabsTranscriptionStreamingOptions`; `providerOptions.elevenlabs.streaming.includeTimestamps` on the wire) to get word `Segments` and the duration on `finish`. `includeLanguageDetection` makes `Language` the detected language (it is the requested `languageCode` until then) and also requests timestamps from the API, but `Segments` stay empty unless you set `includeTimestamps`. `filterBackgroundAudio` cannot be combined with `includeTimestamps` or `includeLanguageDetection` and throws `InvalidArgumentException`. The `streaming` options are `commitStrategy`, `diarize`, `enableLogging`, `entityDetection`, `entityRedaction`, `entityRedactionMode`, `filterBackgroundAudio`, `includeLanguageDetection`, `includeTimestamps`, `keyterms`, `minSilenceDurationMs`, `minSpeechDurationMs`, `multilangMode`, `noVerbatim`, `previousText`, `secondaryLanguages`, `transcriptEdit`, `vadSilenceThresholdSecs` and `vadThreshold`. Explicit `null` values count as absent. Batch-only options (`diarize`, `fileFormat`, `numSpeakers`, `numbersFormat`, `secondaryLanguageCodes`, `tagAudioEvents`, `timestampsGranularity`) add an `unsupported` warning to `stream-start`, and `streaming` on a batch model adds one too.

`commitStrategy` controls when ElevenLabs commits a transcript segment, which arrives as a `transcript-final` part:

- `manual` (default): the provider commits when the audio input ends. ElevenLabs also commits on its own after about 36 seconds of uncommitted audio.
- `vad`: ElevenLabs also commits when it detects silence.
- `turn_prediction` (`ElevenLabsCommitStrategy.TurnPrediction`): ElevenLabs commits when the model predicts that the speaker has finished their turn, in addition to silence commits. Only `scribe_v3_live` supports it; `scribe_v2_realtime` throws `InvalidArgumentException` before connecting.

`scribe_v3_live` reports the estimated probability that the speaker has finished their turn on every `transcript-partial` part, as `ProviderMetadata.elevenlabs.turnProbability`.

ElevenLabs sets the detected language only with `includeLanguageDetection`. With it, the language of each committed transcript is also returned as `CommittedTranscriptsWithTimestamps` in the finish metadata.

The metadata of the `finish` part (`result.ProviderMetadata`) holds `sessionId`, any `warnings` ElevenLabs sent, and the results of the options below. Read it with `ElevenLabsStreamingTranscriptionProviderMetadata.From`.

### Scribe v3 Live options

ElevenLabs rejects these `streaming` options for `scribe_v2_realtime`.

- `diarize` labels which speaker said each word. It cannot be combined with `filterBackgroundAudio`.
- `multilangMode` follows speakers who switch languages.
- `entityDetection` detects entities in each committed transcript: `all`, a category (`pii`, `phi`, `pci`, `other`, `offensive_language`) or entity types such as `email_address`.
- `entityRedaction` redacts entities and takes the same values. `entityRedactionMode` is `redacted`, `entity_type` or `enumerated_entity_type` (the API default).
- `transcriptEdit` is an instruction of 1 to 2000 characters that ElevenLabs applies to each committed transcript. It cannot be combined with `entityDetection` or `entityRedaction`, and it is billed at a higher rate.

ElevenLabs sends the results of `diarize`, `entityDetection`, `entityRedaction` and `transcriptEdit` as separate events after each committed transcript. The `transcript-final` parts and `result.Text` are not changed by them, so with redaction or editing they still hold the original text. The finish metadata holds `DiarizedTranscripts`, `CommittedTranscriptEntities`, `RedactedTranscripts` and `EditedTranscripts`. Only diarized entries carry a `SegmentIndex`, which matches `providerMetadata.elevenlabs.segmentIndex` of the `transcript-final` part. Match the others to a transcript by their trimmed `Text`; ElevenLabs sends no edit for a transcript it could not edit.

After the audio input ends, the stream waits up to 5 seconds for the entity and edited events of the final committed transcript and for a redacted transcript of every committed transcript, and finishes 250ms after the last of them arrives. With `diarize` it waits the full 5 seconds, because ElevenLabs can merge speakers at any point. The stream never finishes without a redacted transcript for every committed transcript with text; it fails instead.

The finish metadata keeps these entries for the whole session. For long sessions, set `IncludeRawChunks` and read the `raw` parts as they arrive.

Turn prediction:

<!-- snippet: stream-transcription-elevenlabs-turn-prediction -->
<a id='snippet-stream-transcription-elevenlabs-turn-prediction'></a>
```cs
// OpenAI generates the test audio: raw 24 kHz, 16-bit, mono PCM.
var turns = new List<byte[]>();
foreach (
    var (voice, text) in new[]
    {
        ("alloy", "What time does the pharmacy on Main Street open tomorrow?"),
        ("alloy", "And can you tell me whether they are open on Sunday?"),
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
            bytes = [.. new byte[chunkSize * 30], .. bytes];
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
            Streaming = new ElevenLabsTranscriptionStreamingOptions
            {
                // Commit a transcript when the model predicts that the speaker has finished their turn.
                CommitStrategy = ElevenLabsCommitStrategy.TurnPrediction,
            },
        },
        CancellationToken = timeout.Token,
    }
);

// Each committed turn arrives as a transcript-final part.
await foreach (var part in result.FullStream)
{
    if (part.Type == "error")
    {
        throw part.Error!;
    }

    if (part.Type == "transcript-partial")
    {
        // The probability that the speaker has finished their turn.
        var probability = part.ProviderMetadata is { } metadata
            ? metadata.GetProperty("elevenlabs").GetProperty("turnProbability").ToString()
            : string.Empty;
        Console.WriteLine("partial: " + part.Text + " " + probability);
    }

    if (part.Type == "transcript-final")
    {
        Console.WriteLine("final: " + part.Text);
    }
}

await feed;
Console.WriteLine("Text: " + await result.Text);
```
<sup><a href='/examples/StreamTranscriptionElevenLabsTurnPrediction/Program.cs#L19-L111' title='Snippet source file'>snippet source</a> | <a href='#snippet-stream-transcription-elevenlabs-turn-prediction' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

Diarization:

<!-- snippet: stream-transcription-elevenlabs-diarization -->
<a id='snippet-stream-transcription-elevenlabs-diarization'></a>
```cs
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
```
<sup><a href='/examples/StreamTranscriptionElevenLabsDiarization/Program.cs#L19-L118' title='Snippet source file'>snippet source</a> | <a href='#snippet-stream-transcription-elevenlabs-diarization' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

Entity redaction:

<!-- snippet: stream-transcription-elevenlabs-entity-redaction -->
<a id='snippet-stream-transcription-elevenlabs-entity-redaction'></a>
```cs
// OpenAI generates the test audio: raw 24 kHz, 16-bit, mono PCM.
var turns = new List<byte[]>();
foreach (
    var (voice, text) in new[]
    {
        ("alloy", "My name is John Smith. You can call me at five five five, zero one four two."),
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
            bytes = [.. new byte[chunkSize * 1], .. bytes];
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
            Streaming = new ElevenLabsTranscriptionStreamingOptions
            {
                EntityDetection = ["all"],
                EntityRedaction = ["pii"],
            },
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

// Transcript parts and the result text are not redacted.
Console.WriteLine("Text: " + await result.Text);

var metadata = ElevenLabsStreamingTranscriptionProviderMetadata.From(await result.ProviderMetadata);
foreach (var entity in (metadata?.CommittedTranscriptEntities ?? []).SelectMany(t => t.Entities))
{
    Console.WriteLine("Entity: " + entity.EntityType + " " + entity.Text);
}

foreach (var transcript in metadata?.RedactedTranscripts ?? [])
{
    Console.WriteLine("Redacted: " + transcript.RedactedText);
}
```
<sup><a href='/examples/StreamTranscriptionElevenLabsEntityRedaction/Program.cs#L19-L113' title='Snippet source file'>snippet source</a> | <a href='#snippet-stream-transcription-elevenlabs-entity-redaction' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

Transcript editing:

<!-- snippet: stream-transcription-elevenlabs-transcript-edit -->
<a id='snippet-stream-transcription-elevenlabs-transcript-edit'></a>
```cs
// OpenAI generates the test audio: raw 24 kHz, 16-bit, mono PCM.
var turns = new List<byte[]>();
foreach (
    var (voice, text) in new[]
    {
        ("alloy", "Our next meeting is on the twelfth of July, twenty twenty-six."),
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
            bytes = [.. new byte[chunkSize * 1], .. bytes];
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
            Streaming = new ElevenLabsTranscriptionStreamingOptions
            {
                TranscriptEdit = "Write all dates in ISO 8601 format (YYYY-MM-DD).",
            },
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

// Transcript parts and the result text are not edited.
Console.WriteLine("Text: " + await result.Text);

var metadata = ElevenLabsStreamingTranscriptionProviderMetadata.From(await result.ProviderMetadata);
foreach (var transcript in metadata?.EditedTranscripts ?? [])
{
    Console.WriteLine("Edited: " + transcript.EditedText);
}
```
<sup><a href='/examples/StreamTranscriptionElevenLabsTranscriptEdit/Program.cs#L19-L107' title='Snippet source file'>snippet source</a> | <a href='#snippet-stream-transcription-elevenlabs-transcript-edit' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

### Errors

When ElevenLabs reports an error on the realtime connection, the stream fails with an `ApiException` whose message is the ElevenLabs message. `ErrorData` is the ElevenLabs event (a `JsonElement`); its `message_type` is the error type, such as `auth_error`, `invalid_request`, `quota_exceeded` or `rate_limited`. `IsRetryable` is `true` for `rate_limited`, `queue_overflow`, `resource_exhausted`, `transcriber_error` and `error`. `Url` is the realtime endpoint without its query, and `StatusCode` is 0, because the error arrives on an open WebSocket. An early close or a socket failure throws `AiSdkException`; the message of an early close has the close code and reason when there are any.

## Batch transcription

`scribe_v3` also takes `numbersFormat` (`digits` or `words`) and `secondaryLanguageCodes` (with `languageCode`; ElevenLabs skips codes it does not recognize). Other listed models add an `unsupported` warning and do not send them.

<!-- snippet: transcribe-elevenlabs-number-format -->
<a id='snippet-transcribe-elevenlabs-number-format'></a>
```cs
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
```
<sup><a href='/examples/TranscribeElevenLabsNumberFormat/Program.cs#L21-L42' title='Snippet source file'>snippet source</a> | <a href='#snippet-transcribe-elevenlabs-number-format' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

The realtime endpoint authenticates with the `xi-api-key` header. `ClientWebSocket` can send it on current .NET runtimes. If a socket error occurs while you use the default transport, the message says to pass a header-capable implementation through `ElevenLabsOptions.WebSocket`.

`DoGenerateAsync` returns the raw word items, including spacing and audio events, in `ProviderMetadata` under `elevenlabs.words`, with `elevenlabs.languageProbability` and `elevenlabs.transcriptionId`. When ElevenLabs sends the `character-cost` header, `Usage` is `{"credits":n}`: the credits the request used, not a price. Assign an `ElevenLabsTranscriptionModelOptions` (transcription) or an `ElevenLabsSpeechModelOptions` (speech, dialogue, music and sound effects) to `ProviderOptions` as it is. `providerOptions.elevenlabs` is validated for batch and streaming calls (`InvalidArgumentError`), for example `numSpeakers` from 1 to 32 or `vadThreshold` from 0.1 to 0.9.

See the [Providers](providers.md) guide for authentication and provider options.

## Model capabilities

Use `ElevenLabsModelCapabilitiesLookup.Get(modelId)` from `Vercel.AI.ElevenLabs` to look up a model's declared capabilities and provider options, grouped by endpoint. It makes no API request and needs no configuration. It returns `null` for a model id the catalog does not list. The result is an `ElevenLabsModelCapabilitiesResult`. Besides the shared `Endpoints`, it has `Speech` (`Speech`, `Streaming`) and `Transcription` (`Timestamps`, `LanguageDetection`, `TurnPrediction`), which are the capability keys upstream returns that `ModelCapabilities` does not declare.

```csharp
using Vercel.AI.ElevenLabs;

var model = ElevenLabsModelCapabilitiesLookup.Get("scribe_v2");
if (model is not null)
{
    foreach (var (endpoint, metadata) in model.Endpoints)
    {
        Console.WriteLine($"{endpoint}: {metadata.Operation}");
    }
}
```

### Speech model capabilities

<!-- model-capabilities:elevenlabs-speech:start -->

| Model                      | Speech | Streaming Speech                                           | Instructions |
| -------------------------- | ------ | ---------------------------------------------------------- | ------------ |
| `eleven_v4`                | ✅      | Conditional: Requires providerOptions.elevenlabs.dialogue. | ❌            |
| `eleven_v4_turbo`          | ✅      | Conditional: Requires providerOptions.elevenlabs.dialogue. | ❌            |
| `eleven_v3`                | ✅      | Conditional: Requires providerOptions.elevenlabs.dialogue. | ❌            |
| `eleven_v3_conversational` | ✅      | Conditional: Requires providerOptions.elevenlabs.dialogue. | ❌            |
| `eleven_multilingual_v2`   | ✅      | ✅                                                          | ❌            |
| `eleven_flash_v2_5`        | ✅      | ✅                                                          | ❌            |
| `eleven_flash_v2`          | ✅      | ✅                                                          | ❌            |
| `eleven_turbo_v2_5`        | ✅      | ✅                                                          | ❌            |
| `eleven_turbo_v2`          | ✅      | ✅                                                          | ❌            |
| `eleven_monolingual_v1`    | ✅      | ❌                                                          | ❌            |
| `eleven_multilingual_v1`   | ✅      | ❌                                                          | ❌            |
| `music_v2_5`               | ✅      | ❌                                                          | ❌            |
| `music_v2`                 | ✅      | ❌                                                          | ❌            |
| `music_v1`                 | ✅      | ❌                                                          | ❌            |
| `eleven_text_to_sound_v2`  | ✅      | ❌                                                          | ❌            |
| `eleven_text_to_sound_v3`  | ✅      | ❌                                                          | ❌            |

<!-- model-capabilities:elevenlabs-speech:end -->

### Transcription model capabilities

<!-- model-capabilities:elevenlabs-transcription:start -->

| Model                    | Transcription | Streaming | Duration | Segments | Language |
| ------------------------ | ------------- | --------- | -------- | -------- | -------- |
| `scribe_v1`              | ✅             | ❌         | ✅        | ✅        | ✅        |
| `scribe_v1_experimental` | ✅             | ❌         | ✅        | ✅        | ✅        |
| `scribe_v2`              | ✅             | ❌         | ✅        | ✅        | ✅        |
| `scribe_v2_realtime`     | ❌             | ✅         | ✅        | ✅        | ✅        |
| `scribe_v3`              | ✅             | ❌         | ✅        | ✅        | ✅        |
| `scribe_v3_live`         | ❌             | ✅         | ✅        | ✅        | ✅        |

<!-- model-capabilities:elevenlabs-transcription:end -->

### Streaming transcription model capabilities

<!-- model-capabilities:elevenlabs-streaming-transcription:start -->

| Model                | Streaming Transcription | Timestamps | Language Detection | Turn Prediction |
| -------------------- | ----------------------- | ---------- | ------------------ | --------------- |
| `scribe_v2_realtime` | ✅                       | ✅          | ✅                  | ❌               |
| `scribe_v3_live`     | ✅                       | ✅          | ✅                  | ✅               |

<!-- model-capabilities:elevenlabs-streaming-transcription:end -->

### Provider option catalog

<!-- model-capabilities:elevenlabs-provider-options:start -->

| Operation     | Option                            | Description                                                               |
| ------------- | --------------------------------- | ------------------------------------------------------------------------- |
| speech        | `withTimestamps`                  | Return character alignment for speech or lyric word timestamps for music. |
| speech        | `languageCode`                    | Language code.                                                            |
| speech        | `voiceSettings`                   | Voice settings.                                                           |
| speech        | `pronunciationDictionaryLocators` | Pronunciation dictionary locators.                                        |
| speech        | `seed`                            | Seed.                                                                     |
| speech        | `previousText`                    | Previous text.                                                            |
| speech        | `nextText`                        | Next text.                                                                |
| speech        | `previousRequestIds`              | Previous request ids.                                                     |
| speech        | `nextRequestIds`                  | Next request ids.                                                         |
| speech        | `applyTextNormalization`          | Apply text normalization.                                                 |
| speech        | `applyLanguageTextNormalization`  | Apply language text normalization.                                        |
| speech        | `enableLogging`                   | Enable logging.                                                           |
| speech        | `streaming`                       | WebSocket speech settings; not used by non-streaming generation.          |
| speech        | `dialogue`                        | Voice settings for streaming text-to-dialogue.                            |
| speech        | `inputs`                          | Text and voice pairs for non-streaming text-to-dialogue.                  |
| speech        | `musicLengthMs`                   | Music length ms.                                                          |
| speech        | `forceInstrumental`               | Force instrumental.                                                       |
| speech        | `compositionPlan`                 | Native music composition plan; replaces the text prompt.                  |
| speech        | `durationSeconds`                 | Duration seconds.                                                         |
| speech        | `promptInfluence`                 | Prompt influence.                                                         |
| speech        | `loop`                            | Loop.                                                                     |
| transcription | `languageCode`                    | Language hint for transcription.                                          |
| transcription | `tagAudioEvents`                  | Include audio event tags in batch transcripts.                            |
| transcription | `numSpeakers`                     | Expected speaker count for batch transcription.                           |
| transcription | `timestampsGranularity`           | Timestamp precision for batch transcription.                              |
| transcription | `diarize`                         | Identify speakers in batch transcripts.                                   |
| transcription | `fileFormat`                      | Input audio format for batch transcription.                               |
| transcription | `sourceUrl`                       | Transcribe a remote audio source in batch mode.                           |
| transcription | `numbersFormat`                   | Write numbers as digits or words in batch transcripts.                    |
| transcription | `secondaryLanguageCodes`          | Other languages that may be spoken in batch audio.                        |
| transcription | `streaming`                       | Scribe realtime transcription settings.                                   |

<!-- model-capabilities:elevenlabs-provider-options:end -->
