---
title: "AlibabaVideoModelOptions"
description: "Provider options for Alibaba video generation, sent under providerOptions.alibaba. Assign it to ProviderOptions as it is. Maps to AlibabaVideoModelOptions an..."
editUrl: false
prev: false
next: false
sidebar:
  label: "AlibabaVideoModelOptions"
  hidden: true
---

<a id="Vercel_AI_Alibaba_AlibabaVideoModelOptions"></a>

Namespace: [Vercel.AI.Alibaba](/api/Vercel.AI.Alibaba/)


```csharp
public sealed class AlibabaVideoModelOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Provider options for Alibaba video generation, sent under `providerOptions.alibaba`. Assign it to
`ProviderOptions` as it is. Maps to `AlibabaVideoModelOptions` and `alibabaVideoModelOptionsSchema`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaVideoModelOptions.cs#L32)

## Properties

<a id="Vercel_AI_Alibaba_AlibabaVideoModelOptions_Audio_"></a>
<a id="Vercel_AI_Alibaba_AlibabaVideoModelOptions_Audio"></a>

### Audio


```csharp
public bool? Audio { get; set; }
```


Enable audio generation (wan2.6 I2V/R2V and wan3 models; wan2.7 models always generate audio).
Defaults to true on wan3.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaVideoModelOptions.cs#L59)

<a id="Vercel_AI_Alibaba_AlibabaVideoModelOptions_AudioUrl_"></a>
<a id="Vercel_AI_Alibaba_AlibabaVideoModelOptions_AudioUrl"></a>

### AudioUrl


```csharp
public string? AudioUrl { get; set; }
```


URL to audio file for audio-video sync (WAV/MP3, 3-30s, max 15MB).

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaVideoModelOptions.cs#L41)

<a id="Vercel_AI_Alibaba_AlibabaVideoModelOptions_Entries_"></a>
<a id="Vercel_AI_Alibaba_AlibabaVideoModelOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaVideoModelOptions.cs#L35)

<a id="Vercel_AI_Alibaba_AlibabaVideoModelOptions_Media_"></a>
<a id="Vercel_AI_Alibaba_AlibabaVideoModelOptions_Media"></a>

### Media


```csharp
public IReadOnlyList<AlibabaVideoModelOptionsMedia>? Media { get; set; }
```


Explicit media array (wan2.7 and wan3 models). Overrides the automatic mapping from
`inputReferences` and `frameImages`. Use `Image 1`, `Video 1`, etc. in prompts to
reference media items (images, videos, and audio are counted separately, in array order).
`reference_audio`, `file`, and `link` are wan3-only. `file` and `link` have no
top-level call option, so they can only be passed here; audio references can also be passed as
`inputReferences` with an `audio/*` media type. wan3 also rejects mixing `reference_*`/`file`/`link` with
`first_frame`/`last_frame`.

**Value:** [IReadOnlyList&lt;AlibabaVideoModelOptionsMedia&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaVideoModelOptions.cs#L76)

<a id="Vercel_AI_Alibaba_AlibabaVideoModelOptions_NegativePrompt_"></a>
<a id="Vercel_AI_Alibaba_AlibabaVideoModelOptions_NegativePrompt"></a>

### NegativePrompt


```csharp
public string? NegativePrompt { get; set; }
```


Negative prompt to specify what to avoid (max 500 chars).

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaVideoModelOptions.cs#L38)

<a id="Vercel_AI_Alibaba_AlibabaVideoModelOptions_OutputFormat_"></a>
<a id="Vercel_AI_Alibaba_AlibabaVideoModelOptions_OutputFormat"></a>

### OutputFormat


```csharp
public AlibabaVideoOutputFormat? OutputFormat { get; set; }
```


Output container for wan3 models such as HappyWan: mp4 (the default) or mov.

**Value:** `AlibabaVideoOutputFormat?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaVideoModelOptions.cs#L100)

<a id="Vercel_AI_Alibaba_AlibabaVideoModelOptions_PollIntervalMs_"></a>
<a id="Vercel_AI_Alibaba_AlibabaVideoModelOptions_PollIntervalMs"></a>

### PollIntervalMs


```csharp
public double? PollIntervalMs { get; set; }
```


Polling interval in milliseconds. Defaults to 5000 (5 seconds).

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaVideoModelOptions.cs#L103)

<a id="Vercel_AI_Alibaba_AlibabaVideoModelOptions_PollTimeoutMs_"></a>
<a id="Vercel_AI_Alibaba_AlibabaVideoModelOptions_PollTimeoutMs"></a>

### PollTimeoutMs


```csharp
public double? PollTimeoutMs { get; set; }
```


Maximum wait time in milliseconds for video generation. Defaults to 600000 (10 minutes).

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaVideoModelOptions.cs#L106)

<a id="Vercel_AI_Alibaba_AlibabaVideoModelOptions_PromptExtend_"></a>
<a id="Vercel_AI_Alibaba_AlibabaVideoModelOptions_PromptExtend"></a>

### PromptExtend


```csharp
public bool? PromptExtend { get; set; }
```


Enable prompt extension/rewriting for better generation. Defaults to true.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaVideoModelOptions.cs#L44)

<a id="Vercel_AI_Alibaba_AlibabaVideoModelOptions_Ratio_"></a>
<a id="Vercel_AI_Alibaba_AlibabaVideoModelOptions_Ratio"></a>

### Ratio


```csharp
public AlibabaVideoRatio? Ratio { get; set; }
```


Aspect ratio (wan2.7 text-to-video and reference-to-video models, and every wan3 generation).
[Adaptive](/api/Vercel.AI.Alibaba/AlibabaVideoRatio/#Vercel_AI_Alibaba_AlibabaVideoRatio_Adaptive) and [Ratio21x9](/api/Vercel.AI.Alibaba/AlibabaVideoRatio/#Vercel_AI_Alibaba_AlibabaVideoRatio_Ratio21x9) are wan3-only, and adaptive is its default.

**Value:** `AlibabaVideoRatio?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaVideoModelOptions.cs#L82)

<a id="Vercel_AI_Alibaba_AlibabaVideoModelOptions_ReferenceTaskType_"></a>
<a id="Vercel_AI_Alibaba_AlibabaVideoModelOptions_ReferenceTaskType"></a>

### ReferenceTaskType


```csharp
public AlibabaVideoReferenceTaskType? ReferenceTaskType { get; set; }
```


Task type for wan3 models such as HappyWan. `auto` (the default) infers the task from the media.
`edit` changes an input video and requires `ratio: 'adaptive'` and `duration: -1`.
`extend` continues an input video and requires `ratio: 'adaptive'`. Text-to-video and
image-to-video requests must use `auto`. One of `auto`, `reference`, `edit`,
`extend`.

**Value:** `AlibabaVideoReferenceTaskType?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaVideoModelOptions.cs#L91)

<a id="Vercel_AI_Alibaba_AlibabaVideoModelOptions_ReferenceUrls_"></a>
<a id="Vercel_AI_Alibaba_AlibabaVideoModelOptions_ReferenceUrls"></a>

### ReferenceUrls


```csharp
public IReadOnlyList<string>? ReferenceUrls { get; set; }
```


Reference URLs for reference-to-video mode (wan2.6 models). Array of URLs to images (0-5) and/or
videos (0-3), max 5 total. Use character identifiers (character1, character2) in prompts to reference them.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaVideoModelOptions.cs#L65)

<a id="Vercel_AI_Alibaba_AlibabaVideoModelOptions_ReturnLastFrame_"></a>
<a id="Vercel_AI_Alibaba_AlibabaVideoModelOptions_ReturnLastFrame"></a>

### ReturnLastFrame


```csharp
public bool? ReturnLastFrame { get; set; }
```


Return the last frame of the generated video as a JPEG (wan3 models such as HappyWan). Its URL is
returned as `providerMetadata.alibaba.lastFrameUrl`. Defaults to false.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaVideoModelOptions.cs#L97)

<a id="Vercel_AI_Alibaba_AlibabaVideoModelOptions_ShotType_"></a>
<a id="Vercel_AI_Alibaba_AlibabaVideoModelOptions_ShotType"></a>

### ShotType


```csharp
public AlibabaVideoShotType? ShotType { get; set; }
```


Shot type: single-shot or multi-shot narrative
(wan2.6 and earlier; wan2.7 models describe shot structure in the prompt).

**Value:** `AlibabaVideoShotType?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaVideoModelOptions.cs#L50)

<a id="Vercel_AI_Alibaba_AlibabaVideoModelOptions_Watermark_"></a>
<a id="Vercel_AI_Alibaba_AlibabaVideoModelOptions_Watermark"></a>

### Watermark


```csharp
public bool? Watermark { get; set; }
```


Whether to add watermark to generated video. Defaults to false.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaVideoModelOptions.cs#L53)

## Methods

<a id="Vercel_AI_Alibaba_AlibabaVideoModelOptions_Parse_"></a>
<a id="Vercel_AI_Alibaba_AlibabaVideoModelOptions_Parse_System_Text_Json_JsonElement_"></a>

### Parse(JsonElement)


```csharp
public static AlibabaVideoModelOptions? Parse(JsonElement providerOptions)
```


Reads `providerOptions.alibaba`. Returns null when absent. An invalid value throws
[InvalidArgumentException](/api/Vercel.AI.Operations/InvalidArgumentException/). Unknown keys are allowed, like `z.looseObject`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `providerOptions` | [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |

**Returns:** [AlibabaVideoModelOptions](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaVideoModelOptions.cs#L238)

<a id="Vercel_AI_Alibaba_AlibabaVideoModelOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_Alibaba_AlibabaVideoModelOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Validates the options and returns them under `alibaba`. Options that are not set are omitted.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

**Exceptions**

| Type | Condition |
| --- | --- |
| [InvalidArgumentException](/api/Vercel.AI.Operations/InvalidArgumentException/) | An option has the wrong value. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaVideoModelOptions.cs#L110)
