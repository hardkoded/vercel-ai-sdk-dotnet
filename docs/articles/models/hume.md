# Hume

`HumeProvider` in the `Vercel.AI.Hume` namespace creates the Hume models that this port implements. The API reference lists every option: [HumeProvider](/api/Vercel.AI.Hume/HumeProvider/).

Browse the upstream catalog of Hume models and their pricing on the [Vercel AI Gateway models page](https://vercel.com/ai-gateway/models).

## Models

| Kind | Factory method | Model ids in this port's tests and docs |
| --- | --- | --- |
| Speech | `SpeechModel` | `default` |

A model id in the table is one that the tests or docs use. It is not the complete list of ids the provider accepts. Pass any id that the provider documents.

## Example

Speech model:

<!-- snippet: models-hume-1 -->
<a id='snippet-models-hume-1'></a>
```cs
var model = HumeProvider.Create().Speech();
var result = await model.GenerateAsync(
    new HumeSpeechRequest("Hello from the Vercel AI SDK for .NET."),
    CancellationToken.None
);

await File.WriteAllBytesAsync("speech.mp3", result.Audio);
```
<sup><a href='/examples/ProviderDocs/HumeDocs.cs#L18-L26' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-hume-1' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

Set `Instructions` to describe how to speak the text, on `HumeSpeechRequest` or on `GenerateSpeechRequest`. Hume receives it as the utterance `description`.

`Voice` defaults to `d8ab67c6-953d-4bd8-9370-8fa53a0f1453` when it is null. An empty string is sent as given.

`OutputFormat` supports `mp3`, `pcm` and `wav`, and defaults to `mp3` when it is null or empty. Any other value adds a warning and mp3 is used.

See the [Providers](providers.md) guide for authentication and provider options.

## Model capabilities

Use `HumeModelCapabilitiesLookup.Get(modelId)` from `Vercel.AI.Hume` to look up a model's declared capabilities and provider options, grouped by endpoint. It makes no API request and needs no configuration. It returns `null` for a model id the catalog does not list. Hume has no selectable model id, so the only id it lists is the empty string.

For `Speed` and `OutputFormats`, cast the speech section: `(HumeSpeechCapabilities)model.Endpoints["speech"].Capabilities.Speech!`.

```csharp
using Vercel.AI.Hume;

var model = HumeModelCapabilitiesLookup.Get("");
if (model is not null)
{
    foreach (var (endpoint, metadata) in model.Endpoints)
    {
        Console.WriteLine($"{endpoint}: {metadata.Operation}");
    }
}
```

### Speech model capabilities

<!-- model-capabilities:hume-speech:start -->

| Model     | Instructions | Speed | Output Formats |
| --------- | ------------ | ----- | -------------- |
| `default` | ✅            | ✅     | mp3, pcm, wav  |

<!-- model-capabilities:hume-speech:end -->

### Provider option catalog

<!-- model-capabilities:hume-provider-options:start -->

| Operation | Option    | Description                                                                                                                                         |
| --------- | --------- | --------------------------------------------------------------------------------------------------------------------------------------------------- |
| speech    | `context` | Context for the speech synthesis request. Can be either a generationId for retrieving a previous generation, or a list of utterances to synthesize. |

<!-- model-capabilities:hume-provider-options:end -->
