# Fireworks

`FireworksProvider` in the `Vercel.AI.Fireworks` namespace creates the Fireworks models that this port implements. The API reference lists every option: [FireworksProvider](/api/Vercel.AI.Fireworks/FireworksProvider/).

Browse the upstream catalog of Fireworks models and their pricing on the [Vercel AI Gateway models page](https://vercel.com/ai-gateway/models).

## Models

| Kind | Factory method | Model ids in this port's tests and docs |
| --- | --- | --- |
| Language | `LanguageModel` | `fireworks-chat-model`, `accounts/fireworks/models/gpt-oss-120b` |

A model id in the table is one that the tests or docs use. It is not the complete list of ids the provider accepts. Pass any id that the provider documents.

## Example

Language model:

<!-- snippet: models-fireworks-1 -->
<a id='snippet-models-fireworks-1'></a>
```cs
var model = FireworksProvider.Create().LanguageModel("fireworks-chat-model");
var result = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = model,
        Prompt = "Invent a new holiday and describe its traditions.",
    }
);

Console.WriteLine(result.Text);
```
<sup><a href='/examples/ProviderDocs/FireworksDocs.cs#L18-L29' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-fireworks-1' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

See the [Providers](providers.md) guide for authentication and provider options.

## Model capabilities

Use `FireworksModelCapabilitiesLookup.Get(modelId)` from `Vercel.AI.Fireworks` to look up a model's declared capabilities and provider options, grouped by endpoint. It makes no API request and needs no configuration. It returns `null` for a model id the catalog does not list.

For the maximum input tokens (`MaxTokens`), cast the embedding section: `(FireworksEmbeddingCapabilities)model.Endpoints["embedding"].Capabilities.Embedding!`.

```csharp
using Vercel.AI.Fireworks;

var model = FireworksModelCapabilitiesLookup.Get("accounts/fireworks/models/kimi-k2p6");
foreach (var (endpoint, metadata) in model?.Endpoints ?? [])
{
    Console.WriteLine($"{endpoint}: {metadata.Operation}");
}
```

A model listed for the `completion` API also reports a `completion` endpoint, which declares no image input, object generation, tool or reasoning support and keeps only the `echo`, `logitBias`, `suffix` and `user` options. The language section of the `chat` endpoint of a Fireworks result is a `FireworksLanguageCapabilities`, which adds `StructuredOutput.JsonSchema`. The image section is a `FireworksImageCapabilities`, which adds `Size`. Cast them to read these. The `completion` endpoint's language section is a plain `LanguageCapabilities`, so do not cast it:

```csharp
var language = model?.Endpoints["chat"].Capabilities.Language as FireworksLanguageCapabilities;
```

### Language models

<!-- model-capabilities:fireworks-language:start -->

| Model                                                      | Image Input | Object Generation | Tool Usage | Tool Streaming |
| ---------------------------------------------------------- | ----------- | ----------------- | ---------- | -------------- |
| `accounts/fireworks/models/deepseek-v3`                    | ❌           | ✅                 | ✅          | ❌              |
| `accounts/fireworks/models/llama-v3p3-70b-instruct`        | ❌           | ✅                 | ✅          | ❌              |
| `accounts/fireworks/models/llama-v3p2-3b-instruct`         | ❌           | ✅                 | ✅          | ❌              |
| `accounts/fireworks/models/llama-v3p1-405b-instruct`       | ❌           | ✅                 | ✅          | ✅              |
| `accounts/fireworks/models/llama-v3p1-8b-instruct`         | ❌           | ✅                 | ✅          | ❌              |
| `accounts/fireworks/models/mixtral-8x7b-instruct`          | ❌           | ✅                 | ✅          | ❌              |
| `accounts/fireworks/models/mixtral-8x22b-instruct`         | ❌           | ✅                 | ✅          | ❌              |
| `accounts/fireworks/models/mixtral-8x7b-instruct-hf`       | ❌           | ✅                 | ✅          | ❌              |
| `accounts/fireworks/models/qwen2p5-coder-32b-instruct`     | ❌           | ✅                 | ✅          | ❌              |
| `accounts/fireworks/models/qwen2p5-72b-instruct`           | ❌           | ✅                 | ✅          | ❌              |
| `accounts/fireworks/models/qwen-qwq-32b-preview`           | ❌           | ✅                 | ❌          | ❌              |
| `accounts/fireworks/models/qwen2-vl-72b-instruct`          | ✅           | ✅                 | ❌          | ❌              |
| `accounts/fireworks/models/llama-v3p2-11b-vision-instruct` | ✅           | ✅                 | ✅          | ❌              |
| `accounts/fireworks/models/qwq-32b`                        | ❌           | ✅                 | ❌          | ❌              |
| `accounts/fireworks/models/yi-large`                       | ❌           | ✅                 | ✅          | ❌              |
| `accounts/fireworks/models/kimi-k2-instruct`               | ❌           | ✅                 | ✅          | ❌              |
| `accounts/fireworks/models/kimi-k2-thinking`               | ❌           | ✅                 | ✅          | ❌              |
| `accounts/fireworks/models/kimi-k2p6`                      | ✅           | ✅                 | ✅          | ❌              |
| `accounts/fireworks/models/minimax-m2`                     | ❌           | ✅                 | ✅          | ❌              |
| `accounts/fireworks/models/firefunction-v1`                | ❌           | ✅                 | ✅          | ✅              |
| `accounts/fireworks/models/deepseek-r1`                    | ❌           | ✅                 | ❌          | ❌              |

<!-- model-capabilities:fireworks-language:end -->

The table above lists popular models. See the [Fireworks models page](https://fireworks.ai/models) for a full list of available models.

### Embedding models

<!-- model-capabilities:fireworks-embedding:start -->

| Model                            | Dimensions | Max Tokens |
| -------------------------------- | ---------- | ---------- |
| `nomic-ai/nomic-embed-text-v1.5` | 768        | 8192       |

<!-- model-capabilities:fireworks-embedding:end -->

For more embedding models, see the [Fireworks models page](https://fireworks.ai/models).

### Image models

<!-- model-capabilities:fireworks-image:start -->

| Model                                                        | Dimensions Specification | Image Editing |
| ------------------------------------------------------------ | ------------------------ | ------------- |
| `accounts/fireworks/models/flux-1-dev-fp8`                   | Aspect Ratio             | ❌             |
| `accounts/fireworks/models/flux-1-schnell-fp8`               | Aspect Ratio             | ❌             |
| `accounts/fireworks/models/flux-kontext-pro`                 | Aspect Ratio             | ✅             |
| `accounts/fireworks/models/flux-kontext-max`                 | Aspect Ratio             | ✅             |
| `accounts/fireworks/models/playground-v2-5-1024px-aesthetic` | Size                     | ❌             |
| `accounts/fireworks/models/japanese-stable-diffusion-xl`     | Size                     | ❌             |
| `accounts/fireworks/models/playground-v2-1024px-aesthetic`   | Size                     | ❌             |
| `accounts/fireworks/models/SSD-1B`                           | Size                     | ❌             |
| `accounts/fireworks/models/stable-diffusion-xl-1024-v1-0`    | Size                     | ❌             |

<!-- model-capabilities:fireworks-image:end -->

For more details, see the [Fireworks models page](https://fireworks.ai/models).

#### Stability AI Models

Fireworks also presents several Stability AI models backed by Stability AI API keys and endpoint. The Fireworks provider does not currently include support for these models:

<!-- model-capabilities:fireworks-stability:start -->

| Model                                  |
| -------------------------------------- |
| `accounts/stability/models/sd3-turbo`  |
| `accounts/stability/models/sd3-medium` |
| `accounts/stability/models/sd3`        |

<!-- model-capabilities:fireworks-stability:end -->

## Provider Option Reference

The following option definitions are generated from the provider catalog.

<!-- model-capabilities:fireworks-provider-options:start -->

| Operation | Option                | Description                                                                                                                                                                                                    |
| --------- | --------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| language  | `user`                | A unique identifier representing your end-user, which can help providers to monitor and detect abuse.                                                                                                          |
| language  | `reasoningEffort`     | Reasoning effort for reasoning models. Defaults to `medium`. Set to `null` to send `"reasoning_effort": null`, for providers that treat an explicit `null` differently from an omitted field.                  |
| language  | `textVerbosity`       | Controls the verbosity of the generated text. Defaults to `medium`.                                                                                                                                            |
| language  | `strictJsonSchema`    | Whether to use strict JSON schema validation. When true, the model uses constrained decoding to guarantee schema compliance. Only used when the provider supports structured outputs and a schema is provided. |
| language  | `echo`                | Echo back the prompt in addition to the completion.                                                                                                                                                            |
| language  | `logitBias`           | Modify the likelihood of specified tokens appearing in the completion. Accepts a JSON object that maps tokens (specified by their token ID in the GPT tokenizer) to an associated bias value from -100 to 100. |
| language  | `suffix`              | The suffix that comes after a completion of inserted text.                                                                                                                                                     |
| language  | `promptCacheKey`      | A stable key for routing requests with shared prompt prefixes to the same prompt cache.                                                                                                                        |
| language  | `serviceTier`         | Use Fireworks Priority serving path for higher reliability during peak traffic.                                                                                                                                |
| language  | `thinking`            | thinking                                                                                                                                                                                                       |
| language  | `reasoningHistory`    | reasoningHistory                                                                                                                                                                                               |
| embedding | `dimensions`          | The number of dimensions the resulting output embeddings should have. Only supported in text-embedding-3 and later models.                                                                                     |
| embedding | `user`                | A unique identifier representing your end-user, which can help providers to monitor and detect abuse.                                                                                                          |
| image     | `guidance_scale`      | Classifier-free guidance scale for the image diffusion process.                                                                                                                                                |
| image     | `num_inference_steps` | Number of denoising steps for the image generation process.                                                                                                                                                    |
| image     | `output_format`       | Desired output image format.                                                                                                                                                                                   |
| image     | `webhook_url`         | URL to receive webhook notifications for async Kontext requests.                                                                                                                                               |
| image     | `webhook_secret`      | Secret for webhook signature verification.                                                                                                                                                                     |
| image     | `prompt_upsampling`   | Whether Fireworks should automatically modify the prompt for more creative generation.                                                                                                                         |
| image     | `safety_tolerance`    | Moderation tolerance level for inputs and outputs.                                                                                                                                                             |
| image     | `cfg_scale`           | Guidance scale for legacy image_generation models.                                                                                                                                                             |
| image     | `steps`               | Number of generation steps for legacy image_generation models.                                                                                                                                                 |

<!-- model-capabilities:fireworks-provider-options:end -->
