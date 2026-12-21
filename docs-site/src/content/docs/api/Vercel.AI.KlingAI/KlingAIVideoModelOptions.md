---
title: "KlingAIVideoModelOptions"
description: "The klingai provider options of a video call. A null value counts as not set. Maps to KlingAIVideoModelOptions and its schemas in klingai-video-model-options..."
editUrl: false
prev: false
next: false
sidebar:
  label: "KlingAIVideoModelOptions"
  hidden: true
---

<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions"></a>

Namespace: [Vercel.AI.KlingAI](/api/Vercel.AI.KlingAI/)


```csharp
public sealed class KlingAIVideoModelOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


The `klingai` provider options of a video call. A null value counts as not set.
Maps to `KlingAIVideoModelOptions` and its schemas in `klingai-video-model-options.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIVideoModelOptions.cs#L309)

## Constructors

<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions__ctor_"></a>
<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions__ctor"></a>

### KlingAIVideoModelOptions()


```csharp
public KlingAIVideoModelOptions()
```


Creates options to set and pass to [ToProviderOptions()](#Vercel_AI_KlingAI_KlingAIVideoModelOptions_ToProviderOptions).

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIVideoModelOptions.cs#L315)

## Properties

<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_AspectRatio_"></a>
<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_AspectRatio"></a>

### AspectRatio


```csharp
public KlingAIVideoAspectRatio? AspectRatio { get; set; }
```


Kling 4.x only: the aspect ratio. It takes precedence over the top-level aspect ratio.

**Value:** `KlingAIVideoAspectRatio?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIVideoModelOptions.cs#L432)

<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_Audio_"></a>
<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_Audio"></a>

### Audio


```csharp
public KlingAIVideoAudio? Audio { get; set; }
```


Kling 4.x only: where the audio comes from.

**Value:** `KlingAIVideoAudio?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIVideoModelOptions.cs#L435)

<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_CallbackUrl_"></a>
<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_CallbackUrl"></a>

### CallbackUrl


```csharp
public string? CallbackUrl { get; set; }
```


Kling 4.x only: URL that Kling calls when the task changes.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIVideoModelOptions.cs#L456)

<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_CameraControl_"></a>
<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_CameraControl"></a>

### CameraControl


```csharp
public KlingAICameraControl? CameraControl { get; set; }
```


Camera movement of a text-to-video or image-to-video call.

**Value:** [KlingAICameraControl](/api/Vercel.AI.KlingAI/KlingAICameraControl/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIVideoModelOptions.cs#L399)

<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_CfgScale_"></a>
<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_CfgScale"></a>

### CfgScale


```csharp
public double? CfgScale { get; set; }
```


Flexibility of generation.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIVideoModelOptions.cs#L396)

<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_CharacterOrientation_"></a>
<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_CharacterOrientation"></a>

### CharacterOrientation


```csharp
public KlingAICharacterOrientation? CharacterOrientation { get; set; }
```


Where the orientation of the character comes from, for motion control.

**Value:** `KlingAICharacterOrientation?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIVideoModelOptions.cs#L387)

<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_Contents_"></a>
<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_Contents"></a>

### Contents


```csharp
public IReadOnlyList<KlingAIV4VideoContent>? Contents { get; set; }
```


Kling 4.x only: the ordered contents of the request: prompt text, frames, reference media and elements.

**Value:** [IReadOnlyList&lt;KlingAIV4VideoContent&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIVideoModelOptions.cs#L450)

<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_DraftId_"></a>
<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_DraftId"></a>

### DraftId


```csharp
public string? DraftId { get; set; }
```


Kling 4.x only: the id of a draft to render in full, before its `expiresAt`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIVideoModelOptions.cs#L444)

<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_DynamicMasks_"></a>
<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_DynamicMasks"></a>

### DynamicMasks


```csharp
public IReadOnlyList<KlingAIDynamicMask>? DynamicMasks { get; set; }
```


Dynamic brush masks with their motion trajectories.

**Value:** [IReadOnlyList&lt;KlingAIDynamicMask&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIVideoModelOptions.cs#L408)

<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_ElementList_"></a>
<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_ElementList"></a>

### ElementList


```csharp
public IReadOnlyList<KlingAIElementListItem>? ElementList { get; set; }
```


Element control: the elements that appear in the video.

**Value:** [IReadOnlyList&lt;KlingAIElementListItem&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIVideoModelOptions.cs#L417)

<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_Elements_"></a>
<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_Elements"></a>

### Elements


```csharp
public IReadOnlyList<KlingAIElement>? Elements { get; set; }
```


Kling 4.x only: elements of the request.

**Value:** [IReadOnlyList&lt;KlingAIElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIVideoModelOptions.cs#L453)

<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_Endpoint_"></a>
<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_Endpoint"></a>

### Endpoint


```csharp
public KlingAIVideoEndpoint? Endpoint { get; set; }
```


Kling 4.x only: the endpoint to call, instead of the one picked from the inputs.

**Value:** `KlingAIVideoEndpoint?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIVideoModelOptions.cs#L438)

<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_Entries_"></a>
<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIVideoModelOptions.cs#L312)

<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_ExternalTaskId_"></a>
<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_ExternalTaskId"></a>

### ExternalTaskId


```csharp
public string? ExternalTaskId { get; set; }
```


Kling 4.x only: your own task id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIVideoModelOptions.cs#L459)

<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_ImageTail_"></a>
<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_ImageTail"></a>

### ImageTail


```csharp
public string? ImageTail { get; set; }
```


Last-frame image.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIVideoModelOptions.cs#L402)

<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_KeepOriginalSound_"></a>
<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_KeepOriginalSound"></a>

### KeepOriginalSound


```csharp
public KlingAIKeepOriginalSound? KeepOriginalSound { get; set; }
```


Whether motion control keeps the sound of the reference video.

**Value:** `KlingAIKeepOriginalSound?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIVideoModelOptions.cs#L390)

<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_Mode_"></a>
<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_Mode"></a>

### Mode


```csharp
public KlingAIVideoMode? Mode { get; set; }
```


Generation mode: standard or professional.

**Value:** `KlingAIVideoMode?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIVideoModelOptions.cs#L378)

<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_MultiPrompt_"></a>
<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_MultiPrompt"></a>

### MultiPrompt


```csharp
public IReadOnlyList<KlingAIMultiPromptItem>? MultiPrompt { get; set; }
```


The prompt, index and duration of each shot, for a multi-shot call.

**Value:** [IReadOnlyList&lt;KlingAIMultiPromptItem&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIVideoModelOptions.cs#L414)

<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_MultiShot_"></a>
<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_MultiShot"></a>

### MultiShot


```csharp
public bool? MultiShot { get; set; }
```


Whether to render several shots.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIVideoModelOptions.cs#L411)

<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_NegativePrompt_"></a>
<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_NegativePrompt"></a>

### NegativePrompt


```csharp
public string? NegativePrompt { get; set; }
```


Text the video should avoid.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIVideoModelOptions.cs#L393)

<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_PollIntervalMs_"></a>
<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_PollIntervalMs"></a>

### PollIntervalMs


```csharp
public double? PollIntervalMs { get; set; }
```


Polling interval in milliseconds.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIVideoModelOptions.cs#L372)

<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_PollTimeoutMs_"></a>
<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_PollTimeoutMs"></a>

### PollTimeoutMs


```csharp
public double? PollTimeoutMs { get; set; }
```


Polling timeout in milliseconds.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIVideoModelOptions.cs#L375)

<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_PromptMode_"></a>
<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_PromptMode"></a>

### PromptMode


```csharp
public KlingAIPromptMode? PromptMode { get; set; }
```


Kling 4.x only: how the prompt is read.

**Value:** `KlingAIPromptMode?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIVideoModelOptions.cs#L441)

<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_ReferenceVideoType_"></a>
<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_ReferenceVideoType"></a>

### ReferenceVideoType


```csharp
public KlingAIReferenceVideoType? ReferenceVideoType { get; set; }
```


Kling 4.x only: whether a reference video gives a feature or the base of an edit.

**Value:** `KlingAIReferenceVideoType?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIVideoModelOptions.cs#L447)

<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_Resolution_"></a>
<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_Resolution"></a>

### Resolution


```csharp
public KlingAIVideoResolution? Resolution { get; set; }
```


Kling 4.x only: the output resolution.

**Value:** `KlingAIVideoResolution?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIVideoModelOptions.cs#L429)

<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_ShotType_"></a>
<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_ShotType"></a>

### ShotType


```csharp
public KlingAIShotType? ShotType { get; set; }
```


How multi-shot prompts are split into shots.

**Value:** `KlingAIShotType?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIVideoModelOptions.cs#L384)

<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_Sound_"></a>
<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_Sound"></a>

### Sound


```csharp
public KlingAIVideoSound? Sound { get; set; }
```


Whether the video has generated sound.

**Value:** `KlingAIVideoSound?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIVideoModelOptions.cs#L381)

<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_StaticMask_"></a>
<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_StaticMask"></a>

### StaticMask


```csharp
public string? StaticMask { get; set; }
```


Static brush mask image.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIVideoModelOptions.cs#L405)

<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_VideoUrl_"></a>
<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_VideoUrl"></a>

### VideoUrl


```csharp
public string? VideoUrl { get; set; }
```


Reference video URL.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIVideoModelOptions.cs#L423)

<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_VoiceList_"></a>
<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_VoiceList"></a>

### VoiceList


```csharp
public IReadOnlyList<KlingAIVoiceListItem>? VoiceList { get; set; }
```


Voice control: the voices of the video.

**Value:** [IReadOnlyList&lt;KlingAIVoiceListItem&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIVideoModelOptions.cs#L420)

<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_WatermarkEnabled_"></a>
<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_WatermarkEnabled"></a>

### WatermarkEnabled


```csharp
public bool? WatermarkEnabled { get; set; }
```


Whether to add a watermark.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIVideoModelOptions.cs#L426)

## Methods

<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Validates the options and builds the `klingai` provider options entry. Options that are not set are omitted.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

**Exceptions**

| Type | Condition |
| --- | --- |
| [InvalidArgumentException](/api/Vercel.AI.Operations/InvalidArgumentException/) | An option has a value that Kling AI does not accept. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIVideoModelOptions.cs#L465)
