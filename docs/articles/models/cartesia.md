# Cartesia

`CartesiaProvider` in the `Vercel.AI.Cartesia` namespace creates the Cartesia models that this port implements. The API reference lists every option: [CartesiaProvider](/api/Vercel.AI.Cartesia/CartesiaProvider/).

Browse the upstream catalog of Cartesia models and their pricing on the [Vercel AI Gateway models page](https://vercel.com/ai-gateway/models).

## Models

| Kind | Factory method | Model ids in this port's tests and docs |
| --- | --- | --- |
| Transcription | `TranscriptionModel` | `ink-2` |

A model id in the table is one that the tests or docs use. It is not the complete list of ids the provider accepts. Pass any id that the provider documents.

## Example

Transcription model:

<!-- snippet: models-cartesia-1 -->
<a id='snippet-models-cartesia-1'></a>
```cs
var model = (ITranscriptionCaller)CartesiaProvider.Create().TranscriptionModel("ink-2");
var result = await Transcribe.TranscribeAsync(
    new TranscribeRequest
    {
        Model = model,
        Audio = await File.ReadAllBytesAsync("audio.mp3"),
    }
);

Console.WriteLine(result.Text);
```
<sup><a href='/examples/ProviderDocs/CartesiaDocs.cs#L18-L29' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-cartesia-1' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

Assign a `CartesiaTranscriptionModelOptions` (`Language`, `TimestampGranularities` and `Streaming`, a `CartesiaStreamingTranscriptionOptions` with `Keyterms`, `TurnEndTimeoutMs` and the turn thresholds) or a `CartesiaSpeechModelOptions` (`Container`, `Encoding`, `SampleRate`, `BitRate`, `Speed`, `Volume`, `Emotion`, `Language`, `Locale`, `Normalization` and `PronunciationDictionaryId`) to `ProviderOptions` as it is.

See the [Providers](providers.md) guide for authentication and provider options.

## Model capabilities

Use `CartesiaModelCapabilitiesLookup.Get(modelId)` from `Vercel.AI.Cartesia` to look up a model's declared capabilities and provider options, grouped by endpoint. It makes no API request and needs no configuration. It returns `null` for a model id the catalog does not list.

For `Transcription`, `TurnDetection` and `Keyterms`, cast the realtime section: `(CartesiaRealtimeCapabilities)model.Endpoints["realtime"].Capabilities.Realtime!`.

```csharp
using Vercel.AI.Cartesia;

var model = CartesiaModelCapabilitiesLookup.Get("sonic-3");
if (model is not null)
{
    foreach (var (endpoint, metadata) in model.Endpoints)
    {
        Console.WriteLine($"{endpoint}: {metadata.Operation}");
    }
}
```

### Speech model capabilities

<!-- model-capabilities:cartesia-speech:start -->

| Model          | Instructions |
| -------------- | ------------ |
| `sonic-3.5`    | ❌            |
| `sonic-3`      | ❌            |
| `sonic-2`      | ❌            |
| `sonic-turbo`  | ❌            |
| `sonic-latest` | ❌            |

<!-- model-capabilities:cartesia-speech:end -->

### Realtime transcription model capabilities

<!-- model-capabilities:cartesia-realtime:start -->

| Model   | Streaming Transcription | Turn Detection |
| ------- | ----------------------- | -------------- |
| `ink-2` | ✅                       | ✅              |

<!-- model-capabilities:cartesia-realtime:end -->

### Streaming transcription model capabilities

<!-- model-capabilities:cartesia-streaming-transcription:start -->

| Model   | Streaming Transcription | Turn Detection | Keyterms |
| ------- | ----------------------- | -------------- | -------- |
| `ink-2` | ✅                       | ✅              | ✅        |

<!-- model-capabilities:cartesia-streaming-transcription:end -->

### Batch transcription model capabilities

<!-- model-capabilities:cartesia-transcription:start -->

| Model         | Transcription | Streaming | Duration | Segments | Language |
| ------------- | ------------- | --------- | -------- | -------- | -------- |
| `ink-whisper` | ✅             | ❌         | ✅        | ✅        | ✅        |
| `ink-2`       | ❌             | ✅         | ✅        | ❌        | ✅        |

<!-- model-capabilities:cartesia-transcription:end -->

### Provider option catalog

<!-- model-capabilities:cartesia-provider-options:start -->

| Operation     | Option                      | Description                                                                                                |
| ------------- | --------------------------- | ---------------------------------------------------------------------------------------------------------- |
| speech        | `container`                 | Container format for the output audio (raw, wav, mp3).                                                     |
| speech        | `encoding`                  | Encoding type for the audio output (pcm_f32le, pcm_s16le, pcm_mulaw, pcm_alaw).                            |
| speech        | `sampleRate`                | Sample rate for the output audio in Hz (e.g. 8000, 16000, 22050, 24000, 44100, 48000).                     |
| speech        | `bitRate`                   | Bitrate for mp3 output in bits per second (e.g. 32000, 64000, 128000, 192000).                             |
| speech        | `speed`                     | Controls the speed of the generated speech.                                                                |
| speech        | `volume`                    | Volume of the generated speech, between 0.5 and 2. Sonic 3 and newer.                                      |
| speech        | `emotion`                   | Emotion of the generated speech. Beta, works best with English. Sonic 3 and newer.                         |
| speech        | `language`                  | The language to generate speech in (ISO 639-1 code).                                                       |
| speech        | `locale`                    | The regional locale code to generate speech in (e.g. 'en-GB', 'es-MX'). Supported for Sonic 3.6 and later. |
| speech        | `normalization`             | Controls text normalization ('auto', 'off', or a language or locale code).                                 |
| speech        | `pronunciationDictionaryId` | ID of a pronunciation dictionary created with the Cartesia API. Sonic 3 and newer.                         |
| transcription | `language`                  | The language of the audio (ISO 639-1 code). Defaults to English.                                           |
| transcription | `timestampGranularities`    | The timestamp granularities to populate. Currently only `word` is supported.                               |
| transcription | `streaming`                 | Options for realtime Ink 2 transcription over WebSocket.                                                   |

<!-- model-capabilities:cartesia-provider-options:end -->
