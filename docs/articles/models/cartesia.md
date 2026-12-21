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
