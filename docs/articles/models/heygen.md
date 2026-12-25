# HeyGen

`HeyGenProvider` in the `Vercel.AI.HeyGen` namespace creates the HeyGen models that this port implements. The API reference lists every option: [HeyGenProvider](/api/Vercel.AI.HeyGen/HeyGenProvider/).

Browse the upstream catalog of HeyGen models and their pricing on the [Vercel AI Gateway models page](https://vercel.com/ai-gateway/models).

## Models

| Kind | Factory method | Model ids in this port's tests and docs |
| --- | --- | --- |
| Video | `Video`, `VideoModel` | [`heygen-video-1`](https://vercel.com/ai-gateway/models/heygen-video-1) |
| Decision | `DecisionModel` | [`heygen-decision-1`](https://vercel.com/ai-gateway/models/heygen-decision-1), [`heygen-decision-1-turbo`](https://vercel.com/ai-gateway/models/heygen-decision-1-turbo) |

A model id in the table is one that the tests or docs use. It is not the complete list of ids the provider accepts. Pass any id that the provider documents. An id that links to the Vercel AI Gateway catalog has a Gateway slug listed there.

## Example

Video model:

<!-- snippet: models-heygen-1 -->
<a id='snippet-models-heygen-1'></a>
```cs
var model = HeyGenProvider.Create().Video("heygen-video-1");
var result = await GenerateVideo.GenerateVideoAsync(
    new GenerateVideoRequest
    {
        Model = model,
        Prompt = "A yorkie among dandelions at Crissy Field.",
    }
);

await File.WriteAllBytesAsync("video.mp4", result.Video.Data);
```
<sup><a href='/examples/ProviderDocs/HeygenDocs.cs#L18-L29' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-heygen-1' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

See the [Providers](providers.md) guide for authentication and provider options.

## Provider options

Assign `HeyGenVideoModelOptions` to `ProviderOptions` as it is. It throws `InvalidArgumentException` for a value HeyGen does not accept. It has `Mode` (`HeyGenVideoMode`), `Resolution` (`HeyGenVideoResolution`), `PromptEnhancement` (`HeyGenPromptEnhancement`), `Image`, `ReferenceImages` (up to 9), `ReferenceVideos` (up to 3) and `ReferenceAudio` (up to 3). Create an asset with `HeyGenVideoAsset.FromUrl`, `FromAssetId` or `FromBase64`:

```cs
ProviderOptions = new HeyGenVideoModelOptions
{
    Resolution = HeyGenVideoResolution.P768,
    PromptEnhancement = HeyGenPromptEnhancement.Quality,
},
```

## Model capabilities

Use `HeyGenModelCapabilitiesLookup.Get(modelId)` from `Vercel.AI.HeyGen` to look up a model's declared capabilities and provider options, grouped by endpoint. It makes no API request and needs no configuration. It returns `null` for a model id the catalog does not list.

For the request limits of a decision model, such as `SupportedQuestionTypes`, `MaxQuestions` and `MaxVideos`, cast the decision section: `(HeyGenDecisionCapabilities)model.Endpoints["decision"].Capabilities.Decision!`.

```csharp
using Vercel.AI.HeyGen;

var model = HeyGenModelCapabilitiesLookup.Get("heygen-video-1");
foreach (var (endpoint, metadata) in model?.Endpoints ?? [])
{
    Console.WriteLine($"{endpoint}: {metadata.Operation}");
}
```

### Decision model capabilities

<!-- model-capabilities:heygen-decision:start -->

| Model                     | Boolean | Choice | Score | Box | Image Input | Reasoning | Max Output Tokens |
| ------------------------- | ------- | ------ | ----- | --- | ----------- | --------- | ----------------- |
| `heygen-decision-1`       | ✅       | ✅      | ✅     | ❌   | ✅           | ❌         | ❌                 |
| `heygen-decision-1-turbo` | ✅       | ✅      | ✅     | ❌   | ✅           | ❌         | ❌                 |

<!-- model-capabilities:heygen-decision:end -->

### Video model capabilities

<!-- model-capabilities:heygen-video:start -->

| Model            | Image Input | First Frame | Last Frame | Reference Images | Reference Video | Audio                                                                | Aspect Ratio                                            | Resolution                                              | Duration | FPS                           | Seed |
| ---------------- | ----------- | ----------- | ---------- | ---------------- | --------------- | -------------------------------------------------------------------- | ------------------------------------------------------- | ------------------------------------------------------- | -------- | ----------------------------- | ---- |
| `heygen-video-1` | ✅           | ✅           | ❌          | ✅                | ✅               | Conditional: Audio is always generated; disabling it is unsupported. | Conditional: Supported outside reference-to-video mode. | Conditional: Supported outside reference-to-video mode. | ✅        | Conditional: Fixed at 24 fps. | ✅    |

<!-- model-capabilities:heygen-video:end -->

## Provider option reference

<!-- model-capabilities:heygen-provider-options:start -->

| Operation | Option              | Description                                                                                |
| --------- | ------------------- | ------------------------------------------------------------------------------------------ |
| video     | `mode`              | Inferred from the supplied image and references when omitted.                              |
| video     | `resolution`        | Output size class. Takes precedence over the standard resolution option.                   |
| video     | `promptEnhancement` | Defaults to quality. Use disabled to preserve the original prompt.                         |
| video     | `image`             | First frame, including an existing HeyGen asset. Cannot be combined with a standard image. |
| video     | `referenceImages`   | Additional references, appended after standard inputReferences of the same kind.           |
| video     | `referenceVideos`   | referenceVideos                                                                            |
| video     | `referenceAudio`    | referenceAudio                                                                             |

<!-- model-capabilities:heygen-provider-options:end -->
