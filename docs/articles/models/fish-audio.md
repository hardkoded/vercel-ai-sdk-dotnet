# Fish Audio

`FishAudioProvider` in the `Vercel.AI.FishAudio` namespace creates the Fish Audio models that this port implements. The API reference lists every option: [FishAudioProvider](/api/Vercel.AI.FishAudio/FishAudioProvider/).

Browse the upstream catalog of Fish Audio models and their pricing on the [Vercel AI Gateway models page](https://vercel.com/ai-gateway/models).

## Models

| Kind | Factory method | Model ids in this port's tests and docs |
| --- | --- | --- |
| Speech | `Speech`, `SpeechModel` | [`s1`](https://vercel.com/ai-gateway/models/s1), [`s2-pro`](https://vercel.com/ai-gateway/models/s2-pro) |
| Transcription | `TranscriptionModel` | [`transcribe-1`](https://vercel.com/ai-gateway/models/transcribe-1) |

A model id in the table is one that the tests or docs use. It is not the complete list of ids the provider accepts. Pass any id that the provider documents. An id that links to the Vercel AI Gateway catalog has a Gateway slug listed there.

## Example

Speech model:

<!-- snippet: models-fish-audio-1 -->
<a id='snippet-models-fish-audio-1'></a>
```cs
var model = (ISpeechCaller)FishAudioProvider.Create().Speech("s1");
var result = await GenerateSpeech.GenerateSpeechAsync(
    new GenerateSpeechRequest
    {
        Model = model,
        Text = "Hello from the Vercel AI SDK for .NET.",
    }
);

await File.WriteAllBytesAsync("speech.mp3", result.Audio.Data);
```
<sup><a href='/examples/ProviderDocs/FishAudioDocs.cs#L18-L29' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-fish-audio-1' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

See the [Providers](providers.md) guide for authentication and provider options.

## Errors

A failed speech or transcription request throws an `ApiException`. Its message is the `message` of the Fish Audio error response, or `Unknown Fish Audio error` when the response has none.

## Model capabilities

Use `FishAudioModelCapabilitiesLookup.Get(modelId)` from `Vercel.AI.FishAudio` to look up a model's declared capabilities and provider options, grouped by endpoint. It makes no API request and needs no configuration. It returns `null` for a model id the catalog does not list.

```csharp
using Vercel.AI.FishAudio;

var model = FishAudioModelCapabilitiesLookup.Get("s2-pro");
if (model is not null)
{
    foreach (var (endpoint, metadata) in model.Endpoints)
    {
        Console.WriteLine($"{endpoint}: {metadata.Operation}");
    }
}
```
