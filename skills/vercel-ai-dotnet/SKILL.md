---
name: vercel-ai-dotnet
description: Use the community .NET port of the Vercel AI SDK. Covers GenerateTextAsync, StreamTextAsync, tools, structured output, providers, and the ASP.NET Core UI message stream.
---

# Vercel AI SDK for .NET

Unofficial port of vercel/ai. Apache-2.0. Not an official Vercel product. Parity target is Language Model specification V4.

## Map JavaScript names to C#

- `generateText` → `GenerateTextAsync`
- `streamText` → `StreamTextAsync` (returns `StreamTextResult`)
- `streamObject` (deprecated) → `StreamObjectAsync<T>` (returns `StreamObjectResult<T>`; `Output` is `Object`, `Array`, `Enum` or `NoSchema`; for `Object` and `Array`, `Schema` is optional, as in `GenerateObjectAsync<T>`: it comes from `T`, or from the element type of an array (`Enum` takes `EnumValues`, `NoSchema` takes no schema); read `PartialObjectStream()`, `ElementStream()`, `TextStream()`, `FullStream()`, and the `Object` task; `AllowSystemInMessages` and `ExperimentalDownload` as on `GenerateTextOptions`)
- `AbortSignal` → `CancellationToken`
- `tool()` → `Tool.Function(name, description, execute)`, with a typed input record. The schema comes from the type (`[Description]` sets a description), the input arrives deserialized, and the result is serialized (a string is sent as text). Variants: `(input, CancellationToken)`, `(input, ToolExecutionOptions)`, an `IAsyncEnumerable<T>` method for preliminary results, `needsApproval:`, `strict:`, `serializerOptions:`, `Tool.Function<TInput>(name, description)` for a tool without an executor, and `Tool.Function<TInput, TOutput>(name, description)` to also set `OutputSchema`. Never write a schema, input, or result as a JSON string; the `jsonSchema` string overloads are only for schemas known at run time, such as MCP tools. Typed output: `OutputSpec.Object<T>()` and `OutputSpec.Array<T>()`. Messages: `GeneratedToolCall.Create` / `GetInput<T>`, `ToolModelMessage.Create` / `GetOutput<T>`, `ToolInputExample.Create`
- `stopWhen: isStepCount(n)` → `StopWhen.IsStepCount(n)`
- `"openai/gpt-4.1-mini"` → `GenerateTextOptions.ModelId` (Gateway) or a provider’s `LanguageModel`

## Generate text

```csharp
var model = OpenAIProvider.Create().LanguageModel("gpt-4.1-mini");
var result = await client.GenerateTextAsync(new GenerateTextOptions
{
    Model = model,
    Prompt = "Summarize this incident in one sentence.",
    Tools = new[]
    {
        Tool.Function("lookup", "Lookup a host", (LookupInput input, CancellationToken ct) =>
            Task.FromResult(new { input.Host, ok = true })),
    },
    StopWhen = StopWhen.IsStepCount(4),
    Output = OutputSpec.Object<Report>(name: "report"),
});

record LookupInput(string Host);
record Report(string Summary);
```

`result.Text` is the last step. `result.Output` is the parsed JSON object when `Output` is set. The default stop condition is one model step; tools from that step still execute.

## Stream

`StreamTextResult.TextStream` yields text deltas. `Stream` yields every part. In ASP.NET Core, `result.ToUIMessageStreamResult()` writes `text/event-stream` for a JavaScript `useChat` client. Pass `keepAliveMs` to write `: stream-open` immediately and `: keep-alive` comments while the next part is still pending. Do not add a React or Razor chat component for that protocol. The client gets a failed tool call's error text unchanged, the same text the model received. Pass `redactToolErrors: true` to replace it with the `onError` result (`An error occurred.` by default). `redactToolErrors` defaults to `true` when you pass `onError`. A stream `error` chunk stays masked. Source parts are not sent unless you pass `sendSources: true`. `ToUIMessageStream` also takes `GenerateMessageId` for the response message id. To write the same stream to a `ServerResponse` instead, call `result.PipeUIMessageStreamToResponseAsync(response)` (upstream `pipeUIMessageStreamToResponse`). To build a response from a stream of UI message chunks, call `UIMessageStreamResponses.CreateUIMessageStreamResponse(ReadableStream<JsonObject>.From(chunks), new UIMessageStreamResponseInit { ConsumeSseStream = s => ConsumeStream.ConsumeAsync(s) })` (upstream `createUIMessageStreamResponse` with `consumeSseStream`). The consumer gets a tee of the SSE stream, so a client disconnect reports an abort instead of a cancellation.

