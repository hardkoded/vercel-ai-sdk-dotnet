# Topaz

`TopazProvider` in the `Vercel.AI.Topaz` namespace creates the Topaz models that this port implements. The API reference lists every option: [TopazProvider](/api/Vercel.AI.Topaz/TopazProvider/).

Browse the upstream catalog of Topaz models and their pricing on the [Vercel AI Gateway models page](https://vercel.com/ai-gateway/models).

## Models

| Kind | Factory method | Model ids in this port's tests and docs |
| --- | --- | --- |
| Image | `Image`, `ImageModel` | `wonder-3.5` |
| Video | `Video`, `VideoModel` | `proteus`, `starlight-precise-2.6` |

A model id in the table is one that the tests or docs use. It is not the complete list of ids the provider accepts. Pass any id that the provider documents. An id that links to the Vercel AI Gateway catalog has a Gateway slug listed there.

## Example

Image model:

```csharp
using Vercel.AI.Topaz;

var model = TopazProvider.Create().ImageModel("wonder-3.5");
var result = await GenerateImage.GenerateImageAsync(
    new GenerateImageRequest { Model = model, Text = "A red apple sticker" }
);

await File.WriteAllBytesAsync("image.png", result.Image.Data!);
```

See the [Providers](providers.md) guide for authentication and provider options.
