# Replicate

`ReplicateProvider` in the `Vercel.AI.Replicate` namespace creates the Replicate models that this port implements. The API reference lists every option: [ReplicateProvider](/api/Vercel.AI.Replicate/ReplicateProvider/).

Browse the upstream catalog of Replicate models and their pricing on the [Vercel AI Gateway models page](https://vercel.com/ai-gateway/models).

## Models

| Kind | Factory method | Model ids in this port's tests and docs |
| --- | --- | --- |
| Image | `ImageModel` | `black-forest-labs/flux-schnell` |

A model id in the table is one that the tests or docs use. It is not the complete list of ids the provider accepts. Pass any id that the provider documents.

## Example

Image model:

<!-- snippet: models-replicate-1 -->
<a id='snippet-models-replicate-1'></a>
```cs
var model = (IImageCaller)
    ReplicateProvider.Create().ImageModel("black-forest-labs/flux-schnell");
var result = await GenerateImage.GenerateImageAsync(
    new GenerateImageRequest { Model = model, Text = "A red apple sticker" }
);

await File.WriteAllBytesAsync("image.png", result.Image.Data!);
```
<sup><a href='/examples/ProviderDocs/ReplicateDocs.cs#L18-L26' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-replicate-1' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

See the [Providers](providers.md) guide for authentication and provider options.

## Model capabilities

Use `ReplicateModelCapabilitiesLookup.Get(modelId)` from `Vercel.AI.Replicate` to look up a model's declared capabilities and provider options, grouped by endpoint. It makes no API request and needs no configuration. It returns `null` for a model id the catalog does not list.

```csharp
using Vercel.AI.Replicate;

var model = ReplicateModelCapabilitiesLookup.Get("black-forest-labs/flux-2-pro");
if (model is not null)
{
    foreach (var (endpoint, metadata) in model.Endpoints)
    {
        Console.WriteLine($"{endpoint}: {metadata.Operation}");
    }
}
```
