# Baseten

`BasetenProvider` in the `Vercel.AI.Baseten` namespace creates the Baseten models that this port implements. The API reference lists every option: [BasetenProvider](/api/Vercel.AI.Baseten/BasetenProvider/).

Browse the upstream catalog of Baseten models and their pricing on the [Vercel AI Gateway models page](https://vercel.com/ai-gateway/models).

## Models

| Kind | Factory method | Model ids in this port's tests and docs |
| --- | --- | --- |
| Language | `CreateChatModel`, `LanguageModel` | `deepseek-ai/DeepSeek-V3-0324`, `chat`, `llama` |

A model id in the table is one that the tests or docs use. It is not the complete list of ids the provider accepts. Pass any id that the provider documents.

## Example

Language model:

<!-- snippet: models-baseten-1 -->
<a id='snippet-models-baseten-1'></a>
```cs
var model = BasetenProvider.Create().LanguageModel("deepseek-ai/DeepSeek-V3-0324");
var result = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = model,
        Prompt = "Invent a new holiday and describe its traditions.",
    }
);

Console.WriteLine(result.Text);
```
<sup><a href='/examples/ProviderDocs/BasetenDocs.cs#L18-L29' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-baseten-1' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

See the [Providers](providers.md) guide for authentication and provider options.

## Model capabilities

Use `BasetenModelCapabilitiesLookup.Get(modelId)` from `Vercel.AI.Baseten` to look up a model's declared capabilities and provider options, grouped by endpoint. It makes no API request and needs no configuration. It returns `null` for a model id the catalog does not list.

To read the fields that only Baseten declares, cast a section: `BasetenLanguageCapabilities` adds `StructuredOutput.JsonSchema`, and `BasetenDecisionCapabilities` adds the request limits, such as `SupportedQuestionTypes`, `MaxOptions` and `MaxImages`. For example, `(BasetenDecisionCapabilities)model.Endpoints["decision"].Capabilities.Decision!`.

```csharp
using Vercel.AI.Baseten;

var model = BasetenModelCapabilitiesLookup.Get("deepseek-ai/DeepSeek-V3-0324");
if (model is not null)
{
    foreach (var (endpoint, metadata) in model.Endpoints)
    {
        Console.WriteLine($"{endpoint}: {metadata.Operation}");
    }
}
```

The language endpoint is keyed `chat`. The catalog also lists the Baseten decision models.

### Decision Model Capabilities

<!-- model-capabilities:baseten-decision:start -->

| Model                                        | Boolean | Choice | Score | Box | Image Input | Reasoning | Max Output Tokens |
| -------------------------------------------- | ------- | ------ | ----- | --- | ----------- | --------- | ----------------- |
| `decision-models/baseten-bison-latest`       | ✅       | ✅      | ✅     | ❌   | ✅           | ❌         | ❌                 |
| `decision-models/baseten-groundhog-latest`   | ✅       | ✅      | ✅     | ❌   | ✅           | ❌         | ❌                 |
| `decision-models/baseten-mammoth-27b-latest` | ✅       | ✅      | ✅     | ❌   | ✅           | ❌         | ❌                 |
| `decision-models/baseten-elephant-9b-latest` | ✅       | ✅      | ✅     | ❌   | ✅           | ❌         | ❌                 |
| `decision-models/baseten-joey-2b-latest`     | ✅       | ✅      | ✅     | ❌   | ✅           | ❌         | ❌                 |

<!-- model-capabilities:baseten-decision:end -->

### Language models

<!-- model-capabilities:baseten-language:start -->

<!-- model-capabilities:baseten-language:end -->

## Provider Option Reference

The following option definitions are generated from the provider catalog.

<!-- model-capabilities:baseten-provider-options:start -->

| Operation | Option             | Description                                                                                                                                                                                                    |
| --------- | ------------------ | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| language  | `user`             | A unique identifier representing your end-user, which can help providers to monitor and detect abuse.                                                                                                          |
| language  | `reasoningEffort`  | Reasoning effort for reasoning models. Defaults to `medium`. Set to `null` to send `"reasoning_effort": null`, for providers that treat an explicit `null` differently from an omitted field.                  |
| language  | `textVerbosity`    | Controls the verbosity of the generated text. Defaults to `medium`.                                                                                                                                            |
| language  | `strictJsonSchema` | Whether to use strict JSON schema validation. When true, the model uses constrained decoding to guarantee schema compliance. Only used when the provider supports structured outputs and a schema is provided. |
| language  | `echo`             | Echo back the prompt in addition to the completion.                                                                                                                                                            |
| language  | `logitBias`        | Modify the likelihood of specified tokens appearing in the completion. Accepts a JSON object that maps tokens (specified by their token ID in the GPT tokenizer) to an associated bias value from -100 to 100. |
| language  | `suffix`           | The suffix that comes after a completion of inserted text.                                                                                                                                                     |
| embedding | `dimensions`       | The number of dimensions the resulting output embeddings should have. Only supported in text-embedding-3 and later models.                                                                                     |
| embedding | `user`             | A unique identifier representing your end-user, which can help providers to monitor and detect abuse.                                                                                                          |

<!-- model-capabilities:baseten-provider-options:end -->
