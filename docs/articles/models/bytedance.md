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

Pass these under `providerOptions.bytedance` of a video call. A wrong type or value of an option the provider knows throws `InvalidArgumentException` before any request is sent.

- `resolution` takes the output's pixel dimensions. The provider maps ModelArk's documented sizes to its resolution levels, for example `1920x1080` to `1080p` and `3840x2160` to `4k`, and sends any other value unchanged.
- `draft` enables draft sample mode for a low-cost 480p preview. Seedance 1.5 Pro and Seedance 2.5 support it.
- `outputFormat` (`mp4` or `mov`) sets the container format. Seedance 2.5 and later support it. A `mov` result is returned with the `video/quicktime` media type.
- `omniReferenceTaskType` (`auto`, `reference`, `edit` or `extend`) sets the task type of a request with reference images, videos or audio. Seedance 2.5 and later support it. With `edit` or `extend`, the API validates the task's constraints when it creates the task: both need at least one reference video and `aspectRatio: "adaptive"`, and `edit` also needs `duration: -1`.

Reference inputs in `InputReferences` route by media type: `video/*` becomes a reference video, `audio/*` a reference audio, and anything else a reference image. Seedance 2.0 accepts up to 3 reference videos and 3 reference audio clips of up to 15 seconds each. Seedance 2.5 and 2.6 accept up to 10 of each, with a total length of up to 30 seconds.

## Video provider metadata

A completed video status includes `ProviderMetadata` under `bytedance`:

- `taskId` is the ID of the ModelArk generation task.
- `usage` is the token usage that the API reports (`completion_tokens`).
- `lastFrameUrl` is the URL of the last frame of the video, when `returnLastFrame` is enabled and the API returns it.
- `resolution` (string, for example `720p`), `ratio` (string) and `duration` (number of seconds) describe the rendered video, when the API reports them. The resolution can differ from the requested one: when no resolution is sent, or `null` is passed through `providerOptions`, the model renders at its default.
- `resolvedInputs` describes the request that was actually sent, which can differ from what you passed: `FrameImages` drop reference inputs, `InputReferences` replace `referenceImages` and `referenceVideos`, and a raw `content` provider option replaces the generated content. `videoCount` is the number of video inputs (`video_url` entries) sent. `resolvedInputs` is omitted for an operation started by an earlier version.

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

## Image Model Capabilities

<!-- model-capabilities:bytedance-image:start -->

| Model                          | Name              | Capabilities                                                                                                                          | Image Editing | Mask Input | Max Images Per Call |
| ------------------------------ | ----------------- | ------------------------------------------------------------------------------------------------------------------------------------- | ------------- | ---------- | ------------------- |
| `dola-seedream-5-0-pro-260628` | Seedream 5.0 Pro  | Text-to-image, single/multi image-to-image, interactive editing (markers). Sizes: 1K, 2K. Formats: png, jpeg. Up to 10 references.    | ✅             | ❌          | 1                   |
| `seedream-5-0-260128`          | Seedream 5.0 Lite | Text-to-image, single/multi image-to-image, batch generation. Sizes: 2K, 3K, 4K. Formats: png, jpeg. Up to 14 references.             | ✅             | ❌          | 1                   |
| `seedream-5-0-lite-260128`     | Seedream 5.0 Lite | Text-to-image, single/multi image-to-image, batch generation. Sizes: 2K, 3K, 4K. Formats: png, jpeg. Up to 14 references.             | ✅             | ❌          | 1                   |
| `seedream-4-5-251128`          | Seedream 4.5      | Text-to-image, single/multi image-to-image, batch generation. Sizes: 2K, 4K. Format: jpeg. Up to 14 references.                       | ✅             | ❌          | 1                   |
| `seedream-4-0-250828`          | Seedream 4.0      | Text-to-image, single/multi image-to-image, batch generation, fast prompt mode. Sizes: 1K, 2K, 4K. Format: jpeg. Up to 14 references. | ✅             | ❌          | 1                   |

<!-- model-capabilities:bytedance-image:end -->

## Video Model Capabilities

<!-- model-capabilities:bytedance-video:start -->

