# Prodia

`ProdiaProvider` in the `Vercel.AI.Prodia` namespace creates the Prodia models that this port implements. The API reference lists every option: [ProdiaProvider](/api/Vercel.AI.Prodia/ProdiaProvider/).

Browse the upstream catalog of Prodia models and their pricing on the [Vercel AI Gateway models page](https://vercel.com/ai-gateway/models).

## Models

| Kind | Factory method | Model ids in this port's tests and docs |
| --- | --- | --- |
| Image | `ImageModel` | `inference.flux.schnell.txt2img.v2` |

A model id in the table is one that the tests or docs use. It is not the complete list of ids the provider accepts. Pass any id that the provider documents.

## Example

Image model:

<!-- snippet: models-prodia-1 -->
<a id='snippet-models-prodia-1'></a>
```cs
var model = ProdiaProvider.Create().ImageModel("inference.flux.schnell.txt2img.v2");
var result = await GenerateImage.GenerateImageAsync(
    new GenerateImageRequest { Model = model, Text = "A red apple sticker" }
);

await File.WriteAllBytesAsync("image.png", result.Image.Data!);
```
<sup><a href='/examples/ProviderDocs/ProdiaDocs.cs#L18-L25' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-prodia-1' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

See the [Providers](providers.md) guide for authentication and provider options.

## Model capabilities

Use `ProdiaModelCapabilitiesLookup.Get(modelId)` from `Vercel.AI.Prodia` to look up a model's declared capabilities and provider options, grouped by endpoint. It makes no API request and needs no configuration. It returns `null` for a model id the catalog does not list.

```csharp
using Vercel.AI.Prodia;

var model = ProdiaModelCapabilitiesLookup.Get("inference.flux.schnell.txt2img.v2");
if (model is not null)
{
    foreach (var (endpoint, metadata) in model.Endpoints)
    {
        Console.WriteLine($"{endpoint}: {metadata.Operation}");
    }
}
```

### Image model capabilities

<!-- model-capabilities:prodia-image:start -->

| Model                                    | Description                                          | Sizes                                                                              | Image Editing | Mask Input | Max Images Per Call |
| ---------------------------------------- | ---------------------------------------------------- | ---------------------------------------------------------------------------------- | ------------- | ---------- | ------------------- |
| `inference.flux-fast.schnell.txt2img.v2` | Fast FLUX Schnell model for text-to-image generation | Output width and height in pixels, configured with size or providerOptions.prodia. | ❌             | ❌          | 1                   |
| `inference.flux.schnell.txt2img.v2`      | FLUX Schnell model for text-to-image generation      | Output width and height in pixels, configured with size or providerOptions.prodia. | ❌             | ❌          | 1                   |

<!-- model-capabilities:prodia-image:end -->

### Language model capabilities

<!-- model-capabilities:prodia-language:start -->

| Model                              | Image Input | Object Generation | Tool Usage | Tool Streaming | Text Generation | Image Generation |
| ---------------------------------- | ----------- | ----------------- | ---------- | -------------- | --------------- | ---------------- |
| `inference.nano-banana.img2img.v2` | ✅           | ❌                 | ❌          | ❌              | ❌               | ✅                |

<!-- model-capabilities:prodia-language:end -->

### Video model capabilities

<!-- model-capabilities:prodia-video:start -->

| Model                                   | Image Input | First Frame | Last Frame | Reference Images | Reference Video | Audio | Aspect Ratio | Resolution                                                         | Duration | FPS | Seed |
| --------------------------------------- | ----------- | ----------- | ---------- | ---------------- | --------------- | ----- | ------------ | ------------------------------------------------------------------ | -------- | --- | ---- |
| `inference.wan2-2.lightning.txt2vid.v0` | ❌           | ❌           | ❌          | ❌                | ❌               | ❌     | ❌            | Conditional: Configured through providerOptions.prodia.resolution. | ❌        | ❌   | ✅    |
| `inference.wan2-2.lightning.img2vid.v0` | ✅           | ❌           | ❌          | ❌                | ❌               | ❌     | ❌            | Conditional: Configured through providerOptions.prodia.resolution. | ❌        | ❌   | ✅    |

<!-- model-capabilities:prodia-video:end -->

## Provider option reference

<!-- model-capabilities:prodia-provider-options:start -->

| Operation | Option        | Description                                                                  |
| --------- | ------------- | ---------------------------------------------------------------------------- |
| image     | `steps`       | Amount of computational iterations to run. More is typically higher quality. |
| image     | `width`       | Width of the output image in pixels.                                         |
| image     | `height`      | Height of the output image in pixels.                                        |
| image     | `stylePreset` | Apply a visual theme to your output image.                                   |
| image     | `loras`       | Augment the output with a LoRa model.                                        |
| image     | `progressive` | When using JPEG output, return a progressive JPEG.                           |
| language  | `aspectRatio` | Aspect ratio for the output image.                                           |
| video     | `resolution`  | Video resolution (e.g. "480p", "720p").                                      |

<!-- model-capabilities:prodia-provider-options:end -->
