# Z.ai

`ZaiProvider` in the `Vercel.AI.Zai` namespace creates the Z.ai models that this port implements. The API reference lists every option: [ZaiProvider](/api/Vercel.AI.Zai/ZaiProvider/).

Browse the upstream catalog of Z.ai models and their pricing on the [Vercel AI Gateway models page](https://vercel.com/ai-gateway/models).

## Models

| Kind | Factory method | Model ids in this port's tests and docs |
| --- | --- | --- |
| Language | `LanguageModel` | [`glm-5.3`](https://vercel.com/ai-gateway/models/glm-5.3) |

A model id in the table is one that the tests or docs use. It is not the complete list of ids the provider accepts. Pass any id that the provider documents. An id that links to the Vercel AI Gateway catalog has a Gateway slug listed there.

## Example

Language model:

<!-- snippet: models-z-ai-1 -->
<a id='snippet-models-z-ai-1'></a>
```cs
var model = ZaiProvider.Create().LanguageModel("glm-5.3");
var result = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = model,
        Prompt = "Invent a new holiday and describe its traditions.",
    }
);

Console.WriteLine(result.Text);
```
<sup><a href='/examples/ProviderDocs/ZAiDocs.cs#L18-L29' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-z-ai-1' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

See the [Providers](providers.md) guide for authentication and provider options.

## Model capabilities

Use `ZaiModelCapabilitiesLookup.Get(modelId)` from `Vercel.AI.Zai` to look up a model's declared capabilities and provider options, grouped by endpoint. It makes no API request and needs no configuration. It returns `null` for a model id the catalog does not list.

```csharp
using Vercel.AI.Zai;

var model = ZaiModelCapabilitiesLookup.Get("glm-5.2");
if (model is not null)
{
    foreach (var (endpoint, metadata) in model.Endpoints)
    {
        Console.WriteLine($"{endpoint}: {metadata.Operation}");
    }
}
```

The language endpoint is keyed `chat`.

## Model Capability Reference

<!-- model-capabilities:zai-language:start -->

<!-- model-capabilities:zai-language:end -->

## Provider Option Reference

The following option definitions are generated from the provider catalog.

<!-- model-capabilities:zai-provider-options:start -->

| Operation | Option            | Description                                                                           |
| --------- | ----------------- | ------------------------------------------------------------------------------------- |
| language  | `doSample`        | Enables or disables sampling. When disabled, temperature and topP do not take effect. |
| language  | `thinking`        | Controls model thinking and whether reasoning from earlier turns is kept.             |
| language  | `reasoningEffort` | Controls reasoning effort for GLM-5.2 and later models.                               |
| language  | `toolStream`      | Enables incremental function-call argument streaming on supported models.             |
| language  | `requestId`       | A caller-provided request identifier between 6 and 64 characters.                     |
| language  | `userId`          | A non-sensitive end-user identifier between 6 and 128 characters.                     |

<!-- model-capabilities:zai-provider-options:end -->
