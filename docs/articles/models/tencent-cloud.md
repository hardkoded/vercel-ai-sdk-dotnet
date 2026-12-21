# Tencent Cloud

`TencentProvider` in the `Vercel.AI.Tencent` namespace creates the Tencent Cloud models that this port implements. The API reference lists every option: [TencentProvider](/api/Vercel.AI.Tencent/TencentProvider/).

Browse the upstream catalog of Tencent Cloud models and their pricing on the [Vercel AI Gateway models page](https://vercel.com/ai-gateway/models).

## Models

| Kind | Factory method | Model ids in this port's tests and docs |
| --- | --- | --- |
| Language | `Chat`, `LanguageModel` | [`hy4`](https://vercel.com/ai-gateway/models/hy4), [`hy3`](https://vercel.com/ai-gateway/models/hy3) |
| Video | `Video`, `VideoModel` | `vod/VS/2.0`, `kling-video-v3`, `not-a-model` |

A model id in the table is one that the tests or docs use. It is not the complete list of ids the provider accepts. Pass any id that the provider documents. An id that links to the Vercel AI Gateway catalog has a Gateway slug listed there.

## Example

Language model:

<!-- snippet: models-tencent-cloud-1 -->
<a id='snippet-models-tencent-cloud-1'></a>
```cs
var model = TencentProvider.Create().LanguageModel("hy4");
var result = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = model,
        Prompt = "Invent a new holiday and describe its traditions.",
    }
);

Console.WriteLine(result.Text);
```
<sup><a href='/examples/ProviderDocs/TencentCloudDocs.cs#L18-L29' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-tencent-cloud-1' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

See the [Providers](providers.md) guide for authentication and provider options.

## Provider options

Assign `TencentVideoModelOptions` to `ProviderOptions` as it is. It throws `InvalidArgumentException` for a value Tencent does not accept. It has `Resolution`, `Audio` (`TencentVideoAudio`), `MultiShot`, `CharacterOrientation`, `Elements`, `Voices`, `ReferenceVideoType`, `Watermark`, `ExternalTaskId` for TokenHub Kling models, and `NegativePrompt`, `EnhancePrompt`, `InputRegion`, `SceneType`, `PersonGeneration`, `InputComplianceCheck`, `OutputComplianceCheck`, `EnhanceSwitch`, `OffPeak`, `SessionId`, `SessionContext`, `TasksPriority`, `ExtInfo` and `Assets` for VOD models:

```cs
ProviderOptions = new TencentVideoModelOptions { MultiShot = true, Audio = TencentVideoAudio.Native },
```

## Model capabilities

Use `TencentModelCapabilitiesLookup.Get(modelId)` from `Vercel.AI.Tencent` to look up a model's declared capabilities and provider options, grouped by endpoint. It makes no API request and needs no configuration. It returns `null` for a model id the catalog does not list.

```csharp
using Vercel.AI.Tencent;

var model = TencentModelCapabilitiesLookup.Get("hy4");
foreach (var (endpoint, metadata) in model?.Endpoints ?? [])
{
    Console.WriteLine($"{endpoint}: {metadata.Operation}");
}
```
