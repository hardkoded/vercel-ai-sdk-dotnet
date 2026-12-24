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
var model = TypeSafeAiProvider.Create().DecisionModel("jev-1.16.0");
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

The provider includes these model ids and aliases:

<!-- model-capabilities:typesafe-ai-models:start -->

| Model         | Description                                       |
| ------------- | ------------------------------------------------- |
| `jev-1.13.0`  | Jev 1.13 release.                                 |
| `jev-1.14.0`  | Jev 1.14 release.                                 |
| `jev-1.16.0`  | Jev 1.16 long-term support (LTSafe) release.      |
| `jev-latest`  | Alias for the latest stable release.              |
| `jev-preview` | Alias for the latest release, including previews. |

<!-- model-capabilities:typesafe-ai-models:end -->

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

### Decision model capabilities

<!-- model-capabilities:typesafe-ai-decision:start -->

| Model         | Boolean | Choice | Score | Box | Image Input | Reasoning | Max Output Tokens |
| ------------- | ------- | ------ | ----- | --- | ----------- | --------- | ----------------- |
| `jev-1.13.0`  | ✅       | ✅      | ✅     | ✅   | ✅           | ❌         | ❌                 |
| `jev-1.14.0`  | ✅       | ✅      | ✅     | ✅   | ✅           | ❌         | ❌                 |
| `jev-1.16.0`  | ✅       | ✅      | ✅     | ✅   | ✅           | ❌         | ❌                 |
| `jev-latest`  | ✅       | ✅      | ✅     | ✅   | ✅           | ❌         | ❌                 |
| `jev-preview` | ✅       | ✅      | ✅     | ✅   | ✅           | ❌         | ❌                 |

<!-- model-capabilities:typesafe-ai-decision:end -->

### Provider option catalog

<!-- model-capabilities:typesafe-ai-provider-options:start -->

| Operation | Option            | Description                                                                                                                            |
| --------- | ----------------- | -------------------------------------------------------------------------------------------------------------------------------------- |
| decision  | `longContext`     | Enable experimental long context mode with 262k tokens per request and per question; slower and less accurate than default mode.       |
| decision  | `reference`       | Image file parts only: asset reference used to place the image in state, instructions, or criteria. Defaults to a generated unique ID. |
| decision  | `insertReference` | Image file parts only: whether to insert the asset reference into state. False requires an explicit reference.                         |

<!-- model-capabilities:typesafe-ai-provider-options:end -->
