# ByteDance

`ByteDanceProvider` in the `Vercel.AI.ByteDance` namespace creates the ByteDance models that this port implements. The API reference lists every option: [ByteDanceProvider](/api/Vercel.AI.ByteDance/ByteDanceProvider/).

Browse the upstream catalog of ByteDance models and their pricing on the [Vercel AI Gateway models page](https://vercel.com/ai-gateway/models).

## Models

| Kind | Factory method | Model ids in this port's tests and docs |
| --- | --- | --- |
| Image | `ImageModel` | `seedream-5-0-260128`, `seedream-4-5-251128` |
| Video | `VideoModel` | `seedance-1-0-pro-250528`, `seedance-1-5-pro-251215` |

A model id in the table is one that the tests or docs use. It is not the complete list of ids the provider accepts. Pass any id that the provider documents.

## Example

Image model:

<!-- snippet: models-bytedance-1 -->
<a id='snippet-models-bytedance-1'></a>
```cs
var model = ByteDanceProvider.Create().ImageModel("seedream-5-0-260128");
var result = await GenerateImage.GenerateImageAsync(
    new GenerateImageRequest { Model = model, Text = "A red apple sticker" }
);

await File.WriteAllBytesAsync("image.png", result.Image.Data!);
```
<sup><a href='/examples/ProviderDocs/BytedanceDocs.cs#L18-L25' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-bytedance-1' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

See the [Providers](providers.md) guide for authentication and provider options.

## Video options

Pass these under `providerOptions.bytedance` of a video call.

- `resolution` takes the output's pixel dimensions. The provider maps ModelArk's documented sizes to its resolution levels, for example `1920x1080` to `1080p` and `3840x2160` to `4k`, and sends any other value unchanged.
- `draft` enables draft sample mode for a low-cost 480p preview. Seedance 1.5 Pro and Seedance 2.5 support it.
- `outputFormat` (`mp4` or `mov`) sets the container format. Seedance 2.5 and later support it. A `mov` result is returned with the `video/quicktime` media type.
- `omniReferenceTaskType` (`auto`, `reference`, `edit` or `extend`) sets the task type of a request with reference images, videos or audio. Seedance 2.5 and later support it. With `edit` or `extend`, the API validates the task's constraints when it creates the task: both need at least one reference video and `aspectRatio: "adaptive"`, and `edit` also needs `duration: -1`.

Reference inputs in `InputReferences` route by media type: `video/*` becomes a reference video, `audio/*` a reference audio, and anything else a reference image. Seedance 2.0 accepts up to 3 reference videos and 3 reference audio clips of up to 15 seconds each. Seedance 2.5 and 2.6 accept up to 10 of each, with a total length of up to 30 seconds.

## Model capabilities

Use `ByteDanceModelCapabilitiesLookup.Get(modelId)` from `Vercel.AI.ByteDance` to look up a model's declared capabilities and provider options, grouped by endpoint. It makes no API request and needs no configuration. It returns `null` for a model id the catalog does not list.

```csharp
using Vercel.AI.ByteDance;

var model = ByteDanceModelCapabilitiesLookup.Get("seedream-5-0-260128");
if (model is not null)
{
    foreach (var (endpoint, metadata) in model.Endpoints)
    {
        Console.WriteLine($"{endpoint}: {metadata.Operation}");
    }
}
```
