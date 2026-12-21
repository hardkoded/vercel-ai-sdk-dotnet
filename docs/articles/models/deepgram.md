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

- Flux speech-to-text (`flux-general-en`, `flux-general-multi`) streams with `StreamTranscribe.Start`. Batch `Transcribe` throws. See [Deepgram Flux streaming transcription](../providers.md#deepgram-flux-streaming-transcription).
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

Runnable examples live in `examples/`: `GenerateSpeechDeepgramFlux`, `GenerateSpeechDeepgramFluxMultilingual`, `StreamSpeechDeepgramBasic`, `StreamTranscribeDeepgramFlux`, `StreamTranscribeDeepgramFluxMultilingual`, and `TranscribeDeepgramAudioIntelligence`, and `TranscribeDeepgramNova3Medical`.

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

## Errors

A failed speech or transcription request throws an `ApiException`. Its message is the `err_msg` of the Deepgram error response.
