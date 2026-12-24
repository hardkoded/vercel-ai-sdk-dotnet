# Open Responses

`OpenResponsesProvider` in the `Vercel.AI.OpenResponses` namespace creates the Open Responses models that this port implements. The API reference lists every option: [OpenResponsesProvider](/api/Vercel.AI.OpenResponses/OpenResponsesProvider/).

Browse the upstream catalog of Open Responses models and their pricing on the [Vercel AI Gateway models page](https://vercel.com/ai-gateway/models).

## Models

| Kind | Factory method | Model ids in this port's tests and docs |
| --- | --- | --- |
| Language | `LanguageModel` | [`openai/gpt-6-astra`](https://vercel.com/ai-gateway/models/gpt-6-astra) |

A model id in the table is one that the tests or docs use. It is not the complete list of ids the provider accepts. Pass any id that the provider documents. An id that links to the Vercel AI Gateway catalog has a Gateway slug listed there.

## Example

Language model:

<!-- snippet: models-open-responses-1 -->
<a id='snippet-models-open-responses-1'></a>
```cs
var model = OpenResponsesProvider.Create().LanguageModel("openai/gpt-6-astra");
var result = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = model,
        Prompt = "Invent a new holiday and describe its traditions.",
    }
);

Console.WriteLine(result.Text);
```
<sup><a href='/examples/ProviderDocs/OpenResponsesDocs.cs#L18-L29' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-open-responses-1' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

The API key is optional. When `OpenResponsesOptions.ApiKey` (or the `AI_GATEWAY_API_KEY` environment variable) holds a key, it is sent as a bearer token in the `Authorization` header. Without a key the header is omitted, so a local server that needs no authentication works.

See the [Providers](providers.md) guide for authentication and provider options.

## Provider Option Reference

The following option definitions are generated from the provider catalog.

<!-- model-capabilities:open-responses-provider-options:start -->

| Operation | Option             | Description                                                                                                                                |
| --------- | ------------------ | ------------------------------------------------------------------------------------------------------------------------------------------ |
| language  | `reasoningEffort`  | Provider-native reasoning effort. The value is passed through to the endpoint and takes precedence over the top-level `reasoning` setting. |
| language  | `reasoningSummary` | Controls reasoning summary output from the model. Valid values: 'concise', 'detailed', 'auto'.                                             |

<!-- model-capabilities:open-responses-provider-options:end -->
