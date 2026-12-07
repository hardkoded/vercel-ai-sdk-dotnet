# TypeSafe

`TypeSafeAiProvider` in the `Vercel.AI.TypeSafeAi` namespace creates the TypeSafe models that this port implements. The API reference lists every option: [TypeSafeAiProvider](/api/Vercel.AI.TypeSafeAi/TypeSafeAiProvider/).

Browse the upstream catalog of TypeSafe models and their pricing on the [Vercel AI Gateway models page](https://vercel.com/ai-gateway/models).

## Models

| Kind | Factory method | Model ids in this port's tests and docs |
| --- | --- | --- |
| Decision | `DecisionModel` | `jev-latest`, `jev-future` |

A model id in the table is one that the tests or docs use. It is not the complete list of ids the provider accepts. Pass any id that the provider documents.

## Example

Decision model:

<!-- snippet: models-typesafe-1 -->
<a id='snippet-models-typesafe-1'></a>
```cs
var model = TypeSafeAiProvider.Create().DecisionModel("jev-latest");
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
<sup><a href='/examples/ProviderDocs/TypesafeDocs.cs#L18-L46' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-typesafe-1' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

See the [Providers](providers.md) guide for authentication and provider options.

## Model capabilities

Use `TypeSafeAiModelCapabilitiesLookup.Get(modelId)` from `Vercel.AI.TypeSafeAi` to look up a model's declared capabilities and provider options, grouped by endpoint. It makes no API request and needs no configuration. It returns `null` for a model id the catalog does not list.

```csharp
using Vercel.AI.TypeSafeAi;

var model = TypeSafeAiModelCapabilitiesLookup.Get("jev-latest");
if (model is not null)
{
    foreach (var (endpoint, metadata) in model.Endpoints)
    {
        Console.WriteLine($"{endpoint}: {metadata.Operation}");
    }
}
```
