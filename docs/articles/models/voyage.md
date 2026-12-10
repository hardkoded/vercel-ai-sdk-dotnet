# Voyage

`VoyageProvider` in the `Vercel.AI.Voyage` namespace creates the Voyage models that this port implements. The API reference lists every option: [VoyageProvider](/api/Vercel.AI.Voyage/VoyageProvider/).

Browse the upstream catalog of Voyage models and their pricing on the [Vercel AI Gateway models page](https://vercel.com/ai-gateway/models).

## Models

| Kind | Factory method | Model ids in this port's tests and docs |
| --- | --- | --- |
| Embedding | `EmbeddingModel` | [`voyage-3.5`](https://vercel.com/ai-gateway/models/voyage-3.5) |
| Reranking | `RerankingModel` | [`rerank-2.5`](https://vercel.com/ai-gateway/models/rerank-2.5) |

A model id in the table is one that the tests or docs use. It is not the complete list of ids the provider accepts. Pass any id that the provider documents. An id that links to the Vercel AI Gateway catalog has a Gateway slug listed there.

## Example

Embedding model:

<!-- snippet: models-voyage-1 -->
<a id='snippet-models-voyage-1'></a>
```cs
var model = (VoyageProvider.VoyageEmbeddingModel)
    VoyageProvider.Create().EmbeddingModel("voyage-3.5");
var result = await model.EmbedAsync(
    new VoyageEmbeddingRequest(new[] { "sunny day at the beach" }),
    CancellationToken.None
);

Console.WriteLine(result.Embeddings[0].Length);
```
<sup><a href='/examples/ProviderDocs/VoyageDocs.cs#L18-L27' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-voyage-1' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

Reranking model:

<!-- snippet: models-voyage-2 -->
<a id='snippet-models-voyage-2'></a>
```cs
var model = (VoyageProvider.VoyageRerankingModel)
    VoyageProvider.Create().RerankingModel("rerank-2.5");
var result = await model.RerankAsync(
    new VoyageRerankRequest
    {
        Query = "What is an agent?",
        TextDocuments = new[] { "An agent calls tools in a loop.", "Bananas are yellow." },
        TopK = 1,
    },
    CancellationToken.None
);

foreach (var ranked in result.Ranking)
{
    Console.WriteLine($"{ranked.Index}: {ranked.Score}");
}
```
<sup><a href='/examples/ProviderDocs/VoyageDocs.cs#L32-L49' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-voyage-2' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

`VoyageRerankRequest` also takes `ReturnDocuments` and `Truncation`. They are sent as `return_documents` and `truncation` when set. Through `IRerankingModel.DoRerankAsync` or `RerankOptions.ProviderOptions`, pass `voyage.returnDocuments` and `voyage.truncation` as provider options (upstream's `providerOptions`).

See the [Providers](providers.md) guide for authentication and provider options.

## Model capabilities

Use `VoyageModelCapabilitiesLookup.Get(modelId)` from `Vercel.AI.Voyage` to look up a model's declared capabilities and provider options, grouped by endpoint. It makes no API request and needs no configuration. It returns `null` for a model id the catalog does not list.

```csharp
using Vercel.AI.Voyage;

var model = VoyageModelCapabilitiesLookup.Get("voyage-3.5");
if (model is not null)
{
    foreach (var (endpoint, metadata) in model.Endpoints)
    {
        Console.WriteLine($"{endpoint}: {metadata.Operation}");
    }
}
```
