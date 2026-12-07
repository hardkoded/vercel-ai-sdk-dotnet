# fal

`FalProvider` in the `Vercel.AI.Fal` namespace creates the fal models that this port implements. The API reference lists every option: [FalProvider](/api/Vercel.AI.Fal/FalProvider/).

Browse the upstream catalog of fal models and their pricing on the [Vercel AI Gateway models page](https://vercel.com/ai-gateway/models).

## Models

| Kind | Factory method | Model ids in this port's tests and docs |
| --- | --- | --- |
| Image | `ImageModel` | `fal-ai/flux/dev` |
| Speech | `SpeechModel` | `fal-ai/minimax/speech-02-hd` |
| Transcription | `TranscriptionModel` | `wizper` |

A model id in the table is one that the tests or docs use. It is not the complete list of ids the provider accepts. Pass any id that the provider documents.

## Example

Image model:

<!-- snippet: models-fal-1 -->
<a id='snippet-models-fal-1'></a>
```cs
var model = (IImageCaller)FalProvider.Create().ImageModel("fal-ai/flux/dev");
var result = await GenerateImage.GenerateImageAsync(
    new GenerateImageRequest { Model = model, Text = "A red apple sticker" }
);

await File.WriteAllBytesAsync("image.png", result.Image.Data!);
```
<sup><a href='/examples/ProviderDocs/FalDocs.cs#L18-L25' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-fal-1' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

## Guarded transport

Fal downloads the generated file from a URL in the response. Set `OpenAICompatibleOptions.DownloadFetch` (the provider `fetch` upstream) to route those downloads through a `GuardedFetch`, and pass its pinned `Client` as the provider's `HttpClient`, so API calls and downloads share validated connections. The response URL is untrusted and gets no API key.

<!-- snippet: models-fal-2 -->
<a id='snippet-models-fal-2'></a>
```cs
using var guardedFetch = new GuardedFetch(["https://fal.run"]);
var provider = new FalProvider(
    guardedFetch.Client,
    new OpenAICompatibleOptions { ApiKey = key, DownloadFetch = guardedFetch }
);
```
<sup><a href='/examples/ProviderDocs/FalDocs.cs#L30-L36' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-fal-2' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

See the [Providers](providers.md) guide for authentication and provider options.

## Model capabilities

Use `FalModelCapabilitiesLookup.Get(modelId)` from `Vercel.AI.Fal` to look up a model's declared capabilities and provider options, grouped by endpoint. It makes no API request and needs no configuration. It returns `null` for a model id the catalog does not list.

```csharp
using Vercel.AI.Fal;

var model = FalModelCapabilitiesLookup.Get("whisper");
if (model is not null)
{
    foreach (var (endpoint, metadata) in model.Endpoints)
    {
        Console.WriteLine($"{endpoint}: {metadata.Operation}");
    }
}
```