| Model                                | Name                    | Capabilities                                                                                                                                                                                                                         | Image Input                                            | First Frame                                            | Last Frame                                                      | Reference Images                                           | Reference Video                              | Audio                                                  | Aspect Ratio | Resolution | Duration | FPS | Seed |
| ------------------------------------ | ----------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ | ------------------------------------------------------ | ------------------------------------------------------ | --------------------------------------------------------------- | ---------------------------------------------------------- | -------------------------------------------- | ------------------------------------------------------ | ------------ | ---------- | -------- | --- | ---- |
| `dreamina-seedance-2-6-261215`       | Seedance 2.6            | T2V, I2V (first frame), I2V (first+last frame), reference images (up to 30), videos (up to 10), and audio (up to 10), video editing and extension, audio-video sync. Duration: 4-30s. Resolution: 720p, 1080p, 4k.                   | Conditional: Requires an image-capable Seedance model. | Conditional: Requires an image-capable Seedance model. | Conditional: Requires a model supporting first and last frames. | Conditional: Requires a model supporting reference images. | Conditional: Requires Seedance 2.0 or later. | Conditional: Requires an audio-capable Seedance model. | ✅            | ✅          | ✅        | ❌   | ✅    |
| `dreamina-seedance-2-5-260628`       | Seedance 2.5            | T2V, I2V (first frame), I2V (first+last frame), reference images (up to 30), videos (up to 10), and audio (up to 10), video editing and extension, audio-video sync, draft mode. Duration: 4-30s. Resolution: 480p, 720p, 1080p, 4k. | Conditional: Requires an image-capable Seedance model. | Conditional: Requires an image-capable Seedance model. | Conditional: Requires a model supporting first and last frames. | Conditional: Requires a model supporting reference images. | Conditional: Requires Seedance 2.0 or later. | Conditional: Requires an audio-capable Seedance model. | ✅            | ✅          | ✅        | ❌   | ✅    |
| `dreamina-seedance-2-5-flash-261115` | Seedance 2.5 Flash      | T2V, I2V (first frame), I2V (first+last frame), reference images (up to 10), videos (up to 5), and audio (up to 5), video editing and extension, audio-video sync. Duration: 4-30s. Resolution: 480p, 720p.                          | Conditional: Requires an image-capable Seedance model. | Conditional: Requires an image-capable Seedance model. | Conditional: Requires a model supporting first and last frames. | Conditional: Requires a model supporting reference images. | Conditional: Requires Seedance 2.0 or later. | Conditional: Requires an audio-capable Seedance model. | ✅            | ✅          | ✅        | ❌   | ✅    |
| `dreamina-seedance-2-0-mini-260615`  | Seedance 2.0 Mini       | T2V, I2V, reference videos (up to 3), reference audio (up to 3), audio-video sync. Duration: 4-15s. Resolution: 480p, 720p.                                                                                                          | Conditional: Requires an image-capable Seedance model. | Conditional: Requires an image-capable Seedance model. | Conditional: Requires a model supporting first and last frames. | Conditional: Requires a model supporting reference images. | Conditional: Requires Seedance 2.0 or later. | Conditional: Requires an audio-capable Seedance model. | ✅            | ✅          | ✅        | ❌   | ✅    |
| `dreamina-seedance-2-0-fast-260128`  | Seedance 2.0 Fast       | T2V, I2V, reference videos (up to 3), reference audio (up to 3), audio-video sync. Optimized for speed. Duration: 4-15s. Resolution: 480p, 720p.                                                                                     | Conditional: Requires an image-capable Seedance model. | Conditional: Requires an image-capable Seedance model. | Conditional: Requires a model supporting first and last frames. | Conditional: Requires a model supporting reference images. | Conditional: Requires Seedance 2.0 or later. | Conditional: Requires an audio-capable Seedance model. | ✅            | ✅          | ✅        | ❌   | ✅    |
| `dreamina-seedance-2-0-260128`       | Seedance 2.0            | T2V, I2V, reference videos (up to 3), reference audio (up to 3), audio-video sync. Duration: 4-15s. Resolution: 480p, 720p, 1080p, 4k.                                                                                               | Conditional: Requires an image-capable Seedance model. | Conditional: Requires an image-capable Seedance model. | Conditional: Requires a model supporting first and last frames. | Conditional: Requires a model supporting reference images. | Conditional: Requires Seedance 2.0 or later. | Conditional: Requires an audio-capable Seedance model. | ✅            | ✅          | ✅        | ❌   | ✅    |
| `seedance-1-5-pro-251215`            | Seedance 1.5 Pro        | T2V, I2V (first frame), I2V (first+last frame), audio-video sync, draft mode. Duration: 4-12s. Resolution: 480p, 720p, 1080p.                                                                                                        | Conditional: Requires an image-capable Seedance model. | Conditional: Requires an image-capable Seedance model. | Conditional: Requires a model supporting first and last frames. | Conditional: Requires a model supporting reference images. | Conditional: Requires Seedance 2.0 or later. | Conditional: Requires an audio-capable Seedance model. | ✅            | ✅          | ✅        | ❌   | ✅    |
| `seedance-1-0-pro-250528`            | Seedance 1.0 Pro        | T2V, I2V (first frame), I2V (first+last frame). Duration: 2-12s. Resolution: 480p, 720p, 1080p.                                                                                                                                      | Conditional: Requires an image-capable Seedance model. | Conditional: Requires an image-capable Seedance model. | Conditional: Requires a model supporting first and last frames. | Conditional: Requires a model supporting reference images. | Conditional: Requires Seedance 2.0 or later. | Conditional: Requires an audio-capable Seedance model. | ✅            | ✅          | ✅        | ❌   | ✅    |
| `seedance-1-0-pro-fast-251015`       | Seedance 1.0 Pro Fast   | T2V, I2V (first frame). Optimized for speed and cost. Duration: 2-12s.                                                                                                                                                               | Conditional: Requires an image-capable Seedance model. | Conditional: Requires an image-capable Seedance model. | Conditional: Requires a model supporting first and last frames. | Conditional: Requires a model supporting reference images. | Conditional: Requires Seedance 2.0 or later. | Conditional: Requires an audio-capable Seedance model. | ✅            | ✅          | ✅        | ❌   | ✅    |
| `seedance-1-0-lite-t2v-250428`       | Seedance 1.0 Lite (T2V) | Text-to-video only. Duration: 2-12s. Resolution: 480p, 720p, 1080p.                                                                                                                                                                  | Conditional: Requires an image-capable Seedance model. | Conditional: Requires an image-capable Seedance model. | Conditional: Requires a model supporting first and last frames. | Conditional: Requires a model supporting reference images. | Conditional: Requires Seedance 2.0 or later. | Conditional: Requires an audio-capable Seedance model. | ✅            | ✅          | ✅        | ❌   | ✅    |
| `seedance-1-0-lite-i2v-250428`       | Seedance 1.0 Lite (I2V) | I2V (first frame), I2V (first+last frame), multi-reference images (1-4). Duration: 2-12s. Resolution: 480p, 720p.                                                                                                                    | Conditional: Requires an image-capable Seedance model. | Conditional: Requires an image-capable Seedance model. | Conditional: Requires a model supporting first and last frames. | Conditional: Requires a model supporting reference images. | Conditional: Requires Seedance 2.0 or later. | Conditional: Requires an audio-capable Seedance model. | ✅            | ✅          | ✅        | ❌   | ✅    |

