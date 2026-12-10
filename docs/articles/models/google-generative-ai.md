# Google Generative AI

`GoogleProvider` in the `Vercel.AI.Google` namespace creates the Google Generative AI models that this port implements. The API reference lists every option: [GoogleProvider](/api/Vercel.AI.Google/GoogleProvider/).

Browse the upstream catalog of Google Generative AI models and their pricing on the [Vercel AI Gateway models page](https://vercel.com/ai-gateway/models).

## Models

| Kind | Factory method | Model ids in this port's tests and docs |
| --- | --- | --- |
| Language | `Chat`, `LanguageModel` | `gemini-pro`, [`gemini-2.5-flash`](https://vercel.com/ai-gateway/models/gemini-2.5-flash), `xai/grok-4.1-fast-reasoning`, `endpoints/1234567890`, `gemini-3-pro-preview`, `meta/llama-3.1-8b-instruct-maas` |
| Embedding | `EmbeddingModel` | `embedding-001`, `text`, [`text-embedding-005`](https://vercel.com/ai-gateway/models/text-embedding-005), [`gemini-embedding-2`](https://vercel.com/ai-gateway/models/gemini-embedding-2), [`gemini-embedding-001`](https://vercel.com/ai-gateway/models/gemini-embedding-001) |
| Image | `Image`, `ImageModel` | [`gemini-2.5-flash-image`](https://vercel.com/ai-gateway/models/gemini-2.5-flash-image) |
| Speech | `Speech`, `SpeechModel` | `chirp-3-hd`, `gemini-2.5-flash-tts`, `gemini-2.5-flash-preview-tts`, `gemini-2.5-pro-tts`, `gemini-2.5-pro-preview-tts` |
| Transcription | `TranscriptionModel` | [`gemini-3.5-transcribe`](https://vercel.com/ai-gateway/models/gemini-3.5-transcribe), [`gemini-3.5-transcribe-live`](https://vercel.com/ai-gateway/models/gemini-3.5-transcribe-live), `chirp_3`, `chirp_2` |
| Video | `Video`, `VideoModel` | `veo-2.0-generate-001`, `veo-3.1-generate-preview`, `veo-3.0-generate-001`, `veo-3.1-generate` |
| Decision | `DecisionModel` | [`gemini-decision-1`](https://vercel.com/ai-gateway/models/gemini-decision-1) |

A model id in the table is one that the tests or docs use. It is not the complete list of ids the provider accepts. Pass any id that the provider documents. An id that links to the Vercel AI Gateway catalog has a Gateway slug listed there.

## Example

Language model:

```csharp
using Vercel.AI.Google;

var model = GoogleProvider.Create().LanguageModel("gemini-pro");
var result = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = model,
        Prompt = "Invent a new holiday and describe its traditions.",
    }
);

Console.WriteLine(result.Text);
```

See the [Providers](providers.md) guide for authentication and provider options.
