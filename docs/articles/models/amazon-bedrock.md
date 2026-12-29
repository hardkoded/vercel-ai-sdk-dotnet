# Amazon Bedrock

`AmazonBedrockProvider` in the `Vercel.AI.AmazonBedrock` namespace creates the Amazon Bedrock models that this port implements. The API reference lists every option: [AmazonBedrockProvider](/api/Vercel.AI.AmazonBedrock/AmazonBedrockProvider/).

Browse the upstream catalog of Amazon Bedrock models and their pricing on the [Vercel AI Gateway models page](https://vercel.com/ai-gateway/models).

## Models

| Kind | Factory method | Model ids in this port's tests and docs |
| --- | --- | --- |
| Language | `Chat`, `LanguageModel` | `openai.gpt-oss-20b`, `anthropic.claude-3-haiku-20240307-v1:0` |
| Embedding | `EmbeddingModel` | `amazon.nova-2-multimodal-embeddings-v1:0`, `amazon.titan-embed-text-v2:0`, `amazon.titan-embed-text-v1` |
| Image | `Image` | `amazon.titan-image-generator`, `amazon.nova-canvas-v1:0` |
| Reranking | `RerankingModel` | `cohere.rerank-v3-5:0`, `amazon.rerank-v1:0` |

A model id in the table is one that the tests or docs use. It is not the complete list of ids the provider accepts. Pass any id that the provider documents.

## Example

Language model:

<!-- snippet: models-amazon-bedrock-1 -->
<a id='snippet-models-amazon-bedrock-1'></a>
```cs
var model = AmazonBedrockProvider.Create().LanguageModel("openai.gpt-oss-20b");
var result = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = model,
        Prompt = "Invent a new holiday and describe its traditions.",
    }
);

Console.WriteLine(result.Text);
```
<sup><a href='/examples/ProviderDocs/AmazonBedrockDocs.cs#L18-L29' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-amazon-bedrock-1' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

See the [Providers](providers.md) guide for authentication and provider options.

## Provider options

Pass these under the `amazon-bedrock` provider options key.

- `structuredOutputMode` is `outputFormat`, `jsonTool`, or `auto` (the default). Any other value, or a value that is not a string, throws `ArgumentException` before the request is sent.
- `serviceTier` is `reserved`, `priority`, `default`, or `flex`. Any other value throws `ArgumentException`.
- `requestMetadata` is an object whose values are all strings.

## Amazon Ergo

Call Amazon Ergo with an inference profile id such as `us.amazon.ergo-1.0` or `global.amazon.ergo-1.0`. The model always reasons, so `Reasoning = "none"` or `"minimal"` is sent as low effort with a warning. Set the effort (`low`, `medium`, `high`, `xhigh`, or `max`) with `Reasoning` or `reasoningConfig.maxReasoningEffort`. It is sent as a nested `reasoning.effort`. For a readable reasoning summary, set `additionalModelRequestFields` to `{ "reasoning": { "summary": "auto" } }`. The model accepts text input only and rejects `Temperature`, `TopP`, and `StopSequences` on Converse, so the provider removes them with a warning. When you set `MaxOutputTokens`, AWS recommends at least 8192, because reasoning uses part of the limit.

## Cache points

`AmazonBedrockApiTypes.CreateAmazonBedrockCachePoint(ttl)` is the C# name of upstream `createAmazonBedrockCachePoint`. It returns the complete `{ "cachePoint": { "type": "default", "ttl": ... } }` block. The `ttl` is `5m` or `1h`. When it is null, the `ttl` field is left out and Bedrock uses its default of five minutes. Pass the `cachePoint` value of the block, not the block itself, as the `cachePoint` provider option.

## Authentication

`AmazonBedrockOptions` signs requests with SigV4 unless an API key is set.

- `ApiKey` (or the `AWS_BEARER_TOKEN_BEDROCK` environment variable) sends a bearer token and takes precedence over SigV4.
- `Region` falls back to the `AWS_REGION` environment variable. There is no default region. SigV4 signing, a built host name and a reranking model need one, and throw `LoadSettingError` when neither is set. A bearer token sent to a `BaseUrl` needs none, except for reranking.
- `AccessKeyId`, `SecretAccessKey` and `SessionToken` fall back to the `AWS_ACCESS_KEY_ID`, `AWS_SECRET_ACCESS_KEY` and `AWS_SESSION_TOKEN` environment variables. When both `AccessKeyId` and `SecretAccessKey` are set in the options, only `SessionToken` from the options is used, and `AWS_SESSION_TOKEN` is ignored.
- `CredentialProvider` is the C# name of upstream `credentialProvider`. It resolves the keys before each request, and its keys replace the three static settings. The region still comes from `Region`. A failure is reported as `AWS credential provider failed: ...`.

## Citations

Set `citations.enabled` to `true` under the `amazonBedrock` (or `bedrock`) provider options of a document file part to turn on citations for that document. The document block then carries `citations: { enabled: true }`. A `text/plain` document with citations enabled is sent as `source.text`, because Bedrock reads its bytes as a PDF. Every other inline document is sent as `source.bytes`. A top-level-only media type such as `image`, `video` or `application` takes its subtype from the file bytes. When the bytes do not identify it, the call throws `UnsupportedFunctionalityException`.

Inline text (`FileContentPart.FromText`) is always sent as a document. A media type that is not full, such as `text`, counts as `text/plain`, and a media type that is not a document type, such as `image/png`, throws. A URL works only for an image or a video in an `s3://` bucket. A document URL, any other URL and a provider reference throw `UnsupportedFunctionalityException`.

## Model Capabilities

### Language models

<!-- model-capabilities:amazon-bedrock-language:start -->

| Model                                          | Image Input | Object Generation | Tool Usage | Tool Streaming |
| ---------------------------------------------- | ----------- | ----------------- | ---------- | -------------- |
| `amazon.titan-tg1-large`                       | ❌           | ❌                 | ❌          | ❌              |
| `amazon.titan-text-express-v1`                 | ❌           | ❌                 | ❌          | ❌              |
| `anthropic.claude-v2`                          | ❌           | ❌                 | ❌          | ❌              |
| `anthropic.claude-v2:1`                        | ❌           | ❌                 | ❌          | ❌              |
| `anthropic.claude-instant-v1`                  | ❌           | ❌                 | ❌          | ❌              |
| `anthropic.claude-haiku-4-5-20251001-v1:0`     | ✅           | ✅                 | ✅          | ✅              |
| `anthropic.claude-sonnet-4-5-20250929-v1:0`    | ✅           | ✅                 | ✅          | ✅              |
| `anthropic.claude-sonnet-4-20250514-v1:0`      | ✅           | ✅                 | ✅          | ✅              |
| `anthropic.claude-opus-4-20250514-v1:0`        | ✅           | ✅                 | ✅          | ✅              |
| `anthropic.claude-opus-4-1-20250805-v1:0`      | ✅           | ✅                 | ✅          | ✅              |
| `anthropic.claude-3-5-sonnet-20240620-v1:0`    | ✅           | ✅                 | ✅          | ✅              |
| `anthropic.claude-3-5-sonnet-20241022-v2:0`    | ✅           | ✅                 | ✅          | ✅              |
| `anthropic.claude-3-sonnet-20240229-v1:0`      | ✅           | ✅                 | ✅          | ✅              |
| `anthropic.claude-3-haiku-20240307-v1:0`       | ✅           | ✅                 | ✅          | ✅              |
| `anthropic.claude-3-opus-20240229-v1:0`        | ✅           | ✅                 | ✅          | ✅              |
| `cohere.command-text-v14`                      | ❌           | ❌                 | ❌          | ❌              |
| `cohere.command-light-text-v14`                | ❌           | ❌                 | ❌          | ❌              |
| `cohere.command-r-v1:0`                        | ❌           | ❌                 | ✅          | ❌              |
| `cohere.command-r-plus-v1:0`                   | ❌           | ❌                 | ✅          | ❌              |
| `meta.llama3-70b-instruct-v1:0`                | ❌           | ❌                 | ❌          | ❌              |
| `meta.llama3-8b-instruct-v1:0`                 | ❌           | ❌                 | ❌          | ❌              |
| `meta.llama3-1-405b-instruct-v1:0`             | ❌           | ❌                 | ❌          | ❌              |
| `meta.llama3-1-70b-instruct-v1:0`              | ❌           | ❌                 | ❌          | ❌              |
| `meta.llama3-1-8b-instruct-v1:0`               | ❌           | ❌                 | ❌          | ❌              |
| `meta.llama3-2-11b-instruct-v1:0`              | ❌           | ❌                 | ❌          | ❌              |
| `meta.llama3-2-1b-instruct-v1:0`               | ❌           | ❌                 | ❌          | ❌              |
| `meta.llama3-2-3b-instruct-v1:0`               | ❌           | ❌                 | ❌          | ❌              |
| `meta.llama3-2-90b-instruct-v1:0`              | ❌           | ❌                 | ❌          | ❌              |
| `mistral.mistral-7b-instruct-v0:2`             | ❌           | ❌                 | ❌          | ❌              |
| `mistral.mixtral-8x7b-instruct-v0:1`           | ❌           | ❌                 | ❌          | ❌              |
| `mistral.mistral-large-2402-v1:0`              | ❌           | ❌                 | ❌          | ❌              |
| `mistral.mistral-small-2402-v1:0`              | ❌           | ❌                 | ❌          | ❌              |
| `openai.gpt-oss-120b-1:0`                      | ❌           | ✅                 | ✅          | ✅              |
| `openai.gpt-oss-20b-1:0`                       | ❌           | ✅                 | ✅          | ✅              |
| `amazon.titan-text-lite-v1`                    | ❌           | ❌                 | ❌          | ❌              |
| `us.amazon.nova-premier-v1:0`                  | ✅           | ✅                 | ✅          | ✅              |
| `us.amazon.nova-pro-v1:0`                      | ✅           | ✅                 | ✅          | ✅              |
| `us.amazon.nova-micro-v1:0`                    | ❌           | ✅                 | ✅          | ✅              |
| `us.amazon.nova-lite-v1:0`                     | ✅           | ✅                 | ✅          | ✅              |
| `us.anthropic.claude-3-sonnet-20240229-v1:0`   | ✅           | ✅                 | ✅          | ✅              |
| `us.anthropic.claude-3-opus-20240229-v1:0`     | ✅           | ✅                 | ✅          | ✅              |
| `us.anthropic.claude-3-haiku-20240307-v1:0`    | ✅           | ✅                 | ✅          | ✅              |
| `us.anthropic.claude-3-5-sonnet-20240620-v1:0` | ✅           | ✅                 | ✅          | ✅              |
| `us.anthropic.claude-3-5-sonnet-20241022-v2:0` | ✅           | ✅                 | ✅          | ✅              |
| `us.anthropic.claude-sonnet-4-5-20250929-v1:0` | ✅           | ✅                 | ✅          | ✅              |
| `us.anthropic.claude-sonnet-4-20250514-v1:0`   | ✅           | ✅                 | ✅          | ✅              |
| `us.anthropic.claude-opus-4-20250514-v1:0`     | ✅           | ✅                 | ✅          | ✅              |
| `us.anthropic.claude-opus-4-1-20250805-v1:0`   | ✅           | ✅                 | ✅          | ✅              |
| `us.meta.llama3-2-11b-instruct-v1:0`           | ❌           | ✅                 | ✅          | ✅              |
| `us.meta.llama3-2-3b-instruct-v1:0`            | ❌           | ✅                 | ✅          | ✅              |
| `us.meta.llama3-2-90b-instruct-v1:0`           | ❌           | ✅                 | ✅          | ✅              |
| `us.meta.llama3-2-1b-instruct-v1:0`            | ❌           | ✅                 | ✅          | ✅              |
| `us.meta.llama3-1-8b-instruct-v1:0`            | ❌           | ✅                 | ✅          | ✅              |
| `us.meta.llama3-1-70b-instruct-v1:0`           | ❌           | ✅                 | ✅          | ✅              |
| `us.meta.llama3-3-70b-instruct-v1:0`           | ❌           | ✅                 | ✅          | ✅              |
| `us.deepseek.r1-v1:0`                          | ❌           | ✅                 | ✅          | ✅              |
| `us.mistral.pixtral-large-2502-v1:0`           | ✅           | ✅                 | ✅          | ✅              |
| `us.meta.llama4-scout-17b-instruct-v1:0`       | ❌           | ✅                 | ✅          | ✅              |
| `us.meta.llama4-maverick-17b-instruct-v1:0`    | ❌           | ✅                 | ✅          | ✅              |
| `us.amazon.ergo-1.0`                           | ❌           | ✅                 | ✅          | ✅              |
| `global.amazon.ergo-1.0`                       | ❌           | ✅                 | ✅          | ✅              |

<!-- model-capabilities:amazon-bedrock-language:end -->

The table above lists popular models. See the [Amazon Bedrock docs](https://docs.aws.amazon.com/bedrock/latest/userguide/conversation-inference-supported-models-features.html) for a full list of available models. You can also pass any available provider model ID as a string.

### Embedding models

<!-- model-capabilities:amazon-bedrock-embedding:start -->

| Model                          | Default Dimensions | Custom Dimensions |
| ------------------------------ | ------------------ | ----------------- |
| `amazon.titan-embed-text-v1`   | 1536               | ❌                 |
| `amazon.titan-embed-text-v2:0` | 1024               | ✅                 |
| `amazon.nova-embed-text-v2:0`  | 1024               | ✅                 |
| `cohere.embed-english-v3`      | 1024               | ❌                 |
| `cohere.embed-multilingual-v3` | 1024               | ❌                 |
| `cohere.embed-v4:0`            | 1536               | ✅                 |

<!-- model-capabilities:amazon-bedrock-embedding:end -->

### Reranking models

<!-- model-capabilities:amazon-bedrock-reranking:start -->

| Model                  | Text Documents | Object Documents | Top N |
| ---------------------- | -------------- | ---------------- | ----- |
| `amazon.rerank-v1:0`   | ✅              | ✅                | ✅     |
| `cohere.rerank-v3-5:0` | ✅              | ✅                | ✅     |

<!-- model-capabilities:amazon-bedrock-reranking:end -->

### Image models

<!-- model-capabilities:amazon-bedrock-image:start -->

| Model                     | Sizes                                                                                            | Image Editing | Mask Input | Max Images Per Call |
| ------------------------- | ------------------------------------------------------------------------------------------------ | ------------- | ---------- | ------------------- |
| `amazon.nova-canvas-v1:0` | 320–4096 pixels per side, divisible by 16; aspect ratio 1:4 to 4:1; fewer than 4,194,304 pixels. | ✅             | ✅          | 5                   |

<!-- model-capabilities:amazon-bedrock-image:end -->

### Bedrock Anthropic provider

<!-- model-capabilities:amazon-bedrock-anthropic:start -->

| Model                                          | Image Input | Object Generation | Tool Usage | Computer Use | Reasoning |
| ---------------------------------------------- | ----------- | ----------------- | ---------- | ------------ | --------- |
| `us.anthropic.claude-fable-5-1`                | ✅           | ✅                 | ✅          | ✅            | ✅         |
| `us.anthropic.claude-fable-5-2`                | ✅           | ✅                 | ✅          | ✅            | ✅         |
| `us.anthropic.claude-sonnet-5-5`               | ✅           | ✅                 | ✅          | ✅            | ✅         |
| `us.anthropic.claude-sonnet-5-6`               | ✅           | ✅                 | ✅          | ✅            | ✅         |
| `us.anthropic.claude-sonnet-5`                 | ✅           | ✅                 | ✅          | ✅            | ✅         |
| `us.anthropic.claude-haiku-5-5`                | ✅           | ✅                 | ✅          | ✅            | ✅         |
| `us.anthropic.claude-fable-5`                  | ✅           | ✅                 | ✅          | ✅            | ✅         |
| `us.anthropic.claude-opus-4-8`                 | ✅           | ✅                 | ✅          | ✅            | ✅         |
| `us.anthropic.claude-opus-4-7`                 | ✅           | ✅                 | ✅          | ✅            | ✅         |
| `us.anthropic.claude-opus-4-6-v1`              | ✅           | ✅                 | ✅          | ✅            | ✅         |
| `us.anthropic.claude-opus-4-5-20251101-v1:0`   | ✅           | ✅                 | ✅          | ✅            | ✅         |
| `us.anthropic.claude-sonnet-4-5-20250929-v1:0` | ✅           | ✅                 | ✅          | ✅            | ✅         |
| `us.anthropic.claude-opus-4-20250514-v1:0`     | ✅           | ✅                 | ✅          | ✅            | ✅         |
| `us.anthropic.claude-sonnet-4-20250514-v1:0`   | ✅           | ✅                 | ✅          | ✅            | ✅         |
| `us.anthropic.claude-opus-4-1-20250805-v1:0`   | ✅           | ✅                 | ✅          | ✅            | ✅         |
| `us.anthropic.claude-haiku-4-5-20251001-v1:0`  | ✅           | ✅                 | ✅          | ✅            | ✅         |
| `us.anthropic.claude-3-5-sonnet-20241022-v2:0` | ✅           | ✅                 | ✅          | ❌            | ❌         |

<!-- model-capabilities:amazon-bedrock-anthropic:end -->

The Bedrock Anthropic provider uses the native InvokeModel API and supports all features available in the Anthropic API, except for the Files API and MCP Connector, which are not supported on Bedrock.

### Bedrock Mantle provider

<!-- model-capabilities:amazon-bedrock-mantle:start -->

| Model                           | Chat Completions | Responses API |
| ------------------------------- | ---------------- | ------------- |
| `openai.gpt-oss-20b`            | ✅                | ✅             |
| `openai.gpt-oss-120b`           | ✅                | ✅             |
| `openai.gpt-oss-safeguard-20b`  | ✅                | ❌             |
| `openai.gpt-oss-safeguard-120b` | ✅                | ❌             |

<!-- model-capabilities:amazon-bedrock-mantle:end -->

The Bedrock Mantle provider uses the OpenAI-compatible API format. Models available through the Mantle endpoint may differ from those available through the Bedrock Converse API. Use the Mantle endpoint's model listing API to discover all available models.

## Provider Option Reference

The following option definitions are generated from the provider catalog.

<!-- model-capabilities:amazon-bedrock-provider-options:start -->

| Operation | Option                         | Description                                                            |
| --------- | ------------------------------ | ---------------------------------------------------------------------- |
| language  | `structuredOutputMode`         | Select native structured output or JSON tools.                         |
| language  | `additionalModelRequestFields` | Additional model-specific inference fields.                            |
| language  | `reasoningConfig`              | Thinking mode, budget, effort, and display.                            |
| language  | `anthropicBeta`                | Anthropic beta features to enable.                                     |
| language  | `serviceTier`                  | Request service tier.                                                  |
| language  | `requestMetadata`              | Invocation logging and cost attribution metadata.                      |
| embedding | `dimensions`                   | Titan v2 output dimensions.                                            |
| embedding | `normalize`                    | Normalize Titan v2 embeddings.                                         |
| embedding | `embeddingDimension`           | Nova output dimensions.                                                |
| embedding | `embeddingPurpose`             | Nova embedding purpose.                                                |
| embedding | `inputType`                    | Cohere embedding input type.                                           |
| embedding | `truncate`                     | Cohere or Nova truncation mode.                                        |
| embedding | `outputDimension`              | Cohere v4 output dimensions.                                           |
| image     | `quality`                      | Image quality.                                                         |
| image     | `negativeText`                 | Content to avoid.                                                      |
| image     | `cfgScale`                     | Prompt adherence scale.                                                |
| image     | `style`                        | Image generation style.                                                |
| image     | `taskType`                     | Generation, variation, inpainting, outpainting, or background removal. |
| image     | `maskPrompt`                   | Text describing the region to mask.                                    |
| image     | `outPaintingMode`              | Outpainting mode.                                                      |
| image     | `similarityStrength`           | Similarity to reference images.                                        |
| reranking | `nextToken`                    | Pagination token.                                                      |
| reranking | `additionalModelRequestFields` | Additional model-specific reranking fields.                            |

<!-- model-capabilities:amazon-bedrock-provider-options:end -->
