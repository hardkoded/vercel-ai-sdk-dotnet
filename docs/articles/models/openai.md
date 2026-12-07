# OpenAI

`OpenAIProvider` in the `Vercel.AI.OpenAI` namespace creates the OpenAI models that this port implements. The API reference lists every option: [OpenAIProvider](/api/Vercel.AI.OpenAI/OpenAIProvider/).

Browse the upstream catalog of OpenAI models and their pricing on the [Vercel AI Gateway models page](https://vercel.com/ai-gateway/models).

## Models

| Kind | Factory method | Model ids in this port's tests and docs |
| --- | --- | --- |
| Language | `ChatModel`, `LanguageModel`, `ResponsesModel` | `gpt-3.5-turbo`, [`gpt-4o`](https://vercel.com/ai-gateway/models/gpt-4o), [`gpt-5-mini`](https://vercel.com/ai-gateway/models/gpt-5-mini), `gpt-5.6`, [`gpt-5.3-codex`](https://vercel.com/ai-gateway/models/gpt-5.3-codex), [`gpt-5.2`](https://vercel.com/ai-gateway/models/gpt-5.2) |
| Embedding | `EmbeddingModel` | [`text-embedding-3-small`](https://vercel.com/ai-gateway/models/text-embedding-3-small), [`text-embedding-3-large`](https://vercel.com/ai-gateway/models/text-embedding-3-large) |
| Image | `ImageModel` | `gpt-image-99` |
| Decision | `DecisionModel` | [`gpt-6-luna`](https://vercel.com/ai-gateway/models/gpt-6-luna), `future-decisions-model` |

A model id in the table is one that the tests or docs use. It is not the complete list of ids the provider accepts. Pass any id that the provider documents. An id that links to the Vercel AI Gateway catalog has a Gateway slug listed there.

## Example

Language model:

<!-- snippet: models-openai-1 -->
<a id='snippet-models-openai-1'></a>
```cs
var model = OpenAIProvider.Create().ResponsesModel("gpt-3.5-turbo");
var result = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = model,
        Prompt = "Invent a new holiday and describe its traditions.",
    }
);

Console.WriteLine(result.Text);
```
<sup><a href='/examples/ProviderDocs/OpenaiDocs.cs#L18-L29' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-openai-1' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

See the [Providers](providers.md) guide for authentication and provider options.

## Decision model images

A decision state image part takes the file part provider option `openai.imageDetail` (`low`, `high`, `auto`, or `original`). The value is sent as `detail` on the `input_image` item. Without the option no `detail` is sent.

## Structured output schemas

OpenAI structured output does not accept `propertyNames` or regex lookaround in `pattern`, so both are removed before the schema is sent, with a `compatibility` warning. A non-null `propertyNames` that is a boolean or has no explicit `type: "string"` is rejected with an `AiSdkException`. A singleton local reference `allOf` (`{ "allOf": [{ "$ref": "#/definitions/person" }] }`, which Zod 4 emits for recursive schemas) becomes a direct `$ref`. At the schema root, the referenced definition is expanded in place, because OpenAI requires an object at the root.

## Model capabilities

Use `OpenAIModelCapabilitiesLookup.Get(modelId)` from `Vercel.AI.OpenAI` to look up a model's capabilities and provider options by endpoint. It makes no API request and needs no configuration. It returns `null` for a model id the catalog does not list.

```csharp
using Vercel.AI.OpenAI;

var model = OpenAIModelCapabilitiesLookup.Get("gpt-5.6");
Console.WriteLine(model?.Endpoints["responses"].Operation);
```

A language model has a `responses` and a `chat` endpoint, as far as the model supports them, and a `decision` endpoint when it can answer decision questions. The `responses` endpoint also carries the description and per-model support of each `providerOptions.openai` option. Image, embedding, transcription, speech translation and speech models have an endpoint of their own, and realtime models have `realtime` or `live`. The two aliases of the dated `gpt-image-2.5` models and `chatgpt-image-latest` resolve to an image endpoint.

The language section of the `responses` and `chat` endpoints is an `OpenAILanguageCapabilities`. It derives from the shared `LanguageCapabilities` and adds `ServiceTiers`, `PromptCache`, `Tools.WithReasoning`, and, on `responses` only, `Tools.Async` and `ConfigurationUpdates`. Cast it to read them:

```csharp
var language = model?.Endpoints["responses"].Capabilities.Language as OpenAILanguageCapabilities;
Console.WriteLine(language?.ServiceTiers.Flex);
```

GPT-5 Pro and GPT-5.4 Pro do not support flex processing. For GPT-5.1, GPT-5.2, GPT-5.4 (including mini and nano), GPT-5.5, and GPT-5.6 models, logprobs require reasoning effort `none`. GPT-5, GPT-5 mini and nano, GPT-5 Pro, GPT-5.2 Pro, and GPT-5.4 Pro do not support logprobs. The Responses model removes `logprobs` and `include: ["message.output_text.logprobs"]` from a request that reasons, and adds an `unsupported` warning (`logprobs is not supported for reasoning models`). Flex processing on a model that rejects it is removed with an `unsupported` warning.
