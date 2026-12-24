# Gladia

`GladiaProvider` in the `Vercel.AI.Gladia` namespace creates the Gladia models that this port implements. The API reference lists every option: [GladiaProvider](/api/Vercel.AI.Gladia/GladiaProvider/).

Browse the upstream catalog of Gladia models and their pricing on the [Vercel AI Gateway models page](https://vercel.com/ai-gateway/models).

## Models

| Kind | Factory method | Model ids in this port's tests and docs |
| --- | --- | --- |
| Transcription | `TranscriptionModel` | `solaria-3` |

A model id in the table is one that the tests or docs use. It is not the complete list of ids the provider accepts. Pass any id that the provider documents.

## Example

Transcription model:

<!-- snippet: models-gladia-1 -->
<a id='snippet-models-gladia-1'></a>
```cs
var model = (GladiaProvider.GladiaTranscriptionModel)
    GladiaProvider.Create().TranscriptionModel("solaria-3");
var result = await model.TranscribeAsync(
    new AudioInput(await File.ReadAllBytesAsync("audio.mp3"), "audio/mpeg", null),
    new GladiaTranscriptionRequest(),
    CancellationToken.None
);

Console.WriteLine(result.Text);
```
<sup><a href='/examples/ProviderDocs/GladiaDocs.cs#L18-L28' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-gladia-1' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

See the [Providers](providers.md) guide for authentication and provider options.

## Model capabilities

Use `GladiaModelCapabilitiesLookup.Get(modelId)` from `Vercel.AI.Gladia` to look up a model's declared capabilities and provider options, grouped by endpoint. It makes no API request and needs no configuration. It returns `null` for a model id the catalog does not list.

```csharp
using Vercel.AI.Gladia;

var model = GladiaModelCapabilitiesLookup.Get("solaria-3");
if (model is not null)
{
    foreach (var (endpoint, metadata) in model.Endpoints)
    {
        Console.WriteLine($"{endpoint}: {metadata.Operation}");
    }
}
```

### Transcription model capabilities

<!-- model-capabilities:gladia-transcription:start -->

| Model       | Transcription | Streaming | Duration | Segments | Language |
| ----------- | ------------- | --------- | -------- | -------- | -------- |
| `solaria-1` | ✅             | ❌         | ✅        | ✅        | ✅        |
| `solaria-3` | ✅             | ❌         | ✅        | ✅        | ✅        |

<!-- model-capabilities:gladia-transcription:end -->

### Provider option catalog

<!-- model-capabilities:gladia-provider-options:start -->

| Operation     | Option                           | Description                                                                                        |
| ------------- | -------------------------------- | -------------------------------------------------------------------------------------------------- |
| transcription | `contextPrompt`                  | Deprecated and ignored with an unsupported warning.                                                |
| transcription | `customVocabulary`               | Custom vocabulary to improve transcription accuracy. Can be a boolean or an array of custom terms. |
| transcription | `customVocabularyConfig`         | Configuration for custom vocabulary.                                                               |
| transcription | `detectLanguage`                 | Whether to automatically detect the language of the audio.                                         |
| transcription | `enableCodeSwitching`            | Whether to enable code switching (multiple languages in the same audio).                           |
| transcription | `codeSwitchingConfig`            | Configuration for code switching.                                                                  |
| transcription | `language`                       | Specific language for transcription.                                                               |
| transcription | `languageConfig`                 | Language configuration for transcription.                                                          |
| transcription | `callback`                       | Whether to enable callback when transcription is complete.                                         |
| transcription | `callbackConfig`                 | Configuration for callback.                                                                        |
| transcription | `subtitles`                      | Whether to generate subtitles.                                                                     |
| transcription | `subtitlesConfig`                | Configuration for subtitles generation.                                                            |
| transcription | `diarization`                    | Whether to enable speaker diarization (speaker identification).                                    |
| transcription | `diarizationConfig`              | Configuration for diarization.                                                                     |
| transcription | `translation`                    | Whether to translate the transcription.                                                            |
| transcription | `translationConfig`              | Configuration for translation.                                                                     |
| transcription | `summarization`                  | Whether to generate a summary of the transcription.                                                |
| transcription | `summarizationConfig`            | Configuration for summarization.                                                                   |
| transcription | `moderation`                     | Deprecated and ignored with an unsupported warning.                                                |
| transcription | `namedEntityRecognition`         | Whether to enable named entity recognition.                                                        |
| transcription | `chapterization`                 | Deprecated and ignored with an unsupported warning.                                                |
| transcription | `nameConsistency`                | Deprecated and ignored with an unsupported warning.                                                |
| transcription | `customSpelling`                 | Whether to enable custom spelling.                                                                 |
| transcription | `customSpellingConfig`           | Configuration for custom spelling.                                                                 |
| transcription | `structuredDataExtraction`       | Deprecated and ignored with an unsupported warning.                                                |
| transcription | `structuredDataExtractionConfig` | Deprecated and ignored with an unsupported warning.                                                |
| transcription | `sentimentAnalysis`              | Whether to perform sentiment analysis on the transcription.                                        |
| transcription | `audioToLlm`                     | Whether to send audio to a language model for processing.                                          |
| transcription | `audioToLlmConfig`               | Configuration for audio to language model processing.                                              |
| transcription | `piiRedaction`                   | Whether to enable PII redaction.                                                                   |
| transcription | `piiRedactionConfig`             | Configuration for PII redaction.                                                                   |
| transcription | `customMetadata`                 | Custom metadata to include with the transcription.                                                 |
| transcription | `sentences`                      | Whether to include sentence-level segmentation.                                                    |
| transcription | `displayMode`                    | Deprecated and ignored with an unsupported warning.                                                |
| transcription | `punctuationEnhanced`            | Whether to enhance punctuation in the transcription.                                               |
| transcription | `pollIntervalMs`                 | Interval between job status checks, in milliseconds; overrides the provider setting.               |
| transcription | `pollTimeoutMs`                  | Maximum polling time in milliseconds; overrides the provider setting.                              |

<!-- model-capabilities:gladia-provider-options:end -->

## Errors

A failed transcription request throws an `ApiException`. Its message is the `error.message` of the Gladia error response.