<!-- model-capabilities:bytedance-video:end -->

## Provider Option Reference

The following option definitions are generated from the provider catalog.

<!-- model-capabilities:bytedance-provider-options:start -->

| Operation | Option                      | Description                                                                                                                                                                                                       |
| --------- | --------------------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| image     | `watermark`                 | Whether to add an "AI generated" watermark to the bottom-right corner of the output image.                                                                                                                        |
| image     | `outputFormat`              | Format of the generated image file. Supported by `seedream-5-0` and `dola-seedream-5-0-pro`; `seedream-4-5` / `seedream-4-0` always return `jpeg`.                                                                |
| image     | `size`                      | A resolution level (e.g. `1K`, `2K`, `3K`, `4K`) as an alternative to passing pixel dimensions via the top-level `size` parameter. When set, this overrides the top-level `size`. Available levels vary by model. |
| image     | `sequentialImageGeneration` | Set to `'auto'` to generate a batch of related images (e.g. storyboards or brand visuals). Defaults to `'disabled'` (single image).                                                                               |
| image     | `maxImages`                 | Maximum number of images to generate when `sequentialImageGeneration` is `'auto'`. The number of input reference images plus generated images must not exceed the model's limit.                                  |
| image     | `optimizePromptMode`        | Prompt optimization mode. `seedream-4-0` supports both `'standard'` and `'fast'`; other models support `'standard'` only.                                                                                         |
| video     | `watermark`                 | watermark                                                                                                                                                                                                         |
| video     | `generateAudio`             | generateAudio                                                                                                                                                                                                     |
| video     | `cameraFixed`               | cameraFixed                                                                                                                                                                                                       |
| video     | `returnLastFrame`           | returnLastFrame                                                                                                                                                                                                   |
| video     | `serviceTier`               | serviceTier                                                                                                                                                                                                       |
| video     | `draft`                     | draft                                                                                                                                                                                                             |
| video     | `omniReferenceTaskType`     | Task type for an omni reference request (`auto`, `reference`, `edit`, or `extend`). Seedance 2.5 and later only.                                                                                                  |
| video     | `outputFormat`              | Container format of the generated video (`mp4` or `mov`). Seedance 2.5 and later only.                                                                                                                            |
| video     | `lastFrameImage`            | lastFrameImage                                                                                                                                                                                                    |
| video     | `referenceImages`           | referenceImages                                                                                                                                                                                                   |
| video     | `referenceVideos`           | referenceVideos                                                                                                                                                                                                   |
| video     | `referenceAudio`            | referenceAudio                                                                                                                                                                                                    |
| video     | `pollIntervalMs`            | pollIntervalMs                                                                                                                                                                                                    |
| video     | `pollTimeoutMs`             | pollTimeoutMs                                                                                                                                                                                                     |

<!-- model-capabilities:bytedance-provider-options:end -->
