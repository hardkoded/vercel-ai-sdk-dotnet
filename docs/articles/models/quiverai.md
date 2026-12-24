# QuiverAI

`QuiverAIProvider` in the `Vercel.AI.QuiverAI` namespace creates the QuiverAI models that this port implements. The API reference lists every option: [QuiverAIProvider](/api/Vercel.AI.QuiverAI/QuiverAIProvider/).

Browse the upstream catalog of QuiverAI models and their pricing on the [Vercel AI Gateway models page](https://vercel.com/ai-gateway/models).

## Models

| Kind | Factory method | Model ids in this port's tests and docs |
| --- | --- | --- |
| Language | `LanguageModel` | [`arrow-2.5`](https://vercel.com/ai-gateway/models/arrow-2.5), [`arrow-2.5-telos`](https://vercel.com/ai-gateway/models/arrow-2.5-telos), [`arrow-2`](https://vercel.com/ai-gateway/models/arrow-2), [`arrow-2-telos`](https://vercel.com/ai-gateway/models/arrow-2-telos) |
| Image | `ImageModel` | `arrow-1` |

A model id in the table is one that the tests or docs use. It is not the complete list of ids the provider accepts. Pass any id that the provider documents. An id that links to the Vercel AI Gateway catalog has a Gateway slug listed there.

## Example

Language model:

<!-- snippet: models-quiverai-1 -->
<a id='snippet-models-quiverai-1'></a>
```cs
var model = QuiverAIProvider.Create().LanguageModel("arrow-2");
var result = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = model,
        Prompt = "Invent a new holiday and describe its traditions.",
    }
);

Console.WriteLine(result.Text);
```
<sup><a href='/examples/ProviderDocs/QuiveraiDocs.cs#L18-L29' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-quiverai-1' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

See the [Providers](providers.md) guide for authentication and provider options.

## Model capabilities

Use `QuiverAIModelCapabilitiesLookup.Get(modelId)` from `Vercel.AI.QuiverAI` to look up a model's declared capabilities and provider options, grouped by endpoint: `responses` for language models and `image` for image models. It makes no API request and needs no configuration. It returns `null` for a model id the catalog does not list.

```csharp
using Vercel.AI.QuiverAI;

var model = QuiverAIModelCapabilitiesLookup.Get("arrow-2");
foreach (var (endpoint, metadata) in model?.Endpoints ?? [])
{
    Console.WriteLine($"{endpoint}: {metadata.Operation}");
}
```

### Language model capabilities

<!-- model-capabilities:quiverai-language:start -->

| Model             | Object Generation | Tool Usage | Tool Streaming | Reasoning |
| ----------------- | ----------------- | ---------- | -------------- | --------- |
| `arrow-2`         | ❌                 | ✅          | ✅              | ✅         |
| `arrow-2-telos`   | ❌                 | ✅          | ✅              | ✅         |
| `arrow-2.5`       | ❌                 | ✅          | ✅              | ✅         |
| `arrow-2.5-telos` | ❌                 | ✅          | ✅              | ✅         |

<!-- model-capabilities:quiverai-language:end -->

### Image model capabilities

<!-- model-capabilities:quiverai-image:start -->

| Model             | Image Input | Mask Input | Animation | SVG Editing                                                                            |
| ----------------- | ----------- | ---------- | --------- | -------------------------------------------------------------------------------------- |
| `arrow-2`         | ✅           | ❌          | ✅         | Conditional: Requires the API key's model inventory to include the svg_edit operation. |
| `arrow-2-telos`   | ✅           | ❌          | ✅         | Conditional: Requires the API key's model inventory to include the svg_edit operation. |
| `arrow-2.5`       | ✅           | ❌          | ✅         | Conditional: Requires the API key's model inventory to include the svg_edit operation. |
| `arrow-2.5-telos` | ✅           | ❌          | ✅         | Conditional: Requires the API key's model inventory to include the svg_edit operation. |
| `arrow-1`         | ✅           | ❌          | ❌         | ❌                                                                                      |
| `arrow-1.1`       | ✅           | ❌          | ❌         | ❌                                                                                      |
| `arrow-1.1-max`   | ✅           | ❌          | ❌         | ❌                                                                                      |

<!-- model-capabilities:quiverai-image:end -->

### Provider option catalog

<!-- model-capabilities:quiverai-provider-options:start -->

| Operation | Option                        | Description                                                                                                                                                                                                                                                                                                                                                                                                                                      |
| --------- | ----------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| language  | `reasoningEffort`             | Controls the amount of reasoning used by the model.                                                                                                                                                                                                                                                                                                                                                                                              |
| language  | `reasoningSummary`            | Requests the model's safe reasoning summary.                                                                                                                                                                                                                                                                                                                                                                                                     |
| image     | `operation`                   | The operation to perform. Defaults to `generate`. - `generate`: Text-to-SVG generation. Requires `prompt`. - `vectorize`: Convert an input raster image into an SVG. Requires a single image in `prompt.images` / `files`. - `animate`: Animate an input SVG. Requires a single SVG in `prompt.images` / `files`; the text prompt is optional. - `edit`: Edit a single SVG from `prompt.images` using `prompt.text` as the required instruction. |
| image     | `instructions`                | Extra style guidance for prompt-based generation.                                                                                                                                                                                                                                                                                                                                                                                                |
| image     | `reasoningEffort`             | Reasoning effort applied to generation or vectorization.                                                                                                                                                                                                                                                                                                                                                                                         |
| image     | `referenceImages`             | Optional reference images for SVG editing. Use `PrepareQuiverAIImageReference` to convert binary inputs.                                                                                                                                                                                                                                                                                                                                         |
| image     | `maxReviewSteps`              | Maximum number of edit review and redo steps (0-5).                                                                                                                                                                                                                                                                                                                                                                                              |
| image     | `attributes`                  | SVG root attributes requested for generation or vectorization.                                                                                                                                                                                                                                                                                                                                                                                   |
| image     | `temperature`                 | Sampling temperature (0-2).                                                                                                                                                                                                                                                                                                                                                                                                                      |
| image     | `topP`                        | Nucleus sampling top-p (0-1).                                                                                                                                                                                                                                                                                                                                                                                                                    |
| image     | `presencePenalty`             | Presence penalty (-2 to 2).                                                                                                                                                                                                                                                                                                                                                                                                                      |
| image     | `maxOutputTokens`             | Maximum number of output tokens (1 - 65536 for Arrow 2 and 2.5 SVG endpoints). The legacy upper bound of 131072 is retained for other model IDs.                                                                                                                                                                                                                                                                                                 |
| image     | `orchestratorMaxOutputTokens` | Provider orchestrator token budget for SVG editing (1-65536).                                                                                                                                                                                                                                                                                                                                                                                    |
| image     | `shallowMaxOutputTokens`      | Provider shallow edit token budget for SVG editing (1-65536).                                                                                                                                                                                                                                                                                                                                                                                    |
| image     | `autoCrop`                    | Whether to auto-crop the input image before vectorization. Only used when `operation` is `vectorize`.                                                                                                                                                                                                                                                                                                                                            |
| image     | `targetSize`                  | Target canvas size in pixels for vectorization (128 - 4096). Only used when `operation` is `vectorize`.                                                                                                                                                                                                                                                                                                                                          |

<!-- model-capabilities:quiverai-provider-options:end -->
