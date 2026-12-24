# AssemblyAI

`AssemblyAIProvider` in the `Vercel.AI.AssemblyAI` namespace creates the AssemblyAI models that this port implements. The API reference lists every option: [AssemblyAIProvider](/api/Vercel.AI.AssemblyAI/AssemblyAIProvider/).

Browse the upstream catalog of AssemblyAI models and their pricing on the [Vercel AI Gateway models page](https://vercel.com/ai-gateway/models).

## Models

| Kind | Factory method | Model ids in this port's tests and docs |
| --- | --- | --- |
| Speech | `Speech` | `assemblyai-tts-1` |
| Transcription | `Transcription` | `assemblyai-stt-3-7`, `universal-2` |
| Streaming transcription | `TranscriptionModel` | `assemblyai-stt-3-7-realtime`, `assemblyai-stt-3-7-realtime-agent` |

A model id in the table is one that the tests or docs use. It is not the complete list of ids the provider accepts. Pass any id that the provider documents.

## Example

Speech model:

<!-- snippet: models-assemblyai-1 -->
<a id='snippet-models-assemblyai-1'></a>
```cs
var model = AssemblyAIProvider.Create().Speech("assemblyai-tts-1");
var result = await model.GenerateAsync(
    new AssemblyAISpeechRequest("Hello from the Vercel AI SDK for .NET.")
    {
        Voice = "aai-kyla",
    },
    CancellationToken.None
);

await File.WriteAllBytesAsync("speech.mp3", result.Audio);
```
<sup><a href='/examples/ProviderDocs/AssemblyaiDocs.cs#L18-L29' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-assemblyai-1' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

AssemblyAI has a typed options class for each endpoint. Assign an `AssemblyAITranscriptionModelOptions` (with `Streaming`, an `AssemblyAIStreamingOptions`, for realtime models) or an `AssemblyAISpeechModelOptions` to `ProviderOptions` as it is. Their properties are the AssemblyAI options in PascalCase.

See the [Providers](providers.md) guide for authentication and provider options.

## Model capabilities

Use `AssemblyAIModelCapabilitiesLookup.Get(modelId)` from `Vercel.AI.AssemblyAI` to look up a model's declared capabilities and provider options, grouped by endpoint. It makes no API request and needs no configuration. It returns `null` for a model id the catalog does not list.

```csharp
using Vercel.AI.AssemblyAI;

var model = AssemblyAIModelCapabilitiesLookup.Get("universal-2");
if (model is not null)
{
    foreach (var (endpoint, metadata) in model.Endpoints)
    {
        Console.WriteLine($"{endpoint}: {metadata.Operation}");
    }
}
```

### Transcription model capabilities

<!-- model-capabilities:assemblyai-transcription:start -->

| Model                               | Transcription | Streaming | Duration | Segments | Language |
| ----------------------------------- | ------------- | --------- | -------- | -------- | -------- |
| `assemblyai-stt-3-7`                | ✅             | ❌         | ✅        | ✅        | ✅        |
| `assemblyai-stt-3-7-realtime`       | ❌             | ✅         | ✅        | ✅        | ✅        |
| `assemblyai-stt-3-7-realtime-agent` | ❌             | ✅         | ✅        | ✅        | ✅        |
| `universal-2`                       | ✅             | ❌         | ✅        | ✅        | ✅        |
| `universal-3-5-pro`                 | ✅             | ❌         | ✅        | ✅        | ✅        |
| `universal-3-6-pro`                 | ❌             | ✅         | ✅        | ✅        | ✅        |

<!-- model-capabilities:assemblyai-transcription:end -->

### Speech model capabilities

<!-- model-capabilities:assemblyai-speech:start -->

| Model              | Instructions |
| ------------------ | ------------ |
| `assemblyai-tts-1` | ❌            |

<!-- model-capabilities:assemblyai-speech:end -->

### Provider option catalog

<!-- model-capabilities:assemblyai-provider-options:start -->

| Operation     | Option                        | Description                                                                                                                                                                                                                                 |
| ------------- | ----------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| speech        | `bitRate`                     | MP3 bit rate in bits per second. MP3 output only.                                                                                                                                                                                           |
| speech        | `container`                   | Output container: `'raw'` for the encoded samples alone or `'wav'` for a WAV file. Requires a `pcm_*` encoding.                                                                                                                             |
| speech        | `encoding`                    | Audio encoding of the output (`'pcm_s16le'`, `'pcm_mulaw'`, `'pcm_alaw'`, or `'mp3'`). Overrides the encoding derived from `outputFormat`.                                                                                                  |
| speech        | `sampleRate`                  | Sample rate of the output audio in Hz (8000, 16000, 22050, 24000, 44100, 48000).                                                                                                                                                            |
| transcription | `audioEndAt`                  | End time of the audio in milliseconds.                                                                                                                                                                                                      |
| transcription | `audioStartFrom`              | Start time of the audio in milliseconds.                                                                                                                                                                                                    |
| transcription | `autoChapters`                | Whether to automatically generate chapters for the transcription.                                                                                                                                                                           |
| transcription | `autoHighlights`              | Whether to automatically generate highlights for the transcription.                                                                                                                                                                         |
| transcription | `boostParam`                  | Boost parameter for word boost (used with `wordBoost`). Allowed values: 'low', 'default', 'high'.                                                                                                                                           |
| transcription | `contentSafety`               | Whether to enable content safety filtering.                                                                                                                                                                                                 |
| transcription | `contentSafetyConfidence`     | Confidence threshold for content safety filtering (25-100).                                                                                                                                                                                 |
| transcription | `customSpelling`              | Custom spelling rules for the transcription.                                                                                                                                                                                                |
| transcription | `disfluencies`                | Whether to include filler words (um, uh, etc.) in the transcription.                                                                                                                                                                        |
| transcription | `domain`                      | Enable a domain-specific model to improve accuracy for specialized terminology. Currently supports `'medical-v1'` (Medical Mode).                                                                                                           |
| transcription | `entityDetection`             | Whether to enable entity detection.                                                                                                                                                                                                         |
| transcription | `filterProfanity`             | Whether to filter profanity from the transcription.                                                                                                                                                                                         |
| transcription | `formatText`                  | Whether to format text with punctuation and capitalization.                                                                                                                                                                                 |
| transcription | `iabCategories`               | Whether to enable IAB categories detection.                                                                                                                                                                                                 |
| transcription | `keytermsPrompt`              | Domain-specific keyterms to boost recognition for (max 6 words per phrase). Replaces `wordBoost` for newer models: supported by `assemblyai-stt-3-7` and `universal-3-5-pro` (and `universal-2` when metaphone is enabled for the account). |
| transcription | `languageCode`                | Language code for the transcription.                                                                                                                                                                                                        |
| transcription | `languageConfidenceThreshold` | Confidence threshold for language detection.                                                                                                                                                                                                |
| transcription | `languageDetection`           | Whether to enable language detection.                                                                                                                                                                                                       |
| transcription | `languageDetectionOptions`    | Options for automatic language detection.                                                                                                                                                                                                   |
| transcription | `multichannel`                | Whether to process audio as multichannel.                                                                                                                                                                                                   |
| transcription | `prompt`                      | Provide natural-language context (up to 1,500 words) to steer the model. Only supported by `assemblyai-stt-3-7` and `universal-3-5-pro`.                                                                                                    |
| transcription | `punctuate`                   | Whether to add punctuation to the transcription.                                                                                                                                                                                            |
| transcription | `redactPii`                   | Whether to redact personally identifiable information (PII).                                                                                                                                                                                |
| transcription | `redactPiiAudio`              | Whether to redact PII in the audio file.                                                                                                                                                                                                    |
| transcription | `redactPiiAudioOptions`       | Options for PII-redacted audio files. Requires `redactPiiAudio`.                                                                                                                                                                            |
| transcription | `redactPiiAudioQuality`       | Audio format for PII redaction.                                                                                                                                                                                                             |
| transcription | `redactPiiPolicies`           | List of PII types to redact.                                                                                                                                                                                                                |
| transcription | `redactPiiReturnUnredacted`   | Return the original unredacted transcript alongside the redacted one. Requires `redactPii`.                                                                                                                                                 |
| transcription | `redactPiiSub`                | Substitution method for redacted PII.                                                                                                                                                                                                       |
| transcription | `redactStaticEntities`        | Map of user-defined labels to exact terms to redact, e.g. `{ INTERNAL_TOOL: ['Bearclaw'] }`. Applied on top of standard PII redaction using `redactPiiSub`. Requires `redactPii`.                                                           |
| transcription | `removeAudioTags`             | Remove inline annotations from rich transcripts. `'all'` removes all inline annotations; `'speaker'` removes only speaker cues. AssemblyAI-STT-3.7 and Universal-3 Pro models.                                                              |
| transcription | `sentimentAnalysis`           | Whether to enable sentiment analysis.                                                                                                                                                                                                       |
| transcription | `speakerLabels`               | Whether to identify different speakers in the audio.                                                                                                                                                                                        |
| transcription | `speakerOptions`              | Options for speaker diarization, e.g. a range of possible speakers.                                                                                                                                                                         |
| transcription | `speakersExpected`            | Number of speakers expected in the audio.                                                                                                                                                                                                   |
| transcription | `speechThreshold`             | Threshold for speech detection (0-1).                                                                                                                                                                                                       |
| transcription | `streaming`                   | Streaming session settings for realtime models (turn detection, keyterms, languages, diarization, redaction).                                                                                                                               |
| transcription | `summarization`               | Whether to generate a summary of the transcription.                                                                                                                                                                                         |
| transcription | `summaryModel`                | Model to use for summarization.                                                                                                                                                                                                             |
| transcription | `summaryType`                 | Type of summary to generate.                                                                                                                                                                                                                |
| transcription | `temperature`                 | Sampling temperature (0-1) controlling randomness. AssemblyAI-STT-3.7 and Universal-3 Pro models.                                                                                                                                           |
| transcription | `webhookAuthHeaderName`       | Name of the authentication header for webhook requests.                                                                                                                                                                                     |
| transcription | `webhookAuthHeaderValue`      | Value of the authentication header for webhook requests.                                                                                                                                                                                    |
| transcription | `webhookUrl`                  | URL to send webhook notifications to.                                                                                                                                                                                                       |
| transcription | `wordBoost`                   | List of words to boost recognition for.                                                                                                                                                                                                     |

<!-- model-capabilities:assemblyai-provider-options:end -->
