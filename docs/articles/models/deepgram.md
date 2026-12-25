# Deepgram

`DeepgramProvider` in the `Vercel.AI.Deepgram` namespace creates the Deepgram models that this port implements. The API reference lists every option: [DeepgramProvider](/api/Vercel.AI.Deepgram/DeepgramProvider/).

Browse the upstream catalog of Deepgram models and their pricing on the [Vercel AI Gateway models page](https://vercel.com/ai-gateway/models).

## Models

| Kind | Factory method | Model ids in this port's tests and docs |
| --- | --- | --- |
| Speech | `SpeechModel` | `flux`, `aura-2` |
| Transcription | `TranscriptionModel` | `nova-3`, `nova-3-medical`, `flux-general-en`, `flux-general-multi` |

A model id in the table is one that the tests or docs use. It is not the complete list of ids the provider accepts. Pass any id that the provider documents.

## Example

Transcription model:

<!-- snippet: models-deepgram-1 -->
<a id='snippet-models-deepgram-1'></a>
```cs
var model = (ITranscriptionCaller)DeepgramProvider.Create().TranscriptionModel("nova-3");
var result = await Transcribe.TranscribeAsync(
    new TranscribeRequest
    {
        Model = model,
        Audio = await File.ReadAllBytesAsync("audio.mp3"),
    }
);

Console.WriteLine(result.Text);
```
<sup><a href='/examples/ProviderDocs/DeepgramDocs.cs#L18-L29' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-deepgram-1' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

Flux models add turn-based streaming and text-to-speech:

- Flux speech-to-text (`flux-general-en`, `flux-general-multi`) streams with `StreamTranscription.Start`. Batch `Transcribe` throws. See [Deepgram Flux streaming transcription](../providers.md#deepgram-flux-streaming-transcription).
- Flux text-to-speech (`flux` plus `Voice` and `Language`) works with `GenerateAsync` and with `StreamSpeech.Start`. See [Deepgram Flux text-to-speech](../providers.md#deepgram-flux-text-to-speech) and [Deepgram streaming speech](../providers.md#deepgram-streaming-speech).

Transcription options are the properties of `DeepgramTranscriptionModelOptions` (`Language`, `DetectLanguage`, `SmartFormat`, `Punctuate`, `Paragraphs`, `Summarize`, `Topics`, `Intents`, `Sentiment`, `DetectEntities`, `Redact`, `Replace`, `Search`, `Keyterm`, `Diarize`, `Utterances`, `UttSplit`, `FillerWords`, `MipOptOut`, `RedactUsage` and `Streaming`, a `DeepgramStreamingOptions` with `InterimResults`, `Endpointing` or `DisableEndpointing`, `Channels`, `Multichannel`, `VadEvents`, `UtteranceEndMs`, `EotThreshold`, `EagerEotThreshold`, `EotTimeoutMs` and `LanguageHints`). Speech options are the properties of `DeepgramSpeechModelOptions` (`BitRate`, `Container`, `Encoding`, `SampleRate`, `Callback`, `CallbackMethod`, `Expressivity`, `MipOptOut` and `Tag`). Assign either class to `ProviderOptions` as it is. The options below apply to pre-recorded and live transcription (they are `providerOptions.deepgram` on the wire):

- `Keyterm` takes a list of strings. Deepgram supports keyterm prompting on Nova-3 and Flux models only. It is sent on pre-recorded and live Nova-3 transcription and on Flux. Each list entry is sent as its own `keyterm` parameter. Empty and whitespace-only entries are skipped. Do not join terms into one string: Deepgram reads a comma-separated value as one literal term.
- `RedactUsage` (bool) stores `[REDACTED]` in Deepgram's usage records in place of the user-supplied text parameters (such as `keyterm`, `replace` and `search`). It does not change the transcription. It is sent as `redact_usage` on pre-recorded, live Nova and Flux transcription.
- `DetectEntities` is sent as `detect_entities` on pre-recorded and live Nova transcription. Deepgram does not run it on streaming Base models. Flux has no entity detection and ignores it with a warning.
- `Replace` is Deepgram's find and replace, written as `find:replacement`.

## Provider metadata

When you turn on `summarize`, `topics`, `intents`, `sentiment`, `detectEntities`, `diarize` or `utterances`, the result's `ProviderMetadata.deepgram` holds what Deepgram returned for each of them. A key is present only when Deepgram returned the matching feature, and `ProviderMetadata.deepgram` is absent when none was returned (`ProviderMetadata` itself is always an object). `DeepgramTranscriptionProviderMetadata` (with `DeepgramEntity`, `DeepgramSpeakerLabel` and `DeepgramFeatureUsage`) describes the shape. Keys are camelCase.

```csharp
var result = await Transcribe.TranscribeAsync(
    new TranscribeRequest
    {
        Model = (ITranscriptionCaller)DeepgramProvider.Create().TranscriptionModel("nova-3"),
        Audio = await File.ReadAllBytesAsync("audio.mp3"),
        ProviderOptions = new DeepgramTranscriptionModelOptions
        {
            Summarize = DeepgramSummarize.V2,
            Topics = true,
            Diarize = true,
        },
    }
);

// These hold recognized speech, so keep them out of logs.
if (
    result.ProviderMetadata.TryGetProperty("deepgram", out var deepgram)
    && deepgram.TryGetProperty("summary", out var summary)
)
{
    Console.WriteLine(summary.GetProperty("short").GetString());
}
```

- **summary**: `short` (the summary text) and `result` (Deepgram's status, `success` or `failure`). Either may be missing.
- **topics**: `segments`, each with `text`, `startWord`, `endWord` and `topics` (`topic`, `confidenceScore`).
- **intents**: `segments`, each with `text`, `startWord`, `endWord` and `intents` (`intent`, `confidenceScore`).
- **sentiments**: `segments`, each with `text`, `startWord`, `endWord`, `sentiment` and `sentimentScore`, and the `average` (`sentiment`, `sentimentScore`).
- **entities**: each with `channelIndex`, `label`, `value`, `confidence`, `startWord` and `endWord`, and `rawValue` (the entity as spoken, before formatting) when Deepgram returns it. `startWord` and `endWord` index the channel's words.
- **speakerLabels**: one entry per word that Deepgram assigned a speaker to, with `channelIndex`, `text`, `startSecond`, `endSecond`, `speaker` and `speakerConfidence`.
- **utterances**: each with `channelIndex`, `text`, `startSecond`, `endSecond`, `speaker` and `confidence`.
- **usage**: the usage Deepgram reports for each audio intelligence feature (`summary`, `topics`, `intents`, `sentiment`), each with `modelUuid`, `inputTokens` and `outputTokens`. A count that Deepgram does not report as a non-negative integer is left out. Check each count rather than whether the feature's key is present.

Each feature is read on its own: if Deepgram returns a feature in an unexpected shape, that key is left out and the transcription is still returned. In a list (entities, speaker labels, utterances, and the segments of topics, intents and sentiments) each item is read on its own: a malformed item is left out and the others are kept. An empty list stays empty. The key is left out when the list has items and none is well formed. Three results look the same for different causes:

- `entities` is `[]` when one channel returned an empty list and another returned only unreadable entities.
- `speakerLabels` is never empty: it is absent both when no word carries a speaker and when none of those words is readable.
- `sentiments.segments` is `[]` both when Deepgram returned no segments and when none was readable but the `average` was.

When Deepgram accepts a feature but does not run it (for example `topics` on audio in an unsupported language), the result's `Warnings` holds an `unsupported` warning. Its `Feature` is the option (for example `providerOptions.deepgram.topics`) and its `Details` is Deepgram's message, when it sends one. Other warnings Deepgram reports appear as `other` warnings.

On live Nova streaming, a `transcript-final` part's `ProviderMetadata.deepgram` adds `speakerLabels` and `entities` next to `speechFinal`. `DeepgramStreamingTranscriptionProviderMetadata` describes it.

Runnable examples live in `examples/`: `GenerateSpeechDeepgramFlux`, `GenerateSpeechDeepgramFluxMultilingual`, `StreamSpeechDeepgramBasic`, `StreamTranscriptionDeepgramFlux`, `StreamTranscriptionDeepgramFluxMultilingual`, and `TranscribeDeepgramAudioIntelligence`, and `TranscribeDeepgramNova3Medical`.

See the [Providers](providers.md) guide for authentication and provider options.

## Model capabilities

Use `DeepgramModelCapabilitiesLookup.Get(modelId)` from `Vercel.AI.Deepgram` to look up a model's declared capabilities and provider options, grouped by endpoint. It makes no API request and needs no configuration. It returns `null` for a model id the catalog does not list.

```csharp
using Vercel.AI.Deepgram;

var model = DeepgramModelCapabilitiesLookup.Get("nova-3");
foreach (var (endpoint, metadata) in model?.Endpoints ?? [])
{
    Console.WriteLine($"{endpoint}: {metadata.Operation}");
}
```

### Transcription model capabilities

<!-- model-capabilities:deepgram-transcription:start -->

| Model                     | Transcription | Streaming | Duration                                                                      | Segments | Language                                                                                                   |
| ------------------------- | ------------- | --------- | ----------------------------------------------------------------------------- | -------- | ---------------------------------------------------------------------------------------------------------- |
| `base`                    | ✅             | ✅         | ✅                                                                             | ✅        | Conditional: Returned when automatic language detection is enabled and the API supplies detected_language. |
| `base-general`            | ✅             | ✅         | ✅                                                                             | ✅        | Conditional: Returned when automatic language detection is enabled and the API supplies detected_language. |
| `base-meeting`            | ✅             | ✅         | ✅                                                                             | ✅        | Conditional: Returned when automatic language detection is enabled and the API supplies detected_language. |
| `base-phonecall`          | ✅             | ✅         | ✅                                                                             | ✅        | Conditional: Returned when automatic language detection is enabled and the API supplies detected_language. |
| `base-finance`            | ✅             | ✅         | ✅                                                                             | ✅        | Conditional: Returned when automatic language detection is enabled and the API supplies detected_language. |
| `base-conversationalai`   | ✅             | ✅         | ✅                                                                             | ✅        | Conditional: Returned when automatic language detection is enabled and the API supplies detected_language. |
| `base-voicemail`          | ✅             | ✅         | ✅                                                                             | ✅        | Conditional: Returned when automatic language detection is enabled and the API supplies detected_language. |
| `base-video`              | ✅             | ✅         | ✅                                                                             | ✅        | Conditional: Returned when automatic language detection is enabled and the API supplies detected_language. |
| `enhanced`                | ✅             | ✅         | ✅                                                                             | ✅        | Conditional: Returned when automatic language detection is enabled and the API supplies detected_language. |
| `enhanced-general`        | ✅             | ✅         | ✅                                                                             | ✅        | Conditional: Returned when automatic language detection is enabled and the API supplies detected_language. |
| `enhanced-meeting`        | ✅             | ✅         | ✅                                                                             | ✅        | Conditional: Returned when automatic language detection is enabled and the API supplies detected_language. |
| `enhanced-phonecall`      | ✅             | ✅         | ✅                                                                             | ✅        | Conditional: Returned when automatic language detection is enabled and the API supplies detected_language. |
| `enhanced-finance`        | ✅             | ✅         | ✅                                                                             | ✅        | Conditional: Returned when automatic language detection is enabled and the API supplies detected_language. |
| `flux-general-en`         | ❌             | ✅         | Conditional: Computed from the audio that was sent; Flux reports no duration. | ✅        | ✅                                                                                                          |
| `flux-general-multi`      | ❌             | ✅         | Conditional: Computed from the audio that was sent; Flux reports no duration. | ✅        | Conditional: Returned when a language is detected.                                                         |
| `nova`                    | ✅             | ✅         | ✅                                                                             | ✅        | Conditional: Returned when automatic language detection is enabled and the API supplies detected_language. |
| `nova-general`            | ✅             | ✅         | ✅                                                                             | ✅        | Conditional: Returned when automatic language detection is enabled and the API supplies detected_language. |
| `nova-phonecall`          | ✅             | ✅         | ✅                                                                             | ✅        | Conditional: Returned when automatic language detection is enabled and the API supplies detected_language. |
| `nova-medical`            | ✅             | ✅         | ✅                                                                             | ✅        | Conditional: Returned when automatic language detection is enabled and the API supplies detected_language. |
| `nova-2`                  | ✅             | ✅         | ✅                                                                             | ✅        | Conditional: Returned when automatic language detection is enabled and the API supplies detected_language. |
| `nova-2-general`          | ✅             | ✅         | ✅                                                                             | ✅        | Conditional: Returned when automatic language detection is enabled and the API supplies detected_language. |
| `nova-2-meeting`          | ✅             | ✅         | ✅                                                                             | ✅        | Conditional: Returned when automatic language detection is enabled and the API supplies detected_language. |
| `nova-2-phonecall`        | ✅             | ✅         | ✅                                                                             | ✅        | Conditional: Returned when automatic language detection is enabled and the API supplies detected_language. |
| `nova-2-finance`          | ✅             | ✅         | ✅                                                                             | ✅        | Conditional: Returned when automatic language detection is enabled and the API supplies detected_language. |
| `nova-2-conversationalai` | ✅             | ✅         | ✅                                                                             | ✅        | Conditional: Returned when automatic language detection is enabled and the API supplies detected_language. |
| `nova-2-voicemail`        | ✅             | ✅         | ✅                                                                             | ✅        | Conditional: Returned when automatic language detection is enabled and the API supplies detected_language. |
| `nova-2-video`            | ✅             | ✅         | ✅                                                                             | ✅        | Conditional: Returned when automatic language detection is enabled and the API supplies detected_language. |
| `nova-2-medical`          | ✅             | ✅         | ✅                                                                             | ✅        | Conditional: Returned when automatic language detection is enabled and the API supplies detected_language. |
| `nova-2-drivethru`        | ✅             | ✅         | ✅                                                                             | ✅        | Conditional: Returned when automatic language detection is enabled and the API supplies detected_language. |
| `nova-2-automotive`       | ✅             | ✅         | ✅                                                                             | ✅        | Conditional: Returned when automatic language detection is enabled and the API supplies detected_language. |
| `nova-2-atc`              | ✅             | ✅         | ✅                                                                             | ✅        | Conditional: Returned when automatic language detection is enabled and the API supplies detected_language. |
| `nova-3`                  | ✅             | ✅         | ✅                                                                             | ✅        | Conditional: Returned when automatic language detection is enabled and the API supplies detected_language. |
| `nova-3-general`          | ✅             | ✅         | ✅                                                                             | ✅        | Conditional: Returned when automatic language detection is enabled and the API supplies detected_language. |
| `nova-3-medical`          | ✅             | ✅         | ✅                                                                             | ✅        | Conditional: Returned when automatic language detection is enabled and the API supplies detected_language. |

<!-- model-capabilities:deepgram-transcription:end -->

### Speech model capabilities

<!-- model-capabilities:deepgram-speech:start -->

| Model    | Instructions |
| -------- | ------------ |
| `aura`   | ❌            |
| `aura-2` | ❌            |
| `flux`   | ❌            |

<!-- model-capabilities:deepgram-speech:end -->

### Provider option catalog

<!-- model-capabilities:deepgram-provider-options:start -->

| Operation     | Option           | Description                                                                                                                                                                                  |
| ------------- | ---------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| speech        | `bitRate`        | Bitrate of the audio in bits per second. Can be a number or predefined enum value.                                                                                                           |
| speech        | `container`      | Container format for the output audio (mp3, wav, etc.).                                                                                                                                      |
| speech        | `encoding`       | Encoding type for the audio output (linear16, mulaw, alaw, etc.).                                                                                                                            |
| speech        | `sampleRate`     | Sample rate for the output audio in Hz (8000, 16000, 24000, 44100, 48000).                                                                                                                   |
| speech        | `callback`       | URL to which Deepgram would deliver the audio asynchronously. Deepgram answers callback requests with a JSON acknowledgement instead of audio, so `generateSpeech` rejects this option.      |
| speech        | `callbackMethod` | HTTP method by which the callback request will be made (POST or PUT).                                                                                                                        |
| speech        | `expressivity`   | Flux TTS only (beta): delivery register from -2 (calm) to 2 (animated).                                                                                                                      |
| speech        | `mipOptOut`      | Opts out requests from the Deepgram Model Improvement Program.                                                                                                                               |
| speech        | `tag`            | Label your requests for the purpose of identification during usage reporting.                                                                                                                |
| transcription | `language`       | Language to use for transcription. If not specified, Deepgram defaults to English. Use `detectLanguage: true` to enable automatic language detection.                                        |
| transcription | `detectLanguage` | Whether to enable automatic language detection. When true, Deepgram will detect the language of the audio.                                                                                   |
| transcription | `smartFormat`    | Whether to use smart formatting, which formats written-out numbers, dates, times, etc.                                                                                                       |
| transcription | `punctuate`      | Whether to add punctuation to the transcript.                                                                                                                                                |
| transcription | `paragraphs`     | Whether to format the transcript into paragraphs.                                                                                                                                            |
| transcription | `summarize`      | Whether to generate a summary of the transcript. Use 'v2' for the latest version or false to disable.                                                                                        |
| transcription | `topics`         | Whether to identify topics in the transcript.                                                                                                                                                |
| transcription | `intents`        | Whether to identify intents in the transcript.                                                                                                                                               |
| transcription | `sentiment`      | Whether to analyze sentiment in the transcript.                                                                                                                                              |
| transcription | `detectEntities` | Whether to detect and tag named entities in the transcript.                                                                                                                                  |
| transcription | `redact`         | Specify terms or patterns to redact from the transcript. Can be a string or array of strings.                                                                                                |
| transcription | `replace`        | Find and replace terms in the transcript, as `find:replacement`.                                                                                                                             |
| transcription | `search`         | Term or phrase to search for in the transcript.                                                                                                                                              |
| transcription | `keyterm`        | Key terms to boost recognition of. Each list entry is sent as a separate `keyterm` parameter; a single string is one term.                                                                   |
| transcription | `diarize`        | Whether to identify different speakers in the audio.                                                                                                                                         |
| transcription | `utterances`     | Whether to segment the transcript into utterances.                                                                                                                                           |
| transcription | `uttSplit`       | Minimum duration of silence (in seconds) to trigger a new utterance.                                                                                                                         |
| transcription | `fillerWords`    | Whether to include filler words (um, uh, etc.) in the transcript.                                                                                                                            |
| transcription | `mipOptOut`      | Opts out requests from the Deepgram Model Improvement Program.                                                                                                                               |
| transcription | `redactUsage`    | Store `[REDACTED]` in Deepgram's usage records in place of the user-supplied text parameters (such as `keyterm`, `replace` and `search`). Does not change the transcription or the response. |
| transcription | `streaming`      | Options for live transcription over the /v1/listen (Nova) and /v2/listen (Flux) WebSockets.                                                                                                  |

<!-- model-capabilities:deepgram-provider-options:end -->

## Errors

A failed speech or transcription request throws an `ApiException`. Its message is the `err_msg` of the Deepgram error response.
