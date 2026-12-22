# Google Generative AI

`GoogleProvider` in the `Vercel.AI.Google` namespace creates the Google Generative AI models that this port implements. The API reference lists every option: [GoogleProvider](/api/Vercel.AI.Google/GoogleProvider/).

Browse the upstream catalog of Google Generative AI models and their pricing on the [Vercel AI Gateway models page](https://vercel.com/ai-gateway/models).

## Models

| Kind | Factory method | Model ids in this port's tests and docs |
| --- | --- | --- |
| Language | `LanguageModel` | `gemini-pro`, [`gemini-2.5-flash`](https://vercel.com/ai-gateway/models/gemini-2.5-flash), `endpoints/1234567890`, `gemini-3-pro-preview`, `meta/llama-3.1-8b-instruct-maas`, `claude-sonnet-4-5@20250929` |
| Embedding | `EmbeddingModel` | `embedding-001`, [`text-embedding-005`](https://vercel.com/ai-gateway/models/text-embedding-005), [`gemini-embedding-2`](https://vercel.com/ai-gateway/models/gemini-embedding-2), `text`, [`gemini-embedding-001`](https://vercel.com/ai-gateway/models/gemini-embedding-001) |
| Image | `ImageModel` | [`gemini-2.5-flash-image`](https://vercel.com/ai-gateway/models/gemini-2.5-flash-image), `imagen-3.0-generate-002` |
| Speech | `SpeechModel` | `chirp-3-hd`, `gemini-2.5-flash-tts`, `gemini-2.5-pro-tts` |
| Transcription | `TranscriptionModel` | [`gemini-3.5-transcribe`](https://vercel.com/ai-gateway/models/gemini-3.5-transcribe), [`gemini-3.5-transcribe-live`](https://vercel.com/ai-gateway/models/gemini-3.5-transcribe-live), `chirp_2`, `chirp_3` |
| Decision | `DecisionModel` | [`gemini-decision-2`](https://vercel.com/ai-gateway/models/gemini-decision-2), [`gemini-decision-1`](https://vercel.com/ai-gateway/models/gemini-decision-1) |

A model id in the table is one that the tests or docs use. It is not the complete list of ids the provider accepts. Pass any id that the provider documents. An id that links to the Vercel AI Gateway catalog has a Gateway slug listed there.

## Example

Language model:

<!-- snippet: models-google-generative-ai-1 -->
<a id='snippet-models-google-generative-ai-1'></a>
```cs
var model = GoogleProvider.Create().LanguageModel("gemini-pro");
var result = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = model,
        Prompt = "Invent a new holiday and describe its traditions.",
    }
);

Console.WriteLine(result.Text);
```
<sup><a href='/examples/ProviderDocs/GoogleGenerativeAiDocs.cs#L18-L29' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-google-generative-ai-1' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

See the [Providers](providers.md) guide for authentication and provider options.

## Model capabilities

Use `GoogleModelCapabilitiesLookup.Get(modelId)` from `Vercel.AI.Google` to look up a model's declared capabilities and provider options, grouped by endpoint. It makes no API request and needs no configuration. It returns `null` for a model id the catalog does not list. A `ModelCapability` property the catalog does not declare is `ModelCapability.Unknown`, which is different from unsupported. Boolean and numeric properties (such as `Tools.Mixed` or `Reasoning.MaxBudget`) cannot be unknown: read them only from a section the catalog declares, because a default `false` or `0` in an empty section does not establish support. A section the catalog does not declare for the model is `null`, and `DefaultDimensions` is `null` when undeclared.

The language section is a `GoogleLanguageCapabilities`, which derives from `LanguageCapabilities` and adds `Inputs.ExternalFileUrls`, `Tools.ProviderTools`, `Tools.CodeExecution`, `Tools.GoogleSearch`, `Tools.UrlContext`, `Tools.FileSearch`, `Tools.Mixed`, `Tools.FunctionResponseParts`, `Tools.ThoughtSignatures`, `Reasoning.MinBudget`, `Reasoning.MaxBudget`, `Sampling.TopK`, `Sampling.Penalties` and `StructuredOutputWithFunctionTools`. A model that supports Interactions also has an `interactions` endpoint.

```csharp
using Vercel.AI.Google;

var model = GoogleModelCapabilitiesLookup.Get("gemini-3.5-flash");
var language = model?.Endpoints["generateContent"].Capabilities.Language as GoogleLanguageCapabilities;
```

The request builder reads the same catalog for ids it lists. It falls back to Gemini family and version rules for any other id (prefixed ids, Vertex AI paths, and new Gemini models), so new models keep working before they are listed.

| Model | Image input | Object generation | Tool usage | Tool streaming | Google Search | URL context |
| --- | --- | --- | --- | --- | --- | --- |
| `gemini-nano-banana-3` | ✅ | ❌ | ❌ | ❌ | ✅ | ❌ |
| `gemini-nano-banana-2.1` | ✅ | ✅ | ✅ | ✅ | ✅ | ❌ |
| `gemini-4-argon` | ✅ | ✅ | ✅ | ✅ | ✅ | ✅ |
| `gemini-4-carbon` | ✅ | ✅ | ✅ | ✅ | ✅ | ✅ |
| `gemini-4-hydrogen` | ✅ | ✅ | ✅ | ✅ | ✅ | ✅ |
| `gemini-4-neon` | ✅ | ✅ | ✅ | ✅ | ✅ | ✅ |
| `gemini-3.8-flash` | ✅ | ✅ | ✅ | ✅ | ✅ | ✅ |
| `gemini-3.7-flash` | ✅ | ✅ | ✅ | ✅ | ✅ | ✅ |
| `gemini-3.6-flash` | ✅ | ✅ | ✅ | ✅ | ✅ | ✅ |
| `gemini-3.5-flash` | ✅ | ✅ | ✅ | ✅ | ✅ | ✅ |
| `gemini-3.5-flash-lite` | ✅ | ✅ | ✅ | ✅ | ✅ | ✅ |
| `gemini-3.1-pro-preview` | ✅ | ✅ | ✅ | ✅ | ✅ | ✅ |
| `gemini-3.1-flash-image-preview` | ✅ | ✅ | ✅ | ✅ | ✅ | ❌ |
| `gemini-3.1-flash-lite-preview` | ✅ | ✅ | ✅ | ✅ | ✅ | ✅ |
| `gemini-3-pro-image-preview` | ✅ | ✅ | ✅ | ✅ | ✅ | ❌ |
| `gemini-3-flash-preview` | ✅ | ✅ | ✅ | ✅ | ✅ | ✅ |
| `gemini-2.5-pro` | ✅ | ✅ | ✅ | ✅ | ✅ | ✅ |
| `gemini-2.5-flash` | ✅ | ✅ | ✅ | ✅ | ✅ | ✅ |
| `gemini-2.5-flash-lite` | ✅ | ✅ | ✅ | ✅ | ✅ | ✅ |

A ❔ cell is not declared. A ⚠️ cell is conditional; read the condition from the lookup result.

## Vertex AI model capabilities

The models that upstream documents for `@ai-sdk/google-vertex`. These tables are reference only: the port has no public lookup for them, as upstream does not export its Vertex AI catalog. An unlisted model id still works.

### Gemini language models

| Model | Image Input | Object Generation | Tool Usage | Tool Streaming |
| --- | --- | --- | --- | --- |
| `gemini-nano-banana-2.1` | ✅ | ✅ | ✅ | ✅ |
| `gemini-4-argon` | ✅ | ✅ | ✅ | ✅ |
| `gemini-4-carbon` | ✅ | ✅ | ✅ | ✅ |
| `gemini-4-hydrogen` | ✅ | ✅ | ✅ | ✅ |
| `gemini-helium` | ✅ | ✅ | ✅ | ✅ |
| `gemini-4-neon` | ✅ | ✅ | ✅ | ✅ |
| `gemini-3.8-flash` | ✅ | ✅ | ✅ | ✅ |
| `gemini-3.7-flash` | ✅ | ✅ | ✅ | ✅ |
| `gemini-3.6-flash` | ✅ | ✅ | ✅ | ✅ |
| `gemini-3.5-flash` | ✅ | ✅ | ✅ | ✅ |
| `gemini-3.5-flash-lite` | ✅ | ✅ | ✅ | ✅ |
| `gemini-2.5-pro` | ✅ | ✅ | ✅ | ✅ |
| `gemini-2.5-flash` | ✅ | ✅ | ✅ | ✅ |
| `gemini-2.5-flash-lite` | ✅ | ✅ | ✅ | ✅ |
| `gemini-3-pro-image-preview` | ✅ | ✅ | ✅ | ✅ |
| `gemini-3-flash-preview` | ✅ | ✅ | ✅ | ✅ |
| `gemini-3.1-pro-preview` | ✅ | ✅ | ✅ | ✅ |
| `gemini-3.1-flash-image-preview` | ✅ | ✅ | ✅ | ✅ |
| `gemini-3.1-flash-lite-preview` | ✅ | ✅ | ✅ | ✅ |

### Embedding models

| Model | Max Values Per Call | Parallel Calls | Multimodal |
| --- | --- | --- | --- |
| `textembedding-gecko` | 250 | ✅ | ❌ |
| `textembedding-gecko@001` | 250 | ✅ | ❌ |
| `textembedding-gecko@003` | 250 | ✅ | ❌ |
| `textembedding-gecko-multilingual` | 250 | ✅ | ❌ |
| `textembedding-gecko-multilingual@001` | 250 | ✅ | ❌ |
| `text-multilingual-embedding-002` | 250 | ✅ | ❌ |
| `text-embedding-004` | 250 | ✅ | ❌ |
| `text-embedding-005` | 250 | ✅ | ❌ |
| `gemini-embedding-001` | 250 | ✅ | ❌ |
| `gemini-embedding-2` | 1 | ✅ | ✅ |
| `gemini-embedding-2-preview` | 1 | ✅ | ✅ |

### Image models

| Model | Image Generation | Image Editing | Aspect Ratios |
| --- | --- | --- | --- |
| `gemini-nano-banana-2.1` | ✅ | ✅ | 1:1, 2:3, 3:2, 3:4, 4:3, 4:5, 5:4, 9:16, 16:9, 21:9, 1:8, 8:1, 1:4, 4:1 |
| `gemini-3-pro-image-preview` | ✅ | ✅ | 1:1, 2:3, 3:2, 3:4, 4:3, 4:5, 5:4, 9:16, 16:9, 21:9 |
| `gemini-3.1-flash-image-preview` | ✅ | ✅ | 1:1, 2:3, 3:2, 3:4, 4:3, 4:5, 5:4, 9:16, 16:9, 21:9 |
| `gemini-2.5-flash-image` | ✅ | ✅ | 1:1, 2:3, 3:2, 3:4, 4:3, 4:5, 5:4, 9:16, 16:9, 21:9 |

### Video models

| Model | Audio Support |
| --- | --- |
| `veo-2.0-generate-preview` | ❌ |
| `veo-2.0-generate-exp` | ❌ |
| `veo-2.0-generate-001` | ❌ |
| `veo-3.0-generate-001` | ✅ |
| `veo-3.0-fast-generate-001` | ✅ |
| `veo-3.0-generate-preview` | ✅ |
| `veo-3.0-fast-generate-preview` | ✅ |
| `veo-3.1-generate-001` | ✅ |
| `veo-3.1-fast-generate-001` | ✅ |
| `veo-3.1-generate-preview` | ✅ |
| `veo-3.1-fast-generate-preview` | ✅ |

### Speech models

| Model | Multi-speaker | Style via instructions |
| --- | --- | --- |
| `gemini-2.5-flash-tts` | ✅ | ✅ |
| `gemini-2.5-pro-tts` | ✅ | ✅ |
| `gemini-2.5-flash-lite-preview-tts` | ✅ | ✅ |
| `gemini-3.1-flash-tts-preview` | ✅ | ✅ |
| `chirp-3-hd` | ❌ | ❌ |

### Speech-to-Text word timestamps and language detection

| Model | Word timestamps | Language detection |
| --- | --- | --- |
| `chirp_2` | Available with a potential quality and speed tradeoff | Auto detection with `['auto']` |
| `chirp_3` | Available with a potential transcription quality tradeoff | Auto detection with `['auto']` |
| `telephony` | Available | Explicit supported language codes, with alternative language detection support |

### Transcription models

| Model | Transcription | Streaming | Duration | Segments | Language |
| --- | --- | --- | --- | --- | --- |
| `chirp_2` | ✅ | ❌ | ✅ | Conditional: Requires word timestamps. | ✅ |
| `chirp_3` | ✅ | ❌ | ✅ | Conditional: Requires word timestamps. | ✅ |
| `telephony` | ✅ | ❌ | ✅ | Conditional: Requires word timestamps. | ✅ |
| `gemini-3.5-transcribe` | ✅ | ❌ | ❌ | Conditional: Requires word timestamps. | ✅ |
| `gemini-3.5-transcribe-live` | ❌ | ✅ | ❌ | ❌ | ✅ |

### Claude models

| Model | Image Input | Object Generation | Tool Usage | Tool Streaming | Computer Use |
| --- | --- | --- | --- | --- | --- |
| `claude-fable-5-1` | ✅ | ✅ | ✅ | ✅ | ✅ |
| `claude-fable-5-2` | ✅ | ✅ | ✅ | ✅ | ✅ |
| `claude-3-7-sonnet@20250219` | ✅ | ✅ | ✅ | ✅ | ✅ |
| `claude-3-5-sonnet-v2@20241022` | ✅ | ✅ | ✅ | ✅ | ✅ |
| `claude-3-5-sonnet@20240620` | ✅ | ✅ | ✅ | ✅ | ❌ |
| `claude-3-5-haiku@20241022` | ❌ | ✅ | ✅ | ✅ | ❌ |
| `claude-3-sonnet@20240229` | ✅ | ✅ | ✅ | ✅ | ❌ |
| `claude-3-haiku@20240307` | ✅ | ✅ | ✅ | ✅ | ❌ |
| `claude-3-opus@20240229` | ✅ | ✅ | ✅ | ✅ | ❌ |

### xAI models

| Model | Reasoning |
| --- | --- |
| `xai/grok-4.20-reasoning` | ✅ |
| `xai/grok-4.20-non-reasoning` | ❌ |
| `xai/grok-4.1-fast-reasoning` | ✅ |
| `xai/grok-4.1-fast-non-reasoning` | ❌ |

### MaaS models

| Model | Provider |
| --- | --- |
| `deepseek-ai/deepseek-r1-0528-maas` | DeepSeek |
| `deepseek-ai/deepseek-v3.1-maas` | DeepSeek |
| `deepseek-ai/deepseek-v3.2-maas` | DeepSeek |
| `openai/gpt-oss-120b-maas` | OpenAI |
| `openai/gpt-oss-20b-maas` | OpenAI |
| `meta/llama-4-maverick-17b-128e-instruct-maas` | Meta |
| `meta/llama-4-scout-17b-16e-instruct-maas` | Meta |
| `minimax/minimax-m2-maas` | MiniMax |
| `qwen/qwen3-coder-480b-a35b-instruct-maas` | Qwen |
| `qwen/qwen3-next-80b-a3b-instruct-maas` | Qwen |
| `qwen/qwen3-next-80b-a3b-thinking-maas` | Qwen |
| `moonshotai/kimi-k2-thinking-maas` | Moonshot |

## Decision models: visual resolution

Set the resolution Gemini uses to read an image, PDF, or video with `GoogleDecisionFileOptions.Resolution` on the file part. Lower resolutions use fewer input tokens. `GoogleDecisionModelOptions.MediaResolution` on the call sets a default for every image, PDF, and video that has no `resolution` of its own.

```cs
var result = await Decide.DecideAsync(
    new DecideRequest
    {
        Model = GoogleProvider.Create().DecisionModel("gemini-decision-1"),
        State = DecisionState.From([
            new DecisionFilePart("image/png", FilePartInput.FromBytes(File.ReadAllBytes("receipt.png")))
            {
                ProviderOptions = new GoogleDecisionFileOptions
                {
                    Resolution = GoogleDecisionResolution.UltraHigh,
                },
            },
            new DecisionFilePart("application/pdf", FilePartInput.FromBytes(File.ReadAllBytes("contract.pdf"))),
        ]),
        Questions = new Dictionary<string, DecisionQuestion>
        {
            ["signed"] = new("boolean", "Is the contract signed?"),
        },
        ProviderOptions = new GoogleDecisionModelOptions { MediaResolution = GoogleDecisionResolution.Low },
    }
);
```

- **Resolution** _`GoogleDecisionResolution`: `Low`, `Medium`, `High` or `UltraHigh`_

  Per-file option. Takes precedence over `MediaResolution`. `UltraHigh` is supported for images only; Google rejects it for PDFs and video. Audio has no resolution, and setting `Resolution` on an audio file throws an `InvalidArgumentException`.

- **MediaResolution** _`GoogleDecisionResolution`_

  Call-level default for images, PDFs, and video. Audio is not affected. The Decisions API has no call-level setting, so the provider sends this value on each visual file. Avoid `UltraHigh` as the default when the state contains PDFs or video.

## Multimodal embeddings

Pass `Content` of `GoogleEmbeddingModelOptions` (`GoogleVertexEmbeddingModelOptions` on Vertex AI) as the call's `ProviderOptions` to embed images, audio, video or files together with the text. There is one entry per value. An entry is a list of `GoogleEmbeddingInlineDataPart`, `GoogleEmbeddingFileDataPart` or `GoogleEmbeddingTextPart` parts, or `null` for a text-only value. The parts follow the value's text in the request. The number of entries must match the number of values, or the call throws.

```cs
var result = await Ai.EmbedManyAsync(
    new EmbedOptions
    {
        Model = vertex.EmbeddingModel("gemini-embedding-2"),
        Values = new[] { "a comic cat" },
        ProviderOptions = new GoogleVertexEmbeddingModelOptions
        {
            Content = [[new GoogleEmbeddingInlineDataPart { MimeType = "image/png", Data = imageData }]],
        },
    }
);
```

`GoogleEmbeddingModelOptions` also sets `OutputDimensionality` and `TaskType` (`GoogleEmbeddingTaskType`). `GoogleVertexEmbeddingModelOptions` adds `Title` and `AutoTruncate`.

## Typed provider options

Every Google option has a typed class that you assign to `ProviderOptions` as it is. Each throws `InvalidArgumentException` for a value Google does not accept. A language model call applies the `GoogleLanguageModelOptions` rules to raw `google` options too: it rejects a wrong value before the request and drops unknown keys inside nested objects, such as `thinkingConfig`.

| Where | Class | Members |
| --- | --- | --- |
| Language model call (`google.LanguageModel(...)`, also on Vertex AI) | `GoogleLanguageModelOptions` | `ResponseModalities`, `ThinkingConfig`, `CachedContent`, `CacheControl`, `StructuredOutputs`, `SafetySettings`, `Threshold`, `AudioTimestamp`, `Labels`, `MediaResolution`, `ImageConfig` (`AspectRatio`, `ImageSize`, `Background`, `Task`, `PersonGeneration`, `ProminentPeople`, `ImageOutputOptions`), `RetrievalConfig`, `StreamFunctionCallArguments`, `ServiceTier`, `ContinuationToken`, `SharedRequestType`, `RequestType` |
| Interactions call (`google.Interactions(...)`) | `GoogleLanguageModelInteractionsOptions` | `Labels`, `PreviousInteractionId`, `Store`, `Agent`, `AgentConfig`, `ThinkingLevel`, `ThinkingSummaries`, `ResponseFormat`, `ImageConfig`, `MediaResolution`, `ImageTask`, `ResponseModalities`, `ServiceTier`, `SystemInstruction`, `Signature`, `InteractionId`, `PollingTimeoutMs`, `Background`, `Environment` |
| File part of a Gemini call | `GoogleFilePartOptions` | `MediaResolution`, `MediaProcessing`, `DocumentMetadata`, `SpreadsheetMetadata`, `AudioMetadata`, `VideoMetadata`, `ImageMetadata` |
| File part of an Interactions call | `GoogleInteractionsFileOptions` | `Resolution`, `ReferenceType`, `Processing` |
| System message of an Interactions call | `GoogleInteractionsSystemMessageOptions` | `SystemInput`, `AddedTools`, `RemovedTools` |

An image-only call sets the output modalities and the image settings with typed members:

```cs
var result = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = google.LanguageModel("gemini-nano-banana-3"),
        Prompt = "A brass steampunk compass game icon, isolated on a transparent background.",
        ProviderOptions = new GoogleLanguageModelOptions
        {
            ResponseModalities = [GoogleResponseModality.Text, GoogleResponseModality.Image],
            ImageConfig = new GoogleImageConfig
            {
                Background = GoogleImageBackground.Transparent,
                ImageSize = GoogleImageSize.Size1K,
            },
        },
    }
);
```

An Interactions call asks for an image with a `GoogleInteractionsImageResponseFormat` entry of `ResponseFormat`, and routes an image task with `ImageTask`:

```cs
ProviderOptions = new GoogleLanguageModelInteractionsOptions
{
    ImageTask = GoogleImageTask.SvgLayering,
    ResponseFormat =
    [
        new GoogleInteractionsImageResponseFormat
        {
            AspectRatio = GoogleImageAspectRatio.Ratio3x4,
            ImageSize = GoogleImageSize.Size1K,
        },
    ],
},
```

To continue an interaction, set `PreviousInteractionId`. To edit an image under a mask, put `new GoogleInteractionsFileOptions { ReferenceType = GoogleInteractionsReferenceType.BaseImage }` (and `Mask`) on the file parts, or `new GoogleFilePartOptions { ImageMetadata = new GoogleImageMetadata { ReferenceType = GoogleImageReferenceType.BaseImage } }` on a Gemini call.
