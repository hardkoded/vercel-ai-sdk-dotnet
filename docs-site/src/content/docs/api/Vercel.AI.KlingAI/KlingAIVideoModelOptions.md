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
public sealed class KlingAIVideoModelOptions
```


The `klingai` provider options of a video call. A null value counts as not set.
Maps to `KlingAIVideoModelOptions` and its schemas in `klingai-video-model-options.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIVideoModelOptions.cs#L15)

## Constructors

<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions__ctor_"></a>
<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions__ctor"></a>

### KlingAIVideoModelOptions()


```csharp
public KlingAIVideoModelOptions()
```


Creates options to set and pass to [ToProviderOptions()](#Vercel_AI_KlingAI_KlingAIVideoModelOptions_ToProviderOptions).

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIVideoModelOptions.cs#L18)

## Properties

<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_AspectRatio_"></a>
<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_AspectRatio"></a>

### AspectRatio


```csharp
public string? AspectRatio { get; set; }
```


Kling 4.x only: `21:9`, `16:9`, `9:16`, `1:1`, `4:3`, `3:4` or `adaptive`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIVideoModelOptions.cs#L74)

<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_Audio_"></a>
<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_Audio"></a>

### Audio


```csharp
public string? Audio { get; set; }
```


Kling 4.x only: `native` or `original`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIVideoModelOptions.cs#L77)

<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_CallbackUrl_"></a>
<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_CallbackUrl"></a>

### CallbackUrl


```csharp
public string? CallbackUrl { get; set; }
```


Kling 4.x only: URL that Kling calls when the task changes.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIVideoModelOptions.cs#L92)

<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_CfgScale_"></a>
<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_CfgScale"></a>

### CfgScale


```csharp
public double? CfgScale { get; set; }
```


Flexibility of generation.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIVideoModelOptions.cs#L53)

<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_CharacterOrientation_"></a>
<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_CharacterOrientation"></a>

### CharacterOrientation


```csharp
public string? CharacterOrientation { get; set; }
```


`image` or `video`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIVideoModelOptions.cs#L44)

<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_DraftId_"></a>
<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_DraftId"></a>

### DraftId


```csharp
public string? DraftId { get; set; }
```


Kling 4.x only: the id of a draft to render in full, before its `expiresAt`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIVideoModelOptions.cs#L86)

<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_Endpoint_"></a>
<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_Endpoint"></a>

### Endpoint


```csharp
public string? Endpoint { get; set; }
```


Kling 4.x only: `text-to-video`, `image-to-video`, `omni-video` or `draft-to-video`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIVideoModelOptions.cs#L80)

<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_ExternalTaskId_"></a>
<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_ExternalTaskId"></a>

### ExternalTaskId


```csharp
public string? ExternalTaskId { get; set; }
```


Kling 4.x only: your own task id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIVideoModelOptions.cs#L95)

<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_ImageTail_"></a>
<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_ImageTail"></a>

### ImageTail


```csharp
public string? ImageTail { get; set; }
```


Last-frame image.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIVideoModelOptions.cs#L56)

<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_KeepOriginalSound_"></a>
<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_KeepOriginalSound"></a>

### KeepOriginalSound


```csharp
public string? KeepOriginalSound { get; set; }
```


`yes` or `no`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIVideoModelOptions.cs#L47)

<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_Mode_"></a>
<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_Mode"></a>

### Mode


```csharp
public string? Mode { get; set; }
```


`std` or `pro`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIVideoModelOptions.cs#L35)

<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_MultiShot_"></a>
<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_MultiShot"></a>

### MultiShot


```csharp
public bool? MultiShot { get; set; }
```


Whether to render several shots.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIVideoModelOptions.cs#L62)

<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_NegativePrompt_"></a>
<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_NegativePrompt"></a>

### NegativePrompt


```csharp
public string? NegativePrompt { get; set; }
```


Text the video should avoid.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIVideoModelOptions.cs#L50)

<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_PollIntervalMs_"></a>
<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_PollIntervalMs"></a>

### PollIntervalMs


```csharp
public double? PollIntervalMs { get; set; }
```


Polling interval in milliseconds.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIVideoModelOptions.cs#L29)

<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_PollTimeoutMs_"></a>
<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_PollTimeoutMs"></a>

### PollTimeoutMs


```csharp
public double? PollTimeoutMs { get; set; }
```


Polling timeout in milliseconds.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIVideoModelOptions.cs#L32)

<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_PromptMode_"></a>
<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_PromptMode"></a>

### PromptMode


```csharp
public string? PromptMode { get; set; }
```


Kling 4.x only: `director` or `precision`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIVideoModelOptions.cs#L83)

<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_ReferenceVideoType_"></a>
<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_ReferenceVideoType"></a>

### ReferenceVideoType


```csharp
public string? ReferenceVideoType { get; set; }
```


Kling 4.x only: `feature` or `base`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIVideoModelOptions.cs#L89)

<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_Resolution_"></a>
<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_Resolution"></a>

### Resolution


```csharp
public string? Resolution { get; set; }
```


Kling 4.x only: `480p`, `720p`, `1080p` or `4k`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIVideoModelOptions.cs#L71)

<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_ShotType_"></a>
<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_ShotType"></a>

### ShotType


```csharp
public string? ShotType { get; set; }
```


`customize` or `intelligence`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIVideoModelOptions.cs#L41)

<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_Sound_"></a>
<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_Sound"></a>

### Sound


```csharp
public string? Sound { get; set; }
```


`on` or `off`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIVideoModelOptions.cs#L38)

<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_StaticMask_"></a>
<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_StaticMask"></a>

### StaticMask


```csharp
public string? StaticMask { get; set; }
```


Static brush mask image.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIVideoModelOptions.cs#L59)

<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_VideoUrl_"></a>
<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_VideoUrl"></a>

### VideoUrl


```csharp
public string? VideoUrl { get; set; }
```


Reference video URL.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIVideoModelOptions.cs#L65)

<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_WatermarkEnabled_"></a>
<a id="Vercel_AI_KlingAI_KlingAIVideoModelOptions_WatermarkEnabled"></a>

### WatermarkEnabled


```csharp
public bool? WatermarkEnabled { get; set; }
```


Whether to add a watermark.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIVideoModelOptions.cs#L68)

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/KlingAI/KlingAIVideoModelOptions.cs#L101)
