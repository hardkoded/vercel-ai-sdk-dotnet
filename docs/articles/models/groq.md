# Groq

`GroqProvider` in the `Vercel.AI.Groq` namespace creates the Groq models that this port implements. The API reference lists every option: [GroqProvider](/api/Vercel.AI.Groq/GroqProvider/).

Browse the upstream catalog of Groq models and their pricing on the [Vercel AI Gateway models page](https://vercel.com/ai-gateway/models).

## Models

| Kind | Factory method | Model ids in this port's tests and docs |
| --- | --- | --- |
| Language | `LanguageModel` or `Chat` | `gemma2-9b-it`, `llama-3.3-70b-versatile`, `qwen/qwen3-32b` |
| Transcription | `TranscriptionModel` | `whisper-large-v3-turbo`, `whisper-large-v3` |

A model id in the table is one that the tests or docs use. It is not the complete list of ids the provider accepts. Pass any id that the provider documents.

`Chat` returns a `GroqChatLanguageModel`. `LanguageModel` returns the same model as an `ILanguageModel`. The model catalog knows the documented Groq language models. It uses it to warn about a `topK` setting, to choose the default structured-output settings, to drop the browser search tool on a model that does not support it, and to map the `reasoning` setting. A model id the catalog does not list keeps working with unknown support.

## Example

Language model:

<!-- snippet: models-groq-1 -->
<a id='snippet-models-groq-1'></a>
```cs
var model = GroqProvider.Create().LanguageModel("gemma2-9b-it");
var result = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = model,
        Prompt = "Invent a new holiday and describe its traditions.",
    }
);

Console.WriteLine(result.Text);
```
<sup><a href='/examples/ProviderDocs/GroqDocs.cs#L18-L29' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-groq-1' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

See the [Providers](providers.md) guide for authentication and provider options.

## Model capabilities

Use `GroqModelCapabilitiesLookup.Get(modelId)` from `Vercel.AI.Groq` to look up a model's declared capabilities and provider options, grouped by endpoint. It makes no API request and needs no configuration. It returns `null` for a model id the catalog does not list.

<!-- model-capabilities:groq-language:start -->

| Model                                           | Image Input | Object Generation | Tool Usage | Tool Streaming | Browser Search |
| ----------------------------------------------- | ----------- | ----------------- | ---------- | -------------- | -------------- |
| `gemma2-9b-it`                                  | ❌           | ✅                 | ✅          | ✅              | ❌              |
| `llama-3.1-8b-instant`                          | ❌           | ✅                 | ✅          | ✅              | ❌              |
| `llama-3.3-70b-versatile`                       | ❌           | ✅                 | ✅          | ✅              | ❌              |
| `meta-llama/llama-guard-4-12b`                  | ✅           | ✅                 | ❌          | ❌              | ❌              |
| `deepseek-r1-distill-llama-70b`                 | ❌           | ✅                 | ✅          | ✅              | ❌              |
| `meta-llama/llama-4-maverick-17b-128e-instruct` | ✅           | ✅                 | ✅          | ✅              | ❌              |
| `meta-llama/llama-4-scout-17b-16e-instruct`     | ✅           | ✅                 | ✅          | ✅              | ❌              |
| `meta-llama/llama-prompt-guard-2-22m`           | ❌           | ✅                 | ❌          | ❌              | ❌              |
| `meta-llama/llama-prompt-guard-2-86m`           | ❌           | ✅                 | ❌          | ❌              | ❌              |
| `moonshotai/kimi-k2-instruct-0905`              | ❌           | ✅                 | ✅          | ✅              | ❌              |
| `qwen/qwen3.6-27b`                              | ❌           | ✅                 | ✅          | ✅              | ❌              |
| `llama-guard-3-8b`                              | ❌           | ✅                 | ✅          | ✅              | ❌              |
| `llama3-70b-8192`                               | ❌           | ✅                 | ✅          | ✅              | ❌              |
| `llama3-8b-8192`                                | ❌           | ✅                 | ✅          | ✅              | ❌              |
| `mixtral-8x7b-32768`                            | ❌           | ✅                 | ✅          | ✅              | ❌              |
| `qwen-qwq-32b`                                  | ❌           | ✅                 | ✅          | ✅              | ❌              |
| `qwen-2.5-32b`                                  | ❌           | ✅                 | ✅          | ✅              | ❌              |
| `deepseek-r1-distill-qwen-32b`                  | ❌           | ✅                 | ✅          | ✅              | ❌              |
| `openai/gpt-oss-20b`                            | ❌           | ✅                 | ✅          | ✅              | ✅              |
| `openai/gpt-oss-120b`                           | ❌           | ✅                 | ✅          | ✅              | ✅              |

<!-- model-capabilities:groq-language:end -->

```csharp
using Vercel.AI.Groq;

var model = GroqModelCapabilitiesLookup.Get("openai/gpt-oss-20b");
foreach (var (endpoint, metadata) in model?.Endpoints ?? [])
{
    Console.WriteLine($"{endpoint}: {metadata.Operation}");
}
```

The shared `LanguageCapabilities` section does not carry everything Groq declares. The language section of a Groq result is a `GroqLanguageCapabilities`, which derives from it and adds `Tools.BrowserSearch`, `Reasoning.Disable`, `Reasoning.Always`, `Sampling.TopK` and `StructuredOutput`. Cast it to read them:

```csharp
var language = model?.Endpoints["chat"].Capabilities.Language as GroqLanguageCapabilities;
```

## Transcription models

### Model capabilities

<!-- model-capabilities:groq-transcription:start -->

| Model                    | Transcription | Streaming | Duration                                                     | Segments                                                     | Language                                                     |
| ------------------------ | ------------- | --------- | ------------------------------------------------------------ | ------------------------------------------------------------ | ------------------------------------------------------------ |
| `whisper-large-v3`       | ✅             | ❌         | Conditional: Returned when responseFormat is 'verbose_json'. | Conditional: Returned when responseFormat is 'verbose_json'. | Conditional: Returned when responseFormat is 'verbose_json'. |
| `whisper-large-v3-turbo` | ✅             | ❌         | Conditional: Returned when responseFormat is 'verbose_json'. | Conditional: Returned when responseFormat is 'verbose_json'. | Conditional: Returned when responseFormat is 'verbose_json'. |

<!-- model-capabilities:groq-transcription:end -->

## Errors

A failed transcription request throws an `ApiException`. Its message is the `error.message` of the Groq error response when the body has string `error.message` and `error.type` fields. For an empty, non-JSON or otherwise different body, the message is the HTTP reason phrase.
