# Cohere

`CohereProvider` in the `Vercel.AI.Cohere` namespace creates the Cohere models that this port implements. The API reference lists every option: [CohereProvider](/api/Vercel.AI.Cohere/CohereProvider/).

Browse the upstream catalog of Cohere models and their pricing on the [Vercel AI Gateway models page](https://vercel.com/ai-gateway/models).

## Models

| Kind | Factory method | Model ids in this port's tests and docs |
| --- | --- | --- |
| Language | `LanguageModel` | `command-r-plus` |
| Embedding | `EmbeddingModel` | `embed-english-v3.0`, [`embed-v4.0`](https://vercel.com/ai-gateway/models/embed-v4.0) |
| Reranking | `RerankingModel` | `rerank-english-v3.0` |

A model id in the table is one that the tests or docs use. It is not the complete list of ids the provider accepts. Pass any id that the provider documents. An id that links to the Vercel AI Gateway catalog has a Gateway slug listed there.

## Example

Language model:

<!-- snippet: models-cohere-1 -->
<a id='snippet-models-cohere-1'></a>
```cs
var model = CohereProvider.Create().LanguageModel("command-r-plus");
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

## Embedding options

Pass the `cohere` provider options to `DoEmbedAsync` to set `inputType`, `truncate`, `embeddingType` (`float`, `int8`, `uint8`, `binary`, or `ubinary`), `outputDimension`, and `content`. `outputDimension` must be 256, 512, 768, 1024, 1536, or 2048. Any other value throws before the request is sent. The embeddings come back in the requested format without conversion.

`inputType` is `search_document`, `search_query` (the default), `classification`, `clustering`, or `image`. Embed v3.0 models require `image` for images. `usage` counts `input_tokens` plus `image_tokens`. Embed v3.0 bills images per image and reports no tokens, so an image-only call reports 0.

### Image embeddings

Embed v3.0 and newer models can embed images. Pass the images with the `content` provider option. It has one entry per value: the parts of an entry are sent after the text of the value at the same index. An entry is `null` for a text-only value, or a non-empty array of `{ "type": "image_url", "image_url": { "url" } }` and `{ "type": "text", "text" }` parts. Use an empty string as the value to embed an image without text. The number of entries must equal the number of values, or the call throws `InvalidArgumentError`. Without `content`, the request sends `texts`. With it, the request sends `inputs`, because Cohere accepts only one of them. `EmbedMany` slices `content` together with the values when it splits a call into requests of 96 values (`TransformProviderOptionsAsync`).

```csharp
var model = CohereProvider.Create().EmbeddingModel("embed-v4.0");
var result = await model.DoEmbedAsync(
    ["A drawing of a cat"],
    new Dictionary<string, JsonElement>
    {
        ["cohere"] = JsonSerializer.SerializeToElement(
            new
            {
                inputType = "search_document",
                content = new[]
                {
                    new[]
                    {
                        new
                        {
                            type = "image_url",
                            image_url = new { url = $"data:image/png;base64,{Convert.ToBase64String(image)}" },
                        },
                    },
                },
            }
        ),
    },
    CancellationToken.None
);
```

Images have to be base64 data URIs in `image/jpeg`, `image/png`, `image/webp`, or `image/gif` format. Cohere rejects other URLs. Embed v3.0 models accept one image per call, without text, and require `inputType: "image"`. Embed v4.0 and newer models accept several images, and text and images in the same input. The port does not enforce these limits: a request that breaks them gets Cohere's error. `CohereEmbeddingCapabilities.ImageInput` and the `content` entry of the model's embedding provider options report this per model.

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
