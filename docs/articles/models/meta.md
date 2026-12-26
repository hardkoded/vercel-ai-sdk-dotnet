# Meta

`MetaProvider` in the `Vercel.AI.Meta` namespace creates the [Meta Model API](https://dev.meta.ai) models that this port implements: the Muse language models, through the [Responses API](https://dev.meta.ai/docs/protocols/responses), Muse Image, through the [images API](https://dev.meta.ai/docs/image-generation), and Muse Video, through the [videos API](https://dev.meta.ai/docs/muse-video). The API reference lists every option: [MetaProvider](/api/Vercel.AI.Meta/MetaProvider/).

## Models

| Kind | Factory method | Model ids in this port's tests and docs |
| --- | --- | --- |
| Language | `LanguageModel`, `Responses` | `muse-spark-1.3`, `muse-spark-1.2`, `muse-wonder-1.0`, `muse-ember-1.1` |
| Image | `Image`, `ImageModel` | `muse-image-1.0` |
| Video | `Video`, `VideoModel` | `muse-video-2.0` |

A model id in the table is one that the tests or docs use. Pass any id that the provider documents. The provider has no embedding models, so `EmbeddingModel` throws `NoSuchModelError`.

## Setup

Create an API key by following the [Meta quickstart](https://dev.meta.ai/docs/quickstart) and set it in the `META_API_KEY` environment variable:

```bash
export META_API_KEY=your_api_key_here
```

Meta's own documentation stores the key in `MODEL_API_KEY`. The provider does not read that variable. Set `META_API_KEY`, or pass the key with `ApiKey`.

`MetaProvider.Create(new OpenAICompatibleOptions { ApiKey = ..., BaseUrl = ..., Headers = ... })` sets the credential (a string, or a `Resolvable<string>` that is resolved before each request), the base URL (default `https://api.meta.ai/v1`) and extra headers. `AddMeta(services)` registers the provider for dependency injection.

`MetaModelCapabilitiesLookup.Get(modelId)` returns the declared capabilities and provider options of a catalog model, grouped by endpoint. It returns `null` for a model that the catalog does not list.

## Language models

Create a Muse model with `LanguageModel` or `Responses`:

<!-- snippet: models-meta-1 -->
<a id='snippet-models-meta-1'></a>
```cs
var result = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = MetaProvider.Create().LanguageModel("muse-spark-1.3"),
        Prompt = "Explain why the sky is blue in two sentences.",
    }
);

Console.WriteLine(result.Text);
```
<sup><a href='/examples/ProviderDocs/MetaDocs.cs#L15-L25' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-meta-1' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

Language models use Meta's Responses API, which is the only Meta endpoint that keeps reasoning across turns. They accept text, image, and PDF input, and support streaming, tool calls, and structured outputs. Images and PDFs can be passed as data or as URLs.

Meta's Responses API follows the Open Responses / OpenAI Responses protocol. The provider is built on the [Open Responses](open-responses.md) model and adapts the requests where Meta differs, as described in the following sections.

### Reasoning

Muse Wonder, Muse Spark, and Muse Ember always reason before they answer. Set the effort with the top-level `Reasoning` option:

<!-- snippet: models-meta-2 -->
<a id='snippet-models-meta-2'></a>
```cs
var result = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = MetaProvider.Create().LanguageModel("muse-spark-1.3"),
        Prompt = "How many prime numbers are there between 100 and 200?",
        Reasoning = "high",
    }
);

Console.WriteLine(result.ReasoningText);
```
<sup><a href='/examples/ProviderDocs/MetaDocs.cs#L30-L41' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-meta-2' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

Meta accepts `minimal`, `low`, `medium`, `high`, `xhigh`, and `max`. When `Reasoning` is omitted, Muse Wonder and Muse Ember use `max`, and Muse Spark uses `high`.

- **none**: Reasoning cannot be turned off, so `none` is sent as `minimal` with a compatibility warning.
- **max**: For models that do not support `max` (`muse-spark-1.2`, `muse-spark-1.2-contributor` and `muse-spark-1.1`), `max` is sent as `xhigh` with a compatibility warning. The [capabilities table](#language-model-capabilities) lists the efforts of each model.

The raw reasoning is never returned. Reasoning text comes from reasoning summaries, which the provider requests with the `detailed` level by default. Meta does not return a summary for every response. Reasoning tokens are included in the output tokens and reported in the reasoning token count. `MaxOutputTokens` limits reasoning and answer tokens together.

To set the effort or the summary level for Meta only, use the provider options. `MetaLanguageModelResponsesOptions.ToProviderOptions()` builds the `meta` entry:

<!-- snippet: models-meta-3 -->
<a id='snippet-models-meta-3'></a>
```cs
var result = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = MetaProvider.Create().LanguageModel("muse-spark-1.3"),
        Prompt = "How many prime numbers are there between 100 and 200?",
        ProviderOptions = new MetaLanguageModelResponsesOptions
        {
            ReasoningEffort = "max",
            ReasoningSummary = "auto",
        },
    }
);

Console.WriteLine(result.Text);
```
<sup><a href='/examples/ProviderDocs/MetaDocs.cs#L46-L61' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-meta-3' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

### Multi-turn conversations

Meta recommends carrying reasoning across turns as encrypted reasoning, without storing responses on its servers. The provider follows that recommendation:

- Requests set `store: false` and ask for the encrypted reasoning.
- The encrypted reasoning is returned in the reasoning parts, under `providerMetadata.meta.reasoningEncryptedContent`.
- When the response messages are sent back on a later turn, the provider returns the reasoning to Meta, so the model keeps its earlier reasoning. This also applies between the steps of a tool-calling loop.

To let Meta manage the history, continue from a stored response with `PreviousResponseId`. The `store` default of the provider only applies without `PreviousResponseId`, so set `Store = true` on the first request.

With `Store = true`, response messages that you send back are replayed in full, not as item references.

Requests with `PreviousResponseId` do not return encrypted reasoning, because Meta does not support the two together. This also applies when `Store` is `false`, which continues from a stored response without storing the new one.

### Message phase

Meta labels assistant text with a `phase`. Text that the model writes before it calls a tool has the phase `commentary`, and text without a phase is a final answer. A model can end its turn early when its earlier narration looks like a final answer, so Meta asks for the phase to be sent back.

The provider returns the phase under `providerMetadata.meta.phase` and sends it back with the response messages. Assistant text that comes before a tool call in the same message is sent as `commentary` when it has no phase, for example when the conversation comes from another provider. To set the phase yourself, set `{"meta":{"phase":"commentary"}}` as the provider options of the text part.

### Typed provider metadata

`MetaResponsesProviderMetadata`, `MetaResponsesReasoningProviderMetadata`, `MetaResponsesTextProviderMetadata` and `MetaResponsesSourceDocumentProviderMetadata` read the `meta` entry of a result's provider metadata as typed objects:

```csharp
var metadata = MetaResponsesProviderMetadata.From(result.ProviderMetadata);
var responseId = metadata?.Meta.ResponseId;
```

Each has a `From` method that returns `null` when the metadata has no `meta` entry. Use `MetaResponsesTextProviderMetadata` on a text part, `MetaResponsesReasoningProviderMetadata` on a reasoning part and `MetaResponsesSourceDocumentProviderMetadata` on a document source.

### Provider options

The following options are available under `providerOptions.meta`. `MetaLanguageModelResponsesOptions` holds them.

- **ReasoningEffort** _string_: The reasoning effort. Takes precedence over the top-level `Reasoning` option. `none` is sent as `minimal`. Other values are sent as given.
- **ReasoningSummary** _string_: The reasoning summary level: `auto`, `concise`, or `detailed`. Defaults to `detailed`. Set `reasoningSummary` to `null` in the raw provider options to request no summary.
- **Store** _bool_: Whether Meta stores the response. Defaults to `false`, unless `PreviousResponseId` is set. See [Multi-turn conversations](#multi-turn-conversations).
- **Include** _IReadOnlyList&lt;string&gt;_: Additional output to include in the response. `reasoning.encrypted_content` returns the encrypted reasoning of stored responses (`Store = true`). Requests with `Store = false` include it automatically. Meta rejects it together with `PreviousResponseId`.
- **PreviousResponseId** _string_: The ID of a stored response to continue from.
- **Instructions** _string_: Developer-level instructions for the request.
- **MaxToolCalls** _int_: The maximum number of built-in tool calls.
- **Metadata** _IReadOnlyDictionary&lt;string, string&gt;_: Metadata to store with the response.
- **ParallelToolCalls** _bool_: Whether the model may call several tools in one turn.
- **PromptCacheKey** _string_: Groups similar requests to improve cache hit rates.
- **PromptCacheRetention** _string_: The prompt cache retention policy: `in_memory` or `24h`.
- **SafetyIdentifier** _string_: A stable identifier for the end user, which helps Meta detect abuse.
- **StrictJsonSchema** _bool_: Whether to use strict JSON schema validation for structured outputs and tools. Defaults to `true`.
- **SystemMessageMode** _string_: The role used for system messages: `system`, `developer`, or `remove`. Defaults to `developer`.

### Web search

The reasoning models can ground their answers in web search results with `MetaTools.WebSearch`:

<!-- snippet: models-meta-4 -->
<a id='snippet-models-meta-4'></a>
```cs
var result = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = MetaProvider.Create().LanguageModel("muse-spark-1.3"),
        Prompt = "What happened in San Francisco last week?",
        Tools =
        [
            MetaTools.WebSearch(
                new MetaWebSearchToolOptions { SearchContextSize = "medium" }
            ),
        ],
    }
);

Console.WriteLine(result.Text);
```
<sup><a href='/examples/ProviderDocs/MetaDocs.cs#L66-L82' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-meta-4' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

`MetaWebSearchToolOptions` sets `SearchContextSize` (`low`, `medium` or `high`) and `UserLocation`, an approximate location (`Country`, `City`, `Region`, `Timezone`). The calls have the input `{}` and an output that reads as `MetaWebSearchOutput`, with the `action` of the model and the retrieved `sources`. Each URL source is also returned as a source part. The provider asks for the sources with `include: ["web_search_call.action.sources"]` and returns the calls to Meta on later turns.

### Safety identifiers

Meta recommends a stable identifier for the end user behind a request, and requires one for some accounts. Requests without an identifier then fail with the message `This request requires an end-user identifier`. Set `SafetyIdentifier` for language models, `safetyIdentifier` for [video models](#video-model-options), and `user` for [image models](#image-model-options).

### Restrictions

- **Image and PDF URLs**: Meta downloads URLs itself and follows the `robots.txt` of their origin. Pass the file data when Meta cannot download a URL.
- **Audio and video input**: Not supported by the provider.

### Moving from the OpenAI provider

Meta models can also be used through the OpenAI provider with a custom base URL. When you move such an application to `MetaProvider`:

- Options under `providerOptions.openai` still apply when `providerOptions.meta` is not set. `forceReasoning` is no longer needed.
- Provider metadata is returned under `providerMetadata.meta`.
- The web search tool is `meta.web_search` (`MetaTools.WebSearch`), with the options that Meta documents. Web search history saved with the OpenAI tool is still replayed.
- Encrypted reasoning that Meta produced and that earlier responses returned under `providerMetadata.openai` is still sent back to Meta. Reasoning from other providers is skipped with a warning.
- The `phase` of assistant text that earlier responses returned under `providerMetadata.openai` is still sent back to Meta.
- Other options of message parts under `providerOptions.openai`, such as item IDs, are not used. Set them under `providerOptions.meta`.

### Language model capabilities

<!-- model-capabilities:meta-language:start -->

| Model                        | Image Input | Object Generation | Tool Usage | Tool Streaming | Reasoning | Reasoning Efforts                      |
| ---------------------------- | ----------- | ----------------- | ---------- | -------------- | --------- | -------------------------------------- |
| `muse-wonder-1.0`            | ✅           | ✅                 | ✅          | ✅              | ✅         | minimal, low, medium, high, xhigh, max |
| `muse-spark-1.3`             | ✅           | ✅                 | ✅          | ✅              | ✅         | minimal, low, medium, high, xhigh, max |
| `muse-spark-1.3-contributor` | ✅           | ✅                 | ✅          | ✅              | ✅         | minimal, low, medium, high, xhigh, max |
| `muse-spark-1.2`             | ✅           | ✅                 | ✅          | ✅              | ✅         | minimal, low, medium, high, xhigh      |
| `muse-spark-1.2-contributor` | ✅           | ✅                 | ✅          | ✅              | ✅         | minimal, low, medium, high, xhigh      |
| `muse-spark-1.1`             | ✅           | ✅                 | ✅          | ✅              | ✅         | minimal, low, medium, high, xhigh      |
| `muse-ember-1.1`             | ✅           | ✅                 | ✅          | ✅              | ✅         | minimal, low, medium, high, xhigh, max |
| `muse-ember-1.0`             | ✅           | ✅                 | ✅          | ✅              | ✅         | minimal, low, medium, high, xhigh, max |

<!-- model-capabilities:meta-language:end -->

## Image models

Create a Muse Image model with `Image` or `ImageModel`:

<!-- snippet: models-meta-5 -->
<a id='snippet-models-meta-5'></a>
```cs
var result = await GenerateImage.GenerateImageAsync(
    new GenerateImageRequest
    {
        Model = MetaProvider.Create().Image("muse-image-1.0"),
        Text = "A watercolor painting of a red fox in a snowy pine forest",
        Size = "1792x1024",
    }
);

await File.WriteAllBytesAsync("fox.webp", result.Image.Data!);
```
<sup><a href='/examples/ProviderDocs/MetaDocs.cs#L87-L98' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-meta-5' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

`Size` sets the aspect ratio of the image. Meta produces the image at its own resolution, so the dimensions of the image can differ from the requested size. The size and file type that Meta generated are returned as `size` and `outputFormat` in `providerMetadata.meta.images`. `AspectRatio` and `Seed` are not supported and add an `unsupported` warning.

### Image editing

Pass input images with the images of the prompt to edit an image or to combine several images. The images go in a JSON body to `/images/edits`. Masks are not supported. A mask is not sent to Meta, and the provider warns that the edit applies to the whole image.

### Image model options

Set the options on `MetaImageModelOptions` and assign it to `ProviderOptions` as it is: `ProviderOptions = new MetaImageModelOptions { OutputFormat = MetaImageOutputFormat.Png }`. It throws `InvalidArgumentException` for a value Meta does not accept.

The following options are available:

- **OutputFormat** _`MetaImageOutputFormat`_ (`Png`, `Jpeg`, `Webp`): The file type of the images. Defaults to `Webp`.
- **ReasoningStrength** _`MetaImageReasoningStrength`_ (`Low`, `High`): How much the model refines the image. `Low` returns after a single pass. Defaults to `High`.
- **ToolEnablement** _`MetaImageToolEnablement`_: Muse Image can look up references and facts before it renders. All tools are available by default. Set a tool to `false` to turn it off:
  - **EnableImageSearch** _bool_: Search the web for visual references.
  - **EnableWebSearch** _bool_: Search the web for facts.
  - **EnableShell** _bool_: Run code to build layouts and charts.
- **Temperature** _double_: The sampling temperature of the planning step, between 0 and 2. It does not change how the image itself is sampled.
- **Moderation** _`MetaImageModeration`_ (`Auto`, `Low`): The moderation level. Only supported by models that enable it.
- **User** _string_: A stable identifier for the end user, which helps Meta detect abuse.

### Image model capabilities

<!-- model-capabilities:meta-image:start -->

| Model            | Sizes                                                                      | Image Editing | Mask Input | Max Images Per Call |
| ---------------- | -------------------------------------------------------------------------- | ------------- | ---------- | ------------------- |
| `muse-image-1.0` | A `WxH` string that sets the aspect ratio. The output resolution is fixed. | ✅             | ❌          | 10                  |

<!-- model-capabilities:meta-image:end -->

## Video models

Create a Muse Video model with `Video` or `VideoModel`:

```cs
var result = await GenerateVideo.GenerateVideoAsync(
    new GenerateVideoRequest
    {
        Model = MetaProvider.Create().Video("muse-video-2.0"),
        Prompt =
            "A paper boat floats down a calm forest stream at sunrise. Static camera, soft water sounds.",
        Duration = 4,
        AspectRatio = "16:9",
        PollIntervalMs = 10_000,
        PollTimeoutMs = 600_000,
    }
);

Console.WriteLine(result.ProviderMetadata.GetProperty("meta"));
```

Muse Video 2 generates MP4 clips with audio at a fixed 24 fps, 4 to 30 seconds long (default 10 seconds), at 720p in `16:9` (default), `9:16`, `4:3`, `3:4`, `1:1`, or `21:9`. Every request needs a prompt. Standard `Resolution` values that match Meta's 720p frame sizes (`1280x720`, `720x1280`, `960x720`, `720x960`, `720x720`, `1680x720`) map to `720p` and the matching ratio. `Seed`, `N > 1` per call, `last_frame` frame images, `Fps` other than `24`, and `GenerateAudio = false` are unsupported and add warnings.

Generation is asynchronous. The model implements `DoStartAsync` and `DoStatusAsync` only. `GenerateVideo` creates a job, polls it until it finishes (Meta recommends polling every 10 to 20 seconds), and downloads the MP4 from `/videos/{video_id}/content` with the credential. Redirects off the API origin are validated and carry no credential or custom header. A `429` or `5xx` on the status poll or the download retries the status check only, so the job is never created twice. Use `StartVideo` and `GetVideoStatus` to poll on your own. Meta keeps completed videos for 30 days.

### References and continuation

Name reference media in the prompt as `@Image1`, `@Video1`, `@Audio1`, and so on. `Image` and a `first_frame` frame image are sent as ordinary reference images ahead of `referenceImages`, so describe their role in the prompt. Pass video or audio input references with a media type. A reference without a media type is sent as an image with a warning. Use `PreviousVideo` to continue from the final frame of an earlier clip, and refer to it as "the previous video":

```cs
var nextShot = await GenerateVideo.GenerateVideoAsync(
    new GenerateVideoRequest
    {
        Model = MetaProvider.Create().Video("muse-video-2.0"),
        Prompt =
            "Continue from the previous video. The paper boat drifts past a mossy stone as a golden leaf lands on the water.",
        Duration = 4,
        ProviderOptions = new MetaVideoModelOptions
        {
            PreviousVideo = MetaVideoReference.FromVideoId("video_abc123"),
        },
    }
);
```

Input videos (`referenceVideos` and `previousVideo`) must be MP4 or MOV at 24 fps, use one of the 720p frame sizes above with no rotation metadata, and be at least 4 seconds long. A request can include at most 30 seconds of input video in total.

### Video model options

Set the options on `MetaVideoModelOptions` and assign it to `ProviderOptions` as it is. Create references with `MetaVideoReference.FromFileId`, `FromImageUrl`, `FromVideoUrl`, `FromVideoId` and `FromAudioUrl`. It throws `InvalidArgumentException` for a value Meta does not accept. The following options are available:

- **ReferenceImages** _list of `MetaVideoReference`_: Up to 20 reference images, from a file id or an image URL.
- **ReferenceVideos** _list of `MetaVideoReference`_: Up to 5 reference videos, from a video URL, a file id or a video id.
- **ReferenceAudios** _list of `MetaVideoReference`_: Up to 5 reference voice or music clips, from an audio URL or a file id.
- **PreviousVideo** _`MetaVideoReference`_: A clip to continue from its final frame, from a video URL, a file id or a video id.
- **Ratio** _`16:9` | `9:16` | `4:3` | `3:4` | `1:1` | `21:9`_: The output aspect ratio. Takes precedence over `AspectRatio`. Defaults to `16:9`.
- **Resolution** _`720p`_: The output resolution tier. Takes precedence over `Resolution`. Defaults to `720p`.
- **SafetyIdentifier** _string_: A stable identifier for the end user, up to 64 characters.

### Video provider metadata and errors

`providerMetadata.meta` (`MetaVideoProviderMetadata`) contains the job `id` (usable as `{ "videoId" }` in `previousVideo` or `referenceVideos`), `seconds`, `size`, `createdAt`, `completedAt`, `referenceVideoCount`, `hasPreviousVideo`, `usage` when Meta returns a valid one, and a `videos` array with one entry per job. `seconds` must be a positive whole number. Anything else throws `InvalidResponseDataException` before the download.

A create request that Meta rejects permanently (for example `400` `content_policy_violation`) throws a non-retryable `ApiException` with Meta's error in `ErrorData`. Like every `ApiException`, a `408`, `409`, `429` or `5xx` stays retryable. A job that ends with `status: failed` throws an error with Meta's `code`, `message`, `retryable` flag, and block reasons. If a job completes but its MP4 cannot be downloaded, `MetaVideoContentDeliveryError` (`Code` is `content_unavailable`) carries the `VideoId` and the job metadata (`VideoMetadata` and `ProviderMetadata`), so a rendered clip is not mistaken for a failed render. It keeps `IsRetryable` of the download failure, so a `429` or `5xx` is still retried as a status check.

### Video model capabilities

<!-- model-capabilities:meta-video:start -->

| Model            | Image Input | First Frame                                                                     | Last Frame | Reference Images | Reference Video | Audio                                                                | Aspect Ratio | Resolution | Duration | FPS                           | Seed |
| ---------------- | ----------- | ------------------------------------------------------------------------------- | ---------- | ---------------- | --------------- | -------------------------------------------------------------------- | ------------ | ---------- | -------- | ----------------------------- | ---- |
| `muse-video-2.0` | ✅           | Conditional: Sent as an ordinary reference image; steer its role in the prompt. | ❌          | ✅                | ✅               | Conditional: Audio is always generated; disabling it is unsupported. | ✅            | ✅          | ✅        | Conditional: Fixed at 24 fps. | ❌    |

<!-- model-capabilities:meta-video:end -->

## Realtime models

`MetaProvider.ExperimentalRealtime(modelId)` creates a `MetaRealtimeModel` for [Muse Realtime Voice](https://dev.meta.ai/docs/muse-realtime-voice). It maps `meta.experimental_realtime()`. Realtime is an experimental feature.

```csharp
var model = MetaProvider.Create().ExperimentalRealtime("muse-realtime-voice-1.0");
```

Meta authenticates a session with your API key inside its first message, and has no short-lived browser tokens. Use a trusted server-owned connection and relay audio to your users' devices from your server. `GetServerWebSocketConfigAsync` returns `wss://api.meta.ai/v1/voice/realtime` with the custom and user-agent headers, never the key. `SerializeClientEventAsync` turns the first `session-update` into the handshake `{ model, authorization: { access_token }, session }`. It throws when `MetaRealtimeModelConfig.RuntimeProbe` reports a browser, so the key cannot reach client code. The `RealtimeMetaBasic` example drives a session.

The session settings are fixed once the session starts. After `session-created`, stream microphone audio with `input-audio-append` (16-bit PCM at 24 kHz). Keep streaming audio for the whole session, including silence between turns: Meta drops a connection that receives nothing for about two minutes. Meta bills a session for as long as the socket is connected, so close it as soon as the conversation ends.

### Session settings

- `Instructions` and `Voice` are sent as given.
- `TurnDetection` with `Type = "server-vad"` and a `SilenceDurationMs` of 200, 400, 600, 800 or 1000 maps to `native_vad`. `Type = "disabled"` or `TurnDetectionDisabled` maps to push-to-talk (`manual_endpointing`): end each turn with `input-audio-commit`.
- Audio is 24 kHz PCM in both directions. Session `Tools`, text-only output, other audio formats, semantic VAD, a threshold, prefix padding and a custom transcription setup throw `UnsupportedFunctionalityException` or `InvalidArgumentException` before the connection opens.

### Turn taking

To hold a reply until you send `response-create`, set `createResponse` to `false`. Send `response-cancel` to stop a reply. When the user talks over a reply, the server stops it and trims it itself, so `input-audio-clear` and `conversation-item-truncate` are not supported. `session-start`, `conversation-item-create` and `response-create` options throw `UnsupportedFunctionalityException`.

### Delegation

The voice model does not call tools. When a request needs a lookup, reasoning or an action, it delegates the work while the conversation continues:

- `delegation: { type: "client" }`: your own agent does the work. On `delegation-created`, send the result with `context-append` and the `DelegationId`, then `response-create`.
- `delegation: { type: "responses" }`: a Muse model does the work through the Responses API. Meta rejects this mode without `safetyIdentifier`. `delegation-created` still arrives, for information only: do not answer it with `context-append`, which Meta rejects in this mode. Each step's result and token usage arrive in the `Raw` payload of a `custom` event with `RawType` `delegation.response.done`. `web_search` is the only supported tool of the delegated model. Use client delegation for your own tools.

Without delegation, the model answers from its own knowledge alone. Use `context-append` without a `DelegationId` to add a developer instruction at any time, for example to have the model speak first.

### Realtime provider options

Set the realtime options under `ProviderOptions["meta"]` of the session config. The [provider option reference](#provider-option-reference) lists them.

### Realtime model capabilities

<!-- model-capabilities:meta-realtime:start -->

| Model                     | Conversation | Transports | Connections      |
| ------------------------- | ------------ | ---------- | ---------------- |
| `muse-realtime-voice-1.0` | turn-based   | websocket  | server-websocket |

<!-- model-capabilities:meta-realtime:end -->

## Provider option reference

<!-- model-capabilities:meta-provider-options:start -->

| Operation | Option                   | Description                                                                                                     |
| --------- | ------------------------ | --------------------------------------------------------------------------------------------------------------- |
| language  | `include`                | Additional output to include, such as encrypted reasoning for stored responses.                                 |
| language  | `instructions`           | Developer-level instructions for the request.                                                                   |
| language  | `maxToolCalls`           | Maximum number of built-in tool calls.                                                                          |
| language  | `metadata`               | Metadata to store with the response.                                                                            |
| language  | `parallelToolCalls`      | Allow multiple tool calls in a single turn.                                                                     |
| language  | `previousResponseId`     | Previous response ID to continue from.                                                                          |
| language  | `promptCacheKey`         | Groups similar requests to improve cache hit rates.                                                             |
| language  | `promptCacheRetention`   | Prompt cache retention policy.                                                                                  |
| language  | `reasoningEffort`        | Reasoning effort. Reasoning cannot be disabled; `none` is sent as `minimal`.                                    |
| language  | `reasoningSummary`       | Reasoning summary level. Defaults to `detailed`.                                                                |
| language  | `safetyIdentifier`       | Stable end-user identifier for abuse detection.                                                                 |
| language  | `store`                  | Store the response for later retrieval. Defaults to `false`.                                                    |
| language  | `strictJsonSchema`       | Use strict JSON schema validation.                                                                              |
| language  | `systemMessageMode`      | Role used for system messages.                                                                                  |
| image     | `outputFormat`           | File type of the generated images.                                                                              |
| image     | `reasoningStrength`      | How much the image generator refines its output.                                                                |
| image     | `moderation`             | Moderation level.                                                                                               |
| image     | `temperature`            | Sampling temperature for the planning step.                                                                     |
| image     | `user`                   | End-user identifier for abuse detection.                                                                        |
| image     | `toolEnablement`         | Tools the image generator may use before it renders.                                                            |
| video     | `referenceImages`        | Up to 20 reference images (`fileId` or `imageUrl`), named `@Image1`, `@Image2`, ... in the prompt.              |
| video     | `referenceVideos`        | Up to 5 reference videos (`videoUrl`, `fileId`, or `videoId`), named `@Video1`, `@Video2`, ... in the prompt.   |
| video     | `referenceAudios`        | Up to 5 reference voice or music clips (`audioUrl` or `fileId`), named `@Audio1`, `@Audio2`, ... in the prompt. |
| video     | `previousVideo`          | A clip to continue from its final frame (`videoUrl`, `fileId`, or `videoId`).                                   |
| video     | `ratio`                  | Output aspect ratio (`16:9`, `9:16`, `4:3`, `3:4`, `1:1`, or `21:9`). Overrides `aspectRatio`.                  |
| video     | `resolution`             | Output resolution tier (`720p`). Overrides `resolution`.                                                        |
| video     | `safetyIdentifier`       | Stable end-user identifier, up to 64 characters, for abuse detection.                                           |
| realtime  | `createResponse`         | Reply as soon as a user turn ends. Set to `false` to wait for `response-create`.                                |
| realtime  | `delegation`             | Who handles delegated work: `client` (your agent) or `responses` (a Muse model, with `web_search`).             |
| realtime  | `delegationInstructions` | What the delegated backend can do.                                                                              |
| realtime  | `maxOutputTokens`        | Maximum tokens in each reply.                                                                                   |
| realtime  | `preseededHistory`       | Earlier turns to start the conversation from.                                                                   |
| realtime  | `safetyIdentifier`       | Stable end-user identifier for abuse detection. Meta rejects `responses` delegation without it.                 |

<!-- model-capabilities:meta-provider-options:end -->

## Workflow serialization

`MetaResponsesLanguageModel`, `MetaImageModel` and `MetaVideoModel` have `Serialize()` and a static `Deserialize(serialized, apiKey, handler)`, mapping upstream's `[WORKFLOW_SERIALIZE]` and `[WORKFLOW_DESERIALIZE]`.

`Serialize()` holds the provider name, the base URL and the resolved request headers (`headers`), including the `Authorization` header with the API key, as upstream does. Treat the serialized model as a secret. A key that resolves asynchronously cannot be serialized, and `Serialize()` throws. `Deserialize` restores the headers and reads the key from `Authorization`. An `apiKey` argument replaces the serialized key. The same applies to all three models. An operation returned by `DoStartAsync` is plain JSON, so it survives the same boundary.
