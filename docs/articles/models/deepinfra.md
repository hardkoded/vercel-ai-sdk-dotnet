# DeepInfra

`DeepInfraProvider` in the `Vercel.AI.DeepInfra` namespace creates the DeepInfra models that this port implements. The API reference lists every option: [DeepInfraProvider](/api/Vercel.AI.DeepInfra/DeepInfraProvider/).

Browse the upstream catalog of DeepInfra models and their pricing on the [Vercel AI Gateway models page](https://vercel.com/ai-gateway/models).

## Models

| Kind | Factory method | Model ids in this port's tests and docs |
| --- | --- | --- |
| Language | `LanguageModel` | `google/gemma-2-9b-it`, `mistralai/Mixtral-8x7B-Instruct-v0.1`, `deepinfra-chat-model` |
| Image | `ImageModel` | `deepinfra-image-model` |

A model id in the table is one that the tests or docs use. It is not the complete list of ids the provider accepts. Pass any id that the provider documents.

## Example

Language model:

<!-- snippet: models-deepinfra-1 -->
<a id='snippet-models-deepinfra-1'></a>
```cs
var model = DeepInfraProvider.Create().LanguageModel("google/gemma-2-9b-it");
var result = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = model,
        Prompt = "Invent a new holiday and describe its traditions.",
    }
);

Console.WriteLine(result.Text);
```
<sup><a href='/examples/ProviderDocs/DeepinfraDocs.cs#L18-L29' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-deepinfra-1' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

See the [Providers](providers.md) guide for authentication and provider options.

An image call throws `InvalidArgumentException` before any request when a `deepinfra` option has the wrong type, for example `guidance: "high"`. It throws `ApiException` ("Invalid JSON response") when a generation response has no `images`, or an edit response lacks `data[].b64_json`.

## Model capabilities

Use `DeepInfraModelCapabilitiesLookup.Get(modelId)` from `Vercel.AI.DeepInfra` to look up a model's declared capabilities and provider options, grouped by endpoint. It makes no API request and needs no configuration. It returns `null` for a model id the catalog does not list.

```csharp
using Vercel.AI.DeepInfra;

var model = DeepInfraModelCapabilitiesLookup.Get("meta-llama/Llama-3.3-70B-Instruct");
if (model is not null)
{
    foreach (var (endpoint, metadata) in model.Endpoints)
    {
        Console.WriteLine($"{endpoint}: {metadata.Operation}");
    }
}
```

### Language models

<!-- model-capabilities:deepinfra-language:start -->

| Model                                               | Image Input | Object Generation | Tool Usage | Tool Streaming |
| --------------------------------------------------- | ----------- | ----------------- | ---------- | -------------- |
| `deepseek-ai/DeepSeek-V3`                           | ❌           | ✅                 | ✅          | ✅              |
| `deepseek-ai/DeepSeek-R1`                           | ❌           | ❌                 | ❌          | ❌              |
| `deepseek-ai/DeepSeek-R1-Distill-Llama-70B`         | ❌           | ❌                 | ❌          | ❌              |
| `deepseek-ai/DeepSeek-R1-Turbo`                     | ❌           | ❌                 | ❌          | ❌              |
| `google/codegemma-7b-it`                            | ❌           | ❌                 | ❌          | ❌              |
| `google/gemma-2-9b-it`                              | ❌           | ❌                 | ❌          | ❌              |
| `meta-llama/Llama-3.2-11B-Vision-Instruct`          | ✅           | ✅                 | ❌          | ❌              |
| `meta-llama/Llama-3.2-90B-Vision-Instruct`          | ✅           | ✅                 | ❌          | ❌              |
| `meta-llama/Llama-3.3-70B-Instruct-Turbo`           | ❌           | ✅                 | ✅          | ✅              |
| `meta-llama/Llama-3.3-70B-Instruct`                 | ❌           | ✅                 | ✅          | ✅              |
| `meta-llama/Llama-4-Maverick-17B-128E-Instruct-FP8` | ✅           | ❌                 | ❌          | ❌              |
| `meta-llama/Llama-4-Scout-17B-16E-Instruct`         | ✅           | ❌                 | ❌          | ❌              |
| `meta-llama/Meta-Llama-3.1-405B-Instruct`           | ❌           | ✅                 | ✅          | ✅              |
| `meta-llama/Meta-Llama-3.1-70B-Instruct-Turbo`      | ❌           | ✅                 | ✅          | ✅              |
| `meta-llama/Meta-Llama-3.1-70B-Instruct`            | ❌           | ✅                 | ✅          | ✅              |
| `meta-llama/Meta-Llama-3.1-8B-Instruct-Turbo`       | ❌           | ✅                 | ✅          | ❌              |
| `meta-llama/Meta-Llama-3.1-8B-Instruct`             | ❌           | ✅                 | ✅          | ✅              |
| `microsoft/WizardLM-2-8x22B`                        | ❌           | ❌                 | ❌          | ❌              |
| `mistralai/Mixtral-8x7B-Instruct-v0.1`              | ❌           | ✅                 | ✅          | ❌              |
| `nvidia/Llama-3.1-Nemotron-70B-Instruct`            | ❌           | ✅                 | ✅          | ❌              |
| `Qwen/Qwen2-7B-Instruct`                            | ❌           | ✅                 | ❌          | ❌              |
| `Qwen/Qwen2.5-72B-Instruct`                         | ❌           | ✅                 | ✅          | ✅              |
| `Qwen/Qwen2.5-Coder-32B-Instruct`                   | ❌           | ✅                 | ❌          | ❌              |
| `Qwen/QwQ-32B-Preview`                              | ❌           | ✅                 | ❌          | ❌              |

<!-- model-capabilities:deepinfra-language:end -->

### Image models

<!-- model-capabilities:deepinfra-image:start -->

| Model                                  | Dimensions Specification | Notes                                                    | Image Editing | Mask Input | Max Images Per Call |
| -------------------------------------- | ------------------------ | -------------------------------------------------------- | ------------- | ---------- | ------------------- |
| `stabilityai/sd3.5`                    | Aspect Ratio             | Premium quality base model, 8B parameters                | ✅             | ✅          | 1                   |
| `black-forest-labs/FLUX-1.1-pro`       | Size                     | Latest state-of-art model with superior prompt following | ✅             | ✅          | 1                   |
| `black-forest-labs/FLUX-1-schnell`     | Size                     | Fast generation in 1-4 steps                             | ✅             | ✅          | 1                   |
| `black-forest-labs/FLUX-1-dev`         | Size                     | Optimized for anatomical accuracy                        | ✅             | ✅          | 1                   |
| `black-forest-labs/FLUX-pro`           | Size                     | Flagship Flux model                                      | ✅             | ✅          | 1                   |
| `black-forest-labs/FLUX.1-Kontext-dev` | Size                     | Image editing and transformation model                   | ✅             | ✅          | 1                   |
| `black-forest-labs/FLUX.1-Kontext-pro` | Size                     | Professional image editing and transformation            | ✅             | ✅          | 1                   |
| `stabilityai/sd3.5-medium`             | Aspect Ratio             | Balanced 2.5B parameter model                            | ✅             | ✅          | 1                   |
| `stabilityai/sdxl-turbo`               | Aspect Ratio             | Optimized for fast generation                            | ✅             | ✅          | 1                   |
| `Qwen/Qwen-Image-Edit`                 | Not declared             | Not declared                                             | ✅             | ✅          | 1                   |

<!-- model-capabilities:deepinfra-image:end -->

### Embedding models

<!-- model-capabilities:deepinfra-embedding:start -->

| Model                                                 | Dimensions | Max Tokens |
| ----------------------------------------------------- | ---------- | ---------- |
| `BAAI/bge-base-en-v1.5`                               | 768        | 512        |
| `BAAI/bge-large-en-v1.5`                              | 1024       | 512        |
| `BAAI/bge-m3`                                         | 1024       | 8192       |
| `intfloat/e5-base-v2`                                 | 768        | 512        |
| `intfloat/e5-large-v2`                                | 1024       | 512        |
| `intfloat/multilingual-e5-large`                      | 1024       | 512        |
| `sentence-transformers/all-MiniLM-L12-v2`             | 384        | 256        |
| `sentence-transformers/all-MiniLM-L6-v2`              | 384        | 256        |
| `sentence-transformers/all-mpnet-base-v2`             | 768        | 384        |
| `sentence-transformers/clip-ViT-B-32`                 | 512        | 77         |
| `sentence-transformers/clip-ViT-B-32-multilingual-v1` | 512        | 77         |
| `sentence-transformers/multi-qa-mpnet-base-dot-v1`    | 768        | 512        |
| `sentence-transformers/paraphrase-MiniLM-L6-v2`       | 384        | 128        |
| `shibing624/text2vec-base-chinese`                    | 768        | 512        |
| `thenlper/gte-base`                                   | 768        | 512        |
| `thenlper/gte-large`                                  | 1024       | 512        |

<!-- model-capabilities:deepinfra-embedding:end -->

## Provider Option Reference

The following option definitions are generated from the provider catalog.

<!-- model-capabilities:deepinfra-provider-options:start -->

| Operation | Option                | Description                                                                                                                                                                                                    |
| --------- | --------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| embedding | `dimensions`          | The number of dimensions the resulting output embeddings should have. Only supported in text-embedding-3 and later models.                                                                                     |
| embedding | `user`                | A unique identifier representing your end-user, which can help providers to monitor and detect abuse.                                                                                                          |
| language  | `user`                | A unique identifier representing your end-user, which can help providers to monitor and detect abuse.                                                                                                          |
| language  | `reasoningEffort`     | Reasoning effort for reasoning models. Defaults to `medium`. Set to `null` to send `"reasoning_effort": null`, for providers that treat an explicit `null` differently from an omitted field.                  |
| language  | `textVerbosity`       | Controls the verbosity of the generated text. Defaults to `medium`.                                                                                                                                            |
| language  | `strictJsonSchema`    | Whether to use strict JSON schema validation. When true, the model uses constrained decoding to guarantee schema compliance. Only used when the provider supports structured outputs and a schema is provided. |
| language  | `echo`                | Echo back the prompt in addition to the completion.                                                                                                                                                            |
| language  | `logitBias`           | Modify the likelihood of specified tokens appearing in the completion. Accepts a JSON object that maps tokens (specified by their token ID in the GPT tokenizer) to an associated bias value from -100 to 100. |
| language  | `suffix`              | The suffix that comes after a completion of inserted text.                                                                                                                                                     |
| image     | `negative_prompt`     | negative_prompt                                                                                                                                                                                                |
| image     | `num_inference_steps` | num_inference_steps                                                                                                                                                                                            |
| image     | `guidance_scale`      | guidance_scale                                                                                                                                                                                                 |
| image     | `guidance`            | guidance                                                                                                                                                                                                       |
| image     | `response_format`     | response_format                                                                                                                                                                                                |
| image     | `quality`             | quality                                                                                                                                                                                                        |
| image     | `style`               | style                                                                                                                                                                                                          |
| image     | `user`                | user                                                                                                                                                                                                           |

<!-- model-capabilities:deepinfra-provider-options:end -->
