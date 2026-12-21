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
