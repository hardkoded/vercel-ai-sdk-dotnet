# MiniMax

`MiniMaxProvider` in the `Vercel.AI.MiniMax` namespace creates the MiniMax models that this port implements. The API reference lists every option: [MiniMaxProvider](/api/Vercel.AI.MiniMax/MiniMaxProvider/).

Browse the upstream catalog of MiniMax models and their pricing on the [Vercel AI Gateway models page](https://vercel.com/ai-gateway/models).

## Models

| Kind | Factory method | Model ids in this port's tests and docs |
| --- | --- | --- |
| Language | `Chat`, `LanguageModel` | [`minimax-m3.1-flash`](https://vercel.com/ai-gateway/models/minimax-m3.1-flash), [`minimax-m3`](https://vercel.com/ai-gateway/models/minimax-m3), [`MiniMax-M3.1-Flash`](https://vercel.com/ai-gateway/models/minimax-m3.1-flash), [`minimax-m2.1`](https://vercel.com/ai-gateway/models/minimax-m2.1) |
| Image | `Image`, `ImageModel` | [`MiniMax-H3-Image`](https://vercel.com/ai-gateway/models/minimax-h3-image), [`MiniMax-H3-Image-Highspeed`](https://vercel.com/ai-gateway/models/minimax-h3-image-highspeed) |
| Video | `Video`, `VideoModel` | [`MiniMax-H3`](https://vercel.com/ai-gateway/models/minimax-h3) |

A model id in the table is one that the tests or docs use. It is not the complete list of ids the provider accepts. Pass any id that the provider documents. An id that links to the Vercel AI Gateway catalog has a Gateway slug listed there.

## Example

Language model:

<!-- snippet: models-minimax-1 -->
<a id='snippet-models-minimax-1'></a>
```cs
var model = MiniMaxProvider.Create().Chat("minimax-m3.1-flash");
var result = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = model,
        Prompt = "Invent a new holiday and describe its traditions.",
    }
);

Console.WriteLine(result.Text);
```
<sup><a href='/examples/ProviderDocs/MinimaxDocs.cs#L18-L29' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-minimax-1' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

## Typed provider options

Build the `minimax` provider options with the typed classes in `Vercel.AI.MiniMax`. Each has `ToProviderOptions()`, which validates the values and returns a dictionary for `LanguageModelCallOptions.ProviderOptions`:

- `MiniMaxLanguageModelOptions`: `Effort` (`low`, `medium`, `high`, `xhigh`, `max`), `ServiceTier` (`standard`, `priority`), and `Thinking.Type` (`adaptive`, `disabled`).
- `MiniMaxCacheControlOptions`: `CacheControl` marks a stable prompt prefix for caching on M3.1 and later models.
- `MiniMaxImagePartOptions`: `Detail` (`low`, `default`, `high`) for an image file part.
- `MiniMaxVideoPartOptions`: `Fps`, from 0.2 to 5, for a video file part.

See the [Providers](providers.md) guide for authentication and provider options.

## Model capabilities

Use `MiniMaxModelCapabilitiesLookup.Get(modelId)` from `Vercel.AI.MiniMax` to look up a model's declared capabilities and provider options, grouped by endpoint. It makes no API request and needs no configuration. It returns `null` for a model id the catalog does not list.

```csharp
using Vercel.AI.MiniMax;

var model = MiniMaxModelCapabilitiesLookup.Get("minimax-m3.1-flash");
foreach (var (endpoint, metadata) in model?.Endpoints ?? [])
{
    Console.WriteLine($"{endpoint}: {metadata.Operation}");
}
```

Language, image and video models are in the catalog. Language models report their endpoint as `chat`.
