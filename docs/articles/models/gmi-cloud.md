# GMI Cloud

`GmiCloudProvider` in the `Vercel.AI.GmiCloud` namespace creates the GMI Cloud models that this port implements. The API reference lists every option: [GmiCloudProvider](/api/Vercel.AI.GmiCloud/GmiCloudProvider/).

Browse the upstream catalog of GMI Cloud models and their pricing on the [Vercel AI Gateway models page](https://vercel.com/ai-gateway/models).

## Models

| Kind | Factory method | Model ids in this port's tests and docs |
| --- | --- | --- |
| Language | `LanguageModel` | `deepseek-ai/DeepSeek-V4-Flash-0731` |

A model id in the table is one that the tests or docs use. It is not the complete list of ids the provider accepts. Pass any id that the provider documents.

## Example

Language model:

<!-- snippet: models-gmi-cloud-1 -->
<a id='snippet-models-gmi-cloud-1'></a>
```cs
var model = GmiCloudProvider.Create().LanguageModel("deepseek-ai/DeepSeek-V4-Flash-0731");
var result = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = model,
        Prompt = "Invent a new holiday and describe its traditions.",
    }
);

Console.WriteLine(result.Text);
```
<sup><a href='/examples/ProviderDocs/GmiCloudDocs.cs#L18-L29' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-gmi-cloud-1' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

See the [Providers](providers.md) guide for authentication and provider options.

## Model capabilities

Use `GmiCloudModelCapabilitiesLookup.Get(modelId)` from `Vercel.AI.GmiCloud` to look up a model's declared capabilities and provider options, grouped by endpoint. It makes no API request and needs no configuration. It returns `null` for a model id the catalog does not list.

```csharp
using Vercel.AI.GmiCloud;

var model = GmiCloudModelCapabilitiesLookup.Get("Qwen/Qwen3.8-Max");
if (model is not null)
{
    foreach (var (endpoint, metadata) in model.Endpoints)
    {
        Console.WriteLine($"{endpoint}: {metadata.Operation}");
    }
}
```

### Language model capabilities

<!-- model-capabilities:gmicloud-language:start -->

<!-- model-capabilities:gmicloud-language:end -->

## Provider option reference

<!-- model-capabilities:gmicloud-provider-options:start -->

| Operation | Option             | Description                                                                                                                                                                                                    |
| --------- | ------------------ | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| language  | `user`             | A unique identifier representing your end-user, which can help providers to monitor and detect abuse.                                                                                                          |
| language  | `reasoningEffort`  | Reasoning effort for reasoning models. Defaults to `medium`. Set to `null` to send `"reasoning_effort": null`, for providers that treat an explicit `null` differently from an omitted field.                  |
| language  | `textVerbosity`    | Controls the verbosity of the generated text. Defaults to `medium`.                                                                                                                                            |
| language  | `strictJsonSchema` | Whether to use strict JSON schema validation. When true, the model uses constrained decoding to guarantee schema compliance. Only used when the provider supports structured outputs and a schema is provided. |
| language  | `echo`             | Echo back the prompt in addition to the completion.                                                                                                                                                            |
| language  | `logitBias`        | Modify the likelihood of specified tokens appearing in the completion. Accepts a JSON object that maps tokens (specified by their token ID in the GPT tokenizer) to an associated bias value from -100 to 100. |
| language  | `suffix`           | The suffix that comes after a completion of inserted text.                                                                                                                                                     |

<!-- model-capabilities:gmicloud-provider-options:end -->
