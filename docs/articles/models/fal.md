# fal

`FalProvider` in the `Vercel.AI.Fal` namespace creates the fal models that this port implements. The API reference lists every option: [FalProvider](/api/Vercel.AI.Fal/FalProvider/).

Browse the upstream catalog of fal models and their pricing on the [Vercel AI Gateway models page](https://vercel.com/ai-gateway/models).

## Models

| Kind | Factory method | Model ids in this port's tests and docs |
| --- | --- | --- |
| Image | `ImageModel` | `fal-ai/flux/dev` |
| Speech | `SpeechModel` | `fal-ai/minimax/speech-02-hd` |
| Transcription | `TranscriptionModel` | `wizper` |

A model id in the table is one that the tests or docs use. It is not the complete list of ids the provider accepts. Pass any id that the provider documents.

## Example

Image model:

<!-- snippet: models-fal-1 -->
<a id='snippet-models-fal-1'></a>
```cs
var model = FalProvider.Create().ImageModel("fal-ai/flux/dev");
var result = await GenerateImage.GenerateImageAsync(
    new GenerateImageRequest { Model = model, Text = "A red apple sticker" }
);

await File.WriteAllBytesAsync("image.png", result.Image.Data!);
```
<sup><a href='/examples/ProviderDocs/FalDocs.cs#L18-L25' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-fal-1' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

## Guarded transport

Fal downloads the generated file from a URL in the response. Set `OpenAICompatibleOptions.DownloadFetch` (the provider `fetch` upstream) to route those downloads through a `GuardedFetch`, and pass its pinned `Client` as the provider's `HttpClient`, so API calls and downloads share validated connections. The response URL is untrusted and gets no API key.

<!-- snippet: models-fal-2 -->
<a id='snippet-models-fal-2'></a>
```cs
using var guardedFetch = new GuardedFetch(["https://fal.run"]);
var provider = new FalProvider(
    guardedFetch.Client,
    new OpenAICompatibleOptions { ApiKey = key, DownloadFetch = guardedFetch }
);
```
<sup><a href='/examples/ProviderDocs/FalDocs.cs#L30-L36' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-fal-2' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

See the [Providers](providers.md) guide for authentication and provider options.

## Model capabilities

Use `FalModelCapabilitiesLookup.Get(modelId)` from `Vercel.AI.Fal` to look up a model's declared capabilities and provider options, grouped by endpoint. It makes no API request and needs no configuration. It returns `null` for a model id the catalog does not list.

```csharp
using Vercel.AI.Fal;

var model = FalModelCapabilitiesLookup.Get("whisper");
if (model is not null)
{
    foreach (var (endpoint, metadata) in model.Endpoints)
    {
        Console.WriteLine($"{endpoint}: {metadata.Operation}");
    }
}
```

### Image models

<!-- model-capabilities:fal-image:start -->

| Model                                          | Description                                                                                                                | Sizes                                                             | Image Editing | Mask Input | Max Images Per Call |
| ---------------------------------------------- | -------------------------------------------------------------------------------------------------------------------------- | ----------------------------------------------------------------- | ------------- | ---------- | ------------------- |
| `bria/text-to-image/3.2`                       | Not declared                                                                                                               | Accepted size or aspect ratio depends on the model and operation. | ❌             | ❌          | 1                   |
| `fal-ai/bria/text-to-image/base`               | Not declared                                                                                                               | Accepted size or aspect ratio depends on the model and operation. | ❌             | ❌          | 1                   |
| `fal-ai/bria/text-to-image/fast`               | Not declared                                                                                                               | Accepted size or aspect ratio depends on the model and operation. | ❌             | ❌          | 1                   |
| `fal-ai/bria/text-to-image/hd`                 | Not declared                                                                                                               | Accepted size or aspect ratio depends on the model and operation. | ❌             | ❌          | 1                   |
| `fal-ai/bytedance/dreamina/v3.1/text-to-image` | Dreamina showcases superior picture effects with improvements in aesthetics, precise and diverse styles, and rich details  | Accepted size or aspect ratio depends on the model and operation. | ❌             | ❌          | 1                   |
| `fal-ai/flux-general/image-to-image`           | Not declared                                                                                                               | Accepted size or aspect ratio depends on the model and operation. | ✅             | ❌          | 1                   |
| `fal-ai/flux-general/inpainting`               | Not declared                                                                                                               | Accepted size or aspect ratio depends on the model and operation. | ✅             | ✅          | 1                   |
| `fal-ai/flux-kontext-lora/text-to-image`       | Not declared                                                                                                               | Accepted size or aspect ratio depends on the model and operation. | ❌             | ❌          | 1                   |
| `fal-ai/flux-lora/image-to-image`              | Not declared                                                                                                               | Accepted size or aspect ratio depends on the model and operation. | ✅             | ❌          | 1                   |
| `fal-ai/flux-lora/inpainting`                  | Not declared                                                                                                               | Accepted size or aspect ratio depends on the model and operation. | ✅             | ✅          | 1                   |
| `fal-ai/flux-pro/kontext`                      | FLUX.1 Kontext [pro] handles both text and reference images as inputs, enabling targeted edits and complex transformations | Accepted size or aspect ratio depends on the model and operation. | ✅             | ❌          | 1                   |
| `fal-ai/flux-pro/kontext/max`                  | FLUX.1 Kontext [max] with improved prompt adherence and typography generation                                              | Accepted size or aspect ratio depends on the model and operation. | ✅             | ❌          | 1                   |
| `fal-ai/flux/dev/image-to-image`               | Not declared                                                                                                               | Accepted size or aspect ratio depends on the model and operation. | ✅             | ❌          | 1                   |
| `fal-ai/flux/krea/image-to-image`              | Not declared                                                                                                               | Accepted size or aspect ratio depends on the model and operation. | ✅             | ❌          | 1                   |
| `fal-ai/recraft/v3/text-to-image`              | SOTA in image generation with vector art and brand style capabilities                                                      | Accepted size or aspect ratio depends on the model and operation. | ❌             | ❌          | 1                   |
| `fal-ai/recraft/v3/image-to-image`             | Not declared                                                                                                               | Accepted size or aspect ratio depends on the model and operation. | ✅             | ❌          | 1                   |
| `fal-ai/wan/v2.2-5b/text-to-image`             | Not declared                                                                                                               | Accepted size or aspect ratio depends on the model and operation. | ❌             | ❌          | 1                   |
| `fal-ai/wan/v2.2-a14b/text-to-image`           | High-resolution, photorealistic images with fine-grained detail                                                            | Accepted size or aspect ratio depends on the model and operation. | ❌             | ❌          | 1                   |
| `fal-ai/flux-2/edit`                           | Not declared                                                                                                               | Accepted size or aspect ratio depends on the model and operation. | ✅             | ❌          | 1                   |

<!-- model-capabilities:fal-image:end -->

### Transcription models

<!-- model-capabilities:fal-transcription:start -->

| Model     | Transcription | Streaming | Duration | Segments | Language |
| --------- | ------------- | --------- | -------- | -------- | -------- |
| `whisper` | ✅             | ❌         | ✅        | ✅        | ✅        |
| `wizper`  | ✅             | ❌         | ✅        | ✅        | ✅        |

<!-- model-capabilities:fal-transcription:end -->

### Speech models

<!-- model-capabilities:fal-speech:start -->

| Model                                     | Description                                                                                                                                                           | Instructions |
| ----------------------------------------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ------------ |
| `fal-ai/minimax/voice-clone`              | Clone a voice from a sample audio and generate speech from text prompts                                                                                               | ❌            |
| `fal-ai/minimax/voice-design`             | Design a personalized voice from a text description and generate speech from text prompts                                                                             | ❌            |
| `fal-ai/dia-tts/voice-clone`              | Clone dialog voices from a sample audio and generate dialogs from text prompts                                                                                        | ❌            |
| `fal-ai/minimax/speech-02-hd`             | Generate speech from text prompts and different voices                                                                                                                | ❌            |
| `fal-ai/minimax/speech-02-turbo`          | Generate fast speech from text prompts and different voices                                                                                                           | ❌            |
| `fal-ai/dia-tts`                          | Directly generates realistic dialogue from transcripts with audio conditioning for emotion control. Produces natural nonverbals like laughter and throat clearing     | ❌            |
| `resemble-ai/chatterboxhd/text-to-speech` | Generate expressive, natural speech with Resemble AI's Chatterbox. Features unique emotion control, instant voice cloning from short audio, and built-in watermarking | ❌            |

<!-- model-capabilities:fal-speech:end -->

## Video Model Capabilities

<!-- model-capabilities:fal-video:start -->

| Model                | Image Input                                            | First Frame | Last Frame | Reference Images | Reference Video | Audio | Aspect Ratio                                           | Resolution                                                   | Duration                                               | FPS | Seed                                                   |
| -------------------- | ------------------------------------------------------ | ----------- | ---------- | ---------------- | --------------- | ----- | ------------------------------------------------------ | ------------------------------------------------------------ | ------------------------------------------------------ | --- | ------------------------------------------------------ |
| `luma-dream-machine` | Conditional: Supported by the selected model endpoint. | ❌           | ❌          | ❌                | ❌               | ❌     | Conditional: Supported by the selected model endpoint. | Conditional: Configured with providerOptions.fal.resolution. | Conditional: Supported by the selected model endpoint. | ❌   | Conditional: Supported by the selected model endpoint. |
| `luma-ray-2`         | Conditional: Supported by the selected model endpoint. | ❌           | ❌          | ❌                | ❌               | ❌     | Conditional: Supported by the selected model endpoint. | Conditional: Configured with providerOptions.fal.resolution. | Conditional: Supported by the selected model endpoint. | ❌   | Conditional: Supported by the selected model endpoint. |
| `luma-ray-2-flash`   | Conditional: Supported by the selected model endpoint. | ❌           | ❌          | ❌                | ❌               | ❌     | Conditional: Supported by the selected model endpoint. | Conditional: Configured with providerOptions.fal.resolution. | Conditional: Supported by the selected model endpoint. | ❌   | Conditional: Supported by the selected model endpoint. |
| `minimax-video`      | Conditional: Supported by the selected model endpoint. | ❌           | ❌          | ❌                | ❌               | ❌     | Conditional: Supported by the selected model endpoint. | Conditional: Configured with providerOptions.fal.resolution. | Conditional: Supported by the selected model endpoint. | ❌   | Conditional: Supported by the selected model endpoint. |
| `minimax-video-01`   | Conditional: Supported by the selected model endpoint. | ❌           | ❌          | ❌                | ❌               | ❌     | Conditional: Supported by the selected model endpoint. | Conditional: Configured with providerOptions.fal.resolution. | Conditional: Supported by the selected model endpoint. | ❌   | Conditional: Supported by the selected model endpoint. |
| `hunyuan-video`      | Conditional: Supported by the selected model endpoint. | ❌           | ❌          | ❌                | ❌               | ❌     | Conditional: Supported by the selected model endpoint. | Conditional: Configured with providerOptions.fal.resolution. | Conditional: Supported by the selected model endpoint. | ❌   | Conditional: Supported by the selected model endpoint. |

<!-- model-capabilities:fal-video:end -->

## Provider Option Reference

The following option definitions are generated from the provider catalog.

<!-- model-capabilities:fal-provider-options:start -->

| Operation     | Option                  | Description                                                                                                                                                                                                                    |
| ------------- | ----------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| image         | `imageUrl`              | imageUrl                                                                                                                                                                                                                       |
| image         | `maskUrl`               | maskUrl                                                                                                                                                                                                                        |
| image         | `guidanceScale`         | guidanceScale                                                                                                                                                                                                                  |
| image         | `numInferenceSteps`     | numInferenceSteps                                                                                                                                                                                                              |
| image         | `enableSafetyChecker`   | enableSafetyChecker                                                                                                                                                                                                            |
| image         | `outputFormat`          | outputFormat                                                                                                                                                                                                                   |
| image         | `syncMode`              | syncMode                                                                                                                                                                                                                       |
| image         | `strength`              | strength                                                                                                                                                                                                                       |
| image         | `acceleration`          | acceleration                                                                                                                                                                                                                   |
| image         | `safetyTolerance`       | safetyTolerance                                                                                                                                                                                                                |
| image         | `useMultipleImages`     | When true, converts multiple input images to `image_urls` array instead of `image_url` string.                                                                                                                                 |
| image         | `image_url`             | image_url                                                                                                                                                                                                                      |
| image         | `mask_url`              | mask_url                                                                                                                                                                                                                       |
| image         | `guidance_scale`        | guidance_scale                                                                                                                                                                                                                 |
| image         | `num_inference_steps`   | num_inference_steps                                                                                                                                                                                                            |
| image         | `enable_safety_checker` | enable_safety_checker                                                                                                                                                                                                          |
| image         | `output_format`         | output_format                                                                                                                                                                                                                  |
| image         | `sync_mode`             | sync_mode                                                                                                                                                                                                                      |
| image         | `safety_tolerance`      | safety_tolerance                                                                                                                                                                                                               |
| speech        | `voice_setting`         | voice_setting                                                                                                                                                                                                                  |
| speech        | `audio_setting`         | audio_setting                                                                                                                                                                                                                  |
| speech        | `language_boost`        | language_boost                                                                                                                                                                                                                 |
| speech        | `pronunciation_dict`    | pronunciation_dict                                                                                                                                                                                                             |
| transcription | `language`              | Language of the audio file. If set to null, the language will be automatically detected. Defaults to null. If translate is selected as the task, the audio will be translated to English, regardless of the language selected. |
| transcription | `diarize`               | Whether to diarize the audio file. Defaults to true.                                                                                                                                                                           |
| transcription | `chunkLevel`            | Level of the chunks to return. Either segment or word. Default value: "segment"                                                                                                                                                |
| transcription | `version`               | Version of the model to use. All of the models are the Whisper large variant. Default value: "3"                                                                                                                               |
| transcription | `batchSize`             | Default value: 64                                                                                                                                                                                                              |
| transcription | `numSpeakers`           | Number of speakers in the audio file. Defaults to null. If not provided, the number of speakers will be automatically detected.                                                                                                |
| video         | `loop`                  | loop                                                                                                                                                                                                                           |
| video         | `motionStrength`        | motionStrength                                                                                                                                                                                                                 |
| video         | `resolution`            | resolution                                                                                                                                                                                                                     |
| video         | `negativePrompt`        | negativePrompt                                                                                                                                                                                                                 |
| video         | `promptOptimizer`       | promptOptimizer                                                                                                                                                                                                                |

<!-- model-capabilities:fal-provider-options:end -->
