# Black Forest Labs

`BlackForestLabsProvider` in the `Vercel.AI.BlackForestLabs` namespace creates the Black Forest Labs models that this port implements. The API reference lists every option: [BlackForestLabsProvider](/api/Vercel.AI.BlackForestLabs/BlackForestLabsProvider/).

Browse the upstream catalog of Black Forest Labs models and their pricing on the [Vercel AI Gateway models page](https://vercel.com/ai-gateway/models).

## Models

| Kind | Factory method | Model ids in this port's tests and docs |
| --- | --- | --- |
| Image | `Image`, `ImageModel` | [`flux-pro-1.1`](https://vercel.com/ai-gateway/models/flux-pro-1.1), [`flux-pro-1.1-ultra`](https://vercel.com/ai-gateway/models/flux-pro-1.1-ultra) |
| Video | `Video`, `VideoModel` | [`flux-3.1-video`](https://vercel.com/ai-gateway/models/flux-3.1-video), [`flux-3-video`](https://vercel.com/ai-gateway/models/flux-3-video) |

A model id in the table is one that the tests or docs use. It is not the complete list of ids the provider accepts. Pass any id that the provider documents. An id that links to the Vercel AI Gateway catalog has a Gateway slug listed there.

## Example

Image model:

<!-- snippet: models-black-forest-labs-1 -->
<a id='snippet-models-black-forest-labs-1'></a>
```cs
var model = BlackForestLabsProvider.Create().ImageModel("flux-pro-1.1");
var result = await GenerateImage.GenerateImageAsync(
    new GenerateImageRequest { Model = model, Text = "A red apple sticker" }
);

await File.WriteAllBytesAsync("image.png", result.Image.Data!);
```
<sup><a href='/examples/ProviderDocs/BlackForestLabsDocs.cs#L18-L25' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-black-forest-labs-1' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

See the [Providers](providers.md) guide for authentication and provider options.

## Provider options

For image calls, assign `BlackForestLabsImageModelOptions` to `ProviderOptions`. The model validates its values, because the accepted ranges differ per model. It has `Resolution` (`BlackForestLabsImageResolution`), `Mode`, `Version`, `OutputFormat`, `Width`, `Height`, `Steps`, `Guidance`, `Grounding`, `SafetyTolerance`, `PromptUpsampling`, `Raw`, `ImagePrompt`, `ImagePromptStrength`, `WebhookUrl`, `WebhookSecret`, `PollIntervalMillis` and `PollTimeoutMillis`.

Assign `BlackForestLabsVideoModelOptions` to `ProviderOptions` as it is. It throws `InvalidArgumentException` for a value Black Forest Labs does not accept. It has `Resolution` (`BlackForestLabsVideoResolution`), `AspectRatio` (`BlackForestLabsVideoAspectRatio`), `Keyframes` (`BlackForestLabsVideoKeyframe`, plain or timed), `SafetyTolerance`, `Draft`, `DraftCache`, `Version` and `Mode` (`BlackForestLabsVideoMode`):

```cs
ProviderOptions = new BlackForestLabsVideoModelOptions
{
    Mode = BlackForestLabsVideoMode.Fast,
    Resolution = BlackForestLabsVideoResolution.Hd,
},
```

## Model capabilities

Use `BlackForestLabsModelCapabilitiesLookup.Get(modelId)` from `Vercel.AI.BlackForestLabs` to look up a model's declared capabilities and provider options, grouped by endpoint. It makes no API request and needs no configuration. It returns `null` for a model id the catalog does not list.

```csharp
using Vercel.AI.BlackForestLabs;

var model = BlackForestLabsModelCapabilitiesLookup.Get("flux-pro-1.1");
if (model is not null)
{
    foreach (var (endpoint, metadata) in model.Endpoints)
    {
        Console.WriteLine($"{endpoint}: {metadata.Operation}");
    }
}
```
