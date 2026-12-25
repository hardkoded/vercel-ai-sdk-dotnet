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
<sup><a href='/examples/ProviderDocs/SubquadraticDocs.cs#L19-L31' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-subquadratic-1' title='Start of snippet'>anchor</a></sup>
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
<sup><a href='/examples/ProviderDocs/SubquadraticDocs.cs#L36-L64' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-subquadratic-2' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

SubQ's confidence values and Score legends are available in `ProviderMetadata["subquadratic"]`, keyed by question ID. `ProviderMetadata["subquadratic"]["usage"]` holds SubQ's raw usage object. When the state includes images, its `input_tokens_details.multimodal_tokens.image` is the number of image tokens included in `input_tokens`. `result.Usage` is unchanged.

See the [Providers](providers.md) guide for authentication and provider options.

## Model capabilities

Use `SubquadraticModelCapabilitiesLookup.Get(modelId)` from `Vercel.AI.Subquadratic` to look up a model's declared capabilities and provider options, grouped by endpoint. It makes no API request and needs no configuration. It returns `null` for a model id the catalog does not list.

To read the fields that only SubQ declares, cast a section: `SubquadraticLanguageCapabilities` adds `StructuredOutput.JsonSchema`, and `SubquadraticDecisionCapabilities` adds the request limits, such as `SupportedQuestionTypes` and `MaxQuestions`. For example, `(SubquadraticDecisionCapabilities)model.Endpoints["decision"].Capabilities.Decision!`.

```csharp
using Vercel.AI.Subquadratic;

var model = SubquadraticModelCapabilitiesLookup.Get("subq-savant-1.4");
foreach (var (endpoint, metadata) in model?.Endpoints ?? [])
{
    Console.WriteLine($"{endpoint}: {metadata.Operation}");
}
```

### Language model capabilities

<!-- model-capabilities:subquadratic-language:start -->

| Model                | Image Input | Object Generation | Tool Usage | Tool Streaming | JSON Schema | Reasoning | Reasoning Efforts | Temperature                                    |
| -------------------- | ----------- | ----------------- | ---------- | -------------- | ----------- | --------- | ----------------- | ---------------------------------------------- |
| `subq-savant-1.4`    | ✅           | ✅                 | ✅          | ✅              | ✅           | ✅         | low, high, max    | Conditional: Only 1; other values are omitted. |
| `subq-savant-latest` | ✅           | ✅                 | ✅          | ✅              | ✅           | ✅         | low, high, max    | Conditional: Only 1; other values are omitted. |

<!-- model-capabilities:subquadratic-language:end -->

### Decision model capabilities

<!-- model-capabilities:subquadratic-decision:start -->

| Model              | Boolean | Choice | Score | Box | Image Input | Reasoning | Max Output Tokens |
| ------------------ | ------- | ------ | ----- | --- | ----------- | --------- | ----------------- |
| `subq-snap-1.2`    | ✅       | ✅      | ✅     | ❌   | ✅           | ❌         | ❌                 |
| `subq-snap-latest` | ✅       | ✅      | ✅     | ❌   | ✅           | ❌         | ❌                 |

<!-- model-capabilities:subquadratic-decision:end -->

## Provider option reference

<!-- model-capabilities:subquadratic-provider-options:start -->

| Operation | Option             | Description                                                                                                                                                                                    |
| --------- | ------------------ | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| language  | `user`             | A unique identifier representing your end-user, which can help providers to monitor and detect abuse.                                                                                          |
| language  | `reasoningEffort`  | Reasoning effort sent as `reasoning_effort`, unchanged. SubQ accepts `low`, `high`, and `max`; `minimal`, `medium`, and `xhigh` run as `low`, `high`, and `max`. Reasoning cannot be disabled. |
| language  | `textVerbosity`    | Controls the verbosity of the generated text. Defaults to `medium`.                                                                                                                            |
| language  | `strictJsonSchema` | Whether to use strict JSON schema validation. When true, the model uses constrained decoding to guarantee schema compliance. Only used when a schema is provided.                              |

<!-- model-capabilities:subquadratic-provider-options:end -->
