# Perplexity

`PerplexityProvider` in the `Vercel.AI.Perplexity` namespace creates the Perplexity models that this port implements. The API reference lists every option: [PerplexityProvider](/api/Vercel.AI.Perplexity/PerplexityProvider/).

Browse the upstream catalog of Perplexity models and their pricing on the [Vercel AI Gateway models page](https://vercel.com/ai-gateway/models).

## Models

| Kind | Factory method | Model ids in this port's tests and docs |
| --- | --- | --- |
| Language | `LanguageModel` | `low`, `fast`, `sonar-pro`, `openai/gpt-5.1` |
| Embedding | `EmbeddingModel` | [`pplx-embed-v1-4b`](https://vercel.com/ai-gateway/models/pplx-embed-v1-4b) |
| Decision | `DecisionModel` | `pplx-decider-v1.3` |

A model id in the table is one that the tests or docs use. It is not the complete list of ids the provider accepts. Pass any id that the provider documents. An id that links to the Vercel AI Gateway catalog has a Gateway slug listed there.

## Example

Language model:

<!-- snippet: models-perplexity-1 -->
<a id='snippet-models-perplexity-1'></a>
```cs
var model = PerplexityProvider.Create().LanguageModel("low");
var result = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = model,
        Prompt = "Invent a new holiday and describe its traditions.",
    }
);

Console.WriteLine(result.Text);
```
<sup><a href='/examples/ProviderDocs/PerplexityDocs.cs#L18-L29' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-perplexity-1' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

See the [Providers](providers.md) guide for authentication and provider options.

## Embedding models

### Embedding model capabilities

<!-- model-capabilities:perplexity-embedding:start -->

| Model                | Dimensions | Max Values Per Call |
| -------------------- | ---------- | ------------------- |
| `pplx-embed-v1-0.6b` | 1024       | 512                 |
| `pplx-embed-v1-4b`   | 2560       | 512                 |

<!-- model-capabilities:perplexity-embedding:end -->

## Decision model options

`PerplexityDecisionModelOptions` sets the options of a Perplexity decision model. `Mode = PerplexityDecisionMode.WebGrounding` searches the web before the questions are answered, and `MaxStaleness` is the maximum age in seconds of a fetched page. Assign it to the `ProviderOptions` of the decision request as it is:

```cs
ProviderOptions = new PerplexityDecisionModelOptions
{
    Mode = PerplexityDecisionMode.WebGrounding,
    MaxStaleness = 86400,
},
```

### Decision model capabilities

<!-- model-capabilities:perplexity-decision:start -->

| Model                                  | Boolean | Choice | Score | Box | Image Input | Reasoning | Max Output Tokens |
| -------------------------------------- | ------- | ------ | ----- | --- | ----------- | --------- | ----------------- |
| `pplx-decider-v1.3`                    | ✅       | ✅      | ✅     | ❌   | ✅           | ❌         | ❌                 |
| `pplx-decider-flash-v1.3`              | ✅       | ✅      | ✅     | ❌   | ✅           | ❌         | ❌                 |
| `pplx-decider-v1.2`                    | ✅       | ✅      | ✅     | ❌   | ✅           | ❌         | ❌                 |
| `pplx-decider-flash-v1.2`              | ✅       | ✅      | ✅     | ❌   | ✅           | ❌         | ❌                 |
| `pplx-decider-latest`                  | ✅       | ✅      | ✅     | ❌   | ✅           | ❌         | ❌                 |
| `pplx-decider-flash-latest`            | ✅       | ✅      | ✅     | ❌   | ✅           | ❌         | ❌                 |
| `perplexity/pplx-decider-latest`       | ✅       | ✅      | ✅     | ❌   | ✅           | ❌         | ❌                 |
| `perplexity/pplx-decider-flash-latest` | ✅       | ✅      | ✅     | ❌   | ✅           | ❌         | ❌                 |
| `pplx-decider-v1.1-27b`                | ✅       | ✅      | ✅     | ❌   | ✅           | ❌         | ❌                 |
| `pplx-decider-v1-27b`                  | ✅       | ✅      | ✅     | ❌   | ✅           | ❌         | ❌                 |

<!-- model-capabilities:perplexity-decision:end -->

## Model capabilities

Use `PerplexityModelCapabilitiesLookup.Get(modelId)` from `Vercel.AI.Perplexity` to look up a model's declared capabilities and provider options, grouped by endpoint. It makes no API request and needs no configuration. It returns `null` for a model id the catalog does not list.

```csharp
using Vercel.AI.Perplexity;

var model = PerplexityModelCapabilitiesLookup.Get("fast");
if (model is not null)
{
    foreach (var (endpoint, metadata) in model.Endpoints)
    {
        Console.WriteLine($"{endpoint}: {metadata.Operation}");
    }
}
```

<!-- model-capabilities:perplexity-language:start -->

| Model    | Image Input | Object Generation | Tool Usage | Tool Streaming |
| -------- | ----------- | ----------------- | ---------- | -------------- |
| `fast`   | ✅           | ✅                 | ✅          | ✅              |
| `low`    | ✅           | ✅                 | ✅          | ✅              |
| `medium` | ✅           | ✅                 | ✅          | ✅              |
| `high`   | ✅           | ✅                 | ✅          | ✅              |
| `xhigh`  | ✅           | ✅                 | ✅          | ✅              |

<!-- model-capabilities:perplexity-language:end -->
