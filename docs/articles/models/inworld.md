# Inworld

`InworldProvider` in the `Vercel.AI.Inworld` namespace creates the Inworld speech and transcription models that this port implements. The API reference lists every option: [InworldProvider](/api/Vercel.AI.Inworld/InworldProvider/).

Browse the upstream catalog of Inworld models and their pricing on the [Vercel AI Gateway models page](https://vercel.com/ai-gateway/models).

## Models

| Kind | Factory method | Model ids in this port's tests and docs |
| --- | --- | --- |
| Speech | `Speech`, `SpeechModel` | `inworld-tts-2`, `inworld-tts-2-flash` |
| Transcription | `Transcription`, `TranscriptionModel` | `inworld/inworld-stt-1` |

A model id in the table is one that the tests or docs use. It is not the complete list of ids the provider accepts. Pass any id that the provider documents. `Transcription()` without an id uses `inworld/inworld-stt-1`.

## Setup

Create an API key in the [Inworld Portal](https://platform.inworld.ai/api-keys) and set the Base64 credential in the `INWORLD_API_KEY` environment variable:

```bash
export INWORLD_API_KEY=your_base64_api_key_here
```

Inworld Portal API keys are already Base64-encoded credentials. Set `INWORLD_API_KEY` to the copied value without the `Basic ` prefix and without encoding it again. The provider sends it verbatim as `Authorization: Basic <apiKey>`.

`InworldProvider.Create(new OpenAICompatibleOptions { ApiKey = ..., BaseUrl = ..., Headers = ... })` sets the credential (a string, or a `Resolvable<string>` that is resolved before each request), the base URL (default `https://api.inworld.ai`) and extra headers. `AddInworld(services)` registers the provider for dependency injection.

## Speech models

Create a speech model with `Speech` or `SpeechModel`. The model calls the non-streaming [Inworld text-to-speech API](https://docs.inworld.ai/api-reference/ttsAPI/texttospeech/synthesize-speech) (`POST /tts/v1/voice`).

<!-- snippet: models-inworld-1 -->
<a id='snippet-models-inworld-1'></a>
```cs
var model = InworldProvider.Create().Speech("inworld-tts-2");
var result = await GenerateSpeech.GenerateSpeechAsync(
    new GenerateSpeechRequest
    {
        Model = model,
        Text = "Hello from Inworld!",
        Voice = "Ashley",
    }
);

await File.WriteAllBytesAsync("speech.mp3", result.Audio.Data);
```
<sup><a href='/examples/ProviderDocs/InworldDocs.cs#L16-L28' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-inworld-1' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

Every speech request requires `Voice` set to an Inworld voice id (for example `Ashley` or `Dennis`; see the [Inworld voice list](https://docs.inworld.ai/api-reference/voiceAPI/voiceservice/list-voices)). A missing or blank voice throws `InvalidArgumentError` for the `voice` parameter before any request is sent.

### Output formats

| `OutputFormat` | Inworld `audioEncoding` | Notes |
| --- | --- | --- |
| `mp3` (default) | `MP3` | Compressed MP3 audio |
| `wav` | `WAV` | 16-bit signed little-endian PCM with WAV header |
| `pcm` | `PCM` | Headerless 16-bit signed little-endian PCM |
| `opus`, `ogg` | `OGG_OPUS` | Opus audio in an Ogg container |
| `flac` | `FLAC` | Lossless FLAC audio |
| `mulaw` | `MULAW` | 8-bit companded μ-law PCM |
| `alaw` | `ALAW` | 8-bit companded A-law PCM |

Any other `OutputFormat` adds an `unsupported` warning and falls back to `MP3`.

### Language and steering

- `Language`: a BCP-47 language tag such as `en-US`. Omit it or pass `auto` to let Inworld detect the language from the text.
- `Speed`: sent as `audioConfig.speakingRate`.
- `Instructions`: Inworld has no instructions field. Passing it adds an `unsupported` warning and leaves `Text` unchanged. On `inworld-tts-2`, write steering instructions inline in `Text` as `[tags]`, such as `[whispering]`.

### Provider options

Assign an `InworldSpeechModelOptions` to `ProviderOptions` as it is. Its properties are the options below in PascalCase (`SampleRate`, `DeliveryMode`, `TimestampType`, `LipsyncConfig` and so on); the enums are `InworldDeliveryMode`, `InworldTimestampType`, `InworldTextNormalization`, `InworldReasoning` and `InworldVisemeSet`. The table names the options by their wire keys.

| Option | Description |
| --- | --- |
| `sampleRate` | Synthesis sample rate in Hz (8000 to 48000). Sent as `audioConfig.sampleRateHertz`. |
| `bitRate` | Bitrate in bits per second for compressed formats (`MP3`, `OGG_OPUS`). Sent as `audioConfig.bitRate`. |
| `deliveryMode` | `STABLE`, `BALANCED` or `CREATIVE`. Only `inworld-tts-2` supports it. On `inworld-tts-2-flash` it adds an `unsupported` warning and is not sent. |
| `temperature` | Sampling temperature between 0 and 2. `inworld-tts-2` ignores it (use `deliveryMode`): it adds an `unsupported` warning and is not sent. |
| `timestampType` | `WORD` or `CHARACTER`. Returns alignment metadata in `ProviderMetadata.inworld.timestampInfo`. |
| `applyTextNormalization` | `ON` or `OFF`. Normalizes numbers, dates, times and abbreviations. |
| `enhanceGeneration` | `true` denoises the synthesized audio. |
| `synthesisContext` | `previousRequests` (earlier turns of the session), plus `reasoning` (`REASONING_ON`) and `reasoningContext` on `inworld-tts-2`. On `inworld-tts-2-flash`, `reasoning` and `reasoningContext` add an `unsupported` warning and are not sent, and `previousRequests` is still sent. |
| `enableCustomPronunciation` | Applies the custom pronunciations saved in the Inworld Portal. Needs `inworld-tts-2` and a matching `Language`. Do not combine with `pronunciationDictionarySettings`. |
| `pronunciationDictionarySettings` | `{ "dictionaries": [{ "dictionary": "workspaces/{workspace_id}/pronunciationDictionaries/{dictionary_id}" }] }`. Needs `inworld-tts-2` and an explicit `Language`. |
| `lipsyncConfig` | `{ "visemeSet": "OPENXR" }`. An empty object enables lip-sync with the default viseme set. Returns `timestampInfo.lipsyncAlignment`. |

The port validates these options before the request, like upstream's `inworldSpeechModelOptionsSchema`: `sampleRate` is an integer from 8000 to 48000, `bitRate` is a positive integer, `temperature` is from 0 to 2, and `deliveryMode`, `timestampType`, `applyTextNormalization` and `lipsyncConfig.visemeSet` take only the values above. A bad value throws an `InvalidArgumentError` for `providerOptions` and sends no request.

### Usage and provider metadata

`SpeechModelResult.Usage` is `{ "characters": n }` from the `processedCharactersCount` Inworld reports. `ProviderMetadata.inworld` holds `processedCharactersCount`, and `timestampInfo` and `reasoningInstruction` when Inworld returns them. The model id Inworld reports is `Response.ModelId`. A text with nothing to speak (only punctuation, whitespace or a lone steering tag) returns empty audio, no usage and no provider metadata.

### Model capabilities

<!-- model-capabilities:inworld-speech:start -->

| Model                 | Delivery Mode | Temperature | Steering | Reasoning | Custom Pronunciation | Instructions |
| --------------------- | ------------- | ----------- | -------- | --------- | -------------------- | ------------ |
| `inworld-tts-2`       | ✅             | ❌           | ✅        | ✅         | ✅                    | ❌            |
| `inworld-tts-2-flash` | ❌             | ✅           | ❌        | ❌         | ❌                    | ❌            |

<!-- model-capabilities:inworld-speech:end -->

This port supports the non-streaming `POST /tts/v1/voice` endpoint (up to 2,000 UTF-16 code units per request). Multi-utterance scripts, HTTP and WebSocket streaming, and async or batch synthesis are not included.

## Transcription models

Create a transcription model with `Transcription` or `TranscriptionModel`. The model calls the [Inworld speech-to-text API](https://docs.inworld.ai/api-reference/sttAPI/speechtotext/transcribe) (`POST /stt/v1/transcribe`) with the audio base64-encoded in a JSON body.

<!-- snippet: models-inworld-2 -->
<a id='snippet-models-inworld-2'></a>
```cs
var model = (ITranscriptionCaller)InworldProvider.Create().Transcription();
var result = await Transcribe.TranscribeAsync(
    new TranscribeRequest
    {
        Model = model,
        Audio = await File.ReadAllBytesAsync("audio.mp3"),
    }
);

Console.WriteLine(result.Text);
```
<sup><a href='/examples/ProviderDocs/InworldDocs.cs#L33-L44' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-inworld-2' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

### Audio encoding

The synchronous endpoint needs a container format (WAV, MP3, OGG, FLAC, M4A or WebM). Headerless raw PCM is rejected and must be wrapped in a WAV header. The provider sends `audioEncoding: "AUTO_DETECT"` so Inworld detects the format from the file header. Override it with `ProviderOptions["inworld"].audioEncoding`, for example `LINEAR16` for a WAV file.

### Provider options

Assign an `InworldTranscriptionModelOptions` to `ProviderOptions` as it is. Its properties are the options below in PascalCase (`AudioEncoding` is an `InworldAudioEncoding`, `VoiceProfile` an `InworldVoiceProfileOptions`). The table names the options by their wire keys.

| Option | Description |
| --- | --- |
| `audioEncoding` | `AUTO_DETECT` (default), `LINEAR16`, `MP3`, `OGG_OPUS`, `FLAC`, `MP4`, `MXF` or `WEBM`. Sent as `transcribeConfig.audioEncoding`. |
| `language` | Language hint in ISO 639-1 or BCP-47 format (`en`, `en-US`). It biases recognition and constrains the output script. |
| `sampleRate` | Sample rate of the audio in Hz. Sent as `sampleRateHertz`. Optional for container formats. |
| `numberOfChannels` | Number of audio channels. Optional for container formats. |
| `prompts` | Custom vocabulary terms (up to 100) that bias recognition. |
| `includeWordTimestamps` | Per-word timings. Defaults to `true` in this provider so that `Segments` is populated. Set `false` to disable. |
| `voiceProfile` | `{ "enableVoiceProfile": true, "topN": 5, "allowedLabels": { "age": [], "gender": [], "emotion": [], "vocalStyle": [], "accent": [] } }`. Sent as `transcribeConfig.voiceProfileConfig`. |

The port validates these options before the request, like upstream's `inworldTranscriptionModelOptionsSchema`: `audioEncoding` is one of the listed encodings, `sampleRate`, `numberOfChannels` and `voiceProfile.topN` are positive integers, and the other values must have the types shown. A bad value throws an `InvalidArgumentError` for `providerOptions` and sends no request.

### Results and provider metadata

- `Segments` come from `transcription.wordTimestamps`, converted from milliseconds to seconds.
- `Language` is `null`, because the Inworld STT API returns no detected language.
- `DurationInSeconds` and `Usage` (`{ "seconds": n }`) come from `usage.transcribedAudioMs` when Inworld reports usage.
- `ProviderMetadata.inworld.voiceProfile` is set when a voice profile was requested. The model id Inworld reports is `Response.ModelId`.

### Model capabilities

<!-- model-capabilities:inworld-transcription:start -->

| Model                   | Transcription | Streaming | Duration | Segments                                                                | Language |
| ----------------------- | ------------- | --------- | -------- | ----------------------------------------------------------------------- | -------- |
| `inworld/inworld-stt-1` | ✅             | ❌         | ✅        | Conditional: Returned when includeWordTimestamps is true (the default). | ❌        |

<!-- model-capabilities:inworld-transcription:end -->

## Errors

A failed speech or transcription request throws an `ApiException`. Its message is the `message` of the Inworld gRPC-style error response (`{ code, message, details }`), or `Unknown Inworld error` when the response has none.

## Workflow serialization

`InworldSpeechModel` and `InworldTranscriptionModel` have `Serialize()` and a static `Deserialize(serialized, apiKey, handler)`, mapping upstream's `[WORKFLOW_SERIALIZE]` and `[WORKFLOW_DESERIALIZE]`. The serialized config holds the provider name and the base URL. It never holds the API key or headers. Pass the key to `Deserialize`, or set `INWORLD_API_KEY`.

## Model capabilities

Use `InworldModelCapabilitiesLookup.Get(modelId)` from `Vercel.AI.Inworld` to look up a model's declared capabilities and provider options, grouped by endpoint. It makes no API request and needs no configuration. It returns `null` for a model id the catalog does not list.

For `DeliveryMode`, `Temperature`, `Steering`, `Reasoning` and `CustomPronunciation`, cast the speech section: `(InworldSpeechCapabilities)model.Endpoints["speech"].Capabilities.Speech!`.

```csharp
using Vercel.AI.Inworld;

var model = InworldModelCapabilitiesLookup.Get("inworld-tts-2");
if (model is not null)
{
    foreach (var (endpoint, metadata) in model.Endpoints)
    {
        Console.WriteLine($"{endpoint}: {metadata.Operation}");
    }
}
```

## Provider option catalog

<!-- model-capabilities:inworld-provider-options:start -->

| Operation     | Option                            | Description                                                                                                                                                                                                                                                   |
| ------------- | --------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| speech        | `sampleRate`                      | Synthesis sample rate in Hz (8000 to 48000). Mapped to `audioConfig.sampleRateHertz`.                                                                                                                                                                         |
| speech        | `bitRate`                         | Bitrate in bits per second for compressed audio formats (`MP3`, `OGG_OPUS`). Defaults to 128000 on the API. Mapped to `audioConfig.bitRate`.                                                                                                                  |
| speech        | `deliveryMode`                    | Controls how varied the output is (`STABLE`, `BALANCED`, or `CREATIVE`). Only supported by `inworld-tts-2`; ignored on other models.                                                                                                                          |
| speech        | `temperature`                     | Sampling temperature between 0 and 2 (default 1.0). Ignored on `inworld-tts-2` (use `deliveryMode` instead).                                                                                                                                                  |
| speech        | `timestampType`                   | Controls timestamp alignment metadata returned with the audio (`WORD` or `CHARACTER`).                                                                                                                                                                        |
| speech        | `applyTextNormalization`          | Controls automatic text normalization for numbers, dates, times, and abbreviations (`ON` or `OFF`).                                                                                                                                                           |
| speech        | `enhanceGeneration`               | Applies denoising to the synthesized audio to reduce background noise and artifacts.                                                                                                                                                                          |
| speech        | `synthesisContext`                | Context from earlier requests in the session (`previousRequests`) and optional steering reasoning (`reasoning`, `reasoningContext` on `inworld-tts-2`).                                                                                                       |
| speech        | `enableCustomPronunciation`       | Applies workspace custom pronunciations saved in the Inworld Portal. Requires `inworld-tts-2` and a matching `language`. Do not combine with `pronunciationDictionarySettings`.                                                                               |
| speech        | `pronunciationDictionarySettings` | Selects saved pronunciation dictionaries by resource name in priority order. Requires `inworld-tts-2` and an explicit `language`. Do not combine with `enableCustomPronunciation`.                                                                            |
| speech        | `lipsyncConfig`                   | Requests viseme timing for lip-sync in `timestampInfo.lipsyncAlignment`. Passing an empty object enables lip-sync with the default `OPENXR` viseme set.                                                                                                       |
| transcription | `audioEncoding`                   | Audio encoding sent in `transcribeConfig.audioEncoding` (`AUTO_DETECT`, `LINEAR16`, `MP3`, `OGG_OPUS`, `FLAC`, `MP4`, `MXF`, or `WEBM`). Defaults to `AUTO_DETECT`. The synchronous endpoint requires a container format (WAV, MP3, OGG, FLAC, M4A, or WebM). |
| transcription | `language`                        | Language hint in ISO 639-1 or BCP-47 format (e.g. `en`, `en-US`). Biases recognition and constrains the output script for supported languages.                                                                                                                |
| transcription | `sampleRate`                      | Sample rate of the audio in Hz (`sampleRateHertz`). Optional for container formats where the sample rate is read from the file header.                                                                                                                        |
| transcription | `numberOfChannels`                | Number of audio channels. Optional for container formats where the channel count is read from the file header.                                                                                                                                                |
| transcription | `prompts`                         | Custom vocabulary terms (names, jargon, acronyms) that softly bias recognition (up to 100 prompts per request).                                                                                                                                               |
| transcription | `includeWordTimestamps`           | Whether to include per-word timing information in the response. Defaults to `true` in this provider so that `result.segments` is populated; set to `false` to disable.                                                                                        |
| transcription | `voiceProfile`                    | Voice profile detection settings (`enableVoiceProfile`, `topN`, `allowedLabels`). Mapped to `transcribeConfig.voiceProfileConfig`.                                                                                                                            |

<!-- model-capabilities:inworld-provider-options:end -->

See the [Providers](providers.md) guide for authentication and provider options.
