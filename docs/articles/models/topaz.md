# Topaz Labs

`TopazProvider` in the `Vercel.AI.Topaz` namespace creates the Topaz Labs models that this port implements. The API reference lists every option: [TopazProvider](/api/Vercel.AI.Topaz/TopazProvider/).

Topaz models enhance media you supply: they upscale, denoise, sharpen and restore an existing image or video. They do not generate media from a text prompt, so an input file is required.

Browse the upstream catalog of Topaz Labs models and their pricing on the [Vercel AI Gateway models page](https://vercel.com/ai-gateway/models).

## Models

| Kind | Factory method | Model ids in this port's tests and docs |
| --- | --- | --- |
| Image | `Image`, `ImageModel` | [`wonder-3.5`](https://vercel.com/ai-gateway/models/wonder-3.5) |
| Video | `Video`, `VideoModel` | [`proteus`](https://vercel.com/ai-gateway/models/proteus), [`starlight-precise-2.6`](https://vercel.com/ai-gateway/models/starlight-precise-2.6) |

A model id in the table is one that the tests or docs use. It is not the complete list of ids the provider accepts. Pass any id that the provider documents. An id that links to the Vercel AI Gateway catalog has a Gateway slug listed there.

## Example

Image model. The example reads an existing `input.png` image to enhance:

<!-- snippet: models-topaz-1 -->
<a id='snippet-models-topaz-1'></a>
```cs
var model = TopazProvider.Create().ImageModel("wonder-3.5");
var result = await GenerateImage.GenerateImageAsync(
    new GenerateImageRequest
    {
        Model = model,
        Prompt = new ImagePrompt(
            null,
            new object?[] { await File.ReadAllBytesAsync("input.png") }
        ),
        Size = "4096x4096",
    }
);

await File.WriteAllBytesAsync("image.png", result.Image.Data!);
```
<sup><a href='/examples/ProviderDocs/TopazDocs.cs#L18-L33' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-topaz-1' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

See the [Providers](providers.md) guide for authentication and provider options.

## Model capabilities

Use `TopazModelCapabilitiesLookup.Get(modelId)` from `Vercel.AI.Topaz` to look up a model's declared capabilities and provider options, grouped by endpoint. It makes no API request and needs no configuration. It returns `null` for a model id the catalog does not list.

```csharp
using Vercel.AI.Topaz;

var model = TopazModelCapabilitiesLookup.Get("wonder-3.5");
if (model is not null)
{
    foreach (var (endpoint, metadata) in model.Endpoints)
    {
        Console.WriteLine($"{endpoint}: {metadata.Operation}");
    }
}
```

### Image model capabilities

<!-- model-capabilities:topaz-image:start -->

| Model        | Image Input | Mask Input |
| ------------ | ----------- | ---------- |
| `wonder-3.5` | ✅           | ❌          |

<!-- model-capabilities:topaz-image:end -->

### Video model capabilities

<!-- model-capabilities:topaz-video:start -->

| Model                   | Video Input | Text Input | Audio Generation | Resolution | FPS |
| ----------------------- | ----------- | ---------- | ---------------- | ---------- | --- |
| `proteus`               | ✅           | ❌          | ❌                | ✅          | ✅   |
| `starlight-precise-2.6` | ✅           | ❌          | ❌                | ✅          | ✅   |

<!-- model-capabilities:topaz-video:end -->

### Provider option catalog

<!-- model-capabilities:topaz-provider-options:start -->

| Operation | Option                       | Description                                                                                                                                             |
| --------- | ---------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------- |
| image     | `enhancementStrength`        | How aggressively the model enhances the image. Defaults to `high`.                                                                                      |
| image     | `grain`                      | Whether to add grain to the output. Defaults to `false`.                                                                                                |
| image     | `grainDensity`               | Grain intensity, 0.0 to 1.0. Defaults to 0.5.                                                                                                           |
| image     | `grainModel`                 | Grain model. Defaults to `silver`.                                                                                                                      |
| image     | `grainSize`                  | Grain particle size, 1 to 5. Defaults to 1.                                                                                                             |
| image     | `grainStrength`              | Grain effect strength, 0.0 to 1.0. Defaults to 0.5.                                                                                                     |
| image     | `inputWidth`                 | Width of the input image in pixels. Topaz infers this from the upload when omitted.                                                                     |
| image     | `inputHeight`                | Height of the input image in pixels. Topaz infers this from the upload when omitted.                                                                    |
| image     | `outputWidth`                | Width of the output image in pixels, 1 to 32000. Takes precedence over the width derived from the `size` call option.                                   |
| image     | `outputHeight`               | Height of the output image in pixels, 1 to 32000. Takes precedence over the height derived from the `size` call option.                                 |
| image     | `outputFormat`               | Output image format. Defaults to the Topaz API default.                                                                                                 |
| image     | `cropToFill`                 | Whether to crop the output to fill the requested dimensions. Defaults to `false`.                                                                       |
| image     | `webhookUrl`                 | URL to receive job-status webhooks.                                                                                                                     |
| image     | `pollIntervalMillis`         | How often to poll the Topaz status endpoint, in milliseconds. Defaults to 2000.                                                                         |
| image     | `pollTimeoutMillis`          | How long to wait for the job to finish before failing, in milliseconds. Defaults to 600000 (10 minutes).                                                |
| video     | `source`                     | Input video metadata and container settings.                                                                                                            |
| video     | `output`                     | Output dimensions, encoding, container, frame rate, and audio transfer settings.                                                                        |
| video     | `additionalFilters`          | Extra `filters[]` entries to send alongside the model's own filter, e.g. a frame-interpolation filter. Each entry must include a `model` key.           |
| video     | `filter`                     | Escape hatch for filter settings this package does not model yet. Merged into the model's filter entry, taking precedence over the typed options below. |
| video     | `videoType`                  | Proteus: how the input frames are encoded.                                                                                                              |
| video     | `auto`                       | Proteus: parameter estimation mode.                                                                                                                     |
| video     | `fieldOrder`                 | Proteus: field order for interlaced input.                                                                                                              |
| video     | `focusFixLevel`              | Proteus: focus-fix strength.                                                                                                                            |
| video     | `compression`                | Proteus: compression artifact removal, -1 to 1.                                                                                                         |
| video     | `details`                    | Proteus: detail recovery, -1 to 1.                                                                                                                      |
| video     | `prenoise`                   | Proteus: pre-processing noise reduction, 0 to 0.1.                                                                                                      |
| video     | `noise`                      | Proteus: noise reduction, -1 to 1.                                                                                                                      |
| video     | `halo`                       | Proteus: halo suppression, -1 to 1.                                                                                                                     |
| video     | `preblur`                    | Proteus: pre-processing blur, -1 to 1.                                                                                                                  |
| video     | `blur`                       | Proteus: sharpening, -1 to 1.                                                                                                                           |
| video     | `grain`                      | Proteus: grain amount, 0 to 0.1.                                                                                                                        |
| video     | `grainSigma`                 | Proteus: grain sigma, 0 to 1.                                                                                                                           |
| video     | `grainSize`                  | Proteus: grain size, 0 to 5.                                                                                                                            |
| video     | `grainType`                  | Proteus: grain model.                                                                                                                                   |
| video     | `recoverOriginalDetailValue` | Proteus: original detail recovery, 0 to 1.                                                                                                              |
| video     | `sharpness`                  | Starlight: sharpening applied to the output, 1.0 to 5.0. Defaults to 5.0.                                                                               |
| video     | `videoBitDepth`              | Starlight: output bit depth.                                                                                                                            |
| video     | `videoCodec`                 | Starlight: output video codec.                                                                                                                          |
| video     | `videoProfile`               | Starlight: output chroma subsampling profile.                                                                                                           |
| video     | `watermark`                  | Starlight: whether to watermark the output. Defaults to `false`.                                                                                        |

<!-- model-capabilities:topaz-provider-options:end -->
