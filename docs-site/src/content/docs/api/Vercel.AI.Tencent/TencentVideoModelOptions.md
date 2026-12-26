---
title: "TencentVideoModelOptions"
description: "Provider-specific options for Tencent video generation, passed as providerOptions.tencent. Options apply to TokenHub Kling models (kling-video-*), VOD AIGC m..."
editUrl: false
prev: false
next: false
sidebar:
  label: "TencentVideoModelOptions"
  hidden: true
---

<a id="Vercel_AI_Tencent_TencentVideoModelOptions"></a>

Namespace: [Vercel.AI.Tencent](/api/Vercel.AI.Tencent/)


```csharp
public sealed class TencentVideoModelOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Provider-specific options for Tencent video generation, passed as `providerOptions.tencent`.
Options apply to TokenHub Kling models (`kling-video-*`), VOD AIGC models (`vod/<ModelName>/<ModelVersion>`), or both.
An option that does not apply to the selected model is ignored with a warning.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Tencent/TencentVideoModelOptions.cs#L137)

## Properties

<a id="Vercel_AI_Tencent_TencentVideoModelOptions_Assets_"></a>
<a id="Vercel_AI_Tencent_TencentVideoModelOptions_Assets"></a>

### Assets


```csharp
public IReadOnlyList<TencentVideoAsset>? Assets { get; set; }
```


VOD: registered materials, referenced by their `asset://` URL. Sent after the other file inputs.