## Decide and extract

`Decide.DecideAsync` answers typed questions (choice, score, boolean, box) about one shared state. `Extract.ExtractAsync` is the other direction: it pulls typed values out of text, JSON, images, or PDFs.

```csharp
var result = await Extract.ExtractAsync(new ExtractRequest
{
    Model = OpenAIProvider.Create().ExtractionModel("gpt-6-luna"),
    State = "Invoice INV-2041, total 1,250.00 USD, due March 3.",
    ReferenceDate = "2027-01-15",
    Fields = new Dictionary<string, ExtractionField>
    {
        ["number"] = new ExtractionField("text", "The invoice number."),
        ["total"] = new ExtractionField("number") { Unit = "USD", Decimals = 2 },
        ["due"] = new ExtractionField("date"),
    },
});
var total = result.Answers["total"].Number; // null when the state has no total
```

Extraction models also resolve by id: `ProviderRegistry.ExtractionModel("provider:model")`, `CustomProvider.AddExtractionModel(alias, model | "id")` and `ExtractRequest.ModelId` (through `DecisionModels.DefaultProvider`, which must implement `IExtractionProvider`; Gateway has none). Unknown ids throw `NoSuchModelError` with `ModelType` `extractionModel`. See `docs/articles/providers.md`.

`ScaleDownProvider.ExtractionModel("extract-1")` extracts `text` fields and `list` fields of `text` items as verbatim spans, with confidence and sources. It accepts `providerOptions.scaledown.threshold` and rejects other field types with `ExtractionUnsupportedFieldTypeError`. See `docs/articles/scaledown.md`.

`ParallelProvider.Default.DecisionModel("fast")` answers `boolean`, `choice`, and `score` questions against evidence from the live web (`PARALLEL_API_KEY`). The mode string is forwarded as is. `providerOptions.parallel.includeExcerpts` (`false`) omits excerpts from `providerMetadata.parallel.citations`. File input and `box` questions are rejected before the request. See `docs/articles/parallel.md`.

OpenAI Responses accepts audio on `gpt-6.3-astra` only (exact id): an `audio/*` `FileContentPart` (inline bytes or a provider reference; the converter rejects a URL part, though `GenerateTextAsync` can download a supported URL first) becomes `input_audio`. Raw `audio/pcm` needs `OpenAIResponsesFilePartOptions.AudioFormat` with a `SampleRate` of 8000 to 48000. Other models throw `UnsupportedFunctionalityException` unless `passThroughUnsupportedFiles` is set.

`SubquadraticProvider.Create().DecisionModel("subq-snap-1.2")` answers `boolean`, `choice`, and `score` questions through the SubQ Decisions API (`SUBQUADRATIC_API_KEY`), with image file parts sent as base64. It does not support `box` questions. `SubquadraticProvider.Create().LanguageModel("subq-savant-1.4")` is the SubQ Savant chat model: `Reasoning` maps to `low`, `high`, or `max`, a temperature other than 1 is omitted with a warning, and its encrypted reasoning trace is returned in `ProviderMetadata.subquadratic.encryptedContent` and sent back on the next turn.

`GatewayProvider.Create().ExtractionModel("scaledown/extract-1")` (or `ExtractRequest.ModelId = "scaledown/extract-1"`, which resolves through the Gateway unless `DecisionModels.DefaultProvider` is set) extracts through the AI Gateway. Which field types work depends on the model. An unsupported field throws `ExtractionUnsupportedFieldTypeError` after the request. Send files as bytes or base64.

Both take URL files in `State` only with `Download = Download.CreateDownload(fetch: ...)`. Without it a URL file throws `DownloadError`.

`GenerateTextOptions.ExperimentalDownload` (also on `StreamTextOptions`) routes prompt file URLs and generated file URLs through a download function, for example `Download.CreateDownload(fetch: ...)`. Prompt URLs that `ILanguageModel.SupportedUrls` matches for the step's model are passed through (`IsUrlSupportedByModel` is true and the function returns `null`); all others are downloaded and inlined. A `null` result for a generated file URL throws `DownloadException`. Each request carries the call's `AbortSignal`. Every `ILanguageModel` implements `SupportedUrls` (media type pattern to URL regular expression); return `UrlSupport.None` when the model reads no URL itself. Streamed files arrive as `FilePart` and `StreamTextResult.Files`. `Download.CreateDownload` returns a `CreatedDownload` with `InvokeAsync(batch)` and `InvokeAsync(single)`; it converts to the `Download` option of transcribe and generateVideo. A provider created with a handler (`OpenAIProvider.Create`, `OpenAICompatibleProvider.Create`) also uses its `HttpClient` for untrusted downloads unless `DownloadHttpClient` is set.

