# Cohere

`CohereProvider` in the `Vercel.AI.Cohere` namespace creates the Cohere models that this port implements. The API reference lists every option: [CohereProvider](/api/Vercel.AI.Cohere/CohereProvider/).

Browse the upstream catalog of Cohere models and their pricing on the [Vercel AI Gateway models page](https://vercel.com/ai-gateway/models).

## Models

| Kind | Factory method | Model ids in this port's tests and docs |
| --- | --- | --- |
| Language | `LanguageModel` | `command-a-plus-05-2026`, `command-r-plus-08-2024`, `command-r-08-2024` |
| Embedding | `EmbeddingModel` | `embed-english-v3.0`, [`embed-v4.0`](https://vercel.com/ai-gateway/models/embed-v4.0) |
| Reranking | `RerankingModel` | `rerank-english-v3.0` |

A model id in the table is one that the tests or docs use. It is not the complete list of ids the provider accepts. Pass any id that the provider documents. An id that links to the Vercel AI Gateway catalog has a Gateway slug listed there.

## Example

Language model:

<!-- snippet: models-cohere-1 -->
<a id='snippet-models-cohere-1'></a>
```cs
var model = CohereProvider.Create().LanguageModel("command-a-plus-05-2026");
var result = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = model,
        Prompt = "Invent a new holiday and describe its traditions.",
    }
);

Console.WriteLine(result.Text);
```
<sup><a href='/examples/ProviderDocs/CohereDocs.cs#L18-L29' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-cohere-1' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

## Chat options

Pass the `cohere` provider options to a chat call. A parameter is only sent when its option is set.

| Option | Sent as | Values |
| --- | --- | --- |
| `thinking` | `thinking` | `{ "type": "enabled" \| "disabled", "tokenBudget": number }` |
| `safetyMode` | `safety_mode` | `CONTEXTUAL` (the default), `STRICT`, or `OFF`. `OFF` is rejected by most models released since Command R7B. Cohere uses `CONTEXTUAL` whenever tools or documents are sent. |
| `citationOptions` | `citation_options` | `{ "mode": "ENABLED" \| "DISABLED" \| "FAST" \| "ACCURATE" \| "OFF" }`. Which modes a model accepts depends on the model. |
| `strictTools` | `strict_tools` | `true` forces tool calls to follow the tool definitions strictly. Only valid when tools are sent. |
| `logprobs` | `logprobs` | `true` returns the log probabilities, see below. |
| `priority` | `priority` | A number from 0 to 999. Lower numbers are handled earlier when the system is under load. The default is 0. |

An option with a value of the wrong type or outside the listed values throws a `TypeValidationException` before the request is sent. Not every model accepts every option. `CohereModelCapabilitiesLookup.Get(modelId)` reports the support for each option.

```csharp
var result = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = CohereProvider.Create().LanguageModel("command-r-08-2024"),
        Prompt = "Write a vegetarian lasagna recipe for 4 people.",
        ProviderOptions = new Dictionary<string, JsonElement>
        {
            ["cohere"] = JsonSerializer.SerializeToElement(
                new { safetyMode = "STRICT", priority = 1 }
            ),
        },
    }
);
```

### Log probabilities

With `logprobs: true`, the log probabilities are returned in `ProviderMetadata` under `cohere.logprobs`, in Cohere's shape: one `{ text, token_ids, logprobs }` entry per text chunk. For `DoGenerateAsync` this is the `logprobs` array of the response. For `DoStreamAsync` the entries of the `content-delta` events are collected and returned with the finish part. Both include the tokens of reasoning content. Without log probabilities there is no provider metadata.

### Reasoning tokens

Cohere reports the reasoning tokens of a response in `usage.tokens.reasoning_tokens`. They are included in the output tokens. `LanguageModelUsage.ReasoningTokens` holds them and `TextTokens` is the output total minus the reasoning tokens. When Cohere omits the field, `ReasoningTokens` is null and `TextTokens` equals the output total.

## Embedding options

Pass the `cohere` provider options to `DoEmbedAsync` to set `inputType`, `truncate`, `embeddingType` (`float`, `int8`, `uint8`, `binary`, or `ubinary`), and `outputDimension`. `outputDimension` must be 256, 512, 768, 1024, 1536, or 2048. Any other value throws before the request is sent. The embeddings come back in the requested format without conversion.

## Files and images

Image files in a user message are sent inline as `image_url` parts. Set the `cohere` provider option `detail` on the file part to pass `image_url.detail`. Other files are sent as documents that carry only their text and file name, so the model can cite them. A file part that refers to a provider upload is not supported and throws `UnsupportedFunctionalityException`.

Provider-defined tools are not supported. They are skipped and add an `unsupported` warning.

See the [Providers](providers.md) guide for authentication and provider options.

## Model capabilities

Use `CohereModelCapabilitiesLookup.Get(modelId)` from `Vercel.AI.Cohere` to look up a model's declared capabilities and provider options, grouped by endpoint. It makes no API request and needs no configuration. It returns `null` for a model id the catalog does not list.

```csharp
using Vercel.AI.Cohere;

var model = CohereModelCapabilitiesLookup.Get("command-a-03-2025");
if (model is not null)
{
    foreach (var (endpoint, metadata) in model.Endpoints)
    {
        Console.WriteLine($"{endpoint}: {metadata.Operation}");
    }
}
```
