# Luma

`LumaProvider` in the `Vercel.AI.Luma` namespace creates the Luma models that this port implements. The API reference lists every option: [LumaProvider](/api/Vercel.AI.Luma/LumaProvider/).

Browse the upstream catalog of Luma models and their pricing on the [Vercel AI Gateway models page](https://vercel.com/ai-gateway/models).

## Models

| Kind | Factory method | Model ids in this port's tests and docs |
| --- | --- | --- |
| Image | `ImageModel` | `luma-v1` |

A model id in the table is one that the tests or docs use. It is not the complete list of ids the provider accepts. Pass any id that the provider documents.

## Example

Image model:

<!-- snippet: models-luma-1 -->
<a id='snippet-models-luma-1'></a>
```cs
var model = (LumaImageModel)LumaProvider.Create().ImageModel("luma-v1");
var result = await model.GenerateAsync(
    new LumaImageRequest("A red apple sticker") { AspectRatio = "16:9" },
    CancellationToken.None
);

await File.WriteAllBytesAsync("image.png", result.Images[0].Data!);
```
<sup><a href='/examples/ProviderDocs/LumaDocs.cs#L18-L26' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-luma-1' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

See the [Providers](providers.md) guide for authentication and provider options.

## Model capabilities

Use `LumaModelCapabilitiesLookup.Get(modelId)` from `Vercel.AI.Luma` to look up a model's declared capabilities and provider options, grouped by endpoint. It makes no API request and needs no configuration. It returns `null` for a model id the catalog does not list.

```csharp
using Vercel.AI.Luma;

var model = LumaModelCapabilitiesLookup.Get("photon-1");
if (model is not null)
{
    foreach (var (endpoint, metadata) in model.Endpoints)
    {
        Console.WriteLine($"{endpoint}: {metadata.Operation}");
    }
}
```

<!-- model-capabilities:luma-image:start -->

| Model            | Description                                                      | Sizes                                                             | Image Editing | Mask Input | Max Images Per Call |
| ---------------- | ---------------------------------------------------------------- | ----------------------------------------------------------------- | ------------- | ---------- | ------------------- |
| `photon-1`       | High-quality image generation with superior prompt understanding | Accepted size or aspect ratio depends on the model and operation. | ✅             | ❌          | 1                   |
| `photon-flash-1` | Faster generation optimized for speed while maintaining quality  | Accepted size or aspect ratio depends on the model and operation. | ✅             | ❌          | 1                   |

<!-- model-capabilities:luma-image:end -->

## Provider Option Reference

The following option definitions are generated from the provider catalog.

<!-- model-capabilities:luma-provider-options:start -->

| Operation | Option               | Description                                                                                                                                                                                                                                                                                                                                           |
| --------- | -------------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| image     | `referenceType`      | The type of image reference to use when providing input images. - `image`: Guide generation using reference images (up to 4). Default. - `style`: Apply a specific style from reference image(s). - `character`: Create consistent characters from reference images (up to 4). - `modify_image`: Transform a single input image with prompt guidance. |
| image     | `images`             | Per-image configuration array. Each entry corresponds to an image in `prompt.images`. Allows setting individual weights for each reference image.                                                                                                                                                                                                     |
| image     | `pollIntervalMillis` | Override the polling interval in milliseconds (default 500).                                                                                                                                                                                                                                                                                          |
| image     | `maxPollAttempts`    | Override the maximum number of polling attempts (default 120).                                                                                                                                                                                                                                                                                        |

<!-- model-capabilities:luma-provider-options:end -->
