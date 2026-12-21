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

### Kling 4.0+ and Kling Image 4.0

| Model | Description | Image input | First frame | Last frame | Reference images | Reference video | Resolution | Duration |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| `kling-4.0` | Unified T2V, multi-keyframe I2V, and Omni multi-reference video (720p/1080p/4K, 3-30s, native audio) | Yes | Yes | Yes | Yes | Yes | Yes | Yes |
| `kling-4.0-flash` | Fast T2V, first-frame I2V, and Omni multi-reference video (720p, 3-20s, native audio) | Yes | Yes | No | Yes | Yes | 720p only | Yes |
| `kling-4.5-preview` | T2V, first/last-frame I2V, and 480p-to-1080p Draft Mode (480p/1080p, 3-45s or prompt duration/30s default, native audio) | Yes | Yes | First frame required | No | No | 480p / 1080p | Yes |

| Model | Image editing | Mask input | Sizes | Max images per call |
| --- | --- | --- | --- | --- |
| `kling-image-4.0` | Yes | No | 2K, 4K, and 8K resolution tiers with aspect ratios 16:9, 9:16, 1:1, 4:3, 3:4, 3:2, 2:3, 21:9, or auto. | 9 |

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
