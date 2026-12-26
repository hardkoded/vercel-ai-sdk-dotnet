# Vercel AI Gateway

`GatewayProvider` in the `Vercel.AI.Gateway` namespace creates the Vercel AI Gateway models that this port implements. The API reference lists every option: [GatewayProvider](/api/Vercel.AI.Gateway/GatewayProvider/).

Browse the upstream catalog of Vercel AI Gateway models and their pricing on the [Vercel AI Gateway models page](https://vercel.com/ai-gateway/models).

## Models

| Kind | Factory method | Model ids in this port's tests and docs |
| --- | --- | --- |
| Language | `LanguageModel` | [`openai/gpt-6-astra`](https://vercel.com/ai-gateway/models/gpt-6-astra) |
| Embedding | `EmbeddingModel` | [`openai/text-embedding-3-small`](https://vercel.com/ai-gateway/models/text-embedding-3-small) |
| Image | `ImageModel` | `openai/gpt-image-1` |
| Speech | `SpeechModel` | [`openai/tts-1`](https://vercel.com/ai-gateway/models/tts-1) |
| Video | `VideoModel` | `google/veo-2.0-generate-001` |
| Reranking | `Reranking`, `RerankingModel` | [`cohere/rerank-v3.5`](https://vercel.com/ai-gateway/models/rerank-v3.5) |
| Decision | `DecisionModel` | [`typesafe-ai/jev`](https://vercel.com/ai-gateway/models/jev) |
| Extraction | `ExtractionModel` | [`scaledown/extract-1`](https://vercel.com/ai-gateway/models/extract-1) |

A model id in the table is one that the tests or docs use. It is not the complete list of ids the provider accepts. Pass any id that the provider documents. An id that links to the Vercel AI Gateway catalog has a Gateway slug listed there.

## Look up model capabilities

Use `GatewayModelCapabilitiesLookup.Get(modelId)` from `Vercel.AI.Gateway` to look up a model's serving providers, declared capabilities, and supported option keys by namespace. It makes no API request and needs no configuration. The endpoint is keyed by modality. The lookup returns `null` for ids outside the bundled catalog.

```csharp
using Vercel.AI.Gateway;

var model = GatewayModelCapabilitiesLookup.Get("openai/gpt-6-astra");
if (model is not null)
{
    var language = model.Endpoints["language"];
    Console.WriteLine(string.Join(", ", language.Capabilities.Providers));
    Console.WriteLine(language.ProviderOptions["gateway"].Keys.Count);
}
```

`Capabilities` holds `Providers`, `Variant`, `Reasoning`, `Fast`, and `Tiers`. `ProviderOptions` maps each top-level `providerOptions` namespace (`gateway`, plus every upstream provider namespace the model accepts) to its option keys. Each option is a `ModelCapability`: supported, unsupported, unknown, or supported under a condition. The result is a copy, so changing it does not change the catalog.

Router models such as `vercel/auto` choose the model that serves each request, so their entry lists no providers and no per-model options. You can still pass `gateway` provider options to them. The bundled catalog does not list `vercel/auto` yet, so the lookup returns `null` for it until the catalog is regenerated.

## Example

Language model:

<!-- snippet: models-vercel-ai-gateway-1 -->
<a id='snippet-models-vercel-ai-gateway-1'></a>
```cs
var model = GatewayProvider.Create().LanguageModel("openai/gpt-6-astra");
var result = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = model,
        Prompt = "Invent a new holiday and describe its traditions.",
    }
);

Console.WriteLine(result.Text);
```
<sup><a href='/examples/ProviderDocs/VercelAiGatewayDocs.cs#L18-L29' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-vercel-ai-gateway-1' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

Extraction model: see [Extraction](extraction.md) for text and PDF examples.

## Streaming speech models

> Streaming speech is an experimental feature.

Speech models that support streaming can be used with `StreamSpeech.Start` (`experimental_streamSpeech`). `GatewaySpeechModel` implements `IStreamingSpeechCaller`: the gateway provider connects to AI Gateway over a WebSocket, forwards text deltas as they arrive, and streams audio chunks back. Gateway WebSocket auth is carried in the subprotocols, so no header-capable WebSocket implementation is needed.

Streaming speech works only with models that the [AI Gateway model catalog](https://vercel.com/ai-gateway/models) lists with streaming speech support. A string model id (for example `elevenlabs/eleven-flash-v2.5`) resolves through the global provider, which is AI Gateway by default. Pass `OutputFormat` (for example `audio/pcm` at 24000 Hz) through `StreamSpeechRequest`, then read audio chunks from `result.AudioStream` and usage from `result.Usage`.

### Streaming speech in the browser

To stream speech from browser code without exposing your Gateway credential, mint a short-lived client secret on your server with `ExperimentalSpeechGetTokenAsync` and pass the token to the browser. The token is bound to the streaming speech surface and the requested model. In the browser, create the gateway provider with the token as its API key and get the model with `SpeechModel` (or `Speech`).

See the [Providers](providers.md) guide for authentication and provider options.

## Typed provider options

`GatewayProviderOptions` sets the `gateway` options as typed members: `AllowFallbackFromFast`, `Byok`, `Caching`, `ExperimentalStreamingImageDecoding`, `DisallowPromptTraining`, `Headquarters`, `Has`, `IdempotencyKey`, `Models`, `Only`, `Order`, `ProviderTimeoutsByok`, `QuotaEntityId`, `ServiceTier`, `SessionAffinity`, `SessionId`, `Sort`, `Speed`, `Tags`, `User` and `ZeroDataRetention`. `Caching`, `Sort`, `ServiceTier` and `Speed` are the enums `GatewayCaching`, `GatewaySort`, `GatewayServiceTier` and `GatewaySpeed`. Assign it to `ProviderOptions` as it is:

```cs
ProviderOptions = new GatewayProviderOptions { Caching = GatewayCaching.Auto, SessionId = sessionId },
```

Options for the provider that serves the request use that provider's typed options, such as `OpenAILanguageModelResponsesOptions` for `openai/...` models or `AnthropicLanguageModelOptions` for `anthropic/...` models.
