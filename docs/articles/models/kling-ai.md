# Kling AI

`KlingAIProvider` in the `Vercel.AI.KlingAI` namespace creates the Kling AI models that this port implements. The API reference lists every option: [KlingAIProvider](/api/Vercel.AI.KlingAI/KlingAIProvider/).

Browse the upstream catalog of Kling AI models and their pricing on the [Vercel AI Gateway models page](https://vercel.com/ai-gateway/models).

## Models

| Kind | Factory method | Model ids in this port's tests and docs |
| --- | --- | --- |
| Image | `ImageModel` | `kling-image-4.0` |
| Video | `VideoModel` | `kling-4.0`, `kling-4.0-flash`, `kling-4.5-preview`, [`kling-v3.0-t2v`](https://vercel.com/ai-gateway/models/kling-v3.0-t2v), [`kling-v3.0-i2v`](https://vercel.com/ai-gateway/models/kling-v3.0-i2v), [`kling-v3.0-motion-control`](https://vercel.com/ai-gateway/models/kling-v3.0-motion-control) |

A model id in the table is one that the tests or docs use. It is not the complete list of ids the provider accepts. Pass any id that the provider documents. An id that links to the Vercel AI Gateway catalog has a Gateway slug listed there.

## Example

Video model:

<!-- snippet: models-kling-ai-1 -->
<a id='snippet-models-kling-ai-1'></a>
```cs
var model = KlingAIProvider.Create().VideoModel("kling-v3.0-t2v");
var result = await GenerateVideo.GenerateVideoAsync(
    new GenerateVideoRequest
    {
        Model = model,
        Prompt = "A yorkie among dandelions at Crissy Field.",
    }
);

await File.WriteAllBytesAsync("video.mp4", result.Video.Data);
```
<sup><a href='/examples/ProviderDocs/KlingAiDocs.cs#L18-L29' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-kling-ai-1' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

Image model:

```csharp
var imageModel = KlingAIProvider.Create().ImageModel("kling-image-4.0");
var image = await GenerateImage.GenerateImageAsync(
    new GenerateImageRequest { Model = imageModel, Text = "A sunlit botanical greenhouse" }
);
```

See the [Providers](providers.md) guide for authentication and provider options.

## Model capabilities

Use `KlingAIModelCapabilitiesLookup.Get(modelId)` from `Vercel.AI.KlingAI` to look up a model's declared capabilities and provider options, grouped by endpoint. It makes no API request and needs no configuration. It returns `null` for a model id the catalog does not list.

```csharp
using Vercel.AI.KlingAI;

var model = KlingAIModelCapabilitiesLookup.Get("kling-v3.0-t2v");
if (model is not null)
{
    foreach (var (endpoint, metadata) in model.Endpoints)
    {
        Console.WriteLine($"{endpoint}: {metadata.Operation}");
    }
}
```

## Video Model Capabilities

### Kling 4.0+

<!-- model-capabilities:klingai-v4:start -->

| Model               | Description                                                                                                                                | Image Input | First Frame | Last Frame                                                              | Reference Images | Reference Video | Audio                                                                              | Aspect Ratio                                                                                                     | Resolution                           | Duration | FPS | Seed |
| ------------------- | ------------------------------------------------------------------------------------------------------------------------------------------ | ----------- | ----------- | ----------------------------------------------------------------------- | ---------------- | --------------- | ---------------------------------------------------------------------------------- | ---------------------------------------------------------------------------------------------------------------- | ------------------------------------ | -------- | --- | ---- |
| `kling-4.0`         | Kling 4.0 unified T2V, multi-keyframe I2V, and Omni multi-reference video (720p/1080p/4K, 3-30s, native audio)                             | ✅           | ✅           | ✅                                                                       | ✅                | ✅               | Conditional: Audio is always generated natively; disabling audio is not supported. | ✅                                                                                                                | ✅                                    | ✅        | ❌   | ❌    |
| `kling-4.0-flash`   | Kling 4.0 Flash fast T2V, first-frame I2V, and Omni multi-reference video (720p, 3-20s, native audio)                                      | ✅           | ✅           | ❌                                                                       | ✅                | ✅               | Conditional: Audio is always generated natively; disabling audio is not supported. | ✅                                                                                                                | Conditional: 720p only.              | ✅        | ❌   | ❌    |
| `kling-4.5-preview` | Kling 4.5 Preview T2V, first/last-frame I2V, and 480p-to-1080p Draft Mode (480p/1080p, 3-45s or prompt duration/30s default, native audio) | ✅           | ✅           | Conditional: Requires a first frame; last frame alone is not supported. | ❌                | ❌               | Conditional: Audio is always generated natively; disabling audio is not supported. | Conditional: Supported for text-to-video (including adaptive); image-to-video uses the first frame aspect ratio. | Conditional: 480p (draft) and 1080p. | ✅        | ❌   | ❌    |

<!-- model-capabilities:klingai-v4:end -->

### Text-to-Video

<!-- model-capabilities:klingai-t2v:start -->

| Model                   | Description                                           | Image Input | First Frame | Last Frame | Reference Images | Reference Video | Audio                                                     | Aspect Ratio | Resolution | Duration | FPS | Seed |
| ----------------------- | ----------------------------------------------------- | ----------- | ----------- | ---------- | ---------------- | --------------- | --------------------------------------------------------- | ------------ | ---------- | -------- | --- | ---- |
| `kling-v1-t2v`          | Original V1 model, supports camera control (std)      | ❌           | ❌           | ❌          | ❌                | ❌               | Conditional: Requires a sound-capable model and API mode. | ✅            | ❌          | ✅        | ❌   | ❌    |
| `kling-v1.6-t2v`        | V1.6 generation, std and pro                          | ❌           | ❌           | ❌          | ❌                | ❌               | Conditional: Requires a sound-capable model and API mode. | ✅            | ❌          | ✅        | ❌   | ❌    |
| `kling-v2-master-t2v`   | Master-quality generation                             | ❌           | ❌           | ❌          | ❌                | ❌               | Conditional: Requires a sound-capable model and API mode. | ✅            | ❌          | ✅        | ❌   | ❌    |
| `kling-v2.1-master-t2v` | High-quality generation, pro only                     | ❌           | ❌           | ❌          | ❌                | ❌               | Conditional: Requires a sound-capable model and API mode. | ✅            | ❌          | ✅        | ❌   | ❌    |
| `kling-v2.5-turbo-t2v`  | Optimized for speed, std and pro                      | ❌           | ❌           | ❌          | ❌                | ❌               | Conditional: Requires a sound-capable model and API mode. | ✅            | ❌          | ✅        | ❌   | ❌    |
| `kling-v2.6-t2v`        | V2.6, sound in pro mode                               | ❌           | ❌           | ❌          | ❌                | ❌               | Conditional: Requires a sound-capable model and API mode. | ✅            | ❌          | ✅        | ❌   | ❌    |
| `kling-v3.0-t2v`        | Latest v3.0, multi-shot, voice control, sound (3-15s) | ❌           | ❌           | ❌          | ❌                | ❌               | Conditional: Requires a sound-capable model and API mode. | ✅            | ❌          | ✅        | ❌   | ❌    |

<!-- model-capabilities:klingai-t2v:end -->

### Image-to-Video

<!-- model-capabilities:klingai-i2v:start -->

| Model                   | Description                                                   | Image Input | First Frame | Last Frame                                                     | Reference Images | Reference Video | Audio                                                     | Aspect Ratio                                              | Resolution | Duration | FPS | Seed |
| ----------------------- | ------------------------------------------------------------- | ----------- | ----------- | -------------------------------------------------------------- | ---------------- | --------------- | --------------------------------------------------------- | --------------------------------------------------------- | ---------- | -------- | --- | ---- |
| `kling-v1-i2v`          | Original V1 model, end-frame and motion brush in std/pro      | ✅           | ✅           | Conditional: Requires an end-frame-capable model and API mode. | ✅                | ❌               | Conditional: Requires a sound-capable model and API mode. | Conditional: Supported for multi-image-to-video requests. | ❌          | ✅        | ❌   | ❌    |
| `kling-v1.5-i2v`        | V1.5 generation, end-frame and motion brush in pro            | ✅           | ✅           | Conditional: Requires an end-frame-capable model and API mode. | ✅                | ❌               | Conditional: Requires a sound-capable model and API mode. | Conditional: Supported for multi-image-to-video requests. | ❌          | ✅        | ❌   | ❌    |
| `kling-v1.6-i2v`        | V1.6 generation, end-frame in pro                             | ✅           | ✅           | Conditional: Requires an end-frame-capable model and API mode. | ✅                | ❌               | Conditional: Requires a sound-capable model and API mode. | Conditional: Supported for multi-image-to-video requests. | ❌          | ✅        | ❌   | ❌    |
| `kling-v2-master-i2v`   | Master-quality generation                                     | ✅           | ✅           | Conditional: Requires an end-frame-capable model and API mode. | ✅                | ❌               | Conditional: Requires a sound-capable model and API mode. | Conditional: Supported for multi-image-to-video requests. | ❌          | ✅        | ❌   | ❌    |
| `kling-v2.1-i2v`        | V2.1 generation, end-frame in pro                             | ✅           | ✅           | Conditional: Requires an end-frame-capable model and API mode. | ✅                | ❌               | Conditional: Requires a sound-capable model and API mode. | Conditional: Supported for multi-image-to-video requests. | ❌          | ✅        | ❌   | ❌    |
| `kling-v2.1-master-i2v` | High-quality generation, pro only                             | ✅           | ✅           | Conditional: Requires an end-frame-capable model and API mode. | ✅                | ❌               | Conditional: Requires a sound-capable model and API mode. | Conditional: Supported for multi-image-to-video requests. | ❌          | ✅        | ❌   | ❌    |
| `kling-v2.5-turbo-i2v`  | Optimized for speed, end-frame in pro                         | ✅           | ✅           | Conditional: Requires an end-frame-capable model and API mode. | ✅                | ❌               | Conditional: Requires a sound-capable model and API mode. | Conditional: Supported for multi-image-to-video requests. | ❌          | ✅        | ❌   | ❌    |
| `kling-v2.6-i2v`        | V2.6, sound and end-frame in pro mode                         | ✅           | ✅           | Conditional: Requires an end-frame-capable model and API mode. | ✅                | ❌               | Conditional: Requires a sound-capable model and API mode. | Conditional: Supported for multi-image-to-video requests. | ❌          | ✅        | ❌   | ❌    |
| `kling-v3.0-i2v`        | Latest v3.0, multi-shot, element/voice control, sound (3-15s) | ✅           | ✅           | Conditional: Requires an end-frame-capable model and API mode. | ✅                | ❌               | Conditional: Requires a sound-capable model and API mode. | Conditional: Supported for multi-image-to-video requests. | ❌          | ✅        | ❌   | ❌    |

<!-- model-capabilities:klingai-i2v:end -->

### Motion Control

<!-- model-capabilities:klingai-motion-control:start -->

| Model                       | Description                                                  | Image Input | First Frame | Last Frame | Reference Images | Reference Video | Audio | Aspect Ratio | Resolution | Duration | FPS | Seed |
| --------------------------- | ------------------------------------------------------------ | ----------- | ----------- | ---------- | ---------------- | --------------- | ----- | ------------ | ---------- | -------- | --- | ---- |
| `kling-v2.6-motion-control` | Transfers motion from a reference video to a character image | ✅           | ❌           | ❌          | ❌                | ❌               | ❌     | ❌            | ❌          | ❌        | ❌   | ❌    |
| `kling-v3.0-motion-control` | Latest v3.0, enhanced facial consistency via element binding | ✅           | ❌           | ❌          | ❌                | ❌               | ❌     | ❌            | ❌          | ❌        | ❌   | ❌    |

<!-- model-capabilities:klingai-motion-control:end -->

## Image Model Capabilities

<!-- model-capabilities:klingai-image:start -->

| Model             | Image Editing | Mask Input | Sizes                                                                                                  | Max Images Per Call |
| ----------------- | ------------- | ---------- | ------------------------------------------------------------------------------------------------------ | ------------------- |
| `kling-image-4.0` | ✅             | ❌          | 2K, 4K, and 8K resolution tiers with aspect ratios 16:9, 9:16, 1:1, 4:3, 3:4, 3:2, 2:3, 21:9, or auto. | 9                   |

<!-- model-capabilities:klingai-image:end -->

## Provider options

Assign a typed options class to `ProviderOptions` as it is. Each class throws `InvalidArgumentException` for a value Kling AI does not accept.

`KlingAIVideoModelOptions` holds the video options: `Mode`, `Sound`, `ShotType`, `CharacterOrientation`, `KeepOriginalSound`, `NegativePrompt`, `CfgScale`, `CameraControl` (`KlingAICameraControl`), `ImageTail`, `StaticMask`, `DynamicMasks` (`KlingAIDynamicMask`), `MultiShot`, `MultiPrompt` (`KlingAIMultiPromptItem`), `ElementList` (`KlingAIElementListItem`), `VoiceList` (`KlingAIVoiceListItem`), `VideoUrl`, `WatermarkEnabled`, `PollIntervalMs` and `PollTimeoutMs`. The Kling 4.x options are `Resolution`, `AspectRatio`, `Audio`, `Endpoint`, `PromptMode`, `DraftId`, `ReferenceVideoType`, `Contents` (`KlingAIV4VideoContent`), `Elements` (`KlingAIElement`), `CallbackUrl` and `ExternalTaskId`.

```cs
var result = await GenerateVideo.GenerateVideoAsync(
    new GenerateVideoRequest
    {
        Model = KlingAIProvider.Create().VideoModel("kling-v3.0-t2v"),
        Prompt = "A cat walks through a rainy street.",
        ProviderOptions = new KlingAIVideoModelOptions
        {
            Mode = KlingAIVideoMode.Pro,
            MultiShot = true,
            ShotType = KlingAIShotType.Customize,
            MultiPrompt =
            [
                new KlingAIMultiPromptItem { Index = 1, Prompt = "The cat looks up.", Duration = "3" },
                new KlingAIMultiPromptItem { Index = 2, Prompt = "The cat runs off.", Duration = "3" },
            ],
        },
    }
);
```

`KlingAIImageModelOptions` holds the image options: `Resolution`, `AspectRatio`, `ResultType`, `SeriesAmount` (`KlingAISeriesAmount.Auto` or a number from 2 to 10), `Elements` (`KlingAIElement`), `FileIds`, `WatermarkEnabled`, `ExternalTaskId`, `CallbackUrl`, `PollIntervalMs` and `PollTimeoutMs`:

```cs
ProviderOptions = new KlingAIImageModelOptions
{
    Resolution = KlingAIImageResolution.K4,
    ResultType = KlingAIImageResultType.Series,
    SeriesAmount = 4,
},
```

## Provider Option Reference

The following option definitions are generated from the provider catalog.

<!-- model-capabilities:klingai-provider-options:start -->

| Operation | Option                 | Description                                                                                                                                                                                                                                                                                                                      |
| --------- | ---------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| image     | `resolution`           | Output image resolution tier (`'2k'`, `'4k'`, or `'8k'`). Defaults to `'2k'`.                                                                                                                                                                                                                                                    |
| image     | `aspectRatio`          | Aspect ratio of the generated images. Overrides the top-level `aspectRatio` option and additionally supports `'auto'`.                                                                                                                                                                                                           |
| image     | `resultType`           | Output generation mode: `'single'` for independent images controlled by `n` (1-9), or `'series'` for a coordinated series controlled by `seriesAmount`.                                                                                                                                                                          |
| image     | `seriesAmount`         | Number of images to generate in `'series'` mode (integer 2-10 or `'auto'`). Only applies when `resultType` is `'series'`.                                                                                                                                                                                                        |
| image     | `elements`             | Multi-image reference elements to include alongside reference images, referenced via `@id` in the prompt. Combined images and elements must not exceed 10.                                                                                                                                                                       |
| image     | `fileIds`              | Custom reference IDs corresponding by index to the top-level `files` array, used to reference images via `@id` in the prompt. Defaults to `'image_1'`, `'image_2'`, etc.                                                                                                                                                         |
| image     | `watermarkEnabled`     | Whether to generate watermarked results simultaneously.                                                                                                                                                                                                                                                                          |
| image     | `externalTaskId`       | User-defined external task ID.                                                                                                                                                                                                                                                                                                   |
| image     | `callbackUrl`          | Callback URL for asynchronous task status notifications.                                                                                                                                                                                                                                                                         |
| image     | `pollIntervalMs`       | Polling interval in milliseconds for checking task status. Default: 2000 (2 seconds).                                                                                                                                                                                                                                            |
| image     | `pollTimeoutMs`        | Maximum time in milliseconds to wait for image generation. Default: 300000 (5 minutes).                                                                                                                                                                                                                                          |
| video     | `mode`                 | Video generation mode (Kling v1-v3). - `'std'`: Standard mode — cost-effective. - `'pro'`: Professional mode — higher quality but longer generation time.                                                                                                                                                                        |
| video     | `pollIntervalMs`       | Polling interval in milliseconds for checking task status. Default: 5000 (5 seconds).                                                                                                                                                                                                                                            |
| video     | `pollTimeoutMs`        | Maximum time in milliseconds to wait for video generation. Default: 600000 (10 minutes).                                                                                                                                                                                                                                         |
| video     | `negativePrompt`       | Negative text prompt to specify what to avoid (Kling v1-v3). Cannot exceed 2500 characters.                                                                                                                                                                                                                                      |
| video     | `sound`                | Whether to generate sound simultaneously when generating videos (Kling v2.6-v3.0). Requires `mode: 'pro'`.                                                                                                                                                                                                                       |
| video     | `cfgScale`             | Flexibility in video generation (Kling v1.x). The higher the value, the lower the model's flexibility, and the stronger the relevance to the user's prompt. Value range: [0, 1].                                                                                                                                                 |
| video     | `cameraControl`        | Camera movement control (Kling v1-v3). If not specified, the model will intelligently match based on the input text/images.                                                                                                                                                                                                      |
| video     | `imageTail`            | End frame image for I2V start+end frame control. Supports image URL or raw base64-encoded image data. Requires `mode: 'pro'` for most legacy models.                                                                                                                                                                             |
| video     | `staticMask`           | Static brush mask image for I2V motion brush (Kling v1-v3). Supports image URL or raw base64-encoded image data.                                                                                                                                                                                                                 |
| video     | `dynamicMasks`         | Dynamic brush configurations for I2V motion brush (Kling v1-v3). Up to 6 groups, each with a mask and motion trajectories.                                                                                                                                                                                                       |
| video     | `multiShot`            | Enable multi-shot video generation (Kling v3.0). When true, the video is split into up to 6 storyboard shots with individual prompts and durations. When multiShot is true with shotType 'customize', multiPrompt is required. When multiShot is true, the main prompt parameter is ignored by the API.                          |
| video     | `shotType`             | Storyboard method for multi-shot video generation (Kling v3.0). Required when multiShot is true. - `'customize'`: User-defined shots via multiPrompt. - `'intelligence'`: Model auto-segments based on the main prompt.                                                                                                          |
| video     | `multiPrompt`          | Per-shot details for multi-shot video generation (Kling v3.0). Required when multiShot is true and shotType is 'customize'. Up to 6 shots. Each shot has an index, prompt (max 512 chars), and duration in seconds. Shot durations must sum to the total duration.                                                               |
| video     | `elementList`          | Reference elements for element control (Kling v3.0). Supports video character elements and multi-image elements.                                                                                                                                                                                                                 |
| video     | `voiceList`            | Voice references for voice control (Kling v3.0). Up to 2 voice references. Referenced via `<<<voice_1>>>` template syntax in the prompt.                                                                                                                                                                                         |
| video     | `watermarkEnabled`     | Whether to generate watermarked results simultaneously.                                                                                                                                                                                                                                                                          |
| video     | `videoUrl`             | URL of the reference video for motion control (Kling v2.6-v3.0). Supports .mp4/.mov, max 100MB, side lengths 340px-3850px, duration 3-30 seconds.                                                                                                                                                                                |
| video     | `characterOrientation` | Orientation of the characters in the generated video for motion control (Kling v2.6-v3.0). - `'image'`: Same orientation as the person in the image. - `'video'`: Same orientation as the person in the video.                                                                                                                   |
| video     | `keepOriginalSound`    | Whether to keep the original sound of the reference video for motion control (Kling v2.6-v3.0). Default: `'yes'`.                                                                                                                                                                                                                |
| video     | `resolution`           | Output video resolution tier for Kling 4.0+ models (`'720p'`, `'1080p'`, or `'4k'` on `kling-4.0`; `'720p'` on `kling-4.0-flash`; `'480p'` or `'1080p'` on `kling-4.5-preview`; `'1080p'` only on `/draft-to-video` — any other resolution emits an unsupported warning and omits `settings`). Overrides top-level `resolution`. |
| video     | `aspectRatio`          | Aspect ratio of the generated video for Kling 4.0+ models (`'21:9'`, `'16:9'`, `'9:16'`, `'1:1'`, `'4:3'`, `'3:4'`, or `'adaptive'`). Overrides top-level `aspectRatio`.                                                                                                                                                         |
| video     | `audio`                | Audio handling mode for Kling 4.0+ Omni video generation (`'native'` or `'original'`). Defaults to `'native'`.                                                                                                                                                                                                                   |
| video     | `endpoint`             | Explicit endpoint selection for Kling 4.0+ video models (`'text-to-video'`, `'image-to-video'`, `'omni-video'` on Kling 4.0, or `'draft-to-video'` on `kling-4.5-preview`). Auto-selected from inputs when omitted.                                                                                                              |
| video     | `promptMode`           | Prompt interpretation mode for `kling-4.5-preview` text-to-video and image-to-video (`'director'` or `'precision'`). `'precision'` requires Kling enterprise allowlisting and returns an error otherwise.                                                                                                                        |
| video     | `draftId`              | Draft video output ID (`outputs[].id`) from a succeeded 480p draft task on `kling-4.5-preview`, used to render the final 1080p video via `/draft-to-video`. Only `'1080p'` resolution is accepted; any other resolution emits an unsupported warning and omits `settings`.                                                       |
| video     | `referenceVideoType`   | Role for video files passed via `inputReferences` on Kling 4.0+ models (`'feature'` for `feature_video`, `'base'` for `base_video`). Defaults to `'feature'`.                                                                                                                                                                    |
| video     | `contents`             | Explicit structured `contents` array for Kling 4.0+ image-to-video and Omni requests (supports `middle_frame`, custom `@id` names, and mixed media). Overrides top-level media inputs.                                                                                                                                           |
| video     | `elements`             | Reference elements for Kling 4.0+ Omni video generation, referenced via `@id` in the prompt.                                                                                                                                                                                                                                     |
| video     | `callbackUrl`          | Callback URL for asynchronous Kling 4.0+ video task status notifications. Overrides top-level `webhookUrl` when both are provided.                                                                                                                                                                                               |
| video     | `externalTaskId`       | User-defined external task ID for Kling 4.0+ video tasks.                                                                                                                                                                                                                                                                        |

<!-- model-capabilities:klingai-provider-options:end -->
