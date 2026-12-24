# Replicate

`ReplicateProvider` in the `Vercel.AI.Replicate` namespace creates the Replicate models that this port implements. The API reference lists every option: [ReplicateProvider](/api/Vercel.AI.Replicate/ReplicateProvider/).

Browse the upstream catalog of Replicate models and their pricing on the [Vercel AI Gateway models page](https://vercel.com/ai-gateway/models).

## Models

| Kind | Factory method | Model ids in this port's tests and docs |
| --- | --- | --- |
| Image | `ImageModel` | `black-forest-labs/flux-schnell` |

A model id in the table is one that the tests or docs use. It is not the complete list of ids the provider accepts. Pass any id that the provider documents.

## Example

Image model:

<!-- snippet: models-replicate-1 -->
<a id='snippet-models-replicate-1'></a>
```cs
var model = ReplicateProvider.Create().ImageModel("black-forest-labs/flux-schnell");
var result = await GenerateImage.GenerateImageAsync(
    new GenerateImageRequest { Model = model, Text = "A red apple sticker" }
);

await File.WriteAllBytesAsync("image.png", result.Image.Data!);
```
<sup><a href='/examples/ProviderDocs/ReplicateDocs.cs#L18-L25' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-replicate-1' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

See the [Providers](providers.md) guide for authentication and provider options.

## Model capabilities

Use `ReplicateModelCapabilitiesLookup.Get(modelId)` from `Vercel.AI.Replicate` to look up a model's declared capabilities and provider options, grouped by endpoint. It makes no API request and needs no configuration. It returns `null` for a model id the catalog does not list.

```csharp
using Vercel.AI.Replicate;

var model = ReplicateModelCapabilitiesLookup.Get("black-forest-labs/flux-2-pro");
if (model is not null)
{
    foreach (var (endpoint, metadata) in model.Endpoints)
    {
        Console.WriteLine($"{endpoint}: {metadata.Operation}");
    }
}
```

## Image Model Capabilities

<!-- model-capabilities:replicate-image:start -->

| Model                             | Sizes                                                             | Image Editing | Mask Input | Max Images Per Call |
| --------------------------------- | ----------------------------------------------------------------- | ------------- | ---------- | ------------------- |
| `black-forest-labs/flux-fill-pro` | Accepted size or aspect ratio depends on the model and operation. | ✅             | ✅          | 1                   |
| `black-forest-labs/flux-fill-dev` | Accepted size or aspect ratio depends on the model and operation. | ✅             | ✅          | 1                   |
| `black-forest-labs/flux-2-pro`    | Accepted size or aspect ratio depends on the model and operation. | ✅             | ❌          | 8                   |
| `black-forest-labs/flux-2-dev`    | Accepted size or aspect ratio depends on the model and operation. | ✅             | ❌          | 8                   |

<!-- model-capabilities:replicate-image:end -->

## Video Model Capabilities

<!-- model-capabilities:replicate-video:start -->

| Model                                                                                                  | Image Input                                   | First Frame | Last Frame | Reference Images | Reference Video | Audio | Aspect Ratio                                  | Resolution                                    | Duration                                      | FPS                                           | Seed                                          |
| ------------------------------------------------------------------------------------------------------ | --------------------------------------------- | ----------- | ---------- | ---------------- | --------------- | ----- | --------------------------------------------- | --------------------------------------------- | --------------------------------------------- | --------------------------------------------- | --------------------------------------------- |
| `minimax/video-01`                                                                                     | Conditional: Supported by the selected model. | ❌           | ❌          | ❌                | ❌               | ❌     | Conditional: Supported by the selected model. | Conditional: Supported by the selected model. | Conditional: Supported by the selected model. | Conditional: Supported by the selected model. | Conditional: Supported by the selected model. |
| `minimax/video-01:6c1e4171-288a-4ca2-a738-894f0e87699d`                                                | Conditional: Supported by the selected model. | ❌           | ❌          | ❌                | ❌               | ❌     | Conditional: Supported by the selected model. | Conditional: Supported by the selected model. | Conditional: Supported by the selected model. | Conditional: Supported by the selected model. | Conditional: Supported by the selected model. |
| `stability-ai/stable-video-diffusion:3f0457e4619daac51203dedb472816fd4af51f3149fa7a9e0b5ffcf1b8172438` | Conditional: Supported by the selected model. | ❌           | ❌          | ❌                | ❌               | ❌     | Conditional: Supported by the selected model. | Conditional: Supported by the selected model. | Conditional: Supported by the selected model. | Conditional: Supported by the selected model. | Conditional: Supported by the selected model. |

<!-- model-capabilities:replicate-video:end -->

## Provider Option Reference

The following option definitions are generated from the provider catalog.

<!-- model-capabilities:replicate-provider-options:start -->

| Operation | Option                 | Description                                                                                                                                                                                                                                                                                |
| --------- | ---------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| image     | `maxWaitTimeInSeconds` | Maximum time in seconds to wait for the prediction to complete in sync mode. By default, Replicate uses sync mode with a 60-second timeout. - When not specified: Uses default 60-second sync wait (`prefer: wait`) - When set to a positive number: Uses that duration (`prefer: wait=N`) |
| image     | `pollIntervalMillis`   | Interval in milliseconds between polling attempts when the prediction does not complete within the synchronous wait duration. Defaults to 500 milliseconds.                                                                                                                                |
| image     | `maxPollAttempts`      | Maximum number of polling attempts before giving up. Defaults to 240 attempts.                                                                                                                                                                                                             |
| image     | `guidance_scale`       | Guidance scale for classifier-free guidance. Higher values make the output more closely match the prompt.                                                                                                                                                                                  |
| image     | `num_inference_steps`  | Number of denoising steps. More steps = higher quality but slower.                                                                                                                                                                                                                         |
| image     | `negative_prompt`      | Negative prompt to guide what to avoid in the generation.                                                                                                                                                                                                                                  |
| image     | `output_format`        | Output image format.                                                                                                                                                                                                                                                                       |
| image     | `output_quality`       | Output image quality (1-100). Only applies to jpg and webp.                                                                                                                                                                                                                                |
| image     | `strength`             | Strength of the transformation for img2img (0-1). Lower values keep more of the original image.                                                                                                                                                                                            |
| video     | `pollIntervalMs`       | pollIntervalMs                                                                                                                                                                                                                                                                             |
| video     | `pollTimeoutMs`        | pollTimeoutMs                                                                                                                                                                                                                                                                              |
| video     | `maxWaitTimeInSeconds` | Maximum time in seconds to wait for the prediction to complete in sync mode. By default, Replicate uses sync mode with a 60-second timeout. - When not specified: Uses default 60-second sync wait (`prefer: wait`) - When set to a positive number: Uses that duration (`prefer: wait=N`) |
| video     | `guidance_scale`       | Guidance scale for classifier-free guidance. Higher values make the output more closely match the prompt.                                                                                                                                                                                  |
| video     | `num_inference_steps`  | Number of denoising steps. More steps = higher quality but slower.                                                                                                                                                                                                                         |
| video     | `motion_bucket_id`     | motion_bucket_id                                                                                                                                                                                                                                                                           |
| video     | `cond_aug`             | cond_aug                                                                                                                                                                                                                                                                                   |
| video     | `decoding_t`           | decoding_t                                                                                                                                                                                                                                                                                 |
| video     | `video_length`         | video_length                                                                                                                                                                                                                                                                               |
| video     | `sizing_strategy`      | sizing_strategy                                                                                                                                                                                                                                                                            |
| video     | `frames_per_second`    | frames_per_second                                                                                                                                                                                                                                                                          |
| video     | `prompt_optimizer`     | prompt_optimizer                                                                                                                                                                                                                                                                           |

<!-- model-capabilities:replicate-provider-options:end -->
