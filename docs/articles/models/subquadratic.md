# SubQ

`SubquadraticProvider` in the `Vercel.AI.Subquadratic` namespace creates the SubQ models that this port implements. The API reference lists every option: [SubquadraticProvider](/api/Vercel.AI.Subquadratic/SubquadraticProvider/).

Browse the upstream catalog of SubQ models and their pricing on the [Vercel AI Gateway models page](https://vercel.com/ai-gateway/models).

## Models

| Kind | Factory method | Model ids in this port's tests and docs |
| --- | --- | --- |
| Language | `LanguageModel` | `subq-savant-1.4`, `subq-savant-latest` |
| Decision | `DecisionModel` | `subq-snap-1.2`, `subq-snap-latest` |

A model id in the table is one that the tests or docs use. It is not the complete list of ids the provider accepts. Pass any id that the provider documents. An id that links to the Vercel AI Gateway catalog has a Gateway slug listed there.

## Example

Language model:

<!-- snippet: models-subquadratic-1 -->
<a id='snippet-models-subquadratic-1'></a>
```cs
var model = SubquadraticProvider.Create().LanguageModel("subq-savant-1.4");
var result = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = model,
        Prompt =
            "In three bullets, explain indemnification, limitation of liability, and insurance requirements.",
    }
);

Console.WriteLine(result.Text);
```
<sup><a href='/examples/ProviderDocs/SubquadraticDocs.cs#L20-L32' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-subquadratic-1' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

Decision model:

<!-- snippet: models-subquadratic-2 -->
<a id='snippet-models-subquadratic-2'></a>
```cs
var model = SubquadraticProvider.Create().DecisionModel("subq-snap-1.2");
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
<sup><a href='/examples/ProviderDocs/SubquadraticDocs.cs#L37-L65' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-subquadratic-2' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

SubQ's confidence values and Score legends are available in `ProviderMetadata["subquadratic"]`, keyed by question ID. `ProviderMetadata["subquadratic"]["usage"]` holds SubQ's raw usage object. When the state includes images, its `input_tokens_details.multimodal_tokens.image` is the number of image tokens included in `input_tokens`. `result.Usage` is unchanged.

See the [Providers](providers.md) guide for authentication and provider options.

## Model capabilities

Use `SubquadraticModelCapabilitiesLookup.Get(modelId)` from `Vercel.AI.Subquadratic` to look up a model's declared capabilities and provider options, grouped by endpoint. It makes no API request and needs no configuration. It returns `null` for a model id the catalog does not list.

```csharp
using Vercel.AI.Subquadratic;

var model = SubquadraticModelCapabilitiesLookup.Get("subq-savant-1.4");
foreach (var (endpoint, metadata) in model?.Endpoints ?? [])
{
    Console.WriteLine($"{endpoint}: {metadata.Operation}");
}
```
