# Mistral

`MistralProvider` in the `Vercel.AI.Mistral` namespace creates the Mistral models that this port implements. The API reference lists every option: [MistralProvider](/api/Vercel.AI.Mistral/MistralProvider/).

Browse the upstream catalog of Mistral models and their pricing on the [Vercel AI Gateway models page](https://vercel.com/ai-gateway/models).

## Models

| Kind | Factory method | Model ids in this port's tests and docs |
| --- | --- | --- |
| Language | `LanguageModel` | `mistral-small-latest` |
| Embedding | `EmbeddingModel` | [`mistral-embed`](https://vercel.com/ai-gateway/models/mistral-embed), [`codestral-embed`](https://vercel.com/ai-gateway/models/codestral-embed) |

A model id in the table is one that the tests or docs use. It is not the complete list of ids the provider accepts. Pass any id that the provider documents. An id that links to the Vercel AI Gateway catalog has a Gateway slug listed there.

## Example

Language model:

<!-- snippet: models-mistral-1 -->
<a id='snippet-models-mistral-1'></a>
```cs
var model = MistralProvider.Create().LanguageModel("mistral-small-latest");
var result = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = model,
        Prompt = "Invent a new holiday and describe its traditions.",
    }
);

Console.WriteLine(result.Text);
```
<sup><a href='/examples/ProviderDocs/MistralDocs.cs#L18-L29' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-mistral-1' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

See the [Providers](providers.md) guide for authentication and provider options.
