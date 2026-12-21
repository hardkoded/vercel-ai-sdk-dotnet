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
