# Together AI

`TogetherAIProvider` in the `Vercel.AI.TogetherAI` namespace creates the Together AI models that this port implements. The API reference lists every option: [TogetherAIProvider](/api/Vercel.AI.TogetherAI/TogetherAIProvider/).

Browse the upstream catalog of Together AI models and their pricing on the [Vercel AI Gateway models page](https://vercel.com/ai-gateway/models).

## Models

| Kind | Factory method | Model ids in this port's tests and docs |
| --- | --- | --- |
| Language | `CreateChatModel` | `together-chat-model` |
| Reranking | `RerankingModel` | `rerank-model`, `Salesforce/Llama-Rank-v1` |

A model id in the table is one that the tests or docs use. It is not the complete list of ids the provider accepts. Pass any id that the provider documents.

## Example

Language model:

<!-- snippet: models-together-ai-1 -->
<a id='snippet-models-together-ai-1'></a>
```cs
var model = TogetherAIProvider.Create().CreateChatModel("together-chat-model");
var result = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = model,
        Prompt = "Invent a new holiday and describe its traditions.",
    }
);

Console.WriteLine(result.Text);
```
<sup><a href='/examples/ProviderDocs/TogetherAiDocs.cs#L18-L29' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-together-ai-1' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

See the [Providers](providers.md) guide for authentication and provider options.

## Model capabilities

Use `TogetherAIModelCapabilitiesLookup.Get(modelId)` from `Vercel.AI.TogetherAI` to look up a model's declared capabilities and provider options, grouped by endpoint. It makes no API request and needs no configuration. It returns `null` for a model id the catalog does not list.

```csharp
using Vercel.AI.TogetherAI;

var model = TogetherAIModelCapabilitiesLookup.Get("openai/gpt-oss-120b");
foreach (var (endpoint, metadata) in model?.Endpoints ?? [])
{
    Console.WriteLine($"{endpoint}: {metadata.Operation}");
}
```

A model listed for the `completion` API also reports a `completion` endpoint, which declares no image input, object generation, tool or reasoning support and keeps only the `echo`, `logitBias`, `suffix` and `user` options. Language models appear only when the catalog lists them. The language section of the `chat` endpoint of a Together AI result is a `TogetherAILanguageCapabilities`, which adds `StructuredOutput.JsonSchema`. The image section is a `TogetherAIImageCapabilities`, which adds `Diffusion` and `EditingDescription`. Cast them to read these. The `completion` endpoint's language section is a plain `LanguageCapabilities`, so do not cast it.

### Language models

<!-- model-capabilities:togetherai-language:start -->

| Model                                               | Image Input | Object Generation | Tool Usage | Tool Streaming |
| --------------------------------------------------- | ----------- | ----------------- | ---------- | -------------- |
| `moonshotai/Kimi-K2.5`                              | ✅           | ✅                 | ✅          | ✅              |
| `Qwen/Qwen3.5-397B-A17B`                            | ✅           | ✅                 | ✅          | ✅              |
| `MiniMaxAI/MiniMax-M2.5`                            | ❌           | ✅                 | ✅          | ✅              |
| `zai-org/GLM-5`                                     | ❌           | ✅                 | ✅          | ✅              |
| `deepseek-ai/DeepSeek-V3.1`                         | ❌           | ✅                 | ✅          | ✅              |
| `openai/gpt-oss-120b`                               | ❌           | ✅                 | ✅          | ✅              |
| `openai/gpt-oss-20b`                                | ❌           | ✅                 | ✅          | ✅              |
| `meta-llama/Llama-4-Maverick-17B-128E-Instruct-FP8` | ✅           | ✅                 | ✅          | ✅              |

<!-- model-capabilities:togetherai-language:end -->

The table above lists popular models. See the [Together.ai docs](https://docs.together.ai/docs/serverless-models) for a full list of available models. You can also pass any available provider model ID as a string.

### Supported Image Editing Models

<!-- model-capabilities:togetherai-image-editing:start -->

| Model                                  | Description                                             |
| -------------------------------------- | ------------------------------------------------------- |
| `black-forest-labs/FLUX.1-kontext-pro` | Production quality, balanced speed                      |
| `black-forest-labs/FLUX.1-kontext-max` | Maximum image fidelity                                  |
| `black-forest-labs/FLUX.1-kontext-dev` | Development and experimentation                         |
| `black-forest-labs/FLUX.2-pro`         | High fidelity single-image editing                      |
| `black-forest-labs/FLUX.2-flex`        | Single-image editing with adjustable steps and guidance |

<!-- model-capabilities:togetherai-image-editing:end -->

`SupportsFileInputs` reports `true` for these models and `SupportsMaskInputs` reports `false`. The provider sends the first input image as `image_url`, so it takes a single input image per request. FLUX.2 Dev and `google/gemini-3-pro-image` require `reference_images`, which this mapping does not send, so their file input capability is `false`. Unrecognized model IDs report `null` (unknown), including IDs under a known provider namespace.

### Image models

Together.ai image models support various image dimensions that vary by model. Common sizes include 512x512, 768x768, and 1024x1024, with some models supporting up to 1792x1792. The default size is 1024x1024.

<!-- model-capabilities:togetherai-image:start -->

| Model                                      | Sizes                                                               | Image Editing | Mask Input | Max Images Per Call |
| ------------------------------------------ | ------------------------------------------------------------------- | ------------- | ---------- | ------------------- |
| `stabilityai/stable-diffusion-xl-base-1.0` | Explicit width and height; accepted dimensions depend on the model. | ❌             | ❌          | 1                   |
| `black-forest-labs/FLUX.1-dev`             | Explicit width and height; accepted dimensions depend on the model. | ❌             | ❌          | 1                   |
| `black-forest-labs/FLUX.1-dev-lora`        | Explicit width and height; accepted dimensions depend on the model. | ❌             | ❌          | 1                   |
| `black-forest-labs/FLUX.1-schnell`         | Explicit width and height; accepted dimensions depend on the model. | ❌             | ❌          | 1                   |
| `black-forest-labs/FLUX.1-canny`           | Explicit width and height; accepted dimensions depend on the model. | ✅             | ❌          | 1                   |
| `black-forest-labs/FLUX.1-depth`           | Explicit width and height; accepted dimensions depend on the model. | ✅             | ❌          | 1                   |
| `black-forest-labs/FLUX.1-redux`           | Explicit width and height; accepted dimensions depend on the model. | ✅             | ❌          | 1                   |
| `black-forest-labs/FLUX.1.1-pro`           | Explicit width and height; accepted dimensions depend on the model. | ❌             | ❌          | 1                   |
| `black-forest-labs/FLUX.1-pro`             | Explicit width and height; accepted dimensions depend on the model. | ❌             | ❌          | 1                   |
| `black-forest-labs/FLUX.1-schnell-Free`    | Explicit width and height; accepted dimensions depend on the model. | ❌             | ❌          | 1                   |
| `black-forest-labs/FLUX.1-kontext-pro`     | Explicit width and height; accepted dimensions depend on the model. | ✅             | ❌          | 1                   |
| `black-forest-labs/FLUX.1-kontext-max`     | Explicit width and height; accepted dimensions depend on the model. | ✅             | ❌          | 1                   |
| `black-forest-labs/FLUX.1-kontext-dev`     | Explicit width and height; accepted dimensions depend on the model. | ✅             | ❌          | 1                   |
| `black-forest-labs/FLUX.2-pro`             | Explicit width and height; accepted dimensions depend on the model. | ✅             | ❌          | 1                   |
| `black-forest-labs/FLUX.2-flex`            | Explicit width and height; accepted dimensions depend on the model. | ✅             | ❌          | 1                   |
| `black-forest-labs/FLUX.2-dev`             | Explicit width and height; accepted dimensions depend on the model. | ❌             | ❌          | 1                   |
| `google/gemini-3-pro-image`                | Explicit width and height; accepted dimensions depend on the model. | ❌             | ❌          | 1                   |

<!-- model-capabilities:togetherai-image:end -->

See the [Together.ai models page](https://docs.together.ai/docs/serverless-models#image-models) for a full list of available image models and their capabilities.

### Embedding models

<!-- model-capabilities:togetherai-embedding:start -->

| Model                                     | Dimensions | Max Tokens |
| ----------------------------------------- | ---------- | ---------- |
| `BAAI/bge-large-en-v1.5`                  | 1024       | 512        |
| `Alibaba-NLP/gte-modernbert-base`         | 768        | 8192       |
| `intfloat/multilingual-e5-large-instruct` | 1024       | 514        |

<!-- model-capabilities:togetherai-embedding:end -->

For a complete list of available embedding models, see the [Together.ai models page](https://docs.together.ai/docs/serverless-models#embedding-models).

### Reranking models

<!-- model-capabilities:togetherai-reranking:start -->

| Model                                 | Text Documents | Object Documents | Top N |
| ------------------------------------- | -------------- | ---------------- | ----- |
| `Salesforce/Llama-Rank-v1`            | ✅              | ✅                | ✅     |
| `mixedbread-ai/Mxbai-Rerank-Large-V2` | ✅              | ✅                | ✅     |

<!-- model-capabilities:togetherai-reranking:end -->

## Provider Option Reference

The following option definitions are generated from the provider catalog.

<!-- model-capabilities:togetherai-provider-options:start -->

| Operation | Option                   | Description                                                                                                                                                                                                    |
| --------- | ------------------------ | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| embedding | `dimensions`             | The number of dimensions the resulting output embeddings should have. Only supported in text-embedding-3 and later models.                                                                                     |
| embedding | `user`                   | A unique identifier representing your end-user, which can help providers to monitor and detect abuse.                                                                                                          |
| language  | `user`                   | A unique identifier representing your end-user, which can help providers to monitor and detect abuse.                                                                                                          |
| language  | `reasoningEffort`        | Reasoning effort for reasoning models. Defaults to `medium`. Set to `null` to send `"reasoning_effort": null`, for providers that treat an explicit `null` differently from an omitted field.                  |
| language  | `textVerbosity`          | Controls the verbosity of the generated text. Defaults to `medium`.                                                                                                                                            |
| language  | `strictJsonSchema`       | Whether to use strict JSON schema validation. When true, the model uses constrained decoding to guarantee schema compliance. Only used when the provider supports structured outputs and a schema is provided. |
| language  | `echo`                   | Echo back the prompt in addition to the completion.                                                                                                                                                            |
| language  | `logitBias`              | Modify the likelihood of specified tokens appearing in the completion. Accepts a JSON object that maps tokens (specified by their token ID in the GPT tokenizer) to an associated bias value from -100 to 100. |
| language  | `suffix`                 | The suffix that comes after a completion of inserted text.                                                                                                                                                     |
| image     | `steps`                  | Number of generation steps. Higher values can improve quality.                                                                                                                                                 |
| image     | `guidance`               | Guidance scale for image generation.                                                                                                                                                                           |
| image     | `negative_prompt`        | Negative prompt to guide what to avoid.                                                                                                                                                                        |
| image     | `disable_safety_checker` | Disable the safety checker for image generation. When true, the API will not reject images flagged as potentially NSFW. Not available for Flux Schnell Free and Flux Pro models.                               |
| reranking | `rankFields`             | List of keys in the JSON Object document to rank by. Defaults to use all supplied keys for ranking.                                                                                                            |

<!-- model-capabilities:togetherai-provider-options:end -->
