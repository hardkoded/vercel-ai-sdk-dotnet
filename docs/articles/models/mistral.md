# Mistral

`MistralProvider` in the `Vercel.AI.Mistral` namespace creates the Mistral models that this port implements. The API reference lists every option: [MistralProvider](/api/Vercel.AI.Mistral/MistralProvider/).

Browse the upstream catalog of Mistral models and their pricing on the [Vercel AI Gateway models page](https://vercel.com/ai-gateway/models).

## Models

| Kind | Factory method | Model ids in this port's tests and docs |
| --- | --- | --- |
| Language | `LanguageModel` | `mistral-small-latest` |
| Embedding | `EmbeddingModel` | [`mistral-embed`](https://vercel.com/ai-gateway/models/mistral-embed), [`codestral-embed`](https://vercel.com/ai-gateway/models/codestral-embed) |

A model id in the table is one that the tests or docs use. It is not the complete list of ids the provider accepts. Pass any id that the provider documents. An id that links to the Vercel AI Gateway catalog has a Gateway slug listed there.

## Example

Language model:

<!-- snippet: models-mistral-1 -->
<a id='snippet-models-mistral-1'></a>
```cs
var model = MistralProvider.Create().LanguageModel("mistral-small-latest");
var result = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = model,
        Prompt = "Invent a new holiday and describe its traditions.",
    }
);

Console.WriteLine(result.Text);
```
<sup><a href='/examples/ProviderDocs/MistralDocs.cs#L18-L29' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-mistral-1' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

See the [Providers](providers.md) guide for authentication and provider options.

## Model capabilities

Use `MistralModelCapabilitiesLookup.Get(modelId)` from `Vercel.AI.Mistral` to look up a model's declared capabilities and provider options, grouped by endpoint. It makes no API request and needs no configuration. It returns `null` for a model id the catalog does not list.

<!-- model-capabilities:mistral-language:start -->

| Model                     | Image Input                                                                                      | Tool Usage |
| ------------------------- | ------------------------------------------------------------------------------------------------ | ---------- |
| `labs-leanstral-1-5`      | ✅                                                                                                | ✅          |
| `magistral-medium-latest` | ✅                                                                                                | ✅          |
| `magistral-small-latest`  | Conditional: Image requests were accepted, but visual recognition was not verified by the audit. | ✅          |
| `ministral-14b-latest`    | ✅                                                                                                | ✅          |
| `ministral-8b-latest`     | ✅                                                                                                | ✅          |
| `mistral-5-flash`         | ✅                                                                                                | ✅          |
| `mistral-5-nano`          | ✅                                                                                                | ✅          |
| `mistral-large-latest`    | ✅                                                                                                | ✅          |
| `mistral-medium-latest`   | ✅                                                                                                | ✅          |
| `mistral-small-latest`    | Conditional: Image requests were accepted, but visual recognition was not verified by the audit. | ✅          |
| `voxtral-small-latest`    | ❌                                                                                                | ✅          |
| `zai-glm-5-2`             | ❌                                                                                                | ✅          |

<!-- model-capabilities:mistral-language:end -->

```csharp
using Vercel.AI.Mistral;

var model = MistralModelCapabilitiesLookup.Get("mistral-large-latest");
Console.WriteLine(model?.Availability.Status);
foreach (var (endpoint, metadata) in model?.Endpoints ?? [])
{
    Console.WriteLine($"{endpoint}: {metadata.Operation}");
}
```

A language model has two endpoints, `chat` and `conversation`. They differ in reasoning, tools and some provider options. The result also carries `Availability`, which says whether the model is `active` or `deprecated` and why.

The shared `TranscriptionCapabilities` and `SpeechCapabilities` sections do not carry everything Mistral declares. The transcription section of a Mistral result is a `MistralTranscriptionCapabilities`, which derives from it and adds `LanguageWithTimestamps`, `Timestamps`, `Diarization`, `ContextBias` and `TimestampGranularities`. The speech section is a `MistralSpeechCapabilities`, which adds `SavedVoices`, `ReferenceAudio`, `NonStreaming` and `OutputFormats`. Cast them to read these fields:

```csharp
var model = MistralModelCapabilitiesLookup.Get("voxtral-mini-transcribe-latest");
var transcription = model?.Endpoints["transcription"].Capabilities.Transcription as MistralTranscriptionCapabilities;
Console.WriteLine(transcription?.Diarization.IsSupported);
```

## Transcription models

Voxtral 3 transcription models accept segment timestamps only; the audit rejected word timestamps. `voxtral-mini-latest` accepts both, but its context bias entries must not contain commas or whitespace.

<!-- model-capabilities:mistral-transcription:start -->

| Model                          | Timestamps | Diarization | Context Bias                                                             |
| ------------------------------ | ---------- | ----------- | ------------------------------------------------------------------------ |
| `voxtral-mini-transcribe-3-0`  | ✅          | ✅           | ✅                                                                        |
| `voxtral-small-transcribe-3-0` | ✅          | ✅           | ✅                                                                        |
| `voxtral-mini-latest`          | ✅          | ✅           | Conditional: Context bias entries must not contain commas or whitespace. |

<!-- model-capabilities:mistral-transcription:end -->

## Speech models

`voxtral-mini-tts-2603` rejects the `expressiveness` and `phonemeHints` provider options. `voxtral-mini-tts-3-0` accepts those settings and requires reference audio to be at most 30 seconds long.

<!-- model-capabilities:mistral-speech:start -->

| Model                   | Saved Voices | Reference Audio                                               | Non-Streaming |
| ----------------------- | ------------ | ------------------------------------------------------------- | ------------- |
| `voxtral-mini-tts-3-0`  | ✅            | Conditional: Reference audio must be at most 30 seconds long. | ✅             |
| `voxtral-mini-tts-2603` | ✅            | ✅                                                             | ✅             |

<!-- model-capabilities:mistral-speech:end -->

## Embedding models

<!-- model-capabilities:mistral-embedding:start -->

| Model             | Default Dimensions |
| ----------------- | ------------------ |
| `mistral-embed`   | 1024               |
| `codestral-embed` | 1536               |

<!-- model-capabilities:mistral-embedding:end -->

## Errors

A failed embedding, speech, transcription or realtime session request throws an `ApiException`. Its message is the `message` of the Mistral error response.
