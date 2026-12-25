# Alibaba

`AlibabaProvider` in the `Vercel.AI.Alibaba` namespace creates the Alibaba models that this port implements. The API reference lists every option: [AlibabaProvider](/api/Vercel.AI.Alibaba/AlibabaProvider/).

Browse the upstream catalog of Alibaba models and their pricing on the [Vercel AI Gateway models page](https://vercel.com/ai-gateway/models).

## Models

| Kind | Factory method | Model ids in this port's tests and docs |
| --- | --- | --- |
| Language | `LanguageModel` | `qwen-plus` |
| Embedding | `EmbeddingModel` | `text-embedding-v4` |
| Video | `VideoModel`, `Video` | `wan2.6-t2v`, `wan2.6-i2v`, `wan2.6-r2v-flash`, `wan2.7-r2v`, `wan3.0-video`, `happywan`, `happywan-prime`, `happywan-prime-us` |

A model id in the table is one that the tests or docs use. It is not the complete list of ids the provider accepts. Pass any id that the provider documents.

## Example

Language model:

<!-- snippet: models-alibaba-1 -->
<a id='snippet-models-alibaba-1'></a>
```cs
var model = AlibabaProvider.Create().LanguageModel("qwen-plus");
var result = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = model,
        Prompt = "Invent a new holiday and describe its traditions.",
    }
);

Console.WriteLine(result.Text);
```
<sup><a href='/examples/ProviderDocs/AlibabaDocs.cs#L18-L29' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-alibaba-1' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

Pass the chat options with `AlibabaLanguageModelChatOptions` and assign it to `ProviderOptions` as it is: `EnableThinking`, `ThinkingBudget`, `ReasoningEffort`, `PromptCacheOptions`, `PreserveThinking` and `ParallelToolCalls`.

Video models are described in [Alibaba video models](providers.md#alibaba-video-models).

## Reasoning effort

Set `ReasoningEffort` (`AlibabaReasoningEffort`) on `AlibabaLanguageModelChatOptions` to send it as `reasoning_effort`, as given. `qwen4-max` accepts `xhigh`:

<!-- snippet: models-alibaba-4 -->
<a id='snippet-models-alibaba-4'></a>
```cs
var result = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = AlibabaProvider.Create().LanguageModel("qwen4-max"),
        Prompt = "How many \"r\"s are in the word \"strawberry\"?",
        ProviderOptions = new AlibabaLanguageModelChatOptions
        {
            ReasoningEffort = AlibabaReasoningEffort.XHigh,
        },
    }
);

Console.WriteLine("Reasoning:");
Console.WriteLine(result.ReasoningText);
Console.WriteLine();
Console.WriteLine("Text:");
Console.WriteLine(result.Text);
Console.WriteLine();
Console.WriteLine(
    $"Token usage: {result.Usage.InputTokens} in, {result.Usage.OutputTokens} out"
);
Console.WriteLine("Finish reason: " + result.FinishReason);
```
<sup><a href='/examples/ProviderDocs/AlibabaDocs.cs#L54-L77' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-alibaba-4' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

## Provider settings

`AlibabaProvider.Create` takes `OpenAICompatibleOptions`. Pass `AlibabaProviderSettings`, which extends it, for the Alibaba settings:

- `BaseUrl`: the URL prefix for chat calls. The default is `https://dashscope-intl.aliyuncs.com/compatible-mode/v1`.
- `EmbeddingBaseUrl`: the URL prefix for embedding calls. The embedding API uses the DashScope native endpoint, not the OpenAI-compatible one. The default is `https://dashscope-intl.aliyuncs.com/api/v1`.
- `ApiKey`: sent in the `Authorization` header. It defaults to the `ALIBABA_API_KEY` environment variable. A callback is called before each request.
- `Headers`: custom headers for every request.
- `IncludeUsage`: includes token usage in the final chunk of a streaming response. It defaults to `true`. Set it to `false` on `AlibabaProviderSettings` to turn it off. Plain `OpenAICompatibleOptions` cannot tell an unset value from `false`, so the provider turns usage on for them.

The upstream `fetch` setting is the `HttpClient` you pass to the `AlibabaProvider` constructor, or the handler you pass to `Create`.

<!-- snippet: models-alibaba-2 -->
<a id='snippet-models-alibaba-2'></a>
```cs
var provider = AlibabaProvider.Create(
    new AlibabaProviderSettings
    {
        EmbeddingBaseUrl = "https://dashscope.aliyuncs.com/api/v1",
        IncludeUsage = false,
    }
);
```
<sup><a href='/examples/ProviderDocs/AlibabaDocs.cs#L34-L42' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-alibaba-2' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

`ChatModel(id)` and `LanguageModel(id)` create the same `AlibabaChatLanguageModel`.

## Prompt caching

Alibaba supports implicit and explicit prompt caching. Implicit caching needs no configuration. For explicit caching, assign an `AlibabaCacheControlOptions` with a `CacheControl` (`AlibabaCacheControl`, type `ephemeral` by default, optional `Ttl`) to the `ProviderOptions` of a message or of a single content part:

```cs
var ephemeral = new AlibabaCacheControlOptions { CacheControl = new AlibabaCacheControl() };

var result = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = AlibabaProvider.Create().LanguageModel("qwen-plus"),
        Messages =
        [
            new SystemModelMessage("You are a helpful assistant. [... long system prompt ...]")
            {
                ProviderOptions = ephemeral,
            },
            new UserModelMessage(
                new UserContentPart[]
                {
                    new TextContentPart("Context: Please analyze this document."),
                    new TextContentPart(longDocument) { ProviderOptions = ephemeral },
                }
            ),
        ],
    }
);
```

The minimum content length for a cache block is 1,024 tokens. Alibaba allows at most 4 cache breakpoints per request. More than 4 add a warning, and only the last 4 take effect.

With `PromptCacheOptions` (`AlibabaPromptCacheOptions`), `Mode = AlibabaPromptCacheMode.Implicit` places the breakpoint automatically at the end of the input, and the cache entry it writes is an explicit cache entry with the requested TTL. This example requests a 1-hour explicit cache with automatic caching (the cached prefix must contain at least 1,024 tokens):

<!-- snippet: models-alibaba-5 -->
<a id='snippet-models-alibaba-5'></a>
```cs
// Demonstrates a 1-hour explicit cache with automatic caching. The cached prefix must contain at
// least 1,024 tokens. `mode: 'implicit'` only places the breakpoint automatically at the end of
// the input; the cache entry it writes is an explicit cache entry with the requested TTL.
var longDocument = string.Concat(
    Enumerable.Repeat("Paris is the capital of France. ", 400)
);

foreach (
    var question in new[] { "Summarize this document.", "What is the capital of France?" }
)
{
    var result = await Ai.GenerateTextAsync(
        new GenerateTextOptions
        {
            Model = AlibabaProvider.Create().LanguageModel("qwen4-max"),
            ProviderOptions = new AlibabaLanguageModelChatOptions
            {
                EnableThinking = false,
                PromptCacheOptions = new AlibabaPromptCacheOptions
                {
                    Mode = AlibabaPromptCacheMode.Implicit,
                    Ttl = AlibabaPromptCacheTtl.OneHour,
                },
            },
            Messages =
            [
                new UserModelMessage(longDocument),
                new AssistantModelMessage([
                    new AssistantTextPart("I have read the document."),
                ]),
                new UserModelMessage(question),
            ],
        }
    );

    var cacheWritesByTtl =
        result.FinalStep.Usage.Raw is { } raw
        && raw.TryGetProperty("prompt_tokens_details", out var promptTokensDetails)
        && promptTokensDetails.TryGetProperty("cache_creation", out var cacheCreation)
            ? cacheCreation.GetRawText()
            : null;

    Console.WriteLine("Question: " + question);
    Console.WriteLine(
        "Text: " + result.Text.Substring(0, Math.Min(80, result.Text.Length))
    );
    Console.WriteLine($"Cache read tokens: {result.Usage.CacheReadTokens ?? 0}");
    Console.WriteLine($"Cache write tokens: {result.Usage.CacheWriteTokens ?? 0}");
    Console.WriteLine($"Cache writes by TTL: {cacheWritesByTtl}");
    Console.WriteLine();
}
```
<sup><a href='/examples/ProviderDocs/AlibabaDocs.cs#L82-L134' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-alibaba-5' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

## Video input

A language model accepts a `video/mp4` file part with a remote URL alongside text:

<!-- snippet: models-alibaba-6 -->
<a id='snippet-models-alibaba-6'></a>
```cs
var result = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = AlibabaProvider.Create().LanguageModel("qwen4-max"),
        Messages =
        [
            new UserModelMessage([
                new TextContentPart("Describe what happens in this video."),
                new FileContentPart(
                    "video/mp4",
                    "https://help-static-aliyun-doc.aliyuncs.com/file-manage-files/en-US/20250415/nvwkcj/test.mp4",
                    null,
                    null
                ),
            ]),
        ],
    }
);

Console.WriteLine("Text:");
Console.WriteLine(result.Text);
Console.WriteLine();
Console.WriteLine(
    $"Token usage: {result.Usage.InputTokens} in, {result.Usage.OutputTokens} out"
);
```
<sup><a href='/examples/ProviderDocs/AlibabaDocs.cs#L139-L165' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-alibaba-6' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

## Embedding models

`Embedding(id)` and `EmbeddingModel(id)` create an `AlibabaEmbeddingModel` for text embeddings:

<!-- snippet: models-alibaba-3 -->
<a id='snippet-models-alibaba-3'></a>
```cs
var model = AlibabaProvider.Create().Embedding("text-embedding-v4");
```
<sup><a href='/examples/ProviderDocs/AlibabaDocs.cs#L47-L49' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-alibaba-3' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

Alibaba text embedding models take up to 10 values per call. A call with more throws `TooManyEmbeddingValuesForCallException`. `EmbedMany` splits larger batches and sends them one after the other.

Set these on `AlibabaEmbeddingModelOptions` and assign it to `ProviderOptions` as it is:

| Option | Request field | Description |
| --- | --- | --- |
| `TextType` (`AlibabaEmbeddingTextType`) | `parameters.text_type` | `Query` or `Document`. Tells query text from document text for asymmetric retrieval. Defaults to `Document`. |
| `Dimension` | `parameters.dimension` | The dimension of the output vectors. Defaults to 1024. `text-embedding-v4` also supports 1536 and 2048. It wins over the `Dimensions` of the call. |
| `OutputType` (`AlibabaEmbeddingOutputType`) | `parameters.output_type` | `Dense`, `Sparse` or `DenseAndSparse`. Defaults to `Dense`. |

Embeddings are dense number arrays, so `OutputType = AlibabaEmbeddingOutputType.Sparse` throws `UnsupportedFunctionalityException` before the request is sent. Use `DenseAndSparse` to get the dense vectors as embeddings and the sparse vectors in `providerMetadata.alibaba.sparseEmbeddings`. Each entry has `textIndex` and `sparseEmbedding`, a list of `{ index, value, token }`.

When the response has no `usage`, the token count is left unset. `EmbeddingResult.Response` holds the raw headers and body.

### Embedding Model Capabilities

<!-- model-capabilities:alibaba-embedding:start -->

| Model               | Default Dimensions | Flexible Dimensions                      | Max Values per Call |
| ------------------- | ------------------ | ---------------------------------------- | ------------------- |
| `text-embedding-v4` | 1024               | 64, 128, 256, 512, 768, 1024, 1536, 2048 | 10                  |
| `text-embedding-v3` | 1024               | 512, 768, 1024                           | 10                  |

<!-- model-capabilities:alibaba-embedding:end -->

The table above lists the currently documented Alibaba text embedding models. You can also pass any available provider model ID as a string.

## Video Model Capabilities

### Text-to-Video

<!-- model-capabilities:alibaba-video-t2v:start -->

| Model                   | Audio    | Resolution        | Duration |
| ----------------------- | -------- | ----------------- | -------- |
| `wan2.6-t2v`            | Yes      | 720P, 1080P       | 2-15s    |
| `wan2.5-t2v-preview`    | Yes      | 480P, 720P, 1080P | 5s, 10s  |
| `wan2.7-t2v`            | Yes      | 720P, 1080P       | 2-15s    |
| `wan2.7-t2v-2026-06-12` | Yes      | 720P, 1080P       | 2-15s    |
| `happywan`              | Optional | 480P, 720P, 1080P | 2-45s    |
| `happywan-prime`        | Optional | 480P, 720P, 1080P | 2-45s    |
| `happywan-prime-us`     | Optional | 480P, 720P, 1080P | 2-45s    |

<!-- model-capabilities:alibaba-video-t2v:end -->

### Image-to-Video (First Frame)

<!-- model-capabilities:alibaba-video-i2v:start -->

| Model              | Audio    | Resolution  | Duration |
| ------------------ | -------- | ----------- | -------- |
| `wan2.6-i2v`       | Yes      | 720P, 1080P | 2-15s    |
| `wan2.6-i2v-flash` | Optional | 720P, 1080P | 2-15s    |

<!-- model-capabilities:alibaba-video-i2v:end -->

### Reference-to-Video

<!-- model-capabilities:alibaba-video-r2v:start -->

| Model                   | Audio    | Resolution  | Duration                      |
| ----------------------- | -------- | ----------- | ----------------------------- |
| `wan2.6-r2v`            | Yes      | 720P, 1080P | 2-10s                         |
| `wan2.6-r2v-flash`      | Optional | 720P, 1080P | 2-10s                         |
| `wan2.7-r2v`            | Yes      | 720P, 1080P | 2-10s (with video ref), 2-15s |
| `wan2.7-r2v-2026-06-12` | Yes      | 720P, 1080P | 2-10s (with video ref), 2-15s |

<!-- model-capabilities:alibaba-video-r2v:end -->

The tables above list models available in the Singapore International region. You can also pass any available provider model ID as a string.

See the [Providers](providers.md) guide for authentication and provider options.

## Model capabilities

Use `AlibabaModelCapabilitiesLookup.Get(modelId)` from `Vercel.AI.Alibaba` to look up a model's declared capabilities and provider options, grouped by endpoint. It makes no API request and needs no configuration. It returns `null` for a model id the catalog does not list.

To read the fields that only Alibaba declares, cast a section: `AlibabaLanguageCapabilities` adds `StructuredOutput.JsonSchema`, `Reasoning.Preserved` and `Reasoning.PortableEfforts`; `AlibabaEmbeddingCapabilities` adds `Dimensions`, `MaxEmbeddingsPerCall` and `SupportsParallelCalls`; and `AlibabaVideoCapabilities` adds `AudioMode`, `ResolutionTiers` and `DurationRange`. For example, `(AlibabaLanguageCapabilities)model.Endpoints["chat"].Capabilities.Language!`.

```csharp
using Vercel.AI.Alibaba;

var model = AlibabaModelCapabilitiesLookup.Get("qwen-plus");
foreach (var (endpoint, metadata) in model?.Endpoints ?? [])
{
    Console.WriteLine($"{endpoint}: {metadata.Operation}");
}
```

See the [Alibaba Cloud Model Studio docs](https://www.alibabacloud.com/help/en/model-studio/models) for a full list of available models. You can also pass any available provider model ID as a string.

## Language Model Capabilities

<!-- model-capabilities:alibaba-language:start -->

<!-- model-capabilities:alibaba-language:end -->

## Video Capability Reference

<!-- model-capabilities:alibaba-video-all:start -->

| Model                   | Text Input | Image Input | First Frame | Last Frame | Reference Images | Reference Video | Audio | Aspect Ratio | Resolution | Duration | FPS | Seed |
| ----------------------- | ---------- | ----------- | ----------- | ---------- | ---------------- | --------------- | ----- | ------------ | ---------- | -------- | --- | ---- |
| `wan2.6-t2v`            | ✅          | ❌           | ❌           | ❌          | ❌                | ❌               | ✅     | ❌            | ✅          | ✅        | ❌   | ✅    |
| `wan2.5-t2v-preview`    | ✅          | ❌           | ❌           | ❌          | ❌                | ❌               | ✅     | ❌            | ✅          | ✅        | ❌   | ✅    |
| `wan2.7-t2v`            | ✅          | ❌           | ❌           | ❌          | ❌                | ❌               | ✅     | ✅            | ✅          | ✅        | ❌   | ✅    |
| `wan2.7-t2v-2026-06-12` | ✅          | ❌           | ❌           | ❌          | ❌                | ❌               | ✅     | ✅            | ✅          | ✅        | ❌   | ✅    |
| `wan2.6-i2v`            | ✅          | ✅           | ✅           | ❌          | ❌                | ❌               | ✅     | ❌            | ✅          | ✅        | ❌   | ✅    |
| `wan2.6-i2v-flash`      | ✅          | ✅           | ✅           | ❌          | ❌                | ❌               | ✅     | ❌            | ✅          | ✅        | ❌   | ✅    |
| `wan2.6-r2v`            | ✅          | ❌           | ❌           | ❌          | ✅                | ✅               | ✅     | ❌            | ✅          | ✅        | ❌   | ✅    |
| `wan2.6-r2v-flash`      | ✅          | ❌           | ❌           | ❌          | ✅                | ✅               | ✅     | ❌            | ✅          | ✅        | ❌   | ✅    |
| `wan2.7-r2v`            | ✅          | ❌           | ✅           | ❌          | ✅                | ✅               | ✅     | ✅            | ✅          | ✅        | ❌   | ✅    |
| `wan2.7-r2v-2026-06-12` | ✅          | ❌           | ✅           | ❌          | ✅                | ✅               | ✅     | ✅            | ✅          | ✅        | ❌   | ✅    |
| `wan3.0-video`          | ✅          | ✅           | ✅           | ✅          | ✅                | ✅               | ✅     | ✅            | ✅          | ✅        | ❌   | ✅    |
| `happywan`              | ✅          | ✅           | ✅           | ✅          | ✅                | ✅               | ✅     | ✅            | ✅          | ✅        | ❌   | ✅    |
| `happywan-prime`        | ✅          | ✅           | ✅           | ✅          | ✅                | ✅               | ✅     | ✅            | ✅          | ✅        | ❌   | ✅    |
| `happywan-prime-us`     | ✅          | ✅           | ✅           | ✅          | ✅                | ✅               | ✅     | ✅            | ✅          | ✅        | ❌   | ✅    |

<!-- model-capabilities:alibaba-video-all:end -->

## Provider Option Reference

The following option definitions are generated from the provider catalog.

<!-- model-capabilities:alibaba-provider-options:start -->

| Operation | Option               | Description                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                         |
| --------- | -------------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| language  | `enableThinking`     | Enable thinking/reasoning mode for supported models. When enabled, the model generates reasoning content before the response.                                                                                                                                                                                                                                                                                                                                                                                                                                                       |
| language  | `thinkingBudget`     | Maximum number of reasoning tokens to generate.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                     |
| language  | `reasoningEffort`    | Reasoning effort level, sent as `reasoning_effort` as given: `none`, `minimal`, `low`, `medium`, `high`, `xhigh`, or `max`. Some models reject values they do not support, and some reject it together with `thinkingBudget`. `none` disables thinking on models that can turn it off.                                                                                                                                                                                                                                                                                              |
| language  | `promptCacheOptions` | Request-level prompt cache settings, sent as `prompt_cache_options`. `mode: implicit` places an automatic cache breakpoint at the end of the input; `mode: explicit` caches only at `cacheControl` breakpoints. `ttl` (`5m` or `1h`, default `5m`) applies to every breakpoint in the request.                                                                                                                                                                                                                                                                                      |
| language  | `preserveThinking`   | Whether to preserve reasoning from previous assistant messages. When enabled, historical reasoning is sent separately as `reasoning_content` and Alibaba receives `preserve_thinking: true`. Defaults to `true` for models that support preserved thinking; set to `false` to opt out.                                                                                                                                                                                                                                                                                              |
| language  | `parallelToolCalls`  | Whether to enable parallel function calling during tool use.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                        |
| embedding | `textType`           | Differentiates query text from document text for asymmetric retrieval tasks. Defaults to `document`.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                |
| embedding | `dimension`          | The dimension of the output embedding vectors. Defaults to 1024. `text-embedding-v4` also supports 1536 and 2048 dimensions.                                                                                                                                                                                                                                                                                                                                                                                                                                                        |
| embedding | `outputType`         | The output vector type. Defaults to `dense`. Sparse-only output is not supported by the AI SDK embedding interface, which requires dense number arrays.                                                                                                                                                                                                                                                                                                                                                                                                                             |
| video     | `negativePrompt`     | Negative prompt to specify what to avoid (max 500 chars).                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                           |
| video     | `audioUrl`           | URL to audio file for audio-video sync (WAV/MP3, 3-30s, max 15MB).                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                  |
| video     | `promptExtend`       | Enable prompt extension/rewriting for better generation. Defaults to true.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                          |
| video     | `shotType`           | Shot type: 'single' for single-shot or 'multi' for multi-shot narrative (wan2.6 and earlier; wan2.7 models describe shot structure in the prompt).                                                                                                                                                                                                                                                                                                                                                                                                                                  |
| video     | `watermark`          | Whether to add watermark to generated video. Defaults to false.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                     |
| video     | `audio`              | Enable audio generation (wan2.6 I2V/R2V and wan3 models; wan2.7 models always generate audio). Defaults to true on wan3.                                                                                                                                                                                                                                                                                                                                                                                                                                                            |
| video     | `referenceUrls`      | Reference URLs for reference-to-video mode (wan2.6 models). Array of URLs to images (0-5) and/or videos (0-3), max 5 total. Use character identifiers (character1, character2) in prompts to reference them.                                                                                                                                                                                                                                                                                                                                                                        |
| video     | `media`              | Explicit media array (wan2.7 and wan3 models). Overrides the automatic mapping from `inputReferences` and `frameImages`. Use `Image 1`, `Video 1`, etc. in prompts to reference media items (images, videos, and audio are counted separately, in array order). `reference_audio`, `file`, and `link` are wan3-only. `file` and `link` have no top-level call option, so they can only be passed here; audio references can also be passed as `inputReferences` with an `audio/*` media type. wan3 also rejects mixing `reference_*`/`file`/`link` with `first_frame`/`last_frame`. |
| video     | `ratio`              | Aspect ratio (wan2.7 text-to-video and reference-to-video models, and every wan3 generation). `adaptive` and `21:9` are wan3-only, and `adaptive` is its default.                                                                                                                                                                                                                                                                                                                                                                                                                   |
| video     | `referenceTaskType`  | Task type for wan3 models such as HappyWan. `auto` (the default) infers the task from the media. `edit` changes an input video and requires `ratio: 'adaptive'` and `duration: -1`. `extend` continues an input video and requires `ratio: 'adaptive'`. Text-to-video and image-to-video requests must use `auto`.                                                                                                                                                                                                                                                                  |
| video     | `returnLastFrame`    | Return the last frame of the generated video as a JPEG (wan3 models such as HappyWan). Its URL is returned as `providerMetadata.alibaba.lastFrameUrl`. Defaults to false.                                                                                                                                                                                                                                                                                                                                                                                                           |
| video     | `outputFormat`       | Output container for wan3 models such as HappyWan. Defaults to `mp4`.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                               |
| video     | `pollIntervalMs`     | Polling interval in milliseconds. Defaults to 5000 (5 seconds).                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                     |
| video     | `pollTimeoutMs`      | Maximum wait time in milliseconds for video generation. Defaults to 600000 (10 minutes).                                                                                                                                                                                                                                                                                                                                                                                                                                                                                            |

<!-- model-capabilities:alibaba-provider-options:end -->
