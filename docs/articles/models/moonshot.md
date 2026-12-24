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

The Moonshot V1 series and Kimi K2.5 are unavailable to newly registered users and are scheduled for full platform sunset on August 31, 2026. They remain listed because they are still part of the Chat Completions API model surface, but new applications should use Kimi K3, Kimi K2.7 Code, or Kimi K2.6.

<!-- model-capabilities:moonshotai-language:start -->

| Model                             | Image Input | Video Input | Object Generation | Tool Usage | Tool Streaming |
| --------------------------------- | ----------- | ----------- | ----------------- | ---------- | -------------- |
| `moonshot-v1-auto`                | ❌           | ❌           | ✅                 | ✅          | ✅              |
| `moonshot-v1-8k`                  | ❌           | ❌           | ✅                 | ✅          | ✅              |
| `moonshot-v1-32k`                 | ❌           | ❌           | ✅                 | ✅          | ✅              |
| `moonshot-v1-128k`                | ❌           | ❌           | ✅                 | ✅          | ✅              |
| `moonshot-v1-8k-vision-preview`   | ✅           | ❌           | ✅                 | ✅          | ✅              |
| `moonshot-v1-32k-vision-preview`  | ✅           | ❌           | ✅                 | ✅          | ✅              |
| `moonshot-v1-128k-vision-preview` | ✅           | ❌           | ✅                 | ✅          | ✅              |
| `kimi-k2.5`                       | ✅           | ✅           | ✅                 | ✅          | ✅              |
| `kimi-k2.6`                       | ✅           | ✅           | ✅                 | ✅          | ✅              |
| `kimi-k2.7-code`                  | ✅           | ✅           | ✅                 | ✅          | ✅              |
| `kimi-k2.7-code-highspeed`        | ✅           | ✅           | ✅                 | ✅          | ✅              |
| `kimi-k3`                         | ✅           | ✅           | ✅                 | ✅          | ✅              |
| `kimi-k3.1-pro`                   | ✅           | ✅           | ✅                 | ✅          | ✅              |
| `kimi-k3.1-pro-highspeed`         | ✅           | ✅           | ✅                 | ✅          | ✅              |

<!-- model-capabilities:moonshotai-language:end -->

See the [Kimi model list](https://platform.kimi.ai/docs/models) and [model parameter reference](https://platform.kimi.ai/docs/api/models-overview) for current availability and model-specific constraints. You can also pass custom or retired provider model IDs as strings when needed.

## Provider Option Reference

The following option definitions are generated from the provider catalog.

<!-- model-capabilities:moonshotai-provider-options:start -->

| Operation | Option               | Description                                                                                                                                                                                                                                                          |
| --------- | -------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| language  | `strictJsonSchema`   | Whether to use strict JSON schema validation for structured outputs.                                                                                                                                                                                                 |
| language  | `logprobs`           | Whether to return log probabilities for generated tokens.                                                                                                                                                                                                            |
| language  | `topLogprobs`        | Number of most likely tokens to return at each token position. Setting this option automatically enables `logprobs`.                                                                                                                                                 |
| language  | `reasoningEffort`    | Reasoning effort for Kimi K3.                                                                                                                                                                                                                                        |
| language  | `prediction`         | Static predicted content that can accelerate responses when much of the output is known ahead of time.                                                                                                                                                               |
| language  | `thinking`           | Controls thinking on Kimi K2.5 and K2.6. K2.7 is always enabled.                                                                                                                                                                                                     |
| language  | `reasoningHistory`   | Controls preserved reasoning behavior in multi-turn conversations. `disabled` and `interleaved` are compatibility values that leave the request unchanged. `preserved` maps to `thinking.keep: 'all'` for Kimi K2.6. Kimi K2.7 and K3 preserve reasoning by default. |
| language  | `promptCacheKey`     | Used to cache responses for similar requests to optimize cache hit rates. Typically a session or task id.                                                                                                                                                            |
| language  | `promptCacheOptions` | Context caching options for Kimi K3 models. `ttl` selects the cache write tier (`5m` or `1h`). Moonshot uses `5m` when omitted.                                                                                                                                      |
| language  | `safetyIdentifier`   | A stable identifier used to help Moonshot detect users violating usage policies. Recommended to hash the username or email address.                                                                                                                                  |

<!-- model-capabilities:moonshotai-provider-options:end -->
