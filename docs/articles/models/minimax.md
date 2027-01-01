# MiniMax

`MiniMaxProvider` in the `Vercel.AI.MiniMax` namespace creates the MiniMax models that this port implements. The API reference lists every option: [MiniMaxProvider](/api/Vercel.AI.MiniMax/MiniMaxProvider/).

Browse the upstream catalog of MiniMax models and their pricing on the [Vercel AI Gateway models page](https://vercel.com/ai-gateway/models).

## Models

| Kind | Factory method | Model ids in this port's tests and docs |
| --- | --- | --- |
| Language | `Chat`, `LanguageModel` | [`minimax-m3.1-flash`](https://vercel.com/ai-gateway/models/minimax-m3.1-flash), [`minimax-m3`](https://vercel.com/ai-gateway/models/minimax-m3), [`MiniMax-M3.1-Flash`](https://vercel.com/ai-gateway/models/minimax-m3.1-flash), [`minimax-m2.1`](https://vercel.com/ai-gateway/models/minimax-m2.1) |
| Image | `Image`, `ImageModel` | [`MiniMax-H3-Image`](https://vercel.com/ai-gateway/models/minimax-h3-image), [`MiniMax-H3-Image-Highspeed`](https://vercel.com/ai-gateway/models/minimax-h3-image-highspeed) |
| Video | `Video`, `VideoModel` | [`MiniMax-H3`](https://vercel.com/ai-gateway/models/minimax-h3) |

A model id in the table is one that the tests or docs use. It is not the complete list of ids the provider accepts. Pass any id that the provider documents. An id that links to the Vercel AI Gateway catalog has a Gateway slug listed there.

## Example

Language model:

<!-- snippet: models-minimax-1 -->
<a id='snippet-models-minimax-1'></a>
```cs
var model = MiniMaxProvider.Create().Chat("minimax-m3.1-flash");
var result = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = model,
        Prompt = "Invent a new holiday and describe its traditions.",
    }
);

Console.WriteLine(result.Text);
```
<sup><a href='/examples/ProviderDocs/MinimaxDocs.cs#L18-L29' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-minimax-1' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

## Request headers

Chat models take `MiniMaxOptions.Headers` with the same rules as the [Anthropic request headers](anthropic.md#request-headers). A configured `x-api-key` replaces the one from the API key, and `ai-sdk-minimax/<version>` is appended to a configured `user-agent`.

## Typed provider options

Build the `minimax` provider options with the typed classes in `Vercel.AI.MiniMax`. Each has `ToProviderOptions()`, which validates the values and returns a dictionary for `LanguageModelCallOptions.ProviderOptions`:

- `MiniMaxLanguageModelOptions`: `Effort` (`MiniMaxEffort`), `ServiceTier` (`MiniMaxServiceTier`), and `Thinking.Type` (`MiniMaxThinkingType`).
- `MiniMaxCacheControlOptions`: `CacheControl` marks a stable prompt prefix for caching on M3.1 and later models.
- `MiniMaxImagePartOptions`: `Detail` (`MiniMaxImageDetail`) for an image file part.
- `MiniMaxVideoPartOptions`: `Fps`, from 0.2 to 5, for a video file part.

See the [Providers](providers.md) guide for authentication and provider options.

## Model capabilities

Use `MiniMaxModelCapabilitiesLookup.Get(modelId)` from `Vercel.AI.MiniMax` to look up a model's declared capabilities and provider options, grouped by endpoint. It makes no API request and needs no configuration. It returns `null` for a model id the catalog does not list.

```csharp
using Vercel.AI.MiniMax;

var model = MiniMaxModelCapabilitiesLookup.Get("minimax-m3.1-flash");
foreach (var (endpoint, metadata) in model?.Endpoints ?? [])
{
    Console.WriteLine($"{endpoint}: {metadata.Operation}");
}
```

Language, image and video models are in the catalog. Language models report their endpoint as `chat`.

<!-- model-capabilities:minimax-language:start -->

| Model                    | Image Input | Object Generation | Tool Usage | Tool Streaming |
| ------------------------ | ----------- | ----------------- | ---------- | -------------- |
| `minimax-m3.1-flash`     | ✅           | ✅                 | ✅          | ✅              |
| `minimax-m3`             | ❌           | ✅                 | ✅          | ✅              |
| `minimax-m2.7`           | ❌           | ✅                 | ✅          | ✅              |
| `minimax-m2.7-highspeed` | ❌           | ✅                 | ✅          | ✅              |
| `minimax-m2.5`           | ❌           | ✅                 | ✅          | ✅              |
| `minimax-m2.5-highspeed` | ❌           | ✅                 | ✅          | ✅              |
| `minimax-m2.1`           | ❌           | ✅                 | ✅          | ✅              |
| `minimax-m2.1-highspeed` | ❌           | ✅                 | ✅          | ✅              |
| `minimax-m2`             | ❌           | ✅                 | ✅          | ✅              |

<!-- model-capabilities:minimax-language:end -->

See the [MiniMax docs](https://platform.minimax.io/docs) for a full list of available models. You can also pass any available provider model ID as a string.

## Video Model Capabilities

<!-- model-capabilities:minimax-video:start -->

| Model            | Image Input | First Frame | Last Frame                                   | Reference Images | Reference Video | Audio | Aspect Ratio                               | Resolution | Duration | FPS | Seed |
| ---------------- | ----------- | ----------- | -------------------------------------------- | ---------------- | --------------- | ----- | ------------------------------------------ | ---------- | -------- | --- | ---- |
| `MiniMax-H3`     | ✅           | ✅           | Conditional: A first frame is also supplied. | ✅                | ✅               | ❌     | Conditional: No frame images are supplied. | ✅          | ✅        | ❌   | ❌    |
| `MiniMax-H3-Max` | ✅           | ✅           | Conditional: A first frame is also supplied. | ❌                | ❌               | ❌     | Conditional: No frame images are supplied. | ✅          | ✅        | ❌   | ❌    |

<!-- model-capabilities:minimax-video:end -->

## Provider Option Reference

The following option definitions are generated from the provider catalog.

<!-- model-capabilities:minimax-provider-options:start -->

| Operation | Option                  | Description                                                                                                                                                             |
| --------- | ----------------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| image     | `area`                  | Output area: 1K, 2K, or 4K. Use without a pixel size.                                                                                                                   |
| image     | `disablePromptEnhanced` | Disable prompt enhancement for text-to-image requests.                                                                                                                  |
| image     | `outputCompression`     | JPEG or WebP compression quality, from 0 to 100.                                                                                                                        |
| image     | `outputFormat`          | Output format: JPEG, PNG, or WebP.                                                                                                                                      |
| language  | `effort`                | Reasoning effort for MiniMax M3.1 and later models. Higher levels can use more reasoning tokens and increase latency. Defaults to the server's setting.                 |
| language  | `serviceTier`           | Request admission tier (`standard` or `priority`), sent as `service_tier`. Priority admission is billed at 1.5x the standard price. Omit to use the API's default tier. |
| language  | `thinking`              | thinking                                                                                                                                                                |
| video     | `resolution`            | Output resolution.                                                                                                                                                      |
| video     | `ratio`                 | Aspect ratio of the generated video. Overrides the top-level `aspectRatio`.                                                                                             |
| video     | `referenceAudioUrls`    | Reference audio URLs for reference-to-video generation.                                                                                                                 |
| video     | `aigcWatermark`         | Whether to embed an AIGC watermark in the output. Defaults to `false`.                                                                                                  |
| video     | `pollIntervalMs`        | Interval in milliseconds between task status polls. Default: 10000.                                                                                                     |
| video     | `pollTimeoutMs`         | Maximum time in milliseconds to poll before timing out. Default: 600000.                                                                                                |

<!-- model-capabilities:minimax-provider-options:end -->
