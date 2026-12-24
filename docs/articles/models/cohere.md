# Cohere

`CohereProvider` in the `Vercel.AI.Cohere` namespace creates the Cohere models that this port implements. The API reference lists every option: [CohereProvider](/api/Vercel.AI.Cohere/CohereProvider/).

Browse the upstream catalog of Cohere models and their pricing on the [Vercel AI Gateway models page](https://vercel.com/ai-gateway/models).

## Models

| Kind | Factory method | Model ids in this port's tests and docs |
| --- | --- | --- |
| Language | `LanguageModel` | `command-a-plus-05-2026`, `command-r-plus-08-2024`, `command-r-08-2024` |
| Embedding | `EmbeddingModel` | `embed-english-v3.0`, [`embed-v4.0`](https://vercel.com/ai-gateway/models/embed-v4.0) |
| Reranking | `RerankingModel` | `rerank-english-v3.0` |
| Transcription | `TranscriptionModel` | `cohere-transcribe-2.0`, `cohere-transcribe-2.0-nano`, `cohere-transcribe-03-2026`, `cohere-transcribe-arabic-07-2026` |

A model id in the table is one that the tests or docs use. It is not the complete list of ids the provider accepts. Pass any id that the provider documents. An id that links to the Vercel AI Gateway catalog has a Gateway slug listed there.

## Example

Language model:

<!-- snippet: models-cohere-1 -->
<a id='snippet-models-cohere-1'></a>
```cs
var model = CohereProvider.Create().LanguageModel("command-a-plus-05-2026");
var result = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = model,
        Prompt = "Invent a new holiday and describe its traditions.",
    }
);

Console.WriteLine(result.Text);
```
<sup><a href='/examples/ProviderDocs/CohereDocs.cs#L18-L29' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-cohere-1' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

## Reranking relevant spans

Rerank 5 models can return the passages of each document that are most relevant to the query. Set `RelevantSpans` on `CohereRerankingModelOptions` (an empty `CohereRelevantSpansOptions` uses the defaults). The spans come back in `ProviderMetadata`, in the order of the ranking. `CohereRerankingProviderMetadata.From` reads them as typed values. Positions count Unicode code points.

```cs
var model = CohereProvider.Create().RerankingModel("rerank-v5.0-pro");
var result = await model.DoRerankAsync(
    "What is the capital of the United States?",
    documents,
    topN: 3,
    CancellationToken.None,
    providerOptions: new CohereRerankingModelOptions
    {
        RelevantSpans = new CohereRelevantSpansOptions { Threshold = 0.1, MaxSpans = 3 },
    }
);

var metadata = CohereRerankingProviderMetadata.From(result.ProviderMetadata);
foreach (var entry in metadata!.RelevantSpans)
{
    var characters = documents[entry.Index].EnumerateRunes().ToArray();
    foreach (var span in entry.Spans)
    {
        Console.WriteLine($"{span.Score} {string.Concat(characters[span.Start..span.End])}");
    }
}
```

### Reranking model capabilities

<!-- model-capabilities:cohere-reranking:start -->

| Model                      | Text Documents | Object Documents                                                                 | Top N | Relevant Spans |
| -------------------------- | -------------- | -------------------------------------------------------------------------------- | ----- | -------------- |
| `rerank-v5.0-pro`          | ✅              | Conditional: Objects are converted to JSON strings with a compatibility warning. | ✅     | ✅              |
| `rerank-v5.0-fast`         | ✅              | Conditional: Objects are converted to JSON strings with a compatibility warning. | ✅     | ✅              |
| `rerank-v4.0-pro`          | ✅              | Conditional: Objects are converted to JSON strings with a compatibility warning. | ✅     | ❌              |
| `rerank-v4.0-fast`         | ✅              | Conditional: Objects are converted to JSON strings with a compatibility warning. | ✅     | ❌              |
| `rerank-v3.5`              | ✅              | Conditional: Objects are converted to JSON strings with a compatibility warning. | ✅     | ❌              |
| `rerank-english-v3.0`      | ✅              | Conditional: Objects are converted to JSON strings with a compatibility warning. | ✅     | ❌              |
| `rerank-multilingual-v3.0` | ✅              | Conditional: Objects are converted to JSON strings with a compatibility warning. | ✅     | ❌              |

<!-- model-capabilities:cohere-reranking:end -->

## Chat options

Pass the `cohere` provider options to a chat call. `CohereLanguageModelChatOptions` types `SafetyMode` (`CohereSafetyMode`), `CitationMode` (`CohereCitationMode`), `StrictTools`, `Logprobs` and `Priority`, and you assign it to `ProviderOptions` as it is. A parameter is only sent when its option is set.

| Option | Sent as | Values |
| --- | --- | --- |
| `thinking` | `thinking` | `{ "type": "enabled" \| "disabled", "tokenBudget": number }` |
| `safetyMode` | `safety_mode` | `CONTEXTUAL` (the default), `STRICT`, or `OFF`. `OFF` is rejected by most models released since Command R7B. Cohere uses `CONTEXTUAL` whenever tools or documents are sent. |
| `citationOptions` | `citation_options` | `{ "mode": "ENABLED" \| "DISABLED" \| "FAST" \| "ACCURATE" \| "OFF" }`. Which modes a model accepts depends on the model. |
| `strictTools` | `strict_tools` | `true` forces tool calls to follow the tool definitions strictly. Only valid when tools are sent. |
| `logprobs` | `logprobs` | `true` returns the log probabilities, see below. |
| `priority` | `priority` | A number from 0 to 999. Lower numbers are handled earlier when the system is under load. The default is 0. |

An option with a value of the wrong type or outside the listed values throws a `TypeValidationException` before the request is sent. Not every model accepts every option. `CohereModelCapabilitiesLookup.Get(modelId)` reports the support for each option.

```csharp
var result = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = CohereProvider.Create().LanguageModel("command-r-08-2024"),
        Prompt = "Write a vegetarian lasagna recipe for 4 people.",
        ProviderOptions = new CohereLanguageModelChatOptions
        {
            SafetyMode = CohereSafetyMode.Strict,
            Priority = 1,
        },
    }
);
```

### Log probabilities

With `logprobs: true`, the log probabilities are returned in `ProviderMetadata` under `cohere.logprobs`, in Cohere's shape: one `{ text, token_ids, logprobs }` entry per text chunk. For `DoGenerateAsync` this is the `logprobs` array of the response. For `DoStreamAsync` the entries of the `content-delta` events are collected and returned with the finish part. Both include the tokens of reasoning content. Without log probabilities and without billed units there is no provider metadata.

### Billed units

Cohere does not bill the tokens it adds to the prompt itself, so the billed units of a call can be lower than its token usage. They are returned in `ProviderMetadata` under `cohere.billedUnits`, next to the regular token usage. `CohereLanguageModelChatProviderMetadata.From` reads them as a typed `CohereBilledUnits`:

```csharp
var result = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = CohereProvider.Create().LanguageModel("command-a-03-2025"),
        Prompt = "Write a haiku about the ocean.",
    }
);

var billedUnits = CohereLanguageModelChatProviderMetadata.From(result.ProviderMetadata)?.BilledUnits;

Console.WriteLine(result.Usage.InputTokens); // tokens the model processed
Console.WriteLine(billedUnits?.InputTokens); // input tokens Cohere bills
```

`CohereBilledUnits` can contain `InputTokens`, `OutputTokens`, `SearchUnits`, and `Classifications`. Keys that Cohere omits are null. With streaming, the billed units are returned on the finish part.

### Reasoning tokens

Cohere reports the reasoning tokens of a response in `usage.tokens.reasoning_tokens`. They are included in the output tokens. `LanguageModelUsage.ReasoningTokens` holds them and `TextTokens` is the output total minus the reasoning tokens. When Cohere omits the field, `ReasoningTokens` is null and `TextTokens` equals the output total.

## Embedding options

Pass a `CohereEmbeddingModelOptions` to `DoEmbedAsync` to set `InputType` (`CohereInputType`), `Truncate` (`CohereTruncate`), `EmbeddingType` (`CohereEmbeddingType`: `Float`, `Int8`, `Uint8`, `Binary`, or `Ubinary`), `OutputDimension`, and `Content` (`CohereEmbeddingContentPart.FromImageUrl` and `FromText`). `outputDimension` must be 256, 512, 768, 1024, 1536, or 2048. Any other value throws before the request is sent. The embeddings come back in the requested format without conversion.

`inputType` is `search_document`, `search_query` (the default), `classification`, `clustering`, or `image`. Embed v3.0 models require `image` for images. `usage` counts `input_tokens` plus `image_tokens`. Embed v3.0 bills images per image and reports no tokens, so an image-only call reports 0.

### Image embeddings

Embed v3.0 and newer models can embed images. Pass the images with the `content` provider option. It has one entry per value: the parts of an entry are sent after the text of the value at the same index. An entry is `null` for a text-only value, or a non-empty array of `{ "type": "image_url", "image_url": { "url" } }` and `{ "type": "text", "text" }` parts. Use an empty string as the value to embed an image without text. The number of entries must equal the number of values, or the call throws `InvalidArgumentError`. Without `content`, the request sends `texts`. With it, the request sends `inputs`, because Cohere accepts only one of them. `EmbedMany` slices `content` together with the values when it splits a call into requests of 96 values (`TransformProviderOptionsAsync`).

```csharp
var model = CohereProvider.Create().EmbeddingModel("embed-v4.0");
var result = await model.DoEmbedAsync(
    ["A drawing of a cat"],
    new CohereEmbeddingModelOptions
    {
        InputType = CohereInputType.SearchDocument,
        Content =
        [
            [CohereEmbeddingContentPart.FromImageUrl($"data:image/png;base64,{Convert.ToBase64String(image)}")],
        ],
    },
    CancellationToken.None
);
```

Images have to be base64 data URIs in `image/jpeg`, `image/png`, `image/webp`, or `image/gif` format. Cohere rejects other URLs. Embed v3.0 models accept one image per call, without text, and require `inputType: "image"`. Embed v4.0 and newer models accept several images, and text and images in the same input. The port does not enforce these limits: a request that breaks them gets Cohere's error. `CohereEmbeddingCapabilities.ImageInput` and the `content` entry of the model's embedding provider options report this per model.

### Embedding model capabilities

<!-- model-capabilities:cohere-embedding:start -->

| Model                           | Default Dimensions | Supported Dimensions            | Custom Dimensions | Image Input                                                                 |
| ------------------------------- | ------------------ | ------------------------------- | ----------------- | --------------------------------------------------------------------------- |
| `embed-v5.0-pro`                | 2048               | 256, 512, 768, 1024, 1536, 2048 | ✅                 | ✅                                                                           |
| `embed-v5.0-fast`               | 2048               | 256, 512, 768, 1024, 1536, 2048 | ✅                 | ✅                                                                           |
| `embed-v4.0`                    | 1536               | 256, 512, 1024, 1536            | ✅                 | ✅                                                                           |
| `embed-english-v3.0`            | 1024               | 1024                            | ❌                 | Conditional: One image per call, without text, and with inputType: 'image'. |
| `embed-multilingual-v3.0`       | 1024               | 1024                            | ❌                 | Conditional: One image per call, without text, and with inputType: 'image'. |
| `embed-english-light-v3.0`      | 384                | 384                             | ❌                 | Conditional: One image per call, without text, and with inputType: 'image'. |
| `embed-multilingual-light-v3.0` | 384                | 384                             | ❌                 | Conditional: One image per call, without text, and with inputType: 'image'. |

<!-- model-capabilities:cohere-embedding:end -->

## Transcription

`CohereProvider.TranscriptionModel(id)` returns a `CohereTranscriptionModel` for the [Cohere audio transcriptions API](https://docs.cohere.com/reference/create-audio-transcription). It implements `ITranscriptionModel` and `ITranscriptionCaller`, so it works with `Transcribe.TranscribeAsync`. Cohere accepts FLAC, MP3, MPEG, MPGA, OGG, and WAV files of up to 25MB. Any other type gets the API's error. Cohere has no audio URL parameter and no streaming transcription, so the model implements neither `ITranscriptionUrlCaller` nor streaming.

<!-- snippet: transcribe-cohere-basic -->
<a id='snippet-transcribe-cohere-basic'></a>
```cs
var model = (ITranscriptionCaller)
    CohereProvider.Create().TranscriptionModel("cohere-transcribe-2.0");
var result = await Transcribe.TranscribeAsync(
    new TranscribeRequest { Model = model, Audio = await File.ReadAllBytesAsync(audioPath) }
);

Console.WriteLine("Text: " + result.Text);
Console.WriteLine("Duration: " + result.DurationInSeconds);
Console.WriteLine("Language: " + result.Language);
Console.WriteLine("Warnings: " + result.Warnings.Count);
Console.WriteLine("Responses: " + result.Responses.Count);
```
<sup><a href='/examples/TranscribeCohereBasic/Program.cs#L21-L33' title='Snippet source file'>snippet source</a> | <a href='#snippet-transcribe-cohere-basic' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

### Word timestamps

Cohere Transcribe 2 models return the start and end time of each word when `TranscribeRequest.TimestampGranularities` has `"word"`. The words are in `Words`. Cohere does not provide segment timestamps: `Segments` is always empty, and requesting `"segment"` adds an `unsupported` warning. A model without word timestamps adds the same warning when you request `"word"`.

<!-- snippet: transcribe-cohere-word-timestamps -->
<a id='snippet-transcribe-cohere-word-timestamps'></a>
```cs
var model = (ITranscriptionCaller)
    CohereProvider.Create().TranscriptionModel("cohere-transcribe-2.0");
var result = await Transcribe.TranscribeAsync(
    new TranscribeRequest
    {
        Model = model,
        Audio = await File.ReadAllBytesAsync(audioPath),
        TimestampGranularities = new[] { "word" },
    }
);

Console.WriteLine("Text: " + result.Text);
Console.WriteLine("Duration: " + result.DurationInSeconds);
foreach (var word in result.Words ?? [])
{
    Console.WriteLine($"{word.Text}: {word.StartSecond}-{word.EndSecond}");
}

Console.WriteLine("Warnings: " + result.Warnings.Count);
```
<sup><a href='/examples/TranscribeCohereWordTimestamps/Program.cs#L21-L41' title='Snippet source file'>snippet source</a> | <a href='#snippet-transcribe-cohere-word-timestamps' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

### Transcription options

Pass these under `providerOptions.cohere`. `CohereTranscriptionModelOptions` types them (`Language`, `Temperature`, `TranscriptMode` as `CohereTranscriptMode`), and you assign it to `ProviderOptions` as it is. A value of the wrong type or outside its range throws a `TypeValidationException` before the request is sent.

| Option | Sent as | Values |
| --- | --- | --- |
| `language` | `language` | An ISO-639-1 code such as `en`, or `auto` to let the model detect it. Cohere requires a language for every request. Transcribe 2 models and model ids that the catalog does not list default to `auto`. `cohere-transcribe-03-2026` and `cohere-transcribe-arabic-07-2026` do not detect the language: the call throws `InvalidArgumentError` when you omit the option for them. |
| `temperature` | `temperature` | A number from 0 to 1. |
| `transcriptMode` | `transcript_mode` | `verbatim` (the default) keeps the transcript as spoken. `clean` removes disfluencies such as filler words and repetitions. Only Transcribe 2 models support `clean`. |

<!-- snippet: transcribe-cohere-transcript-mode -->
<a id='snippet-transcribe-cohere-transcript-mode'></a>
```cs
var model = (ITranscriptionCaller)
    CohereProvider.Create().TranscriptionModel("cohere-transcribe-2.0-nano");
var result = await Transcribe.TranscribeAsync(
    new TranscribeRequest
    {
        Model = model,
        Audio = await File.ReadAllBytesAsync(audioPath),
        // transcriptMode "clean" removes filler words and repetitions from the transcript.
        // language "en" skips automatic language detection.
        ProviderOptions = new CohereTranscriptionModelOptions
        {
            TranscriptMode = CohereTranscriptMode.Clean,
            Language = "en",
        },
    }
);

Console.WriteLine("Text: " + result.Text);
Console.WriteLine("Duration: " + result.DurationInSeconds);
Console.WriteLine("Language: " + result.Language);
Console.WriteLine("Warnings: " + result.Warnings.Count);
```
<sup><a href='/examples/TranscribeCohereTranscriptMode/Program.cs#L22-L44' title='Snippet source file'>snippet source</a> | <a href='#snippet-transcribe-cohere-transcript-mode' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

Transcribe 2 models always request the `verbose_json` response format, so `DurationInSeconds` is set. The first-generation models reject that format and never get it. For a model id that the catalog does not list, the format is requested only for word timestamps. The `file` part is always the last multipart field, because Cohere rejects form fields after it.

Cohere does not report the language that a model detects. `Language` is `null` unless you request a language code from a Transcribe 2 model, which returns that code. `Segments` is always empty.

### Model capabilities

<!-- model-capabilities:cohere-transcription:start -->

| Model                              | Duration | Word Timestamps | Language Detection | Clean Transcripts |
| ---------------------------------- | -------- | --------------- | ------------------ | ----------------- |
| `cohere-transcribe-2.0`            | ✅        | ✅               | ✅                  | ✅                 |
| `cohere-transcribe-2.0-nano`       | ✅        | ✅               | ✅                  | ✅                 |
| `cohere-transcribe-03-2026`        | ❌        | ❌               | ❌                  | ❌                 |
| `cohere-transcribe-arabic-07-2026` | ❌        | ❌               | ❌                  | ❌                 |

<!-- model-capabilities:cohere-transcription:end -->

`CohereTranscriptionCapabilities` (read from `CohereModelCapabilitiesLookup.Get(modelId).Endpoints["transcription"].Capabilities.Transcription` with a cast) adds `WordTimestamps`, `LanguageDetection`, and `CleanTranscripts` to the shared transcription capabilities.

## Files and images

Image files in a user message are sent inline as `image_url` parts. Set the `cohere` provider option `detail` on the file part to pass `image_url.detail`. Other files are sent as documents that carry only their text and file name, so the model can cite them. A file part that refers to a provider upload is not supported and throws `UnsupportedFunctionalityException`.

Provider-defined tools are not supported. They are skipped and add an `unsupported` warning.

See the [Providers](providers.md) guide for authentication and provider options.

## Model capabilities

Use `CohereModelCapabilitiesLookup.Get(modelId)` from `Vercel.AI.Cohere` to look up a model's declared capabilities and provider options, grouped by endpoint. It makes no API request and needs no configuration. It returns `null` for a model id the catalog does not list.

<!-- model-capabilities:cohere-language:start -->

| Model                         | Image Input | Object Generation | Tool Usage | Tool Streaming |
| ----------------------------- | ----------- | ----------------- | ---------- | -------------- |
| `command-a-plus-05-2026`      | ✅           | ✅                 | ✅          | ✅              |
| `command-a-03-2025`           | ❌           | ✅                 | ✅          | ✅              |
| `command-a-reasoning-08-2025` | ❌           | ✅                 | ✅          | ✅              |
| `command-a-vision-07-2025`    | ✅           | ✅                 | ❌          | ❌              |
| `command-a-translate-08-2025` | ❌           | ✅                 | ✅          | ✅              |
| `command-r7b-12-2024`         | ❌           | ✅                 | ✅          | ✅              |
| `command-r7b-arabic-02-2025`  | ❌           | ✅                 | ✅          | ✅              |
| `command-r-plus-08-2024`      | ❌           | ✅                 | ✅          | ✅              |
| `command-r-08-2024`           | ❌           | ✅                 | ✅          | ✅              |
| `command-nightly`             | ❌           | ✅                 | ✅          | ✅              |
| `north-mini-code-1.0`         | ❌           | ❌                 | ✅          | ✅              |
| `north-small-translate-1.0`   | ❌           | ❌                 | ❌          | ❌              |
| `c4ai-aya-expanse-32b`        | ❌           | ❌                 | ❌          | ❌              |
| `c4ai-aya-vision-32b`         | ✅           | ❌                 | ❌          | ❌              |

<!-- model-capabilities:cohere-language:end -->

```csharp
using Vercel.AI.Cohere;

var model = CohereModelCapabilitiesLookup.Get("command-a-03-2025");
if (model is not null)
{
    foreach (var (endpoint, metadata) in model.Endpoints)
    {
        Console.WriteLine($"{endpoint}: {metadata.Operation}");
    }
}
```
