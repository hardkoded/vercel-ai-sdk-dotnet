# Moonshot

`MoonshotProvider` in the `Vercel.AI.Moonshot` namespace creates the Moonshot models that this port implements. The API reference lists every option: [MoonshotProvider](/api/Vercel.AI.Moonshot/MoonshotProvider/).

Browse the upstream catalog of Moonshot models and their pricing on the [Vercel AI Gateway models page](https://vercel.com/ai-gateway/models).

## Models

| Kind | Factory method | Model ids in this port's tests and docs |
| --- | --- | --- |
| Language | `LanguageModel` | [`kimi-k3`](https://vercel.com/ai-gateway/models/kimi-k3), [`kimi-k2.5`](https://vercel.com/ai-gateway/models/kimi-k2.5), `kimi-k2-0905-preview`, [`kimi-k3.1-pro`](https://vercel.com/ai-gateway/models/kimi-k3.1-pro) |

A model id in the table is one that the tests or docs use. It is not the complete list of ids the provider accepts. Pass any id that the provider documents. An id that links to the Vercel AI Gateway catalog has a Gateway slug listed there.

## Example

Language model:

<!-- snippet: models-moonshot-1 -->
<a id='snippet-models-moonshot-1'></a>
```cs
var model = MoonshotProvider.Create().LanguageModel("kimi-k3");
var result = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = model,
        Prompt = "Invent a new holiday and describe its traditions.",
    }
);

Console.WriteLine(result.Text);
```
<sup><a href='/examples/ProviderDocs/MoonshotDocs.cs#L18-L29' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-moonshot-1' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

See the [Providers](providers.md) guide for authentication and provider options.

## Model capabilities

Use `MoonshotModelCapabilitiesLookup.Get(modelId)` from `Vercel.AI.Moonshot` to look up a model's declared capabilities and provider options, grouped by endpoint. It makes no API request and needs no configuration. It returns `null` for a model id the catalog does not list.

```csharp
using Vercel.AI.Moonshot;

var model = MoonshotModelCapabilitiesLookup.Get("kimi-k3");
foreach (var (endpoint, metadata) in model?.Endpoints ?? [])
{
    Console.WriteLine($"{endpoint}: {metadata.Operation}");
}
```

Only the listed `moonshot-v1-*` and `kimi-*` models are in the catalog. The language section of a Moonshot result is a `MoonshotLanguageCapabilities`, which adds `Inputs.Video` and `Tools.Required`. Cast it to read them:

```csharp
var language = model?.Endpoints["chat"].Capabilities.Language as MoonshotLanguageCapabilities;
```
