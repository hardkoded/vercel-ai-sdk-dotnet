# Rev.ai

`RevAIProvider` in the `Vercel.AI.RevAI` namespace creates the Rev.ai models that this port implements. The API reference lists every option: [RevAIProvider](/api/Vercel.AI.RevAI/RevAIProvider/).

Browse the upstream catalog of Rev.ai models and their pricing on the [Vercel AI Gateway models page](https://vercel.com/ai-gateway/models).

## Models

| Kind | Factory method | Model ids in this port's tests and docs |
| --- | --- | --- |
| Transcription | `TranscriptionModel` | `machine` |

A model id in the table is one that the tests or docs use. It is not the complete list of ids the provider accepts. Pass any id that the provider documents.

## Example

Transcription model:

<!-- snippet: models-rev-ai-1 -->
<a id='snippet-models-rev-ai-1'></a>
```cs
var model = (RevAIProvider.RevAITranscriptionModel)
    RevAIProvider.Create().TranscriptionModel("machine");
var result = await model.TranscribeAsync(
    new AudioInput(await File.ReadAllBytesAsync("audio.mp3"), "audio/mpeg", null),
    new RevAITranscriptionRequest(),
    CancellationToken.None
);

Console.WriteLine(result.Text);
```
<sup><a href='/examples/ProviderDocs/RevAiDocs.cs#L18-L28' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-rev-ai-1' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

### Polling timeout

Set `PollTimeoutMs` on `RevAITranscriptionRequest` to a positive integer in milliseconds to allow longer jobs to finish. For example, use `300000` for five minutes. The default is `60000`. The SDK checks the elapsed time before each poll, starting after submission. An in-flight request can finish after this limit. A value that is not positive throws an `ArgumentException` before the job is submitted. The submitted job configuration stays unchanged.

```csharp
var result = await model.TranscribeAsync(
    audio,
    new RevAITranscriptionRequest { PollTimeoutMs = 300000 },
    CancellationToken.None
);
```

See the [Providers](providers.md) guide for authentication and provider options.

## Model capabilities

Use `RevAIModelCapabilitiesLookup.Get(modelId)` from `Vercel.AI.RevAI` to look up a model's declared capabilities and provider options, grouped by endpoint. It makes no API request and needs no configuration. It returns `null` for a model id the catalog does not list.

```csharp
using Vercel.AI.RevAI;

var model = RevAIModelCapabilitiesLookup.Get("fusion");
if (model is not null)
{
    foreach (var (endpoint, metadata) in model.Endpoints)
    {
        Console.WriteLine($"{endpoint}: {metadata.Operation}");
    }
}
```

## Errors

A failed transcription request throws an `ApiException`. Its message is the `error.message` of the Rev.ai error response.
