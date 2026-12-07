# ScaleDown

`ScaleDownProvider` in the `Vercel.AI.ScaleDown` namespace creates the ScaleDown models that this port implements. The API reference lists every option: [ScaleDownProvider](/api/Vercel.AI.ScaleDown/ScaleDownProvider/).

Browse the upstream catalog of ScaleDown models and their pricing on the [Vercel AI Gateway models page](https://vercel.com/ai-gateway/models).

## Models

| Kind | Factory method | Model ids in this port's tests and docs |
| --- | --- | --- |
| Decision | `DecisionModel` | `classify-1`, `classify` |

A model id in the table is one that the tests or docs use. It is not the complete list of ids the provider accepts. Pass any id that the provider documents.

## Example

Decision model:

<!-- snippet: models-scaledown-1 -->
<a id='snippet-models-scaledown-1'></a>
```cs
var model = ScaleDownProvider.Create().DecisionModel("classify-1");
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
<sup><a href='/examples/ProviderDocs/ScaledownDocs.cs#L18-L46' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-scaledown-1' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

See the [Providers](providers.md) guide for authentication and provider options.

## Model capabilities

Use `ScaleDownModelCapabilitiesLookup.Get(modelId)` from `Vercel.AI.ScaleDown` to look up a model's declared operations: `decision` for `classify` and `classify-1`, `extraction` for `extract` and `extract-1`. Capability details the catalog does not declare are omitted. It returns `null` for a model id the catalog does not list.

```csharp
using Vercel.AI.ScaleDown;

var model = ScaleDownModelCapabilitiesLookup.Get("classify-1");
if (model is not null)
{
    foreach (var (endpoint, metadata) in model.Endpoints)
    {
        Console.WriteLine($"{endpoint}: {metadata.Operation}");
    }
}
```
