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