## Providers

Verify AI Gateway batch and video completion webhooks with `GatewayWebhook.VerifyGatewayWebhookAsync(new VerifyGatewayWebhookOptions { HttpRequest = context.Request, Secret = secret })` (or `Request` for an `HttpRequestMessage`). It returns a `GatewayBatchWebhookEvent` or `GatewayVideoWebhookEvent` and throws `GatewayWebhookVerificationError` with the HTTP `StatusCode` to answer. Do not bind the body to a parameter first. See `docs/articles/providers.md`.

`GatewayProviderOptions` types the `gateway` provider options; `ToProviderOptions()` returns the `ProviderOptions` entry. Gateway language models read `providerOptions.gateway.sessionId` (a stable conversation or run id; the Gateway tries the provider that served the session's last request first), `sessionAffinity: false` (opt out of provider pinning) and `caching: "auto"` (the Gateway adds cache markers). `ProviderMetadata.gateway.routing` reports `clientSessionId`, `clientSessionIdSource` and `affinity`. See `docs/articles/providers.md`.

Each package exposes `CreateXxx()` / `AddXxx()` and reads the same environment variable as the JavaScript provider. Gateway uses `AI_GATEWAY_API_KEY` and `https://ai-gateway.vercel.sh/v4/ai`. OpenAI-compatible providers share `Vercel.AI.OpenAICompatible`.

Stream live audio with `StreamTranscription.Start(new StreamTranscriptionRequest { ... })`. `StreamTranscribe` and `StreamTranscribeRequest` are its `[Obsolete]` aliases; do not use them in new code.

OpenAI transcription (`OpenAIProvider.TranscriptionModel(id)`, cast to `ITranscriptionCaller`) streams `gpt-transcribe`, `gpt-live-transcribe` and `gpt-realtime-whisper` over the Realtime WebSocket with `StreamTranscription`; set `OpenAIOptions.WebSocket` for a custom socket. `providerOptions.openai` takes `include`, `languages` and `keywords` for REST calls; streaming also sends `keywords` (`gpt-live-transcribe`, `gpt-transcribe`) and `prompt` (not `gpt-realtime-whisper`). See `docs/articles/providers.md`.

Realtime video: send a still frame with `new RealtimeModelV4ClientEvent("input-video-append") { Frame = base64Jpeg, MediaType = "image/jpeg" }`. Google Live models forward it, OpenAI Realtime and xAI drop it, Gateway Realtime passes it through, and the other realtime models reject it. `GoogleProvider.RealtimeModel(id, new GoogleRealtimeOptions { Api = GoogleRealtimeApi.Interactions, Conversation = ... })` returns the Gemini Live Interactions API model (`gemini-live-1` turn-based, `gemini-live-duplex-1` continuous), a server-owned WebSocket model. See `docs/articles/realtime.md`.

xAI speech (`XaiProvider.SpeechModel()`, provider id `xai.speech`) posts to `/tts` and works with `GenerateSpeech`; `providerOptions.xai` is `XaiSpeechModelOptions`, and `providerMetadata.xai` carries `traceId` and, with `withTimestamps`, `duration`, `contentType` and `audioTimestamps`. xAI image (`XaiProvider.ImageModel(id)`, provider id `xai.image`) posts to `/images/generations` or, with input images, `/images/edits`; `providerOptions.xai` is `XaiImageModelOptions`, and `Size`, `Seed` and a mask add `unsupported` warnings. xAI transcription (`XaiProvider.TranscriptionModel(id)` or `TranscriptionModel()` for the default model, cast to `ITranscriptionCaller`) posts to `/stt` and streams over its WebSocket with `StreamTranscription`. It returns `Words` (also in `Segments`) and takes `providerOptions.xai` (`XaiTranscriptionModelOptions`); set `XaiOptions.WebSocket` for a header-capable socket. Gateway image (`GatewayProvider.ImageModel(id)`, cast to `IImageCaller`) posts to `/image-model`. Set the client option `{ "gateway": { "experimental_streamingImageDecoding": true } }` in the call's provider options to decode large base64 images (64 KiB and more) while the response arrives: they come back as `byte[]` (all images become `byte[]` when mixed), and the option is removed from the request. `JsonStreams.ReadJsonAsync(response, schema, ct, experimentalBinaryFields)` does the same for any JSON response and returns the bytes in `JsonBody.Binaries`. Gateway transcription (`GatewayProvider.TranscriptionModel(id)`) posts to `/transcription-model` and returns `Words` when the Gateway sends them. Gateway streaming (`GatewayProvider.ExperimentalTranscription(id)`, set `GatewayOptions.WebSocket` for a custom socket) streams over the `/transcription-model` WebSocket with `StreamTranscription`, and `ExperimentalTranscriptionGetTokenAsync(model)` mints a server-side `vcst_` client secret for a browser; `ExperimentalSpeechGetTokenAsync(model)` mints one for streaming speech. See `docs/articles/providers.md`.

Mistral web search (`MistralProvider.Conversation(id)`) calls the Conversations API (`/conversations`). Pass `MistralTools.WebSearch()` or `MistralTools.WebSearchPremium()` in `Tools`; Mistral runs them, so each comes back as a provider-executed `GeneratedToolCall` and `GeneratedToolResult`, and citations arrive as `GeneratedSource`. The model keeps no history, so send the earlier messages with each call. `SupportedUrls` is `application/pdf` over `https`. See `docs/articles/providers.md`.

Cohere transcription (`CohereProvider.TranscriptionModel(id)`, provider id `cohere.transcription`, cast to `ITranscriptionCaller`) posts to `/audio/transcriptions`. `providerOptions.cohere` is `CohereTranscriptionModelOptions` (`language`, `temperature`, `transcriptMode`). Transcribe 2 models default to `language: auto`, always request `verbose_json` (so `DurationInSeconds` is set), and return `Words` for the `word` granularity. `cohere-transcribe-03-2026` and `cohere-transcribe-arabic-07-2026` throw `InvalidArgumentError` without a `language`. `Segments` is always empty, and a `segment` request adds an `unsupported` warning. There is no URL transcription and no streaming. See `docs/articles/models/cohere.md`.

Azure transcription (`AzureOpenAIProvider.Transcription(id)`) picks the OpenAI, Speech (MAI-Transcribe) or MAI streaming API for each call. Set `providerOptions.azure.api` to override it, and see `docs/articles/providers.md` for the options.

Azure-hosted DeepSeek chat models (`AzureOpenAIProvider.DeepSeek(deploymentName)`, provider id `azure.deepseek`) map top-level `Reasoning` to `reasoning_effort` and stream `reasoning_content` as reasoning parts. Provider options and metadata use the `azure` key; see `docs/articles/providers.md`.

Meta realtime (`MetaProvider.Create().ExperimentalRealtime("muse-realtime-voice-1.0")`, provider id `meta.realtime`) is a `MetaRealtimeModel` for Muse Realtime Voice over a server-owned WebSocket (`GetServerWebSocketConfigAsync` returns the URL and headers, never the key). The first `session-update` serializes to the handshake `{ model, authorization: { access_token }, session }` and throws in a browser runtime. `providerOptions.meta` takes `createResponse`, `delegation` (`client`, or `responses` with `web_search`), `delegationInstructions`, `maxOutputTokens`, `preseededHistory` and `safetyIdentifier`. Session tools, text-only output, other audio formats and semantic VAD throw before connecting. See `docs/articles/models/meta.md`.

Google Vertex (`GoogleVertexProvider`) downloads HTTP(S) file URLs in tool results as inline data: `VertexOptions.ToolResultDownloads.MaxBytes` (default 7 MiB) limits each file, and `VertexOptions.DownloadFetch` is the transport, which never carries the Vertex credentials. `GoogleVertexMaasProvider.ImageModel(id)` downloads image URLs on another origin without credentials; `GoogleVertexPartnerOptions.DownloadHttpClient` sets that client.

Register the client with `services.AddAiSdk()`. Add `services.AddAiSdkOpenTelemetry()` to record spans on the `Vercel.AI` activity source.

## Tests

Mock `HttpMessageHandler`. Use `TestLanguageModel` from `Vercel.AI.Testing` when the test does not care about HTTP. Skip live tests unless the provider key is set.
