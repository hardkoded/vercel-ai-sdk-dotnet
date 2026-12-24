# Tencent Cloud

`TencentProvider` in the `Vercel.AI.Tencent` namespace creates the Tencent Cloud models that this port implements. The API reference lists every option: [TencentProvider](/api/Vercel.AI.Tencent/TencentProvider/).

Browse the upstream catalog of Tencent Cloud models and their pricing on the [Vercel AI Gateway models page](https://vercel.com/ai-gateway/models).

## Models

| Kind | Factory method | Model ids in this port's tests and docs |
| --- | --- | --- |
| Language | `Chat`, `LanguageModel` | [`hy4`](https://vercel.com/ai-gateway/models/hy4), [`hy3`](https://vercel.com/ai-gateway/models/hy3) |
| Video | `Video`, `VideoModel` | `vod/VS/2.0`, `kling-video-v3`, `not-a-model` |

A model id in the table is one that the tests or docs use. It is not the complete list of ids the provider accepts. Pass any id that the provider documents. An id that links to the Vercel AI Gateway catalog has a Gateway slug listed there.

## Example

Language model:

<!-- snippet: models-tencent-cloud-1 -->
<a id='snippet-models-tencent-cloud-1'></a>
```cs
var model = TencentProvider.Create().LanguageModel("hy4");
var result = await Ai.GenerateTextAsync(
    new GenerateTextOptions
    {
        Model = model,
        Prompt = "Invent a new holiday and describe its traditions.",
    }
);

Console.WriteLine(result.Text);
```
<sup><a href='/examples/ProviderDocs/TencentCloudDocs.cs#L18-L29' title='Snippet source file'>snippet source</a> | <a href='#snippet-models-tencent-cloud-1' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

See the [Providers](providers.md) guide for authentication and provider options.

## Provider options

Assign `TencentVideoModelOptions` to `ProviderOptions` as it is. It throws `InvalidArgumentException` for a value Tencent does not accept. It has `Resolution`, `Audio` (`TencentVideoAudio`), `MultiShot`, `CharacterOrientation`, `Elements`, `Voices`, `ReferenceVideoType`, `Watermark`, `ExternalTaskId` for TokenHub Kling models, and `NegativePrompt`, `EnhancePrompt`, `InputRegion`, `SceneType`, `PersonGeneration`, `InputComplianceCheck`, `OutputComplianceCheck`, `EnhanceSwitch`, `OffPeak`, `SessionId`, `SessionContext`, `TasksPriority`, `ExtInfo` and `Assets` for VOD models:

```cs
ProviderOptions = new TencentVideoModelOptions { MultiShot = true, Audio = TencentVideoAudio.Native },
```

## Model capabilities

Use `TencentModelCapabilitiesLookup.Get(modelId)` from `Vercel.AI.Tencent` to look up a model's declared capabilities and provider options, grouped by endpoint. It makes no API request and needs no configuration. It returns `null` for a model id the catalog does not list.

```csharp
using Vercel.AI.Tencent;

var model = TencentModelCapabilitiesLookup.Get("hy4");
foreach (var (endpoint, metadata) in model?.Endpoints ?? [])
{
    Console.WriteLine($"{endpoint}: {metadata.Operation}");
}
```

### Language model capabilities

<!-- model-capabilities:tencent-language:start -->

| Model                  | Chat Completions |
| ---------------------- | ---------------- |
| `hy4`                  | ✅                |
| `hy4-preview`          | ✅                |
| `hy3`                  | ✅                |
| `hy-mt2-pro`           | ✅                |
| `hy-mt2-plus`          | ✅                |
| `hy-mt2-lite`          | ✅                |
| `deepseek-v4-pro-0813` | ✅                |
| `deepseek-v4.1-flash`  | ✅                |
| `glm-5.3`              | ✅                |
| `glm-5.3-flash`        | ✅                |
| `glm-5.2`              | ✅                |
| `mimo-v2.6-pro`        | ✅                |
| `mimo-v2.6-flash`      | ✅                |
| `step-5-preview`       | ✅                |

<!-- model-capabilities:tencent-language:end -->

### Video model capabilities

<!-- model-capabilities:tencent-video:start -->

| Model                             | Text Input                                                   | Image Input                                                  | Reference Image                                              | Reference Video                                              | Audio Generation                                                                  | Seed |
| --------------------------------- | ------------------------------------------------------------ | ------------------------------------------------------------ | ------------------------------------------------------------ | ------------------------------------------------------------ | --------------------------------------------------------------------------------- | ---- |
| `kling-video-v4`                  | ✅                                                            | ✅                                                            | ✅                                                            | ✅                                                            | ❌                                                                                 | ❌    |
| `kling-video-v3`                  | ✅                                                            | ✅                                                            | ❌                                                            | ❌                                                            | ✅                                                                                 | ❌    |
| `kling-video-v3-turbo`            | ✅                                                            | ✅                                                            | ❌                                                            | ❌                                                            | ❌                                                                                 | ❌    |
| `kling-video-v3-omni`             | ✅                                                            | ✅                                                            | ✅                                                            | ✅                                                            | ✅                                                                                 | ❌    |
| `kling-video-motion-control-v3.0` | ✅                                                            | ✅                                                            | ✅                                                            | ✅                                                            | Conditional: Keeps or removes the original audio from the motion reference video. | ❌    |
| `kling-video-motion-control-v2.6` | ✅                                                            | ✅                                                            | ✅                                                            | ✅                                                            | Conditional: Keeps or removes the original audio from the motion reference video. | ❌    |
| `vod/VS/2.5`                      | Conditional: Depends on the selected VOD model and scenario. | Conditional: Depends on the selected VOD model and scenario. | Conditional: Depends on the selected VOD model and scenario. | Conditional: Depends on the selected VOD model and scenario. | Conditional: Depends on the selected VOD model and scenario.                      | ✅    |
| `vod/VS/2.0`                      | Conditional: Depends on the selected VOD model and scenario. | Conditional: Depends on the selected VOD model and scenario. | Conditional: Depends on the selected VOD model and scenario. | Conditional: Depends on the selected VOD model and scenario. | Conditional: Depends on the selected VOD model and scenario.                      | ✅    |
| `vod/VS/2.0-fast`                 | Conditional: Depends on the selected VOD model and scenario. | Conditional: Depends on the selected VOD model and scenario. | Conditional: Depends on the selected VOD model and scenario. | Conditional: Depends on the selected VOD model and scenario. | Conditional: Depends on the selected VOD model and scenario.                      | ✅    |
| `vod/VS/2.0-mini`                 | Conditional: Depends on the selected VOD model and scenario. | Conditional: Depends on the selected VOD model and scenario. | Conditional: Depends on the selected VOD model and scenario. | Conditional: Depends on the selected VOD model and scenario. | Conditional: Depends on the selected VOD model and scenario.                      | ✅    |
| `vod/Kling/3.0`                   | Conditional: Depends on the selected VOD model and scenario. | Conditional: Depends on the selected VOD model and scenario. | Conditional: Depends on the selected VOD model and scenario. | Conditional: Depends on the selected VOD model and scenario. | Conditional: Depends on the selected VOD model and scenario.                      | ✅    |
| `vod/Kling/3.0-Omni`              | Conditional: Depends on the selected VOD model and scenario. | Conditional: Depends on the selected VOD model and scenario. | Conditional: Depends on the selected VOD model and scenario. | Conditional: Depends on the selected VOD model and scenario. | Conditional: Depends on the selected VOD model and scenario.                      | ✅    |
| `vod/Kling/3.0-turbo`             | Conditional: Depends on the selected VOD model and scenario. | Conditional: Depends on the selected VOD model and scenario. | Conditional: Depends on the selected VOD model and scenario. | Conditional: Depends on the selected VOD model and scenario. | Conditional: Depends on the selected VOD model and scenario.                      | ✅    |
| `vod/Kling/2.6`                   | Conditional: Depends on the selected VOD model and scenario. | Conditional: Depends on the selected VOD model and scenario. | Conditional: Depends on the selected VOD model and scenario. | Conditional: Depends on the selected VOD model and scenario. | Conditional: Depends on the selected VOD model and scenario.                      | ✅    |
| `vod/Hailuo/2.3`                  | Conditional: Depends on the selected VOD model and scenario. | Conditional: Depends on the selected VOD model and scenario. | Conditional: Depends on the selected VOD model and scenario. | Conditional: Depends on the selected VOD model and scenario. | Conditional: Depends on the selected VOD model and scenario.                      | ✅    |
| `vod/Vidu/q3-pro`                 | Conditional: Depends on the selected VOD model and scenario. | Conditional: Depends on the selected VOD model and scenario. | Conditional: Depends on the selected VOD model and scenario. | Conditional: Depends on the selected VOD model and scenario. | Conditional: Depends on the selected VOD model and scenario.                      | ✅    |

<!-- model-capabilities:tencent-video:end -->

### Provider option catalog

<!-- model-capabilities:tencent-provider-options:start -->

| Operation | Option                  | Description                                                                                                                                                                                                       |
| --------- | ----------------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| language  | `user`                  | End-user identifier forwarded by the OpenAI-compatible chat adapter.                                                                                                                                              |
| language  | `reasoningEffort`       | Reasoning effort; support depends on the hosted model.                                                                                                                                                            |
| language  | `textVerbosity`         | Text verbosity; support depends on the hosted model.                                                                                                                                                              |
| language  | `strictJsonSchema`      | Strict response schema validation when supported by the hosted model.                                                                                                                                             |
| video     | `resolution`            | Output resolution tier, sent as-is. Takes precedence over the top-level `resolution`. TokenHub Kling: `720p`, `1080p`, `4k`. VOD: e.g. `720P`, `1080P`, `2K`, `4K` depending on the model. Both backends.         |
| video     | `audio`                 | TokenHub Kling: audio track mode. `native` generates audio, `original` keeps the audio of a reference video (omni and motion control), `off` disables audio. Takes precedence over the top-level `generateAudio`. |
| video     | `multiShot`             | TokenHub Kling: whether a multi-shot prompt produces multi-shot output. Supported by `kling-video-v3` and `kling-video-v3-omni`.                                                                                  |
| video     | `characterOrientation`  | TokenHub Kling motion control: whether the character orientation follows the image reference or the motion reference video. Required by the API for motion control models.                                        |
| video     | `elements`              | TokenHub Kling: custom elements (subjects) created through the TokenHub element API. `id` is required by motion control models and lets the prompt reference the element.                                         |
| video     | `voices`                | TokenHub Kling omni: voices to use, referenced in the prompt as `@id`.                                                                                                                                            |
| video     | `referenceVideoType`    | How reference videos from `inputReferences` are used. `feature` uses them as a feature reference, `base` as a video to edit. Defaults to `feature`. TokenHub Kling omni and VOD Kling.                            |
| video     | `watermark`             | Whether to add a watermark (TokenHub `watermark_info`, VOD `LogoAdd`). Both backends.                                                                                                                             |
| video     | `externalTaskId`        | TokenHub Kling: custom task ID, unique within the account.                                                                                                                                                        |
| video     | `negativePrompt`        | VOD: prompt describing what the model should avoid.                                                                                                                                                               |
| video     | `enhancePrompt`         | VOD: whether to optimize the prompt automatically.                                                                                                                                                                |
| video     | `inputRegion`           | VOD: where input files are stored. Tencent defaults to `Mainland`.                                                                                                                                                |
| video     | `sceneType`             | VOD: scenario type, e.g. `motion_control`, `avatar_i2v` or `lip_sync` for Kling.                                                                                                                                  |
| video     | `personGeneration`      | VOD: whether people and faces may be generated.                                                                                                                                                                   |
| video     | `inputComplianceCheck`  | VOD: whether to run a compliance check on the input.                                                                                                                                                              |
| video     | `outputComplianceCheck` | VOD: whether to run a compliance check on the output.                                                                                                                                                             |
| video     | `enhanceSwitch`         | VOD: whether to upscale output with video enhancement. Tencent enables enhancement by default when the resolution exceeds what the model renders natively.                                                        |
| video     | `offPeak`               | VOD: whether to run the task in off-peak mode.                                                                                                                                                                    |
| video     | `sessionId`             | VOD: deduplication identifier. A request that repeats an identifier used within the last three days fails.                                                                                                        |
| video     | `sessionContext`        | VOD: context string passed through to callbacks.                                                                                                                                                                  |
| video     | `tasksPriority`         | VOD: task priority from -10 to 10.                                                                                                                                                                                |
| video     | `extInfo`               | VOD: reserved field for model-specific parameters, sent as-is.                                                                                                                                                    |
| video     | `assets`                | VOD: materials registered with `CreateAigcMaterial`, referenced by their `asset://` URL. VOD requires assets for images that show real people. Sent after the other file inputs.                                  |

<!-- model-capabilities:tencent-provider-options:end -->
