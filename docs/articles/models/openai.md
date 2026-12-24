# OpenAI

`OpenAIProvider` in the `Vercel.AI.OpenAI` namespace creates the OpenAI models that this port implements. The API reference lists every option: [OpenAIProvider](/api/Vercel.AI.OpenAI/OpenAIProvider/).

Browse the upstream catalog of OpenAI models and their pricing on the [Vercel AI Gateway models page](https://vercel.com/ai-gateway/models).

## Models

| Kind | Factory method | Model ids in this port's tests and docs |
| --- | --- | --- |
| Language | `ChatModel`, `LanguageModel`, `ResponsesModel` | `gpt-3.5-turbo`, [`gpt-4o`](https://vercel.com/ai-gateway/models/gpt-4o), [`gpt-5-mini`](https://vercel.com/ai-gateway/models/gpt-5-mini), `gpt-5.6`, [`gpt-5.3-codex`](https://vercel.com/ai-gateway/models/gpt-5.3-codex), [`gpt-5.2`](https://vercel.com/ai-gateway/models/gpt-5.2) |
| Embedding | `EmbeddingModel` | [`text-embedding-3-small`](https://vercel.com/ai-gateway/models/text-embedding-3-small), [`text-embedding-3-large`](https://vercel.com/ai-gateway/models/text-embedding-3-large) |
| Image | `ImageModel` | `gpt-image-99` |
| Decision | `DecisionModel` | [`gpt-6-luna`](https://vercel.com/ai-gateway/models/gpt-6-luna), `future-decisions-model` |

A model id in the table is one that the tests or docs use. It is not the complete list of ids the provider accepts. Pass any id that the provider documents. An id that links to the Vercel AI Gateway catalog has a Gateway slug listed there.

## Example

Language model:

<!-- snippet: models-openai-1 -->
<a id='snippet-models-openai-1'></a>
```cs
var model = OpenAIProvider.Create().ResponsesModel("gpt-3.5-turbo");
var result = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = model,
        Prompt = "Invent a new holiday and describe its traditions.",
    }
);

Console.WriteLine(result.Text);
```
<sup><a href='/examples/ProviderDocs/OpenaiDocs.cs#L18-L29' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-openai-1' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

See the [Providers](providers.md) guide for authentication and provider options.

## Audio understanding

`gpt-6.3-astra` accepts audio in the Responses API (`ResponsesModel`). An `audio/*` user file part becomes an `input_audio` item. Only the exact model id has it: on dated snapshots and other models, the Responses API throws `UnsupportedFunctionalityException` for an audio part (unless the `openai` option `passThroughUnsupportedFiles` is `true`, which sends the file as `input_file`). Chat Completions has its own audio conversion and is not affected by this. `OpenAILanguageModelCapabilities.SupportsAudioUnderstanding` and the `Inputs.Audio` capability of the `responses` endpoint report it.

An audio part is inline bytes or an uploaded Files API reference. The Responses API does not accept a remote audio URL, so the converter rejects a URL part. `GenerateTextAsync` can download a supported HTTPS URL before provider conversion, and the downloaded bytes are then sent as `input_audio`. Inline audio is sent as a base64 `data:` URL. The accepted media types are `audio/wav`, `audio/mpeg`, `audio/mp4`, `audio/webm`, `audio/ogg` and raw `audio/pcm`. The aliases `audio/x-wav`, `audio/wave`, `audio/mp3`, `audio/m4a` and `audio/x-m4a` are normalized, and a bare `audio` media type is detected from the bytes. Any other media type throws `UnsupportedFunctionalityException`.

```csharp
var model = OpenAIProvider.Create().ResponsesModel("gpt-6.3-astra");

// Inline audio, or FileContentPart.FromProviderReference("audio/mpeg", uploaded.ProviderReference) for an uploaded file.
var result = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = model,
        Messages =
        [
            new UserModelMessage(
                new UserContentPart[]
                {
                    new FileContentPart("audio/mpeg", null, await File.ReadAllBytesAsync("galileo.mp3"), null),
                    new TextContentPart("Summarize what the speaker says in this recording."),
                }
            ),
        ],
    }
);
```

Raw PCM (`audio/pcm`) needs the file part option `audioFormat` with an integer `sampleRate` from 8,000 to 48,000 Hz. A container format may carry `audioFormat` too, but its type must match the media type. A missing PCM sample rate, a conflicting format or an out-of-range sample rate is rejected. To cache a recording across follow-up questions, set `PromptCacheOptions` of `OpenAILanguageModelResponsesOptions` to `Mode = OpenAIPromptCacheMode.Explicit` on the request and a `PromptCacheBreakpoint` on the audio part. `OpenAIResponsesFilePartOptions` builds the part options:

```csharp
var audio = new FileContentPart("audio/pcm", null, pcmBytes, null)
{
    ProviderOptions = new OpenAIResponsesFilePartOptions
    {
        AudioFormat = new OpenAIResponsesAudioFormat("audio/pcm", sampleRate: 16000),
        PromptCacheBreakpoint = new OpenAIResponsesPromptCacheBreakpoint(),
    },
};
```

Earlier audio parts are sent again, with their `format` and `prompt_cache_breakpoint`, when you replay the conversation on a later turn. The `GenerateTextOpenAIAudioUnderstanding` example asks a question about a recording and then a follow-up that refers back to it.

## Decision model images

A decision state image part takes the file part provider option `openai.imageDetail` (`low`, `high`, `auto`, or `original`). The value is sent as `detail` on the `input_image` item. Without the option no `detail` is sent.

## Typed provider metadata

`OpenAIResponsesProviderMetadata`, `OpenAIResponsesReasoningProviderMetadata`, `OpenAIResponsesTextProviderMetadata`, `OpenAIResponsesSourceDocumentProviderMetadata`, `OpenAIResponsesToolCallProviderMetadata` and `OpenAIResponsesCompactionProviderMetadata` read the `openai` entry of provider metadata as typed objects. Each has a `From` method that returns `null` when there is no `openai` entry:

```csharp
var toolCall = OpenAIResponsesToolCallProviderMetadata.From(toolCallPart.ToolCall.ProviderMetadata);
var itemId = toolCall?.OpenAI.ItemId;
```

Use the tool-call class on a tool call part (`ItemId`, `Async`, `Namespace` and `Caller`) and the compaction class on an `openai.compaction` custom part (`ItemId` and `EncryptedContent`).

## Structured output schemas

OpenAI structured output does not accept `propertyNames` or regex lookaround in `pattern`, so both are removed before the schema is sent, with a `compatibility` warning. A `propertyNames` without a `type` counts as a string schema. A boolean `propertyNames`, or one with another `type`, is rejected with an `AiSdkException`. A singleton local reference `allOf` (`{ "allOf": [{ "$ref": "#/definitions/person" }] }`, which Zod 4 emits for recursive schemas) becomes a direct `$ref`. At the schema root, the referenced definition is expanded in place, because OpenAI requires an object at the root.

## Model capabilities

Use `OpenAIModelCapabilitiesLookup.Get(modelId)` from `Vercel.AI.OpenAI` to look up a model's capabilities and provider options by endpoint. It makes no API request and needs no configuration. It returns `null` for a model id the catalog does not list.

```csharp
using Vercel.AI.OpenAI;

var model = OpenAIModelCapabilitiesLookup.Get("gpt-5.6");
Console.WriteLine(model?.Endpoints["responses"].Operation);
```

A language model has a `responses` and a `chat` endpoint, as far as the model supports them, and a `decision` endpoint when it can answer decision questions. The `responses` endpoint also carries the description and per-model support of each `providerOptions.openai` option. Image, embedding, transcription, speech translation and speech models have an endpoint of their own, and realtime models have `realtime` or `live`. The two aliases of the dated `gpt-image-2.5` models and `chatgpt-image-latest` resolve to an image endpoint.

The language section of the `responses` and `chat` endpoints is an `OpenAILanguageCapabilities`. It derives from the shared `LanguageCapabilities` and adds `ServiceTiers`, `PromptCache`, `Inputs.Video`, `Tools.WithReasoning`, and, on `responses` only, `Tools.Async`, `Tools.VideoRead` and `ConfigurationUpdates`. Video input is supported on `responses` for the exact id `gpt-6.3-astra` only. See [Video understanding](../tools.md#video-understanding-with-video_read). Cast it to read them:

```csharp
var language = model?.Endpoints["responses"].Capabilities.Language as OpenAILanguageCapabilities;
Console.WriteLine(language?.ServiceTiers.Flex);
```

GPT-5 Pro and GPT-5.4 Pro do not support flex processing. For GPT-5.1, GPT-5.2, GPT-5.4 (including mini and nano), GPT-5.5, and GPT-5.6 models, logprobs require reasoning effort `none`. GPT-5, GPT-5 mini and nano, GPT-5 Pro, GPT-5.2 Pro, and GPT-5.4 Pro do not support logprobs. The Responses model removes `logprobs` and `include: ["message.output_text.logprobs"]` from a request that reasons, and adds an `unsupported` warning (`logprobs is not supported for reasoning models`). Flex processing on a model that rejects it is removed with an `unsupported` warning.

Model ids that Bedrock prefixes with `openai.` and an optional region (`global`, `us`, `eu`, `apac`, `us-gov`, `jp`, `au` or `ca`), such as `global.openai.gpt-5.6-sol`, resolve capabilities like the unprefixed id, so `reasoningEffort` is sent for them. The request still carries the original id.

GPT-5 Pro, GPT-5.2 Pro, and GPT-5.4 Pro use the Responses API only, so their entry has no `chat` endpoint. GPT-5.2 Pro flex processing can be limited by available capacity.

A model can accept only some values of a `providerOptions.openai` option. The support of the `responses` endpoint option names the accepted values:

- `reasoningMode`: GPT-5, GPT-5 mini and nano, GPT-5.1, GPT-5.2, GPT-5.4 (including mini and nano), and GPT-5.5 accept only `standard`. GPT-5.2 Pro and GPT-5.4 Pro accept only `pro`. GPT-5.6 and GPT-6 models accept both.
- `reasoningContext`: GPT-5, GPT-5 mini and nano, GPT-5.1, GPT-5.2, and GPT-5.2 Pro accept only `auto` and `current_turn`.
- `promptCacheRetention`: GPT-5.5 and GPT-5.6 models accept only `24h`. `in_memory` is not supported on them. GPT-5.6 also supports `promptCacheOptions.ttl`. For GPT-6 models, use `promptCacheOptions.ttl`. Chat Completions accepts only `30m` for it; Responses also accepts `12h`.
- `textVerbosity`: GPT-4.1, GPT-4.1 mini and nano, GPT-4o, and GPT-4o mini accept only `medium`.
- `serviceTier`: `ultrafast` is access-controlled and available on `gpt-6-astra`, `gpt-6.1-sol`, `gpt-6.2-astra`, and `gpt-6.2-sol`. `gpt-6.3-astra` supports `fast` and does not support `ultrafast`. `gpt-5.6-sol` does not accept it. GPT-5 Pro does not accept `flex`. GPT-5.4 Pro accepts neither `flex` nor `ultrafast`.

The catalog keeps discontinued model ids for compatibility: GPT-4.1 nano, GPT-5 chat-latest and Codex, GPT-5.1 chat-latest, Codex and Codex mini, GPT-5.2 and GPT-5.3 chat-latest, `gpt-image-1`, `gpt-image-1-mini`, `gpt-image-1.5`, and DALL-E 2 and 3. Their historical capability entries do not say the API still serves them.

`gpt-image-2` accepts the standard size presets and custom dimensions. `gpt-transcribe` reports the audio duration. `gpt-4o-mini-tts` supports speech `instructions`; `tts-1` and `tts-1-hd` do not.

### Language models

<!-- model-capabilities:openai-language:start -->

| Model                 | Image Input | Audio Input                      | Video Input                      | Object Generation | Tool Usage |
| --------------------- | ----------- | -------------------------------- | -------------------------------- | ----------------- | ---------- |
| `gpt-6.3-astra`       | ✅           | Conditional: Responses API only. | Conditional: Responses API only. | ✅                 | ✅          |
| `gpt-6.2-astra`       | ✅           | ❌                                | ❌                                | ✅                 | ✅          |
| `gpt-6.2-sol`         | ✅           | ❌                                | ❌                                | ✅                 | ✅          |
| `gpt-6-astra`         | ✅           | ❌                                | ❌                                | ✅                 | ✅          |
| `gpt-6.1-sol`         | ✅           | ❌                                | ❌                                | ✅                 | ✅          |
| `gpt-6.1-terra`       | ✅           | ❌                                | ❌                                | ✅                 | ✅          |
| `gpt-6-luna`          | ✅           | ❌                                | ❌                                | ✅                 | ✅          |
| `gpt-6-sol`           | ✅           | ❌                                | ❌                                | ✅                 | ✅          |
| `gpt-5.6`             | ✅           | ❌                                | ❌                                | ✅                 | ✅          |
| `gpt-5.6-luna`        | ✅           | ❌                                | ❌                                | ✅                 | ✅          |
| `gpt-5.6-sol`         | ✅           | ❌                                | ❌                                | ✅                 | ✅          |
| `gpt-5.6-terra`       | ✅           | ❌                                | ❌                                | ✅                 | ✅          |
| `gpt-5.5`             | ✅           | ❌                                | ❌                                | ✅                 | ✅          |
| `gpt-5.4-pro`         | ✅           | ❌                                | ❌                                | ✅                 | ✅          |
| `gpt-5.4`             | ✅           | ❌                                | ❌                                | ✅                 | ✅          |
| `gpt-5.4-mini`        | ✅           | ❌                                | ❌                                | ✅                 | ✅          |
| `gpt-5.4-nano`        | ✅           | ❌                                | ❌                                | ✅                 | ✅          |
| `gpt-5.3-chat-latest` | ✅           | ❌                                | ❌                                | ✅                 | ✅          |
| `gpt-5.2-pro`         | ✅           | ❌                                | ❌                                | ✅                 | ✅          |
| `gpt-5.2-chat-latest` | ✅           | ❌                                | ❌                                | ✅                 | ✅          |
| `gpt-5.2`             | ✅           | ❌                                | ❌                                | ✅                 | ✅          |
| `gpt-5.1-codex-mini`  | ✅           | ❌                                | ❌                                | ✅                 | ✅          |
| `gpt-5.1-codex`       | ✅           | ❌                                | ❌                                | ✅                 | ✅          |
| `gpt-5.1-chat-latest` | ✅           | ❌                                | ❌                                | ✅                 | ✅          |
| `gpt-5.1`             | ✅           | ❌                                | ❌                                | ✅                 | ✅          |
| `gpt-5-pro`           | ✅           | ❌                                | ❌                                | ✅                 | ✅          |
| `gpt-5`               | ✅           | ❌                                | ❌                                | ✅                 | ✅          |
| `gpt-5-mini`          | ✅           | ❌                                | ❌                                | ✅                 | ✅          |
| `gpt-5-nano`          | ✅           | ❌                                | ❌                                | ✅                 | ✅          |
| `gpt-5-codex`         | ✅           | ❌                                | ❌                                | ✅                 | ✅          |
| `gpt-5-chat-latest`   | ✅           | ❌                                | ❌                                | ❌                 | ❌          |
| `gpt-4.1`             | ✅           | ❌                                | ❌                                | ✅                 | ✅          |
| `gpt-4.1-mini`        | ✅           | ❌                                | ❌                                | ✅                 | ✅          |
| `gpt-4.1-nano`        | ✅           | ❌                                | ❌                                | ✅                 | ✅          |
| `gpt-4o`              | ✅           | ❌                                | ❌                                | ✅                 | ✅          |
| `gpt-4o-mini`         | ✅           | ❌                                | ❌                                | ✅                 | ✅          |

<!-- model-capabilities:openai-language:end -->

The table above lists popular models. See the [OpenAI docs](https://platform.openai.com/docs/models) for a full list of available models. You can also pass any available provider model ID as a string.

### Request capabilities

Reasoning and sampling support depend on the selected model and request options. Conditional cells describe when a parameter is supported. Every reasoning model lists the reasoning efforts it accepts. "Not declared" means the model does not reason.

<!-- model-capabilities:openai-language-request:start -->

| Model                 | Reasoning | Reasoning Efforts                               | Temperature                                      | Top P                                            |
| --------------------- | --------- | ----------------------------------------------- | ------------------------------------------------ | ------------------------------------------------ |
| `gpt-6.3-astra`       | ✅         | `low`, `medium`, `high`, `xhigh`, `max`         | ❌                                                | ❌                                                |
| `gpt-6.2-astra`       | ✅         | `low`, `medium`, `high`, `xhigh`, `max`         | ❌                                                | ❌                                                |
| `gpt-6.2-sol`         | ✅         | `low`, `medium`, `high`, `xhigh`, `max`         | ❌                                                | ❌                                                |
| `gpt-6-astra`         | ✅         | `low`, `medium`, `high`, `xhigh`, `max`         | ❌                                                | ❌                                                |
| `gpt-6.1-sol`         | ✅         | `low`, `medium`, `high`, `xhigh`, `max`         | ❌                                                | ❌                                                |
| `gpt-6.1-terra`       | ✅         | `none`, `low`, `medium`, `high`, `xhigh`, `max` | Conditional: Only when reasoning effort is none. | Conditional: Only when reasoning effort is none. |
| `gpt-6-luna`          | ✅         | `none`, `low`, `medium`, `high`, `xhigh`, `max` | Conditional: Only when reasoning effort is none. | Conditional: Only when reasoning effort is none. |
| `gpt-6-sol`           | ✅         | `none`, `low`, `medium`, `high`, `xhigh`, `max` | Conditional: Only when reasoning effort is none. | Conditional: Only when reasoning effort is none. |
| `gpt-5.6`             | ✅         | `none`, `low`, `medium`, `high`, `xhigh`, `max` | Conditional: Only when reasoning effort is none. | Conditional: Only when reasoning effort is none. |
| `gpt-5.6-luna`        | ✅         | `none`, `low`, `medium`, `high`, `xhigh`, `max` | Conditional: Only when reasoning effort is none. | Conditional: Only when reasoning effort is none. |
| `gpt-5.6-sol`         | ✅         | `none`, `low`, `medium`, `high`, `xhigh`, `max` | Conditional: Only when reasoning effort is none. | Conditional: Only when reasoning effort is none. |
| `gpt-5.6-terra`       | ✅         | `none`, `low`, `medium`, `high`, `xhigh`, `max` | Conditional: Only when reasoning effort is none. | Conditional: Only when reasoning effort is none. |
| `gpt-5.5`             | ✅         | `none`, `low`, `medium`, `high`, `xhigh`        | Conditional: Only when reasoning effort is none. | Conditional: Only when reasoning effort is none. |
| `gpt-5.4-pro`         | ✅         | `medium`, `high`, `xhigh`                       | ❌                                                | ❌                                                |
| `gpt-5.4`             | ✅         | `none`, `low`, `medium`, `high`, `xhigh`        | Conditional: Only when reasoning effort is none. | Conditional: Only when reasoning effort is none. |
| `gpt-5.4-mini`        | ✅         | `none`, `low`, `medium`, `high`, `xhigh`        | Conditional: Only when reasoning effort is none. | Conditional: Only when reasoning effort is none. |
| `gpt-5.4-nano`        | ✅         | `none`, `low`, `medium`, `high`, `xhigh`        | Conditional: Only when reasoning effort is none. | Conditional: Only when reasoning effort is none. |
| `gpt-5.3-chat-latest` | ✅         | `medium`                                        | ❌                                                | ❌                                                |
| `gpt-5.2-pro`         | ✅         | `medium`, `high`, `xhigh`                       | ❌                                                | ❌                                                |
| `gpt-5.2-chat-latest` | ✅         | `medium`                                        | ❌                                                | ❌                                                |
| `gpt-5.2`             | ✅         | `none`, `low`, `medium`, `high`, `xhigh`        | Conditional: Only when reasoning effort is none. | Conditional: Only when reasoning effort is none. |
| `gpt-5.1-codex-mini`  | ✅         | `none`, `low`, `medium`, `high`                 | Conditional: Only when reasoning effort is none. | Conditional: Only when reasoning effort is none. |
| `gpt-5.1-codex`       | ✅         | `none`, `low`, `medium`, `high`                 | Conditional: Only when reasoning effort is none. | Conditional: Only when reasoning effort is none. |
| `gpt-5.1-chat-latest` | ✅         | `medium`                                        | ❌                                                | ❌                                                |
| `gpt-5.1`             | ✅         | `none`, `low`, `medium`, `high`                 | Conditional: Only when reasoning effort is none. | Conditional: Only when reasoning effort is none. |
| `gpt-5-pro`           | ✅         | `high`                                          | ❌                                                | ❌                                                |
| `gpt-5`               | ✅         | `minimal`, `low`, `medium`, `high`              | ❌                                                | ❌                                                |
| `gpt-5-mini`          | ✅         | `minimal`, `low`, `medium`, `high`              | ❌                                                | ❌                                                |
| `gpt-5-nano`          | ✅         | `minimal`, `low`, `medium`, `high`              | ❌                                                | ❌                                                |
| `gpt-5-codex`         | ✅         | `low`, `medium`, `high`                         | ❌                                                | ❌                                                |
| `gpt-5-chat-latest`   | ❌         | Not declared                                    | ✅                                                | ✅                                                |
| `gpt-4.1`             | ❌         | Not declared                                    | ✅                                                | ✅                                                |
| `gpt-4.1-mini`        | ❌         | Not declared                                    | ✅                                                | ✅                                                |
| `gpt-4.1-nano`        | ❌         | Not declared                                    | ✅                                                | ✅                                                |
| `gpt-4o`              | ❌         | Not declared                                    | ✅                                                | ✅                                                |
| `gpt-4o-mini`         | ❌         | Not declared                                    | ✅                                                | ✅                                                |

<!-- model-capabilities:openai-language-request:end -->

### Realtime models

<!-- model-capabilities:openai-realtime:start -->

| Model          | Conversation | Transports        |
| -------------- | ------------ | ----------------- |
| `gpt-live-1`   | continuous   | websocket, webrtc |
| `gpt-live-1.1` | continuous   | websocket, webrtc |
| `gpt-live-1.2` | continuous   | websocket, webrtc |
| `gpt-realtime` | turn-based   | websocket         |

<!-- model-capabilities:openai-realtime:end -->

### Embedding models

<!-- model-capabilities:openai-embedding:start -->

| Model                    | Default Dimensions | Custom Dimensions |
| ------------------------ | ------------------ | ----------------- |
| `text-embedding-3-large` | 3072               | ✅                 |
| `text-embedding-3-small` | 1536               | ✅                 |
| `text-embedding-ada-002` | 1536               | ❌                 |

<!-- model-capabilities:openai-embedding:end -->

### Image models

<!-- model-capabilities:openai-image:start -->

| Model                    | Generation Formats        | Complexity | Sizes                                  |
| ------------------------ | ------------------------- | ---------- | -------------------------------------- |
| `gpt-image-2.6-flare`    | png, jpeg, webp, gif, svg | ✅          | Standard presets and custom dimensions |
| `gpt-image-2.6-sunburst` | png, jpeg, webp, gif, svg | ✅          | Standard presets and custom dimensions |
| `gpt-image-2.5-flare`    | png, jpeg, webp           | ❌          | Standard presets and custom dimensions |
| `gpt-image-2.5-sunburst` | png, jpeg, webp           | ❌          | Standard presets and custom dimensions |
| `gpt-image-2`            | png, jpeg, webp           | ❌          | Standard presets and custom dimensions |
| `gpt-image-1.5`          | png, jpeg, webp           | ❌          | 1024x1024, 1536x1024, 1024x1536        |
| `gpt-image-1-mini`       | png, jpeg, webp           | ❌          | 1024x1024, 1536x1024, 1024x1536        |
| `gpt-image-1`            | png, jpeg, webp           | ❌          | 1024x1024, 1536x1024, 1024x1536        |
| `dall-e-3`               | png                       | ❌          | 1024x1024, 1792x1024, 1024x1792        |
| `dall-e-2`               | png                       | ❌          | 256x256, 512x512, 1024x1024            |

<!-- model-capabilities:openai-image:end -->

### Transcription models

<!-- model-capabilities:openai-transcription:start -->

| Model                       | Transcription | Streaming | Duration | Segments | Language |
| --------------------------- | ------------- | --------- | -------- | -------- | -------- |
| `whisper-1`                 | ✅             | ✅         | ✅        | ✅        | ✅        |
| `gpt-4o-mini-transcribe`    | ✅             | ✅         | ❌        | ❌        | ❌        |
| `gpt-4o-transcribe`         | ✅             | ✅         | ❌        | ❌        | ❌        |
| `gpt-4o-transcribe-diarize` | ✅             | ❌         | ✅        | ✅        | ❌        |
| `gpt-transcribe`            | ✅             | ✅         | ✅        | ❌        | ✅        |
| `gpt-live-transcribe`       | ❌             | ✅         | ❌        | ❌        | ❌        |
| `gpt-realtime-whisper`      | ❌             | ✅         | ❌        | ❌        | ❌        |

<!-- model-capabilities:openai-transcription:end -->

### Speech translation models

<!-- model-capabilities:openai-speech-translation:start -->

| Model                    | Translated Audio | Translated Text | Source Transcript |
| ------------------------ | ---------------- | --------------- | ----------------- |
| `gpt-realtime-translate` | ✅                | ✅               | ✅                 |

<!-- model-capabilities:openai-speech-translation:end -->

### Speech models

<!-- model-capabilities:openai-speech:start -->

| Model             | Instructions |
| ----------------- | ------------ |
| `tts-1`           | ❌            |
| `tts-1-hd`        | ❌            |
| `gpt-4o-mini-tts` | ✅            |

<!-- model-capabilities:openai-speech:end -->

## Typed image options

`OpenAIImageModelOptions` builds the `openai` image options with validation (`Quality`, `Background`, `OutputFormat`, `Svg`, `Complexity`, `OutputCompression`, `User`, `SafetyIdentifier`). `OpenAIImageModelGenerationOptions` adds `Style`, `FrameCount`, `FrameDurationMs` and `Moderation`, and `OpenAIImageModelEditOptions` adds `InputFidelity`, `Markup` and `Moderation`. Pass `options.ToProviderOptions()` as the request provider options. It throws `InvalidArgumentException` for a value OpenAI does not accept.

## Typed transcription and speech options

Assign an `OpenAITranscriptionModelOptions` to the `ProviderOptions` of a transcription call as it is: `Include`, `Language`, `Languages`, `Keywords`, `Prompt`, `Temperature`, `TimestampGranularities`, `ResponseFormat`, `ChunkingStrategy` (an `OpenAIChunkingStrategy`, `Auto` or `ServerVad`) and `Streaming` (an `OpenAIStreamingTranscriptionOptions` with `Delay` and `Include`, for `gpt-live-transcribe`). An `OpenAISpeechModelOptions` carries the speech `Instructions` and `Speed`. Both throw `InvalidArgumentException` for a value OpenAI does not accept.

## Typed language model options

Assign the typed options to `ProviderOptions` as they are. They throw `InvalidArgumentException` for a value OpenAI does not accept.

- `OpenAILanguageModelResponsesOptions` sets the Responses options: `Conversation`, `Include` (`OpenAIResponsesInclude`), `IncludeWebSearchSources`, `Instructions`, `Logprobs` and `TopLogprobs`, `MaxToolCalls`, `Metadata`, `ParallelToolCalls`, `PreviousResponseId`, `PromptCacheKey`, `PromptCacheOptions`, `PromptCacheRetention`, `ReasoningEffort`, `ReasoningEffortUpdate`, `ReasoningMode`, `ReasoningContext`, `ReasoningSummary`, `SafetyIdentifier`, `ServiceTier`, `Store`, `PassThroughUnsupportedFiles`, `StrictJsonSchema`, `TextVerbosity`, `TextFormat`, `Truncation`, `User`, `SystemMessageMode`, `ForceReasoning`, `ContextManagement`, `CompactionTrigger` and `AllowedTools`.
- `OpenAILanguageModelChatOptions` sets the Chat Completions options: `LogitBias`, `Logprobs` and `TopLogprobs`, `ParallelToolCalls`, `User`, `ReasoningEffort`, `MaxCompletionTokens`, `Store`, `Metadata`, `Prediction`, `ServiceTier`, `StrictJsonSchema`, `TextVerbosity`, `PromptCacheKey`, `PromptCacheOptions`, `PromptCacheRetention`, `SafetyIdentifier`, `SystemMessageMode` and `ForceReasoning`.
- `OpenAIPromptCacheBreakpointOptions` marks the end of a reusable prompt prefix on a message or a message part, such as a text part.
- `OpenAIFilesOptions` sets the `Purpose` and `ExpiresAfter` of a file upload.

```cs
var result = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = provider.ResponsesModel("gpt-6.3-astra"),
        Prompt = "Referring back to the same video, what stands out most near the end?",
        ProviderOptions = new OpenAILanguageModelResponsesOptions
        {
            PreviousResponseId = firstTurn.FinalStep.Response.Id,
            PromptCacheKey = "ticket-prefix",
            PromptCacheOptions = new OpenAIPromptCacheOptions
            {
                Mode = OpenAIPromptCacheMode.Explicit,
                Ttl = OpenAIPromptCacheTtl.Minutes30,
            },
        },
    }
);
```

Through the Vercel AI Gateway, the same classes work for `openai/...` models: the options reach OpenAI under the `openai` key.
