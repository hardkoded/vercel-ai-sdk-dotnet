# Liquid

`LiquidProvider` in the `Vercel.AI.Liquid` namespace creates the Liquid models that this port implements. The API reference lists every option: [LiquidProvider](/api/Vercel.AI.Liquid/LiquidProvider/).

Browse the upstream catalog of Liquid models and their pricing on the [Vercel AI Gateway models page](https://vercel.com/ai-gateway/models).

## Models

| Kind | Factory method | Model ids in this port's tests and docs |
| --- | --- | --- |
| Decision | `DecisionModel` | [`d1.2`](https://vercel.com/ai-gateway/models/d1.2), [`d1.2-ultra`](https://vercel.com/ai-gateway/models/d1.2-ultra) |

A model id in the table is one that the tests or docs use. It is not the complete list of ids the provider accepts. Pass any id that the provider documents. An id that links to the Vercel AI Gateway catalog has a Gateway slug listed there.

## Example

Decision model:

<!-- snippet: models-liquid-1 -->
<a id='snippet-models-liquid-1'></a>
```cs
var model = LiquidProvider.Create().DecisionModel("d1.2");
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
<sup><a href='/examples/ProviderDocs/LiquidDocs.cs#L18-L46' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-liquid-1' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

See the [Providers](providers.md) guide for authentication and provider options.

## Model capabilities

Use `LiquidModelCapabilitiesLookup.Get(modelId)` from `Vercel.AI.Liquid` to look up a model's declared capabilities and provider options, grouped by endpoint. It makes no API request and needs no configuration. It returns `null` for a model id the catalog does not list.

For the request limits, such as `SupportedQuestionTypes`, `MaxQuestions` and `MaxAudioClips`, cast the decision section: `(LiquidDecisionCapabilities)model.Endpoints["decision"].Capabilities.Decision!`.

```csharp
using Vercel.AI.Liquid;

var model = LiquidModelCapabilitiesLookup.Get("d1.2");
foreach (var (endpoint, metadata) in model?.Endpoints ?? [])
{
    Console.WriteLine($"{endpoint}: {metadata.Operation}");
}
```

### Decision model capabilities

<!-- model-capabilities:liquid-decision:start -->

| Model        | Boolean | Choice | Score | Box | Image Input | Reasoning | Max Output Tokens |
| ------------ | ------- | ------ | ----- | --- | ----------- | --------- | ----------------- |
| `d1.2`       | ✅       | ✅      | ✅     | ✅   | ✅           | ❌         | ❌                 |
| `d1.2-ultra` | ✅       | ✅      | ✅     | ✅   | ✅           | ❌         | ❌                 |

<!-- model-capabilities:liquid-decision:end -->
