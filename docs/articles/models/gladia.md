# Gladia

`GladiaProvider` in the `Vercel.AI.Gladia` namespace creates the Gladia models that this port implements. The API reference lists every option: [GladiaProvider](/api/Vercel.AI.Gladia/GladiaProvider/).

Browse the upstream catalog of Gladia models and their pricing on the [Vercel AI Gateway models page](https://vercel.com/ai-gateway/models).

## Models

| Kind | Factory method | Model ids in this port's tests and docs |
| --- | --- | --- |
| Transcription | `TranscriptionModel` | `solaria-3` |

A model id in the table is one that the tests or docs use. It is not the complete list of ids the provider accepts. Pass any id that the provider documents.

## Example

Transcription model:

<!-- snippet: models-gladia-1 -->
<a id='snippet-models-gladia-1'></a>
```cs
var model = (GladiaProvider.GladiaTranscriptionModel)
    GladiaProvider.Create().TranscriptionModel("solaria-3");
var result = await model.TranscribeAsync(
    new AudioInput(await File.ReadAllBytesAsync("audio.mp3"), "audio/mpeg", null),
    new GladiaTranscriptionRequest(),
    CancellationToken.None
);

Console.WriteLine(result.Text);
```
<sup><a href='/examples/ProviderDocs/GladiaDocs.cs#L18-L28' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-gladia-1' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

See the [Providers](providers.md) guide for authentication and provider options.

## Model capabilities

Use `GladiaModelCapabilitiesLookup.Get(modelId)` from `Vercel.AI.Gladia` to look up a model's declared capabilities and provider options, grouped by endpoint. It makes no API request and needs no configuration. It returns `null` for a model id the catalog does not list.

```csharp
using Vercel.AI.Gladia;

var model = GladiaModelCapabilitiesLookup.Get("solaria-3");
if (model is not null)
{
    foreach (var (endpoint, metadata) in model.Endpoints)
    {
        Console.WriteLine($"{endpoint}: {metadata.Operation}");
    }
}
```

## Errors

A failed transcription request throws an `ApiException`. Its message is the `error.message` of the Gladia error response.
