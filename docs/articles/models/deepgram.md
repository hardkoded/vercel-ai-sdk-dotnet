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

Transcription options (`providerOptions.deepgram`), for pre-recorded and live transcription:

- `keyterm` takes a string or a list of strings. Each list entry is sent as its own `keyterm` parameter. Empty and whitespace-only entries are skipped. Do not join terms into one string: Deepgram reads a comma-separated value as one literal term.
- `redactUsage` (bool) stores `[REDACTED]` in Deepgram's usage records in place of the user-supplied text parameters (such as `keyterm`, `replace` and `search`). It does not change the transcription. It is sent as `redact_usage` on pre-recorded, live Nova and Flux transcription.
- `detectEntities` is sent as `detect_entities` on pre-recorded and live Nova transcription. Flux has no entity detection and ignores it with a warning.
- `replace` is Deepgram's find and replace, written as `find:replacement`.

Runnable examples live in `examples/`: `GenerateSpeechDeepgramFlux`, `GenerateSpeechDeepgramFluxMultilingual`, `StreamSpeechDeepgramBasic`, `StreamTranscribeDeepgramFlux`, `StreamTranscribeDeepgramFluxMultilingual`, and `TranscribeDeepgramNova3Medical`.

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