**Value:** [IReadOnlyList&lt;TencentVideoAsset&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Tencent/TencentVideoModelOptions.cs#L213)

<a id="Vercel_AI_Tencent_TencentVideoModelOptions_Audio_"></a>
<a id="Vercel_AI_Tencent_TencentVideoModelOptions_Audio"></a>

### Audio


```csharp
public TencentVideoAudio? Audio { get; set; }
```


TokenHub Kling: where the audio comes from. Takes precedence over the top-level generateAudio.

**Value:** `TencentVideoAudio?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Tencent/TencentVideoModelOptions.cs#L150)

<a id="Vercel_AI_Tencent_TencentVideoModelOptions_CharacterOrientation_"></a>
<a id="Vercel_AI_Tencent_TencentVideoModelOptions_CharacterOrientation"></a>

### CharacterOrientation


```csharp
public TencentVideoCharacterOrientation? CharacterOrientation { get; set; }
```


TokenHub Kling motion control: where the character orientation comes from.

**Value:** `TencentVideoCharacterOrientation?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Tencent/TencentVideoModelOptions.cs#L156)

<a id="Vercel_AI_Tencent_TencentVideoModelOptions_Elements_"></a>
<a id="Vercel_AI_Tencent_TencentVideoModelOptions_Elements"></a>

### Elements


```csharp
public IReadOnlyList<TencentVideoElement>? Elements { get; set; }
```


TokenHub Kling: custom elements.

**Value:** [IReadOnlyList&lt;TencentVideoElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Tencent/TencentVideoModelOptions.cs#L159)

<a id="Vercel_AI_Tencent_TencentVideoModelOptions_EnhancePrompt_"></a>
<a id="Vercel_AI_Tencent_TencentVideoModelOptions_EnhancePrompt"></a>

### EnhancePrompt


```csharp
public bool? EnhancePrompt { get; set; }
```


VOD: whether to optimize the prompt automatically.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Tencent/TencentVideoModelOptions.cs#L177)

<a id="Vercel_AI_Tencent_TencentVideoModelOptions_EnhanceSwitch_"></a>
<a id="Vercel_AI_Tencent_TencentVideoModelOptions_EnhanceSwitch"></a>

### EnhanceSwitch


```csharp
public bool? EnhanceSwitch { get; set; }
```


VOD: whether to upscale output with video enhancement.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Tencent/TencentVideoModelOptions.cs#L195)

<a id="Vercel_AI_Tencent_TencentVideoModelOptions_Entries_"></a>
<a id="Vercel_AI_Tencent_TencentVideoModelOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Tencent/TencentVideoModelOptions.cs#L144)

<a id="Vercel_AI_Tencent_TencentVideoModelOptions_ExtInfo_"></a>
<a id="Vercel_AI_Tencent_TencentVideoModelOptions_ExtInfo"></a>

### ExtInfo


```csharp
public string? ExtInfo { get; set; }
```


VOD: reserved field for model-specific parameters, sent as is.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Tencent/TencentVideoModelOptions.cs#L210)

<a id="Vercel_AI_Tencent_TencentVideoModelOptions_ExternalTaskId_"></a>
<a id="Vercel_AI_Tencent_TencentVideoModelOptions_ExternalTaskId"></a>

### ExternalTaskId


```csharp
public string? ExternalTaskId { get; set; }
```


TokenHub Kling: custom task id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Tencent/TencentVideoModelOptions.cs#L171)

<a id="Vercel_AI_Tencent_TencentVideoModelOptions_InputComplianceCheck_"></a>
<a id="Vercel_AI_Tencent_TencentVideoModelOptions_InputComplianceCheck"></a>

### InputComplianceCheck


```csharp
public bool? InputComplianceCheck { get; set; }
```


VOD: whether to run a compliance check on the input.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Tencent/TencentVideoModelOptions.cs#L189)

<a id="Vercel_AI_Tencent_TencentVideoModelOptions_InputRegion_"></a>
<a id="Vercel_AI_Tencent_TencentVideoModelOptions_InputRegion"></a>

### InputRegion


```csharp
public TencentVideoInputRegion? InputRegion { get; set; }
```


VOD: where input files are stored.

**Value:** `TencentVideoInputRegion?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Tencent/TencentVideoModelOptions.cs#L180)

<a id="Vercel_AI_Tencent_TencentVideoModelOptions_MultiShot_"></a>
<a id="Vercel_AI_Tencent_TencentVideoModelOptions_MultiShot"></a>

### MultiShot


```csharp
public bool? MultiShot { get; set; }
```


TokenHub Kling: whether a multi-shot prompt produces multi-shot output.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Tencent/TencentVideoModelOptions.cs#L153)

<a id="Vercel_AI_Tencent_TencentVideoModelOptions_NegativePrompt_"></a>
<a id="Vercel_AI_Tencent_TencentVideoModelOptions_NegativePrompt"></a>

### NegativePrompt


```csharp
public string? NegativePrompt { get; set; }
```


VOD: prompt describing what the model should avoid.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Tencent/TencentVideoModelOptions.cs#L174)

<a id="Vercel_AI_Tencent_TencentVideoModelOptions_OffPeak_"></a>
<a id="Vercel_AI_Tencent_TencentVideoModelOptions_OffPeak"></a>

### OffPeak


```csharp
public bool? OffPeak { get; set; }
```


VOD: whether to run the task in off-peak mode.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Tencent/TencentVideoModelOptions.cs#L198)

<a id="Vercel_AI_Tencent_TencentVideoModelOptions_OutputComplianceCheck_"></a>
<a id="Vercel_AI_Tencent_TencentVideoModelOptions_OutputComplianceCheck"></a>

### OutputComplianceCheck


```csharp
public bool? OutputComplianceCheck { get; set; }
```


VOD: whether to run a compliance check on the output.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Tencent/TencentVideoModelOptions.cs#L192)

<a id="Vercel_AI_Tencent_TencentVideoModelOptions_PersonGeneration_"></a>
<a id="Vercel_AI_Tencent_TencentVideoModelOptions_PersonGeneration"></a>

### PersonGeneration


```csharp
public TencentVideoPersonGeneration? PersonGeneration { get; set; }
```


VOD: whether people may be generated.

**Value:** `TencentVideoPersonGeneration?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Tencent/TencentVideoModelOptions.cs#L186)

<a id="Vercel_AI_Tencent_TencentVideoModelOptions_ReferenceVideoType_"></a>
<a id="Vercel_AI_Tencent_TencentVideoModelOptions_ReferenceVideoType"></a>

### ReferenceVideoType


```csharp
public TencentVideoReferenceVideoType? ReferenceVideoType { get; set; }
```


How reference videos are used. TokenHub Kling omni and VOD Kling.

**Value:** `TencentVideoReferenceVideoType?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Tencent/TencentVideoModelOptions.cs#L165)

<a id="Vercel_AI_Tencent_TencentVideoModelOptions_Resolution_"></a>
<a id="Vercel_AI_Tencent_TencentVideoModelOptions_Resolution"></a>

### Resolution


```csharp
public string? Resolution { get; set; }
```


Output resolution tier, sent as is. Takes precedence over the top-level resolution. Both backends.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Tencent/TencentVideoModelOptions.cs#L147)

<a id="Vercel_AI_Tencent_TencentVideoModelOptions_SceneType_"></a>
<a id="Vercel_AI_Tencent_TencentVideoModelOptions_SceneType"></a>

### SceneType


```csharp
public string? SceneType { get; set; }
```


VOD: scenario type, for example `motion_control`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Tencent/TencentVideoModelOptions.cs#L183)

<a id="Vercel_AI_Tencent_TencentVideoModelOptions_SessionContext_"></a>
<a id="Vercel_AI_Tencent_TencentVideoModelOptions_SessionContext"></a>

### SessionContext


```csharp
public string? SessionContext { get; set; }
```


VOD: context string passed through to callbacks.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Tencent/TencentVideoModelOptions.cs#L204)

<a id="Vercel_AI_Tencent_TencentVideoModelOptions_SessionId_"></a>
<a id="Vercel_AI_Tencent_TencentVideoModelOptions_SessionId"></a>

### SessionId


```csharp
public string? SessionId { get; set; }
```


VOD: deduplication identifier.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Tencent/TencentVideoModelOptions.cs#L201)

<a id="Vercel_AI_Tencent_TencentVideoModelOptions_TasksPriority_"></a>
<a id="Vercel_AI_Tencent_TencentVideoModelOptions_TasksPriority"></a>

### TasksPriority


```csharp
public int? TasksPriority { get; set; }
```


VOD: task priority from -10 to 10.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Tencent/TencentVideoModelOptions.cs#L207)

<a id="Vercel_AI_Tencent_TencentVideoModelOptions_Voices_"></a>
<a id="Vercel_AI_Tencent_TencentVideoModelOptions_Voices"></a>

### Voices


```csharp
public IReadOnlyList<TencentVideoVoice>? Voices { get; set; }
```


TokenHub Kling omni: voices, referenced in the prompt as `@id`.

**Value:** [IReadOnlyList&lt;TencentVideoVoice&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Tencent/TencentVideoModelOptions.cs#L162)

<a id="Vercel_AI_Tencent_TencentVideoModelOptions_Watermark_"></a>
<a id="Vercel_AI_Tencent_TencentVideoModelOptions_Watermark"></a>

### Watermark


```csharp
public bool? Watermark { get; set; }
```


Whether to add a watermark (TokenHub `watermark_info`, VOD `LogoAdd`). Both backends.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Tencent/TencentVideoModelOptions.cs#L168)

## Methods

<a id="Vercel_AI_Tencent_TencentVideoModelOptions_Parse_"></a>
<a id="Vercel_AI_Tencent_TencentVideoModelOptions_Parse_System_Text_Json_JsonElement_"></a>

### Parse(JsonElement)


```csharp
public static TencentVideoModelOptions? Parse(JsonElement providerOptions)
```


Reads `providerOptions.tencent`. Returns null when absent. An invalid value throws [InvalidArgumentException](/api/Vercel.AI.Operations/InvalidArgumentException/).

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `providerOptions` | [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |

**Returns:** [TencentVideoModelOptions](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Tencent/TencentVideoModelOptions.cs#L325)

<a id="Vercel_AI_Tencent_TencentVideoModelOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_Tencent_TencentVideoModelOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Validates the options and builds the `tencent` provider options entry. Options that are not set are omitted.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

**Exceptions**

| Type | Condition |
| --- | --- |
| [InvalidArgumentException](/api/Vercel.AI.Operations/InvalidArgumentException/) | An option has a value that Tencent does not accept. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Tencent/TencentVideoModelOptions.cs#L231)
