# Alibaba

`AlibabaProvider` in the `Vercel.AI.Alibaba` namespace creates the Alibaba models that this port implements. The API reference lists every option: [AlibabaProvider](/api/Vercel.AI.Alibaba/AlibabaProvider/).

Browse the upstream catalog of Alibaba models and their pricing on the [Vercel AI Gateway models page](https://vercel.com/ai-gateway/models).

## Models

| Kind | Factory method | Model ids in this port's tests and docs |
| --- | --- | --- |
| Language | `LanguageModel` | `qwen-plus` |
| Embedding | `EmbeddingModel` | `text-embedding-v4` |
| Video | `VideoModel`, `Video` | `wan2.6-t2v`, `wan2.6-i2v`, `wan2.6-r2v-flash`, `wan2.7-r2v`, `wan3.0-video` |

A model id in the table is one that the tests or docs use. It is not the complete list of ids the provider accepts. Pass any id that the provider documents.

## Example

Language model:

<!-- snippet: models-alibaba-1 -->
<a id='snippet-models-alibaba-1'></a>
```cs
var model = AlibabaProvider.Create().LanguageModel("qwen-plus");
var result = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = model,
        Prompt = "Invent a new holiday and describe its traditions.",
    }
);

Console.WriteLine(result.Text);
```
<sup><a href='/examples/ProviderDocs/AlibabaDocs.cs#L18-L29' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-alibaba-1' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

Video models are described in [Alibaba video models](providers.md#alibaba-video-models).
## Provider settings

`AlibabaProvider.Create` takes `OpenAICompatibleOptions`. Pass `AlibabaProviderSettings`, which extends it, for the Alibaba settings:

- `BaseUrl`: the URL prefix for chat calls. The default is `https://dashscope-intl.aliyuncs.com/compatible-mode/v1`.
- `EmbeddingBaseUrl`: the URL prefix for embedding calls. The embedding API uses the DashScope native endpoint, not the OpenAI-compatible one. The default is `https://dashscope-intl.aliyuncs.com/api/v1`.
- `ApiKey`: sent in the `Authorization` header. It defaults to the `ALIBABA_API_KEY` environment variable. A callback is called before each request.
- `Headers`: custom headers for every request.
- `IncludeUsage`: includes token usage in the final chunk of a streaming response. It defaults to `true`. Set it to `false` on `AlibabaProviderSettings` to turn it off. Plain `OpenAICompatibleOptions` cannot tell an unset value from `false`, so the provider turns usage on for them.

The upstream `fetch` setting is the `HttpClient` you pass to the `AlibabaProvider` constructor, or the handler you pass to `Create`.

<!-- snippet: models-alibaba-2 -->
<a id='snippet-models-alibaba-2'></a>
```cs
var provider = AlibabaProvider.Create(
    new AlibabaProviderSettings
    {
        EmbeddingBaseUrl = "https://dashscope.aliyuncs.com/api/v1",
        IncludeUsage = false,
    }
);
```
<sup><a href='/examples/ProviderDocs/AlibabaDocs.cs#L34-L42' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-alibaba-2' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

`ChatModel(id)` and `LanguageModel(id)` create the same `AlibabaChatLanguageModel`.

## Prompt caching

Alibaba supports implicit and explicit prompt caching. Implicit caching needs no configuration. For explicit caching, put `cacheControl` in the `alibaba` provider options of a message or of a single content part:

```cs
using System.Text.Json;

var ephemeral = new Dictionary<string, JsonElement>
{
    ["alibaba"] = JsonDocument.Parse("""{"cacheControl":{"type":"ephemeral"}}""").RootElement.Clone(),
};

var result = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = AlibabaProvider.Create().LanguageModel("qwen-plus"),
        Messages =
        [
            new SystemModelMessage("You are a helpful assistant. [... long system prompt ...]")
            {
                ProviderOptions = ephemeral,
            },
            new UserModelMessage(
                new UserContentPart[]
                {
                    new TextContentPart("Context: Please analyze this document."),
                    new TextContentPart(longDocument) { ProviderOptions = ephemeral },
                }
            ),
        ],
    }
);
```

The minimum content length for a cache block is 1,024 tokens. Alibaba allows at most 4 cache breakpoints per request. More than 4 add a warning, and only the last 4 take effect.

## Embedding models

`Embedding(id)` and `EmbeddingModel(id)` create an `AlibabaEmbeddingModel` for text embeddings:

<!-- snippet: models-alibaba-3 -->
<a id='snippet-models-alibaba-3'></a>
```cs
var model = AlibabaProvider.Create().Embedding("text-embedding-v4");
```
<sup><a href='/examples/ProviderDocs/AlibabaDocs.cs#L47-L49' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-alibaba-3' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

Alibaba text embedding models take up to 10 values per call. A call with more throws `TooManyEmbeddingValuesForCallException`. `EmbedMany` splits larger batches and sends them one after the other.

Pass these options as JSON under `alibaba` in the provider options:

| Option | Request field | Description |
| --- | --- | --- |
| `textType` | `parameters.text_type` | `query` or `document`. Tells query text from document text for asymmetric retrieval. Defaults to `document`. |
| `dimension` | `parameters.dimension` | The dimension of the output vectors. Defaults to 1024. `text-embedding-v4` also supports 1536 and 2048. It wins over the `Dimensions` of the call. |
| `outputType` | `parameters.output_type` | `dense`, `sparse` or `dense&sparse`. Defaults to `dense`. |

Embeddings are dense number arrays, so `outputType: 'sparse'` throws `UnsupportedFunctionalityException` before the request is sent. Use `dense&sparse` to get the dense vectors as embeddings and the sparse vectors in `providerMetadata.alibaba.sparseEmbeddings`. Each entry has `textIndex` and `sparseEmbedding`, a list of `{ index, value, token }`.

When the response has no `usage`, the token count is left unset. `EmbeddingResult.Response` holds the raw headers and body.

| Model | Default dimensions | Flexible dimensions | Max values per call |
| --- | --- | --- | --- |
| `text-embedding-v4` | 1024 | 64, 128, 256, 512, 768, 1024, 1536, 2048 | 10 |
| `text-embedding-v3` | 1024 | 512, 768, 1024 | 10 |

See the [Providers](providers.md) guide for authentication and provider options.

## Model capabilities

Use `AlibabaModelCapabilitiesLookup.Get(modelId)` from `Vercel.AI.Alibaba` to look up a model's declared capabilities and provider options, grouped by endpoint. It makes no API request and needs no configuration. It returns `null` for a model id the catalog does not list.

```csharp
using Vercel.AI.Alibaba;

var model = AlibabaModelCapabilitiesLookup.Get("qwen-plus");
foreach (var (endpoint, metadata) in model?.Endpoints ?? [])
{
    Console.WriteLine($"{endpoint}: {metadata.Operation}");
}
```
