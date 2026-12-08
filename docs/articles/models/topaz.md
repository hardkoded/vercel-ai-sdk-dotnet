# Topaz Labs

`TopazProvider` in the `Vercel.AI.Topaz` namespace creates the Topaz Labs models that this port implements. The API reference lists every option: [TopazProvider](/api/Vercel.AI.Topaz/TopazProvider/).

Topaz models enhance media you supply: they upscale, denoise, sharpen and restore an existing image or video. They do not generate media from a text prompt, so an input file is required.

Browse the upstream catalog of Topaz Labs models and their pricing on the [Vercel AI Gateway models page](https://vercel.com/ai-gateway/models).

## Models

| Kind | Factory method | Model ids in this port's tests and docs |
| --- | --- | --- |
| Image | `Image`, `ImageModel` | [`wonder-3.5`](https://vercel.com/ai-gateway/models/wonder-3.5) |
| Video | `Video`, `VideoModel` | [`proteus`](https://vercel.com/ai-gateway/models/proteus), [`starlight-precise-2.6`](https://vercel.com/ai-gateway/models/starlight-precise-2.6) |

A model id in the table is one that the tests or docs use. It is not the complete list of ids the provider accepts. Pass any id that the provider documents. An id that links to the Vercel AI Gateway catalog has a Gateway slug listed there.

## Example

Image model. The example reads an existing `input.png` image to enhance:

<!-- snippet: models-topaz-1 -->
<a id='snippet-models-topaz-1'></a>
```cs
var model = (IImageCaller)TopazProvider.Create().ImageModel("wonder-3.5");
var result = await GenerateImage.GenerateImageAsync(
    new GenerateImageRequest
    {
        Model = model,
        Prompt = new ImagePrompt(
            null,
            new object?[] { await File.ReadAllBytesAsync("input.png") }
        ),
        Size = "4096x4096",
    }
);

await File.WriteAllBytesAsync("image.png", result.Image.Data!);
```
<sup><a href='/examples/ProviderDocs/TopazDocs.cs#L18-L33' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-topaz-1' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

See the [Providers](providers.md) guide for authentication and provider options.

## Model capabilities

Use `TopazModelCapabilitiesLookup.Get(modelId)` from `Vercel.AI.Topaz` to look up a model's declared capabilities and provider options, grouped by endpoint. It makes no API request and needs no configuration. It returns `null` for a model id the catalog does not list.

```csharp
using Vercel.AI.Topaz;

var model = TopazModelCapabilitiesLookup.Get("wonder-3.5");
if (model is not null)
{
    foreach (var (endpoint, metadata) in model.Endpoints)
    {
        Console.WriteLine($"{endpoint}: {metadata.Operation}");
    }
}
```
