# Azure OpenAI

`AzureOpenAIProvider` in the `Vercel.AI.Azure` namespace creates the Azure OpenAI models that this port implements. The API reference lists every option: [AzureOpenAIProvider](/api/Vercel.AI.Azure/AzureOpenAIProvider/).

Browse the upstream catalog of Azure OpenAI models and their pricing on the [Vercel AI Gateway models page](https://vercel.com/ai-gateway/models).

## Models

| Kind | Factory method | Model ids in this port's tests and docs |
| --- | --- | --- |
| Speech | `SpeechModel` | [`mai-voice-2`](https://vercel.com/ai-gateway/models/mai-voice-2), `tts-1`, [`mai-voice-2-flash`](https://vercel.com/ai-gateway/models/mai-voice-2-flash) |
| Transcription | `TranscriptionModel` | `mai-transcribe-2.5`, [`mai-transcribe-2`](https://vercel.com/ai-gateway/models/mai-transcribe-2), `mai-transcribe-1.5`, `whisper-1`, `MAI-Transcribe-2-Streaming`, [`mai-transcribe-2-streaming`](https://vercel.com/ai-gateway/models/mai-transcribe-2-streaming) |

A model id in the table is one that the tests or docs use. It is not the complete list of ids the provider accepts. Pass any id that the provider documents. An id that links to the Vercel AI Gateway catalog has a Gateway slug listed there.

## Example

Transcription model:

<!-- snippet: models-azure-openai-1 -->
<a id='snippet-models-azure-openai-1'></a>
```cs
var model = (ITranscriptionCaller)
    AzureOpenAIProvider.Create().TranscriptionModel("mai-transcribe-2");
var result = await Transcribe.TranscribeAsync(
    new TranscribeRequest
    {
        Model = model,
        Audio = await File.ReadAllBytesAsync("audio.mp3"),
    }
);

Console.WriteLine(result.Text);
```
<sup><a href='/examples/ProviderDocs/AzureOpenaiDocs.cs#L18-L30' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-azure-openai-1' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

For transcription, assign an `AzureTranscriptionModelOptions` (`Api`, `Language`, `Timestamps`, `TranscribeStyle`, `Locales`, `Diarization` and `PhraseList`) to `ProviderOptions` as it is. Its options go under `azure`. The OpenAI transcription options of an Azure OpenAI deployment are an `OpenAITranscriptionModelOptions`, and the OpenAI speech options an `OpenAISpeechModelOptions`.

See the [Providers](providers.md) guide for authentication and provider options.

## Image options

`AzureImageModelOptions` sets the `azure` image options as typed members: `Api` (`AzureImageApi.OpenAI` or `AzureImageApi.Mai`, MAI for MAI-Image models by default), `AutoAspectRatio`, `WebGrounding` and `Background` (`AzureImageBackground`: `Transparent`, `Opaque` or `Auto`; the MAI image API does not accept `Auto`). `AzureImageModelMaiOptions` is its base without `Api`. Assign either to `ProviderOptions` as it is:

```cs
ProviderOptions = new AzureImageModelOptions
{
    Api = AzureImageApi.Mai,
    Background = AzureImageBackground.Transparent,
},
```

## Image model capabilities

The table lists supported DALL-E backing models and Azure MAI image IDs. For OpenAI-backed deployments, the supported sizes depend on the model version behind your deployment.

<!-- model-capabilities:azure-image:start -->

| Model                 | Sizes                                                  |
| --------------------- | ------------------------------------------------------ |
| `dall-e-3`            | 1024x1024, 1792x1024, 1024x1792                        |
| `dall-e-2`            | 256x256, 512x512, 1024x1024                            |
| `mai-image-2.5`       | Sides must be multiples of 16 and at least 768 pixels. |
| `mai-image-2.5-flash` | Sides must be multiples of 16 and at least 768 pixels. |
| `mai-image-2.5-pro`   | Sides must be multiples of 16 and at least 768 pixels. |
| `mai-image-2.6`       | Sides must be multiples of 16 and at least 768 pixels. |
| `mai-image-2.6-flash` | Sides must be multiples of 16 and at least 768 pixels. |
| `mai-image-2.7`       | Sides must be multiples of 16 and at least 768 pixels. |
| `mai-image-2.7-flash` | Sides must be multiples of 16 and at least 768 pixels. |

<!-- model-capabilities:azure-image:end -->

Azure deployment names are user-defined and do not identify the backing model. So for a deployment that is not a MAI image model, `SupportsFileInputs` and `SupportsMaskInputs` are `null` (unknown). If your application knows the capabilities of a deployment, you can advertise them with an image model middleware that sets `OverrideSupportsFileInputs` and `OverrideSupportsMaskInputs`.

## Transcription model capabilities

<!-- model-capabilities:azure-transcription:start -->

| Model                        | Transcription | Streaming | Duration                                                      | Segments | Language                                           |
| ---------------------------- | ------------- | --------- | ------------------------------------------------------------- | -------- | -------------------------------------------------- |
| `whisper-1`                  | ✅             | ✅         | ✅                                                             | ✅        | ✅                                                  |
| `gpt-4o-mini-transcribe`     | ✅             | ✅         | ❌                                                             | ❌        | ❌                                                  |
| `gpt-4o-transcribe`          | ✅             | ✅         | ❌                                                             | ❌        | ❌                                                  |
| `mai-transcribe-2.5`         | ✅             | ❌         | ✅                                                             | ✅        | ✅                                                  |
| `mai-transcribe-2`           | ✅             | ❌         | ✅                                                             | ✅        | ✅                                                  |
| `mai-transcribe-1.5`         | ✅             | ❌         | ✅                                                             | ❌        | ✅                                                  |
| `mai-transcribe-2-streaming` | ❌             | ✅         | Conditional: Requires an audio format with a known byte rate. | ❌        | Conditional: Reports the configured language hint. |

<!-- model-capabilities:azure-transcription:end -->

## Speech model capabilities

The table lists OpenAI TTS backing models and Azure MAI voice IDs. For OpenAI-backed deployments, instruction support depends on the model version behind your deployment.

<!-- model-capabilities:azure-speech:start -->

| Model                 | Instructions |
| --------------------- | ------------ |
| `tts-1`               | ❌            |
| `tts-1-hd`            | ❌            |
| `gpt-4o-mini-tts`     | ✅            |
| `mai-voice-2.1-flash` | ❌            |
| `mai-voice-2.1`       | ❌            |
| `mai-voice-2-flash`   | ❌            |
| `mai-voice-2`         | ❌            |

<!-- model-capabilities:azure-speech:end -->

## Provider Option Reference

The following option definitions are generated from the provider catalog.

<!-- model-capabilities:azure-provider-options:start -->

| Operation     | Option            | Description                                     |
| ------------- | ----------------- | ----------------------------------------------- |
| image         | `api`             | Select the OpenAI or MAI image API.             |
| image         | `autoAspectRatio` | Choose the aspect ratio automatically.          |
| image         | `webGrounding`    | Ground image generation in web search.          |
| image         | `background`      | Transparent or opaque image background.         |
| speech        | `api`             | Select the OpenAI or Azure Speech API.          |
| speech        | `style`           | Speaking style supported by the selected voice. |
| speech        | `styleDegree`     | Intensity of the speaking style.                |
| transcription | `api`             | Select the OpenAI, Azure Speech, or MAI API.    |
| transcription | `language`        | Language hint for MAI streaming transcription.  |
| transcription | `timestamps`      | Word, segment, or no timestamps.                |
| transcription | `transcribeStyle` | Verbatim or cleaned transcription.              |
| transcription | `locales`         | Language to use for transcription.              |
| transcription | `diarization`     | Enable speaker diarization.                     |
| transcription | `phraseList`      | Phrases to bias transcription toward.           |

<!-- model-capabilities:azure-provider-options:end -->
