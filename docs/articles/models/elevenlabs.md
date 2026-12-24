# ElevenLabs

`ElevenLabsProvider` in the `Vercel.AI.ElevenLabs` namespace creates the ElevenLabs models that this port implements. The API reference lists every option: [ElevenLabsProvider](/api/Vercel.AI.ElevenLabs/ElevenLabsProvider/).

Browse the upstream catalog of ElevenLabs models and their pricing on the [Vercel AI Gateway models page](https://vercel.com/ai-gateway/models).

## Models

| Kind | Factory method | Model ids in this port's tests and docs |
| --- | --- | --- |
| Speech | `SpeechModel` | `eleven_multilingual_v2` |
| Transcription | `TranscriptionModel` | `scribe_v1` |
| Streaming transcription | `TranscriptionModel` | `scribe_v2_realtime` |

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

Streaming transcription with Scribe v2 Realtime:

`ElevenLabsTranscriptionModel` implements `ITranscriptionCaller`, so `scribe_v2_realtime` works with `StreamTranscribe`. The model streams over the WebSocket `/v1/speech-to-text/realtime` and takes raw `audio/pcm` at 8000, 16000 (the default), 22050, 24000, 44100 or 48000 Hz, or `audio/pcmu` at 8000 Hz. Calling `DoGenerateAsync` or `TranscribeAsync` on a realtime model, or `DoStreamAsync` on a batch model, throws `UnsupportedFunctionalityException`.

The stream emits `transcript-partial` parts, a `transcript-final` for each committed transcript, and one `finish`. Set `ElevenLabsTranscriptionModelOptions.Streaming.IncludeTimestamps` (an `ElevenLabsTranscriptionStreamingOptions`; `providerOptions.elevenlabs.streaming.includeTimestamps` on the wire) to get word `Segments` and the duration on `finish`. `includeLanguageDetection` makes `Language` the detected language (it is the requested `languageCode` until then) and also requests timestamps from the API, but `Segments` stay empty unless you set `includeTimestamps`. `filterBackgroundAudio` cannot be combined with `includeTimestamps` or `includeLanguageDetection` and throws `InvalidArgumentException`. The `streaming` options are `commitStrategy` (`manual` or `vad`), `enableLogging`, `filterBackgroundAudio`, `includeLanguageDetection`, `includeTimestamps`, `keyterms`, `minSilenceDurationMs`, `minSpeechDurationMs`, `noVerbatim`, `previousText`, `secondaryLanguages`, `vadSilenceThresholdSecs` and `vadThreshold`. Explicit `null` values count as absent. Batch-only options (`diarize`, `fileFormat`, `numSpeakers`, `tagAudioEvents`, `timestampsGranularity`) add an `unsupported` warning to `stream-start`, and `streaming` on a batch model adds one too.

The realtime endpoint authenticates with the `xi-api-key` header. `ClientWebSocket` can send it on current .NET runtimes. If a socket error occurs while you use the default transport, the message says to pass a header-capable implementation through `ElevenLabsOptions.WebSocket`.

`DoGenerateAsync` returns the raw word items, including spacing and audio events, in `ProviderMetadata` under `elevenlabs.words`. Assign an `ElevenLabsTranscriptionModelOptions` (transcription) or an `ElevenLabsSpeechModelOptions` (speech, dialogue, music and sound effects) to `ProviderOptions` as it is. `providerOptions.elevenlabs` is validated for batch and streaming calls (`InvalidArgumentError`), for example `numSpeakers` from 1 to 32 or `vadThreshold` from 0.1 to 0.9.

See the [Providers](providers.md) guide for authentication and provider options.

## Model capabilities

Use `ElevenLabsModelCapabilitiesLookup.Get(modelId)` from `Vercel.AI.ElevenLabs` to look up a model's declared capabilities and provider options, grouped by endpoint. It makes no API request and needs no configuration. It returns `null` for a model id the catalog does not list. The result is an `ElevenLabsModelCapabilitiesResult`. Besides the shared `Endpoints`, it has `Speech` (`Speech`, `Streaming`) and `Transcription` (`Timestamps`, `LanguageDetection`), which are the capability keys upstream returns that `ModelCapabilities` does not declare.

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

<!-- model-capabilities:elevenlabs-transcription:end -->

### Streaming transcription model capabilities

<!-- model-capabilities:elevenlabs-streaming-transcription:start -->

| Model                | Streaming Transcription | Timestamps | Language Detection | Turn Prediction |
| -------------------- | ----------------------- | ---------- | ------------------ | --------------- |
| `scribe_v2_realtime` | ✅                       | ✅          | ✅                  | ❌               |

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
| transcription | `streaming`                       | Scribe realtime transcription settings.                                   |

<!-- model-capabilities:elevenlabs-provider-options:end -->
