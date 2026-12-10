# Hugging Face

`HuggingFaceProvider` in the `Vercel.AI.HuggingFace` namespace creates the Hugging Face models that this port implements. The API reference lists every option: [HuggingFaceProvider](/api/Vercel.AI.HuggingFace/HuggingFaceProvider/).

Browse the upstream catalog of Hugging Face models and their pricing on the [Vercel AI Gateway models page](https://vercel.com/ai-gateway/models).

## Models

| Kind | Factory method | Model ids in this port's tests and docs |
| --- | --- | --- |
| Language | `LanguageModel`, `ResponsesModel` | `org/model` |

A model id in the table is one that the tests or docs use. It is not the complete list of ids the provider accepts. Pass any id that the provider documents.

## Example

Language model:

<!-- snippet: models-hugging-face-1 -->
<a id='snippet-models-hugging-face-1'></a>
```cs
var model = HuggingFaceProvider.Create().ResponsesModel("org/model");
var result = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = model,
        Prompt = "Invent a new holiday and describe its traditions.",
    }
);

Console.WriteLine(result.Text);
```
<sup><a href='/examples/ProviderDocs/HuggingFaceDocs.cs#L18-L29' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-hugging-face-1' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

See the [Providers](providers.md) guide for authentication and provider options.

## Model capabilities

Use `HuggingFaceModelCapabilitiesLookup.Get(modelId)` from `Vercel.AI.HuggingFace` to look up a model's declared capabilities and provider options, grouped by endpoint. It makes no API request and needs no configuration. It returns `null` for a model id the catalog does not list.

```csharp
using Vercel.AI.HuggingFace;

var model = HuggingFaceModelCapabilitiesLookup.Get("meta-llama/Llama-3.3-70B-Instruct");
if (model is not null)
{
    foreach (var (endpoint, metadata) in model.Endpoints)
    {
        Console.WriteLine($"{endpoint}: {metadata.Operation}");
    }
}
```
