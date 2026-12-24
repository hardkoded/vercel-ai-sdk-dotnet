# xAI

`XaiProvider` in the `Vercel.AI.Xai` namespace creates the xAI models that this port implements. The API reference lists every option: [XaiProvider](/api/Vercel.AI.Xai/XaiProvider/).

Browse the upstream catalog of xAI models and their pricing on the [Vercel AI Gateway models page](https://vercel.com/ai-gateway/models).

## Models

| Kind | Factory method | Model ids in this port's tests and docs |
| --- | --- | --- |
| Language | `LanguageModel`, `ResponsesModel` | [`grok-4.3`](https://vercel.com/ai-gateway/models/grok-4.3), `grok-4.7` |
| Transcription | `TranscriptionModel` | `grok-voice-transcribe-2.0` |

A model id in the table is one that the tests or docs use. It is not the complete list of ids the provider accepts. Pass any id that the provider documents. An id that links to the Vercel AI Gateway catalog has a Gateway slug listed there.

## Example

Language model:

<!-- snippet: models-xai-1 -->
<a id='snippet-models-xai-1'></a>
```cs
var model = XaiProvider.Create().ResponsesModel("grok-4.3");
var result = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = model,
        Prompt = "Invent a new holiday and describe its traditions.",
    }
);

Console.WriteLine(result.Text);
```
<sup><a href='/examples/ProviderDocs/XaiDocs.cs#L18-L29' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-xai-1' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

See the [Providers](providers.md) guide for authentication and provider options.

## Provider options

Assign a typed options class to `ProviderOptions` as it is: `XaiVideoModelOptions` for video and `XaiImageModelOptions` for images. They throw `InvalidArgumentException` for a value xAI does not accept.

`XaiVideoModelOptions` has `Mode` (`XaiVideoMode`: `EditVideo`, `ExtendVideo`, `ReferenceToVideo`), `VideoUrl`, `ReferenceImageUrls`, `ReferenceVoiceIds`, `Keyframes` (`XaiVideoKeyframe`), `StorageOptions` (`XaiVideoStorageOptions`), `User`, `OutputUploadUrl`, `PollIntervalMs`, `PollTimeoutMs` and `Resolution` (`XaiVideoResolution`):

```cs
ProviderOptions = new XaiVideoModelOptions
{
    Mode = XaiVideoMode.ReferenceToVideo,
    ReferenceImageUrls = ["https://example.com/cat.png", "https://example.com/dog.png"],
    Resolution = XaiVideoResolution.P720,
},
```

`XaiImageModelOptions` has `AspectRatio`, `OutputFormat`, `SyncMode`, `Resolution` (`XaiImageResolution`), `Quality` (`XaiImageQuality`), `User`, `ResponseFormat` (`XaiImageResponseFormat`) and `StorageOptions` (`XaiImageStorageOptions`).

## Model capabilities

Use `XaiModelCapabilitiesLookup.Get(modelId)` from `Vercel.AI.Xai` to look up a model's declared capabilities and provider options, grouped by endpoint. It makes no API request and needs no configuration. It returns `null` for a model id the catalog does not list.

<!-- model-capabilities:xai-language:start -->

| Model                     | Image Input | Object Generation | Tool Usage | Tool Streaming | Reasoning |
| ------------------------- | ----------- | ----------------- | ---------- | -------------- | --------- |
| `grok-4.7`                | ✅           | ✅                 | ✅          | ✅              | ✅         |
| `grok-4.6`                | ✅           | ✅                 | ✅          | ✅              | ✅         |
| `grok-4.5`                | ✅           | ✅                 | ✅          | ✅              | ✅         |
| `grok-4.20-reasoning`     | ✅           | ✅                 | ✅          | ✅              | ✅         |
| `grok-4.20-non-reasoning` | ✅           | ✅                 | ✅          | ✅              | ❌         |
| `grok-4-1`                | ❌           | ✅                 | ✅          | ✅              | ✅         |
| `grok-4`                  | ✅           | ✅                 | ✅          | ✅              | ✅         |
| `grok-3-mini`             | ✅           | ✅                 | ✅          | ✅              | ✅         |

<!-- model-capabilities:xai-language:end -->

```csharp
using Vercel.AI.Xai;

var model = XaiModelCapabilitiesLookup.Get("grok-4.5");
foreach (var (endpoint, metadata) in model?.Endpoints ?? [])
{
    Console.WriteLine($"{endpoint}: {metadata.Operation}");
}
```

Language models report their endpoint as `responses`. The three video models (`grok-imagine-video`, `grok-imagine-video-1.5`, `grok-imagine-video-1.5-lite`) report an empty `VideoCapabilities`. Details xAI declares beyond the shared capability types are on derived types you read with a cast: `XaiLanguageCapabilities` (`Reasoning.PortableEfforts`), `XaiImageCapabilities` (`Resolutions`, `AspectRatios`), `XaiSpeechCapabilities` (`Language`, `Speed`, `OutputFormats`) and `XaiTranscriptionCapabilities` (`WordTimestamps`, `Diarization`, `Multichannel`).

## Speech models

<!-- model-capabilities:xai-speech:start -->

| Model     | Language | Speed | Output Formats             |
| --------- | -------- | ----- | -------------------------- |
| `default` | ✅        | ✅     | mp3, wav, pcm, mulaw, alaw |

<!-- model-capabilities:xai-speech:end -->

## Transcription models

<!-- model-capabilities:xai-transcription:start -->

| Model                       | Request/Response | Streaming | Word Timestamps | Diarization | Multichannel |
| --------------------------- | ---------------- | --------- | --------------- | ----------- | ------------ |
| `default`                   | ✅                | ✅         | ✅               | ✅           | ✅            |
| `grok-voice-transcribe-2.0` | ✅                | ✅         | ✅               | ✅           | ✅            |

<!-- model-capabilities:xai-transcription:end -->

Word timestamps, diarization results, and segments are only returned on the request/response path. Streaming transcription emits partial and final transcript text with utterance-level timing, but does not surface per-word timestamps, speaker labels, or segments.

## Image models

<!-- model-capabilities:xai-image:start -->

| Model                    | Resolution         | Aspect Ratios                                                                                                              | Image Editing |
| ------------------------ | ------------------ | -------------------------------------------------------------------------------------------------------------------------- | ------------- |
| `grok-imagine-image-2.0` | `1k`, `1.5k`, `2k` | `1:1`, `16:9`, `9:16`, `4:3`, `3:4`, `3:2`, `2:3`, `2:1`, `1:2`, `19.5:9`, `9:19.5`, `20:9`, `9:20`, `21:9`, `5:2`, `auto` | ✅             |
| `grok-imagine-image`     | `1k`, `2k`         | `1:1`, `16:9`, `9:16`, `4:3`, `3:4`, `3:2`, `2:3`, `2:1`, `1:2`, `19.5:9`, `9:19.5`, `20:9`, `9:20`, `21:9`, `5:2`, `auto` | ✅             |

<!-- model-capabilities:xai-image:end -->

`grok-imagine-image-2.0` is xAI's latest image model.
