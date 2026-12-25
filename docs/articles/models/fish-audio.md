# Fish Audio

`FishAudioProvider` in the `Vercel.AI.FishAudio` namespace creates the Fish Audio models that this port implements. The API reference lists every option: [FishAudioProvider](/api/Vercel.AI.FishAudio/FishAudioProvider/).

Browse the upstream catalog of Fish Audio models and their pricing on the [Vercel AI Gateway models page](https://vercel.com/ai-gateway/models).

## Models

| Kind | Factory method | Model ids in this port's tests and docs |
| --- | --- | --- |
| Speech | `Speech`, `SpeechModel` | [`s1`](https://vercel.com/ai-gateway/models/s1), [`s2-pro`](https://vercel.com/ai-gateway/models/s2-pro) |
| Transcription | `TranscriptionModel` | [`transcribe-1`](https://vercel.com/ai-gateway/models/transcribe-1), `transcribe-2-pro` |

A model id in the table is one that the tests or docs use. It is not the complete list of ids the provider accepts. Pass any id that the provider documents. An id that links to the Vercel AI Gateway catalog has a Gateway slug listed there.

## Example

Speech model:

<!-- snippet: models-fish-audio-1 -->
<a id='snippet-models-fish-audio-1'></a>
```cs
var model = FishAudioProvider.Create().Speech("s1");
var result = await GenerateSpeech.GenerateSpeechAsync(
    new GenerateSpeechRequest
    {
        Model = model,
        Text = "Hello from the Vercel AI SDK for .NET.",
    }
);

await File.WriteAllBytesAsync("speech.mp3", result.Audio.Data);
```
<sup><a href='/examples/ProviderDocs/FishAudioDocs.cs#L18-L29' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-fish-audio-1' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

Transcription model:

`Transcription()` creates the default model, `transcribe-1`. It is sent as the `model` HTTP header, the same way as for speech, so you can select another Fish Audio ASR model such as `transcribe-2-pro`. Fish Audio serves `transcribe-1` when the header is missing or not an exact match.

The model id replaces a `model` header set in the provider options (`OpenAICompatibleOptions.Headers`). If you set that header to choose the transcription model, pass the id to `TranscriptionModel` instead. A `model` header passed on a single call still takes precedence.

<!-- snippet: models-fish-audio-2 -->
<a id='snippet-models-fish-audio-2'></a>
```cs
var result = await Transcribe.TranscribeAsync(
    new TranscribeRequest
    {
        Model = (ITranscriptionCaller)
            FishAudioProvider.Create().TranscriptionModel("transcribe-2-pro"),
        Audio = await File.ReadAllBytesAsync("audio.mp3"),
    }
);

Console.WriteLine(result.Text);
```
<sup><a href='/examples/ProviderDocs/FishAudioDocs.cs#L34-L45' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-fish-audio-2' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

See the [Providers](providers.md) guide for authentication and provider options.

## Errors

A failed speech or transcription request throws an `ApiException`. Its message is the `message` of the Fish Audio error response, or `Unknown Fish Audio error` when the response has none.

## Model capabilities

Use `FishAudioModelCapabilitiesLookup.Get(modelId)` from `Vercel.AI.FishAudio` to look up a model's declared capabilities and provider options, grouped by endpoint. It makes no API request and needs no configuration. It returns `null` for a model id the catalog does not list.

For `MultiSpeaker` and `NormalizeLoudness`, cast the speech section: `(FishAudioSpeechCapabilities)model.Endpoints["speech"].Capabilities.Speech!`.

```csharp
using Vercel.AI.FishAudio;

var model = FishAudioModelCapabilitiesLookup.Get("s2-pro");
if (model is not null)
{
    foreach (var (endpoint, metadata) in model.Endpoints)
    {
        Console.WriteLine($"{endpoint}: {metadata.Operation}");
    }
}
```

### Speech model capabilities

<!-- model-capabilities:fish-audio-speech:start -->

| Model      | Multi-Speaker | Loudness Normalization | Instructions |
| ---------- | ------------- | ---------------------- | ------------ |
| `s1`       | ❌             | ❌                      | ❌            |
| `s2-pro`   | ✅             | ✅                      | ❌            |
| `s2.1-pro` | ✅             | ✅                      | ❌            |

<!-- model-capabilities:fish-audio-speech:end -->

`s2.1-pro` is the recommended default. The `s2.1-pro-free` developer tier has no time-to-first-audio or data-processing guarantees; multi-speaker and loudness-normalization support are not declared here.

### Transcription model capabilities

<!-- model-capabilities:fish-audio-transcription:start -->

| Model          | Transcription | Streaming | Duration | Segments                                               | Language |
| -------------- | ------------- | --------- | -------- | ------------------------------------------------------ | -------- |
| `transcribe-1` | ✅             | ❌         | ✅        | Conditional: Returned unless ignoreTimestamps is true. | ✅        |

<!-- model-capabilities:fish-audio-transcription:end -->

### Provider option catalog

<!-- model-capabilities:fish-audio-provider-options:start -->

| Operation     | Option                      | Description                                                                                                                                                                                                                                                                                                                              |
| ------------- | --------------------------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| speech        | `referenceId`               | Voice model ID(s). A single ID selects one speaker; an array enables multi-speaker dialogue (S2-Pro models), in which case the text must mark turns with speaker tokens such as `<\|speaker:0\|>`. The speaker index maps to the position in this array. Takes precedence over the top-level `voice` option.                             |
| speech        | `sampleRate`                | Output sample rate in Hz. Falls back to the format default when unset (44100 Hz for wav/pcm/mp3, 48000 Hz for opus).                                                                                                                                                                                                                     |
| speech        | `mp3Bitrate`                | Bitrate in kbps for mp3 output. Ignored for other formats.                                                                                                                                                                                                                                                                               |
| speech        | `opusBitrate`               | Bitrate in bps for opus output, where `-1000` selects automatic. Ignored for other formats.                                                                                                                                                                                                                                              |
| speech        | `latency`                   | Latency/quality tradeoff. `normal` gives the best quality, `balanced` reduces latency, and `low` is the fastest.                                                                                                                                                                                                                         |
| speech        | `volume`                    | Volume offset in dB. Negative values are quieter.                                                                                                                                                                                                                                                                                        |
| speech        | `normalizeLoudness`         | Loudness normalization. Supported by the S2 family (`s2-pro` and `s2.1-pro`). Fish Audio accepts it on `s1` but ignores it, so the provider emits a warning in that case.                                                                                                                                                                |
| speech        | `temperature`               | Governs expressiveness. Higher values are more varied, lower values more consistent.                                                                                                                                                                                                                                                     |
| speech        | `topP`                      | Controls diversity via nucleus sampling.                                                                                                                                                                                                                                                                                                 |
| speech        | `chunkLength`               | Text segment size for processing.                                                                                                                                                                                                                                                                                                        |
| speech        | `minChunkLength`            | Minimum characters before splitting into a new chunk.                                                                                                                                                                                                                                                                                    |
| speech        | `normalize`                 | Text normalization for English and Chinese. Helps stability with numbers.                                                                                                                                                                                                                                                                |
| speech        | `maxNewTokens`              | Maximum audio tokens to generate per text chunk.                                                                                                                                                                                                                                                                                         |
| speech        | `repetitionPenalty`         | Values above 1.0 discourage repeated audio patterns.                                                                                                                                                                                                                                                                                     |
| speech        | `conditionOnPreviousChunks` | Reuse prior audio as context for voice consistency across chunks.                                                                                                                                                                                                                                                                        |
| speech        | `earlyStopThreshold`        | Early-stop threshold used in batch processing.                                                                                                                                                                                                                                                                                           |
| speech        | `features`                  | Request-scoped flags passed through to the inference backend, e.g. `['quality-guard']`.                                                                                                                                                                                                                                                  |
| transcription | `language`                  | Language of the audio. A hint only. Fish Audio passes it to the model, but auto-detection is authoritative and overrides it, so this changes neither the transcript nor the reported language. The detected language is reported as `result.language`.                                                                                   |
| transcription | `ignoreTimestamps`          | Whether to skip precise timestamps. Mirrors the Fish Audio `ignore_timestamps` parameter, whose API default is `true`. This provider defaults it to `false` so that `result.segments` is populated. Fish Audio documents an added latency cost for audio shorter than 30 seconds; set this to `true` to trade segments for that latency. |

<!-- model-capabilities:fish-audio-provider-options:end -->
