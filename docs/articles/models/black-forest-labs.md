# Black Forest Labs

`BlackForestLabsProvider` in the `Vercel.AI.BlackForestLabs` namespace creates the Black Forest Labs models that this port implements. The API reference lists every option: [BlackForestLabsProvider](/api/Vercel.AI.BlackForestLabs/BlackForestLabsProvider/).

Browse the upstream catalog of Black Forest Labs models and their pricing on the [Vercel AI Gateway models page](https://vercel.com/ai-gateway/models).

## Models

| Kind | Factory method | Model ids in this port's tests and docs |
| --- | --- | --- |
| Image | `Image`, `ImageModel` | [`flux-pro-1.1`](https://vercel.com/ai-gateway/models/flux-pro-1.1), [`flux-pro-1.1-ultra`](https://vercel.com/ai-gateway/models/flux-pro-1.1-ultra) |
| Video | `Video`, `VideoModel` | [`flux-3.1-video`](https://vercel.com/ai-gateway/models/flux-3.1-video), [`flux-3-video`](https://vercel.com/ai-gateway/models/flux-3-video) |

A model id in the table is one that the tests or docs use. It is not the complete list of ids the provider accepts. Pass any id that the provider documents. An id that links to the Vercel AI Gateway catalog has a Gateway slug listed there.

## Example

Image model:

<!-- snippet: models-black-forest-labs-1 -->
<a id='snippet-models-black-forest-labs-1'></a>
```cs
var model = BlackForestLabsProvider.Create().ImageModel("flux-pro-1.1");
var result = await GenerateImage.GenerateImageAsync(
    new GenerateImageRequest { Model = model, Text = "A red apple sticker" }
);

await File.WriteAllBytesAsync("image.png", result.Image.Data!);
```
<sup><a href='/examples/ProviderDocs/BlackForestLabsDocs.cs#L18-L25' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-black-forest-labs-1' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

See the [Providers](providers.md) guide for authentication and provider options.

## Provider options

For image calls, assign `BlackForestLabsImageModelOptions` to `ProviderOptions`. The model validates its values, because the accepted ranges differ per model. It has `Resolution` (`BlackForestLabsImageResolution`), `Mode`, `Version`, `OutputFormat`, `Width`, `Height`, `Steps`, `Guidance`, `Grounding`, `SafetyTolerance`, `PromptUpsampling`, `Raw`, `ImagePrompt`, `ImagePromptStrength`, `WebhookUrl`, `WebhookSecret`, `PollIntervalMillis` and `PollTimeoutMillis`.

Assign `BlackForestLabsVideoModelOptions` to `ProviderOptions` as it is. It throws `InvalidArgumentException` for a value Black Forest Labs does not accept. It has `Resolution` (`BlackForestLabsVideoResolution`), `AspectRatio` (`BlackForestLabsVideoAspectRatio`), `Keyframes` (`BlackForestLabsVideoKeyframe`, plain or timed), `SafetyTolerance`, `Draft`, `DraftCache`, `Version` and `Mode` (`BlackForestLabsVideoMode`):

```cs
ProviderOptions = new BlackForestLabsVideoModelOptions
{
    Mode = BlackForestLabsVideoMode.Fast,
    Resolution = BlackForestLabsVideoResolution.Hd,
},
```

## Model capabilities

Use `BlackForestLabsModelCapabilitiesLookup.Get(modelId)` from `Vercel.AI.BlackForestLabs` to look up a model's declared capabilities and provider options, grouped by endpoint. It makes no API request and needs no configuration. It returns `null` for a model id the catalog does not list.

```csharp
using Vercel.AI.BlackForestLabs;

var model = BlackForestLabsModelCapabilitiesLookup.Get("flux-pro-1.1");
if (model is not null)
{
    foreach (var (endpoint, metadata) in model.Endpoints)
    {
        Console.WriteLine($"{endpoint}: {metadata.Operation}");
    }
}
```

<!-- model-capabilities:black-forest-labs-image:start -->

| Model                | Description                                                                                                                | Sizes                                                             | Image Editing | Mask Input | Max Images Per Call |
| -------------------- | -------------------------------------------------------------------------------------------------------------------------- | ----------------------------------------------------------------- | ------------- | ---------- | ------------------- |
| `flux-3.1-image`     | FLUX 3.1 Image for text-to-image and editing with up to ten reference images, in fast or quality mode, up to 4K            | Accepted size or aspect ratio depends on the model and operation. | ✅             | ❌          | 1                   |
| `flux-3-image`       | FLUX 3 for text-to-image and editing with up to ten reference images and optional web grounding                            | Accepted size or aspect ratio depends on the model and operation. | ✅             | ❌          | 1                   |
| `flux-3-image-klein` | FLUX 3 Image Klein for fast generation and editing, with open weights and exact output dimensions                          | Accepted size or aspect ratio depends on the model and operation. | ✅             | ❌          | 1                   |
| `flux-kontext-pro`   | FLUX.1 Kontext [pro] handles both text and reference images as inputs, enabling targeted edits and complex transformations | Accepted size or aspect ratio depends on the model and operation. | ✅             | ❌          | 1                   |
| `flux-kontext-max`   | FLUX.1 Kontext [max] with improved prompt adherence and typography generation                                              | Accepted size or aspect ratio depends on the model and operation. | ✅             | ❌          | 1                   |
| `flux-pro-1.1-ultra` | Ultra-fast, ultra high-resolution image creation                                                                           | Accepted size or aspect ratio depends on the model and operation. | ❌             | ❌          | 1                   |
| `flux-pro-1.1`       | Fast, high-quality image generation from text.                                                                             | Accepted size or aspect ratio depends on the model and operation. | ❌             | ❌          | 1                   |
| `flux-pro-1.0-fill`  | Inpainting model for filling masked regions of images with new content                                                     | Accepted size or aspect ratio depends on the model and operation. | ✅             | ✅          | 1                   |

<!-- model-capabilities:black-forest-labs-image:end -->

## Video Model Capabilities

<!-- model-capabilities:black-forest-labs-video:start -->

| Model            | Description                                                                                                                                                  | Image Input | First Frame | Last Frame | Reference Images | Reference Video | Audio                                                                | Aspect Ratio | Resolution | Duration | FPS | Seed |
| ---------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------ | ----------- | ----------- | ---------- | ---------------- | --------------- | -------------------------------------------------------------------- | ------------ | ---------- | -------- | --- | ---- |
| `flux-3.1-video` | Up to 4K and 20 seconds, with synchronized audio, in fast or quality mode. Text-to-video, a start frame, and up to eight image, video, and audio references. | ✅           | ✅           | ❌          | ✅                | ✅               | Conditional: Audio is always generated; disabling it is unsupported. | ✅            | ✅          | ✅        | ❌   | ❌    |
| `flux-3-video`   | Up to full-HD and 20 seconds, with synchronized audio. Text-to-video, keyframes, and video continuation.                                                     | ✅           | ✅           | ✅          | ❌                | ✅               | ✅                                                                    | ✅            | ✅          | ✅        | ❌   | ❌    |

<!-- model-capabilities:black-forest-labs-video:end -->

## Provider Option Reference

The following option definitions are generated from the provider catalog.

<!-- model-capabilities:black-forest-labs-provider-options:start -->

| Operation | Option                | Description                                                                                                                                                                                                                                                                                                                                                                                              |
| --------- | --------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| image     | `resolution`          | resolution                                                                                                                                                                                                                                                                                                                                                                                               |
| image     | `grounding`           | grounding                                                                                                                                                                                                                                                                                                                                                                                                |
| image     | `version`             | version                                                                                                                                                                                                                                                                                                                                                                                                  |
| image     | `mode`                | FLUX 3.1 Image speed and quality trade-off: `fast` or `quality`. Defaults to `quality`.                                                                                                                                                                                                                                                                                                                  |
| image     | `imagePrompt`         | imagePrompt                                                                                                                                                                                                                                                                                                                                                                                              |
| image     | `imagePromptStrength` | imagePromptStrength                                                                                                                                                                                                                                                                                                                                                                                      |
| image     | `inputImage`          | inputImage                                                                                                                                                                                                                                                                                                                                                                                               |
| image     | `inputImage2`         | inputImage2                                                                                                                                                                                                                                                                                                                                                                                              |
| image     | `inputImage3`         | inputImage3                                                                                                                                                                                                                                                                                                                                                                                              |
| image     | `inputImage4`         | inputImage4                                                                                                                                                                                                                                                                                                                                                                                              |
| image     | `inputImage5`         | inputImage5                                                                                                                                                                                                                                                                                                                                                                                              |
| image     | `inputImage6`         | inputImage6                                                                                                                                                                                                                                                                                                                                                                                              |
| image     | `inputImage7`         | inputImage7                                                                                                                                                                                                                                                                                                                                                                                              |
| image     | `inputImage8`         | inputImage8                                                                                                                                                                                                                                                                                                                                                                                              |
| image     | `inputImage9`         | inputImage9                                                                                                                                                                                                                                                                                                                                                                                              |
| image     | `inputImage10`        | inputImage10                                                                                                                                                                                                                                                                                                                                                                                             |
| image     | `steps`               | steps                                                                                                                                                                                                                                                                                                                                                                                                    |
| image     | `guidance`            | guidance                                                                                                                                                                                                                                                                                                                                                                                                 |
| image     | `width`               | width                                                                                                                                                                                                                                                                                                                                                                                                    |
| image     | `height`              | height                                                                                                                                                                                                                                                                                                                                                                                                   |
| image     | `outputFormat`        | outputFormat                                                                                                                                                                                                                                                                                                                                                                                             |
| image     | `promptUpsampling`    | promptUpsampling                                                                                                                                                                                                                                                                                                                                                                                         |
| image     | `raw`                 | raw                                                                                                                                                                                                                                                                                                                                                                                                      |
| image     | `safetyTolerance`     | safetyTolerance                                                                                                                                                                                                                                                                                                                                                                                          |
| image     | `webhookSecret`       | webhookSecret                                                                                                                                                                                                                                                                                                                                                                                            |
| image     | `webhookUrl`          | webhookUrl                                                                                                                                                                                                                                                                                                                                                                                               |
| image     | `pollIntervalMillis`  | pollIntervalMillis                                                                                                                                                                                                                                                                                                                                                                                       |
| image     | `pollTimeoutMillis`   | pollTimeoutMillis                                                                                                                                                                                                                                                                                                                                                                                        |
| video     | `resolution`          | Output resolution tier: `hd` or `fhd`, plus `qhd` and `uhd` on FLUX 3.1 video. Takes precedence over the top-level `resolution`, which is expressed as `{width}x{height}` and has to be mapped onto a tier.                                                                                                                                                                                              |
| video     | `aspectRatio`         | Aspect ratio of the generated video. Takes precedence over the top-level `aspectRatio`, and unlike it can be set to `auto`. `9:21` requires FLUX 3.1 video.                                                                                                                                                                                                                                              |
| video     | `keyframes`           | Keyframes for image-to-video generation, for the shapes the top-level `image` and `frameImages` options cannot express: more than two images, or images pinned to a specific second. Takes precedence over both. One image opens the clip, two open and close it, and with more the extras are spaced evenly in between. Three or more plain images require an explicit `duration`. `flux-3-video` only. |
| video     | `safetyTolerance`     | Moderation strictness from 0 (strictest). Defaults to 2. FLUX 3 video accepts up to 4. FLUX 3.1 video accepts up to 6 with an approved organization moderation policy, and up to 4 otherwise. On FLUX 3 video, sexual content is capped at 3 and hate content at 2 regardless of the request, and any request carrying conditioning media is capped at 2.                                                |
| video     | `draft`               | Render a fast, lower-quality preview instead of the finished video. Defaults to `false`. `flux-3-video` only; use `mode: 'fast'` on FLUX 3.1 video.                                                                                                                                                                                                                                                      |
| video     | `draftCache`          | Encrypted draft-cache bundle from a prior `draft` generation, which switches the request to draft-enhance mode: the bundle is replayed at full quality. `flux-3-video` only. Either the base64-encoded `.bin` downloaded from the draft's `draftCache` URL, or that URL itself while it is still in its expiry window.                                                                                   |
| video     | `version`             | Model version to pin. Only `latest` is available today.                                                                                                                                                                                                                                                                                                                                                  |
| video     | `mode`                | Speed and quality trade-off for FLUX 3.1 video: `fast` returns sooner, `quality` gives the highest fidelity. Defaults to `quality`. Not supported by `flux-3-video`.                                                                                                                                                                                                                                     |

<!-- model-capabilities:black-forest-labs-provider-options:end -->
