# OpenAI-compatible

`OpenAICompatibleProvider` in the `Vercel.AI.OpenAICompatible` namespace creates the OpenAI-compatible models that this port implements. The API reference lists every option: [OpenAICompatibleProvider](/api/Vercel.AI.OpenAICompatible/OpenAICompatibleProvider/).

Browse the upstream catalog of OpenAI-compatible models and their pricing on the [Vercel AI Gateway models page](https://vercel.com/ai-gateway/models).

## Models

| Kind | Factory method | Model ids in this port's tests and docs |
| --- | --- | --- |
| Language | `CreateChatModel`, `LanguageModel` | `chat-model`, `chat`, `chat-2` |
| Embedding | `EmbeddingModel` | `text-embedding-3-large`, `embedding-model` |

A model id in the table is one that the tests or docs use. It is not the complete list of ids the provider accepts. Pass any id that the provider documents.

## Example

Language model:

<!-- snippet: models-openai-compatible-1 -->
<a id='snippet-models-openai-compatible-1'></a>
```cs
var model = OpenAICompatibleProvider
    .Create(
        new OpenAICompatibleOptions
        {
            ProviderName = "example",
            BaseUrl = "https://api.example.com/v1",
        }
    )
    .LanguageModel("chat-model");
var result = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = model,
        Prompt = "Invent a new holiday and describe its traditions.",
    }
);

Console.WriteLine(result.Text);
```
<sup><a href='/examples/ProviderDocs/OpenaiCompatibleDocs.cs#L17-L36' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-openai-compatible-1' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

See the [Providers](providers.md) guide for authentication and provider options.

## Provider Option Reference

The following option definitions are generated from the provider catalog.

<!-- model-capabilities:openai-compatible-provider-options:start -->

| Operation | Option               | Description                                                                                                                                                                                                    |
| --------- | -------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| language  | `user`               | A unique identifier representing your end-user, which can help providers to monitor and detect abuse.                                                                                                          |
| language  | `reasoningEffort`    | Reasoning effort for reasoning models. Defaults to `medium`. Set to `null` to send `"reasoning_effort": null`, for providers that treat an explicit `null` differently from an omitted field.                  |
| language  | `textVerbosity`      | Controls the verbosity of the generated text. Defaults to `medium`.                                                                                                                                            |
| language  | `strictJsonSchema`   | Whether to use strict JSON schema validation. When true, the model uses constrained decoding to guarantee schema compliance. Only used when the provider supports structured outputs and a schema is provided. |
| language  | `echo`               | Echo back the prompt in addition to the completion.                                                                                                                                                            |
| language  | `logitBias`          | Modify the likelihood of specified tokens appearing in the completion. Accepts a JSON object that maps tokens (specified by their token ID in the GPT tokenizer) to an associated bias value from -100 to 100. |
| language  | `suffix`             | The suffix that comes after a completion of inserted text.                                                                                                                                                     |
| embedding | `dimensions`         | The number of dimensions the resulting output embeddings should have. Only supported in text-embedding-3 and later models.                                                                                     |
| embedding | `user`               | A unique identifier representing your end-user, which can help providers to monitor and detect abuse.                                                                                                          |
| image     | `size`               | Dimensions of the generated image. Supported values depend on the provider and model.                                                                                                                          |
| image     | `quality`            | Quality of the generated image. Supported values depend on the provider and model.                                                                                                                             |
| image     | `output_format`      | File format of the generated image. Supported values depend on the provider and model.                                                                                                                         |
| image     | `output_compression` | Compression level for JPEG and WebP images.                                                                                                                                                                    |
| image     | `background`         | Background behavior for the generated image. Supported values depend on the provider and model.                                                                                                                |

<!-- model-capabilities:openai-compatible-provider-options:end -->
