# Parallel

`ParallelProvider` in the `Vercel.AI.Parallel` namespace creates the Parallel models that this port implements. The API reference lists every option: [ParallelProvider](/api/Vercel.AI.Parallel/ParallelProvider/).

Browse the upstream catalog of Parallel models and their pricing on the [Vercel AI Gateway models page](https://vercel.com/ai-gateway/models).

## Models

| Kind | Factory method | Model ids in this port's tests and docs |
| --- | --- | --- |
| Decision | `DecisionModel` | `fast`, `future-mode` |

A model id in the table is one that the tests or docs use. It is not the complete list of ids the provider accepts. Pass any id that the provider documents.

## Example

Decision model:

<!-- snippet: models-parallel-1 -->
<a id='snippet-models-parallel-1'></a>
```cs
var model = ParallelProvider.Create().DecisionModel("fast");
var result = await Decide.DecideAsync(
    new DecideRequest
    {
        Model = model,
        State = "I was charged twice for my subscription. Please refund the duplicate.",
        Questions = new Dictionary<string, DecisionQuestion>
        {
            ["category"] = new(
                "choice",
                "Which team should handle this request?",
                new DecisionChoiceCriteria(
                    new Dictionary<string, DecisionInput?>
                    {
                        ["billing"] = "Charges, invoices, and refunds",
                        ["technical"] = "Bugs and outages",
                    }
                )
            ),
        },
    }
);

foreach (var answer in result.Answers)
{
    Console.WriteLine($"{answer.Key}: {answer.Value.Choice}");
}
```
<sup><a href='/examples/ProviderDocs/ParallelDocs.cs#L18-L46' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-parallel-1' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

See the [Providers](providers.md) guide for authentication and provider options.

## Model capabilities

Use `ParallelModelCapabilitiesLookup.Get(modelId)` from `Vercel.AI.Parallel` to look up a model's declared capabilities and provider options, grouped by endpoint. It makes no API request and needs no configuration. It returns `null` for a model id the catalog does not list.

```csharp
using Vercel.AI.Parallel;

var model = ParallelModelCapabilitiesLookup.Get("fast");
foreach (var (endpoint, metadata) in model?.Endpoints ?? [])
{
    Console.WriteLine($"{endpoint}: {metadata.Operation}");
}
```

### Decision model capabilities

<!-- model-capabilities:parallel-decision:start -->

| Model  | Boolean | Choice | Score | Box | Image Input | Reasoning | Max Output Tokens |
| ------ | ------- | ------ | ----- | --- | ----------- | --------- | ----------------- |
| `fast` | ✅       | ✅      | ✅     | ❌   | ❌           | ❌         | ❌                 |

<!-- model-capabilities:parallel-decision:end -->

### Provider option catalog

<!-- model-capabilities:parallel-provider-options:start -->

| Operation | Option            | Description                                               |
| --------- | ----------------- | --------------------------------------------------------- |
| decision  | `includeExcerpts` | Include evidence excerpts in citations. Defaults to true. |

<!-- model-capabilities:parallel-provider-options:end -->
