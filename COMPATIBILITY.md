# Compatibility

Upstream parity target: [vercel/ai](https://github.com/vercel/ai) commit `2052b77ab22e6a6f86389752557e260db939d152` (`Version Packages (#25662)`), recorded on 2026-12-01.

This port targets AI SDK 7 / Language Model specification **V4**. Names are C# versions of the JavaScript API: `generateText` is `GenerateTextAsync`, deprecated `generateObject` is the generic `GenerateObjectAsync<T>`, `streamText` is `StreamTextAsync` (it returns `StreamTextResult`, not a task), `NoObjectGeneratedError` is `NoObjectGeneratedException`, `AbortSignal` is `CancellationToken`, and option properties are PascalCase.

The default `StopWhen` for `GenerateTextAsync` is one step. Tools requested by that step still run. `Agent` stops after 10 steps unless you set another condition.

## Package map

| JavaScript | .NET |
| --- | --- |
| `ai` | `Vercel.AI` |
| `@ai-sdk/provider` | `Vercel.AI.Provider` |
| `@ai-sdk/provider-utils` | `Vercel.AI.ProviderUtils` |
| `@ai-sdk/gateway` | `Vercel.AI.Gateway` |
| `@ai-sdk/openai-compatible` | `Vercel.AI.OpenAICompatible` |
| `@ai-sdk/openai` | `Vercel.AI.OpenAI` |
| `@ai-sdk/anthropic` | `Vercel.AI.Anthropic` (includes Anthropic on AWS) |
| `@ai-sdk/google` and `@ai-sdk/google-vertex` | `Vercel.AI.Google` |
| `@ai-sdk/amazon-bedrock` | `Vercel.AI.AmazonBedrock` |
| `@ai-sdk/azure` | `Vercel.AI.Azure` |
| `@ai-sdk/cohere` | `Vercel.AI.Cohere` |
| `@ai-sdk/mistral` | `Vercel.AI.Mistral` |
| OpenAI-compatible providers (Groq, DeepSeek, xAI, Together, and the others under `packages/`) | `Vercel.AI.<Provider>` |
| Speech, transcription, image, video, and Voyage | one `Vercel.AI.<Provider>` package each |
| `ai` UI message stream used by `useChat` | `Vercel.AI.AspNetCore` (`ToUIMessageStreamResult`) |
| OpenTelemetry | `Vercel.AI.OpenTelemetry` |
| MCP tools | `Vercel.AI.Mcp` |
| `@ai-sdk/tool-web-fetch` | `Vercel.AI.WebFetch` (in `Vercel.AI`) |

`@ai-sdk/typesafe-ai` is `Vercel.AI.TypeSafeAi`. It provides the experimental TypeSafe decision model. See [TypeSafe](docs/articles/typesafe-ai.md). The [TypeSafe.AI.Sdk](https://github.com/hardkoded/typesafe-sdk-dotnet) package remains available as a standalone client.

`@ai-sdk/scaledown` is `Vercel.AI.ScaleDown`. It provides the experimental ScaleDown decision and extraction models. See [ScaleDown](docs/articles/scaledown.md).

`@ai-sdk/parallel` is `Vercel.AI.Parallel`. It provides the experimental Parallel web-grounded decision model. See [Parallel](docs/articles/parallel.md).

## Not ported

These JavaScript packages are Node or browser products, not the model SDK:

- `react`, `vue`, `svelte`, `angular`, `rsc` — replaced by the ASP.NET Core UI message stream, not by those frameworks
- `valibot` — JSON Schema plus `System.Text.Json`
- `zod` and `zod3-to-json-schema` — no Zod-like schema builder. Typed C# classes and JSON Schema already describe tool inputs and structured output, and a runtime schema DSL is not idiomatic .NET. Decided in [#1982](https://github.com/hardkoded/vercel-ai-sdk-dotnet/issues/1982). Do not open a follow-up issue for it.
- `langchain`, `llamaindex`
- `devtools`, `codemod`, `test-server`, `tui`, `harness*`, `workflow*`, `sandbox-*`, `policy-opa`, `code-mode`

`workflow*` includes `WorkflowAgent` (`packages/workflow/src/workflow-agent.ts`, `workflow-agent-telemetry.ts` and their tests). It is a runtime for Vercel's durable Workflow DevKit, which has no .NET counterpart, so the SDK has no agent that emits the `ai.workflowAgent.stream` durable telemetry. `OpenTelemetry.ExperimentalDurable` and `DurableTelemetryContext` stay, for a host runtime that reports durable events itself. Decided in [#1853](https://github.com/hardkoded/vercel-ai-sdk-dotnet/issues/1853), closed as not planned. Do not open a follow-up issue for it.

### Upstream tests not ported

- All `provider-utils/to-json-schema/zod3-to-json-schema` tests (50). The port has no Zod schema model and will not add one, so there is nothing to convert. Decided in [#1982](https://github.com/hardkoded/vercel-ai-sdk-dotnet/issues/1982).
- Every `packages/*/src/lazy-schemas.test.ts` ("lazy schema initialization", one or two tests per provider). Each test mocks `zod/v4`, counts schema factory calls, and asserts `asSchema` caches its validator. The port has no Zod and no runtime schema DSL, so no schema is built lazily and there is nothing to count. Decided in [#2131](https://github.com/hardkoded/vercel-ai-sdk-dotnet/issues/2131), on the #1982 decision. Do not open a follow-up issue for them.
- `provider-utils/schema.test.ts` (32 tests: Zod v4, Zod Mini, StandardSchema, and callable standard schemas, through `zodSchema`, `asSchema`, and `standardSchema`). The port has no Zod and no runtime schema DSL, and a Standard-Schema-like adapter would only wrap one, so nothing is built to run them. Typed C# classes and JSON Schema (`JsonSchemas`) describe the schemas instead. Decided in [#2189](https://github.com/hardkoded/vercel-ai-sdk-dotnet/issues/2189), on the #1982 decision. Do not open a follow-up issue for them.
- `ai/model` adapter tests (`as-embedding-model-v3`, `as-image-model-v3`, `as-language-model-v3`, `as-speech-model-v3`, `as-transcription-model-v3`, and the matching `-v4` files, 151 tests). The port is V4 only and will never have `asImageModelV4`, `asLanguageModelV4` or the other V2/V3 adapters, so there is nothing to wrap. This includes `asImageModelV4` "should leave image editing capabilities unknown" (issue #2016). Do not open a follow-up issue for them.
- `ai/registry` V2/V3 adaptation tests. The port is V4 only: it has no `ProviderV2`/`ProviderV3` or V2/V3 model types, so `createProviderRegistry` and `customProvider` have nothing to convert. The same holds for `wrapProvider`: its test "should work when the provider is a ProviderV2" stays Partial, because the port wraps a plain V4 provider and asserts no V2-to-V4 adaptation (issue #2264, decided: no V2 types). Not ported: `custom-provider.test.ts` "should convert v2/v3 ... to v4 on demand" (language, embedding, image, transcription, speech, reranking, video, and fallback variants), `provider-registry.test.ts` "should convert v3 video models to v4 on demand" and "ProviderV3 compatibility", and `decision-model.test.ts` "preserves experimental capabilities when adapting a legacy fallback" plus the two partial decision registry tests ("preserves legacy provider extensions and custom separators", "preserves deprecated factories when adapting a v3 provider").
- `generateSpeech` test "should not measure output bytes when no telemetry integration is configured". Upstream counts `byteLength` reads on a `Uint8Array` subclass. A .NET `byte[]` has no observable length getter, and `GeneratedAudio` takes a `byte[]`, so no test can count reads. `GenerateSpeech` builds `GenerateSpeechAudioInfo.ByteLength` only inside the `OnEnd` branch, as upstream does. Decided in [#1754](https://github.com/hardkoded/vercel-ai-sdk-dotnet/issues/1754).
- 29 `provider-utils` tests that test JavaScript runtime behavior or build values .NET cannot hold. The catalog marks them out of scope (`"scopeReason": "rejected-by-types"`, `TESTS_REJECTED_BY_TYPES` in `build/collect-upstream-tests.py`). Decided in [#2187](https://github.com/hardkoded/vercel-ai-sdk-dotnet/issues/2187). Do not open a follow-up issue for them.
  - `convert-async-iterator-to-readable-stream.test.ts` (4) and `create-null-language-model-usage.test.ts` (2): the port has no `convertAsyncIteratorToReadableStream` or `createNullLanguageModelUsage`.
  - `convert-inline-file-data-to-uint8-array.test.ts`: cross-realm `Uint8Array`, `ArrayBuffer`, cross-realm `ArrayBuffer`, and stream inputs (4). `cross-realm-file-data.node.test.ts` (2).
  - `is-abort-error.test.ts` "DOMException is not a constructor"; `handle-fetch-error.test.ts` "cyclic error causes" (a .NET `InnerException` chain cannot be cyclic).
  - `read-response-with-size-limit.test.ts` "should read a $name correctly" and "compact chunks instead of oversized backing buffers" (`Uint8Array` offsets and backing buffers).
  - `parse-json.test.ts` three `rawValue` cases after a schema transform; `connect-to-websocket.test.ts` "request ArrayBuffer frames" (`binaryType`); `transcription-stream-envelope.test.ts` "cross-realm Error payloads" and "parts carrying %s (envelope rule 4)" (bigint and cyclic payloads).
  - `uint8-utils.node.test.ts` (2) and `response-handler.node.test.ts` (3) heap regressions; `create-text-output-capture.test.ts` "does not keep a large source alive"; `detect-media-type.test.ts` "inherited property name".
- `ai/ui` `convert-file-list-to-file-ui-parts.test.ts` "should throw UnsupportedFunctionalityError when FileList is unavailable". `convertFileListToFileUIParts` reads a browser `FileList` with `FileReader`. .NET has no `FileList`, and a typed port would have to take `object`, which the repo rules forbid. The catalog marks the test out of scope (`"scopeReason": "browser-only"`). Decided in [#2086](https://github.com/hardkoded/vercel-ai-sdk-dotnet/issues/2086).
- `is-url-supported.test.ts` "does not depend on or mutate caller-owned lastIndex" and "restores caller-owned state when evaluation throws". They check `RegExp.lastIndex` and a monkey-patched `exec`. A .NET `Regex` is immutable and has no `lastIndex`, so `IsUrlSupported` has no state to leave alone or restore. Not ported; the other stateful-regexp tests stay linked as Partial.
- `mcp-events-adapter-creation.test.ts` JS-only validation tests: "rejects bound operations with createAdapter=%s before transport startup", "requires a callable %s operation", and "rejects $name results without an unhandled rejection". They check that `createAdapter` is a function, that each operation is callable, and that the result is not a Promise or thenable. The typed `IMcpEventAdapter` and `IMcpEventOperations` interfaces make each of those inputs impossible to write in C#, so the port adds no runtime check. The null-result case stays covered by "rejects an invalid operations result (%j) before starting the transport". Decided in [#2153](https://github.com/hardkoded/vercel-ai-sdk-dotnet/issues/2153). Do not open a follow-up issue for it.
- `google-vertex` default-instance and edge tests. .NET has no default module-level provider instance, and the port has no `googleCredentials` option on the edge providers. Not ported: `google-vertex-xai-provider-node.test.ts` "should export default googleVertexXai instance", `google-vertex-maas-provider-node.test.ts` "should export default googleVertexMaas instance", and `google-vertex-xai-provider-edge.test.ts` "should pass googleCredentials to generateAuthToken" and "should export default googleVertexXai instance". The Node providers take `GoogleAuthOptions` through `GoogleVertexNode.CreateGoogleVertexAnthropic`, `CreateGoogleVertexMaas` and `CreateGoogleVertexXai` (#2138). Decided in [#1932](https://github.com/hardkoded/vercel-ai-sdk-dotnet/issues/1932).
- `google-vertex` partner node tests for JS-only wiring. Decided in [#2315](https://github.com/hardkoded/vercel-ai-sdk-dotnet/issues/2315). Do not open a follow-up issue for them.
  - Anthropic `google-vertex-anthropic-provider-node.test.ts` "accepts a generateAuthToken that returns null (matches default signature)" is ported Partial: `GoogleVertexAnthropicOptions.GenerateAuthToken` returns `Task<string?>` like upstream, but a null token throws `InvalidOperationException` instead of sending `Bearer null` when no explicit Authorization header is set (an explicit Authorization header still wins, as before) — the same decision as the Application Default Credentials default documented in `docs/articles/providers.md`.
  - MaaS `google-vertex-maas-provider-node.test.ts` "should handle async custom headers": JS headers may be a Promise or an async function. `GoogleVertexPartnerOptions.Headers` is a synchronous dictionary, like every .NET provider's headers, so there is no async-headers shape to test. Synchronous merging is covered by "should merge custom headers with auth header".
  - MaaS "should set headers to undefined in base provider call": a mock assertion on JS factory wiring. The port applies the partner headers in `GoogleVertexAuthHandler` and passes none to the inner OpenAI-compatible provider, so the observable behavior (headers sent once, with auth) is covered by the merge tests; there is no mock-factory surface to assert on.
  - MaaS "should not send credentials or custom headers to other origins": asserts on the JS `provider.fetch` wrapper, which has no .NET counterpart (the port has no public fetch wrapper). Off-origin credential isolation is implemented in the image download transport and covered (Partial) by the port of `google-vertex-maas-provider-node-download.test.ts` ("downloads images and redirect hops through the %s fetch without credentials").
  - Default instances: decided in the `google-vertex` default-instance bullet above (#1932). The Anthropic node module's `googleVertexAnthropic` default export is likewise not ported; upstream has no node test for it.
- `@ai-sdk/react` `MCPAppRenderer` (the React component that renders MCP app iframes). The port has no React component model. Tracked in [#2334](https://github.com/hardkoded/vercel-ai-sdk-dotnet/issues/2334).
- `convert-to-anthropic-prompt.test.ts` "custom media conversion" > "converts the original file part and preserves %s cache control" stays partial. Upstream asserts `expect(part).toBe(file)`. The port converts the prompt to SDK message JSON once and gives the `AnthropicMediaPartConverter` hook a `JsonElement`. A `JsonElement` is a value with no identity, so the test checks the part's content instead. Passing the typed `FileContentPart` would need the Anthropic request path to keep typed prompts, which the shared JSON pipeline (also used by MiniMax) does not do.
- `parse-tool-call.test.ts` stays partial for three tests, because the port has no Zod and no Node runtime. Decided in [#2000](https://github.com/hardkoded/vercel-ai-sdk-dotnet/issues/2000). Do not open a follow-up issue for them.
  - "should throw InvalidToolInputError when args are invalid": upstream asserts the Zod issue list text. The port validates with a JSON Schema validator, so the message names the failing property but has no Zod text.
  - "should re-throw error if tool call repair returns null": upstream asserts the `AI_JSONParseError:` prefix and the Node `SyntaxError: Unexpected token 'i', ...` text. The port reports the .NET parser message.
  - "should reject when aborted during repaired input validation": upstream cancels inside an async Zod `superRefine`. The JSON Schema validator is synchronous, so the port cancels inside the async `RefineToolInput` hook.
- `google-files.test.ts` "should send ArrayBuffer-backed data and let fetch derive its content length" and "should preserve ArrayBuffer-backed upload data" stay partial. Decided in [#2301](https://github.com/hardkoded/vercel-ai-sdk-dotnet/issues/2301). The first copies a `SharedArrayBuffer`-backed `Uint8Array` into an `ArrayBuffer`-backed one, and .NET has no shared-buffer type. The second checks with `toBe` that the offset view reaches `fetch` by identity. The port sends the bytes as `HttpContent`, so identity of the caller's buffer is not observable, and accepting `ReadOnlyMemory<byte>` in `UploadData` would not make it so. The tests check the sent bytes, method and headers. Do not open a follow-up issue for them.
- Alibaba video tier-case tests stay Partial for the JS-only inputs of "should leave the non-tier I2V resolution %s as before" and "should still warn on and drop the non-tier %s resolution %s". Decided in [#2318](https://github.com/hardkoded/vercel-ai-sdk-dotnet/issues/2318). Do not open a follow-up issue for them. `VideoModelCall.Resolution` is `string?`, so the numeric `720` case runs as `"720"`. Upstream's tier map is a plain object, so `constructor`, `toString` and `__proto__` find inherited members there. A C# dictionary has no inheritance, so the port sends them as the literal string on I2V, and the wan2.7/wan3 warning path matches.
- `clone-model-message.test.ts`: only "clones Uint8Array and ArrayBuffer instances" is ported. `StepResponse.Messages` copies the `byte[]` of assistant file and reasoning-file parts (`CloneModelMessage.CloneModelMessages`). The rest map to nothing in .NET, because messages are immutable and hold no `URL`, `Date`, `__proto__` keys, cross-realm views, or free-form objects. "preserves a reference to the outer message array" needs a message that holds its own outer array, and no .NET message type can. Decided in [#2006](https://github.com/hardkoded/vercel-ai-sdk-dotnet/issues/2006).
- The three `toolChoice: none` tests of `@ai-sdk/workflow` (upstream vercel/ai 0a5d0e7): `do-generate-step.test.ts` "rejects tool calls with tool choice none without repairing them", `do-stream-step.test.ts` "withholds tool calls with tool choice none", and `workflow-agent.test.ts` "should allow stream options to override constructor toolChoice". The port does not ship `@ai-sdk/workflow` (`WorkflowAgent`, `doGenerateStep`, `doStreamStep`), as the `workflow*` entry above says, so there is nothing to run them against. The core `ToolChoice.None` behavior is ported in #749 and #741. Decided in [#1824](https://github.com/hardkoded/vercel-ai-sdk-dotnet/issues/1824). Do not open a follow-up issue for them.
- `docs/articles/models/*.md` has no generator. Upstream writes its provider pages by hand, so the port's pages are hand-written too, with MarkdownSnippets examples. The old `build/generate-model-pages.py` and `build/gateway-model-slugs.json` were removed because rerunning the script deleted about 1,700 lines of hand-written content (issue #2642). Edit the pages directly.

## UI message stream

`ToUIMessageStreamResult` emits `text/event-stream` with header `x-vercel-ai-ui-message-stream: v1` and these chunks: `start`, `start-step`, `text-start`, `text-delta`, `text-end`, `reasoning-start`, `reasoning-delta`, `reasoning-end`, `tool-input-start`, `tool-input-delta`, `tool-input-available`, `tool-input-error`, `tool-approval-request`, `tool-output-available`, `tool-output-error`, `source-url`, `finish-step`, `finish`, `abort`, `error`, and `data: [DONE]`. The `text-end` chunk carries `citations` when the step's text has them.

Optional `keepAliveMs` writes `: stream-open` before the start event and `: keep-alive` while the next part is still pending. Null sends no comment lines.

Not emitted yet, because the core stream does not surface them:

- `message-metadata`
- custom `data-*` parts
- `source-document`
- `file` (generated files are not a `StreamTextResult` part)

## Provider notes

- Gateway language, embedding, image, transcription, and video calls use `https://ai-gateway.vercel.sh/v4/ai`, the V4 specification headers, `ai-gateway-protocol-version: 0.0.1`, and `ai-gateway-auth-method` (`api-key`, or `oidc` when no key is set). They are not only the OpenAI-compatible `/v1/chat/completions` route.
- The Gateway model id lists (`GatewayModelId`, `GatewayDecisionModelId`, `GatewayExtractionModelId`, and the other `Gateway*ModelId` classes in `src/Vercel.AI/Gateway/Gateway*ModelSettings.cs`) are generated from `https://ai-gateway.vercel.sh/v1/models` by `dotnet run --project scripts/Vercel.AI.Gateway.Scripts` from the repo root (upstream `packages/gateway/scripts/generate-model-settings.ts`). Upstream emits TypeScript string unions; the port emits one `const string` per id, and Gateway models still accept any string.
- OpenResponses defaults to `https://ai-gateway.vercel.sh/v1/responses`.
- Azure OpenAI uses the `/openai/v1` URLs with API version `v1` and the `api-key` header. `UseDeploymentBasedUrls` switches to the deployments URLs.
- Amazon Bedrock uses the Converse API and Signature Version 4. Streaming calls `/converse-stream` and decodes the AWS event stream.
- Amazon Bedrock Anthropic and Mantle delegate to the Anthropic Messages and OpenAI models. The Mantle Responses model does not turn off `supportsWebSearchSourcesInclude`, and the Bedrock Anthropic provider has no `credentialProvider` or `tools` member.
- OpenAI Realtime WebSocket headers are implemented on `net10.0`. `netstandard2.0` throws `PlatformNotSupportedException`.
- MiniMax uses the Anthropic-compatible `/anthropic/v1` base through the shared Anthropic adapter, as the JavaScript package does. The MiniMax video provider factories (`Video`, `VideoModel`, `VideoBaseUrl`) and `MiniMaxVideoModelOptions` are ported; `MiniMaxVideoModel` builds requests, starts, reads status (with redirect validation), polls, and maps MiniMax errors. Upstream's `AISDKError` names (`MINIMAX_VIDEO_GENERATION_FAILED`, `_CANCELLED`, `_EXPIRED`, `_TIMEOUT`, `_ERROR`) are the `Name` of an internal `MiniMaxVideoGenerationException`, which derives from `AiSdkException`; the public API has no `Name`. The model catalog entry `getMiniMaxVideoModelEntry` is internal (`MiniMaxModelCatalog`). The image provider factories (`Image`, `ImageModel`, `ImageBaseUrl`), `MiniMaxImageModel`, and `MiniMaxImageModelOptions` are ported. The upstream model catalog entry for image models (`getMiniMaxImageModelEntry`, `miniMaxProviderOptions.image`) has no .NET counterpart. The typed `MiniMaxLanguageModelOptions`, `MiniMaxCacheControlOptions`, `MiniMaxImagePartOptions`, and `MiniMaxVideoPartOptions` types are not ported either; pass the options as JSON under `minimax`.
- Media providers speak that provider’s public HTTP API for one modality. Their inherited chat method is the OpenAI-compatible client and is not the supported entry point.
- Perplexity language generation uses the Agent API at `{base}/v1/agent`. Embeddings stay on the OpenAI-compatible embeddings route. Legacy Sonar model ids are not aliased. Sonar PDF input, video input, and image or video results have no Agent API equivalent.
