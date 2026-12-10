# Kling AI

`KlingAIProvider` in the `Vercel.AI.KlingAI` namespace creates the Kling AI models that this port implements. The API reference lists every option: [KlingAIProvider](/api/Vercel.AI.KlingAI/KlingAIProvider/).

Browse the upstream catalog of Kling AI models and their pricing on the [Vercel AI Gateway models page](https://vercel.com/ai-gateway/models).

## Models

| Kind | Factory method | Model ids in this port's tests and docs |
| --- | --- | --- |
| Image | `Image` | `kling-image-4.0` |
| Video | `Video`, `VideoModel` | [`kling-v3.0-t2v`](https://vercel.com/ai-gateway/models/kling-v3.0-t2v), [`kling-v3.0-i2v`](https://vercel.com/ai-gateway/models/kling-v3.0-i2v), [`kling-v3.0-motion-control`](https://vercel.com/ai-gateway/models/kling-v3.0-motion-control), `kling-4.0` |

A model id in the table is one that the tests or docs use. It is not the complete list of ids the provider accepts. Pass any id that the provider documents. An id that links to the Vercel AI Gateway catalog has a Gateway slug listed there.

## Example

Image model:

```csharp
using Vercel.AI.KlingAI;

var model = KlingAIProvider.Create().Image("kling-image-4.0");
var result = await GenerateImage.GenerateImageAsync(
    new GenerateImageRequest { Model = model, Text = "A red apple sticker" }
);

await File.WriteAllBytesAsync("image.png", result.Image.Data!);
```

See the [Providers](providers.md) guide for authentication and provider options.
