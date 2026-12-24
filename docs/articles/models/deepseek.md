# DeepSeek

`DeepSeekProvider` in the `Vercel.AI.DeepSeek` namespace creates the DeepSeek models that this port implements. The API reference lists every option: [DeepSeekProvider](/api/Vercel.AI.DeepSeek/DeepSeekProvider/).

Browse the upstream catalog of DeepSeek models and their pricing on the [Vercel AI Gateway models page](https://vercel.com/ai-gateway/models).

## Models

| Kind | Factory method | Model ids in this port's tests and docs |
| --- | --- | --- |
| Language | `ChatModel`, `ResponsesModel` | [`deepseek-v4-pro`](https://vercel.com/ai-gateway/models/deepseek-v4-pro), `deepseek-chat`, [`deepseek-v4-flash`](https://vercel.com/ai-gateway/models/deepseek-v4-flash) |

A model id in the table is one that the tests or docs use. It is not the complete list of ids the provider accepts. Pass any id that the provider documents. An id that links to the Vercel AI Gateway catalog has a Gateway slug listed there.

## Example

Language model:

<!-- snippet: models-deepseek-1 -->
<a id='snippet-models-deepseek-1'></a>
```cs
var model = DeepSeekProvider.Create().ChatModel("deepseek-v4-pro");
var result = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = model,
        Prompt = "Invent a new holiday and describe its traditions.",
    }
);

Console.WriteLine(result.Text);
```
<sup><a href='/examples/ProviderDocs/DeepseekDocs.cs#L18-L29' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-deepseek-1' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

See the [Providers](providers.md) guide for authentication and provider options.

## Model capabilities

Use `DeepSeekModelCapabilitiesLookup.Get(modelId)` from `Vercel.AI.DeepSeek` to look up a model's declared capabilities and provider options, grouped by endpoint. The `chat` endpoint always has an entry, and `responses` too when the model is served there. It makes no API request and needs no configuration. It returns `null` for a model id the catalog does not list.

<!-- model-capabilities:deepseek-language:start -->

| Model                          | Text Generation | Object Generation | Image Input | Tool Usage | Tool Streaming |
| ------------------------------ | --------------- | ----------------- | ----------- | ---------- | -------------- |
| `deepseek-flash`               | ✅               | ✅                 | ❌           | ✅          | ✅              |
| `deepseek-v4-flash`            | ✅               | ✅                 | ❌           | ✅          | ✅              |
| `deepseek-v4-pro`              | ✅               | ✅                 | ❌           | ✅          | ✅              |
| `deepseek-v4-flash-vision-exp` | ✅               | ✅                 | ✅           | ✅          | ✅              |

<!-- model-capabilities:deepseek-language:end -->

```csharp
using Vercel.AI.DeepSeek;

var model = DeepSeekModelCapabilitiesLookup.Get("deepseek-v4-pro");
foreach (var (endpoint, metadata) in model?.Endpoints ?? [])
{
    Console.WriteLine($"{endpoint}: {metadata.Operation}");
}
```

The shared `LanguageCapabilities` section does not carry everything DeepSeek declares. The language section of a DeepSeek result is a `DeepSeekLanguageCapabilities`, which derives from it and adds `Tools.Strict`, `Reasoning.Configurable`, `Sampling.Penalties` and `StructuredOutput`. Cast it to read them:

```csharp
var language = model?.Endpoints["chat"].Capabilities.Language as DeepSeekLanguageCapabilities;
```
