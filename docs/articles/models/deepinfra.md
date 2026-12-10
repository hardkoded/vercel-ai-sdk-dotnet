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
