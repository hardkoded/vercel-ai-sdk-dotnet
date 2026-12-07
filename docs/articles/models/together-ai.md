# Together AI

`TogetherAIProvider` in the `Vercel.AI.TogetherAI` namespace creates the Together AI models that this port implements. The API reference lists every option: [TogetherAIProvider](/api/Vercel.AI.TogetherAI/TogetherAIProvider/).

Browse the upstream catalog of Together AI models and their pricing on the [Vercel AI Gateway models page](https://vercel.com/ai-gateway/models).

## Models

| Kind | Factory method | Model ids in this port's tests and docs |
| --- | --- | --- |
| Language | `CreateChatModel` | `together-chat-model` |
| Reranking | `RerankingModel` | `rerank-model`, `Salesforce/Llama-Rank-v1` |

A model id in the table is one that the tests or docs use. It is not the complete list of ids the provider accepts. Pass any id that the provider documents.

## Example

Language model:

<!-- snippet: models-together-ai-1 -->
<a id='snippet-models-together-ai-1'></a>
```cs
var model = TogetherAIProvider.Create().CreateChatModel("together-chat-model");
var result = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = model,
        Prompt = "Invent a new holiday and describe its traditions.",
    }
);

Console.WriteLine(result.Text);
```
<sup><a href='/examples/ProviderDocs/TogetherAiDocs.cs#L18-L29' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-together-ai-1' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

See the [Providers](providers.md) guide for authentication and provider options.

## Model capabilities

Use `TogetherAIModelCapabilitiesLookup.Get(modelId)` from `Vercel.AI.TogetherAI` to look up a model's declared capabilities and provider options, grouped by endpoint. It makes no API request and needs no configuration. It returns `null` for a model id the catalog does not list.

```csharp
using Vercel.AI.TogetherAI;

var model = TogetherAIModelCapabilitiesLookup.Get("openai/gpt-oss-120b");
foreach (var (endpoint, metadata) in model?.Endpoints ?? [])
{
    Console.WriteLine($"{endpoint}: {metadata.Operation}");
}
```

A model listed for the `completion` API also reports a `completion` endpoint, which declares no image input, object generation, tool or reasoning support and keeps only the `echo`, `logitBias`, `suffix` and `user` options. Language models appear only when the catalog lists them. The language section of the `chat` endpoint of a Together AI result is a `TogetherAILanguageCapabilities`, which adds `StructuredOutput.JsonSchema`. The image section is a `TogetherAIImageCapabilities`, which adds `Diffusion` and `EditingDescription`. Cast them to read these. The `completion` endpoint's language section is a plain `LanguageCapabilities`, so do not cast it.
