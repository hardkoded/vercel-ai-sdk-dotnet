---
title: "ByteDanceVideoModelOptions"
description: "ByteDance video options. Assign it to ProviderOptions as it is. Maps to ByteDanceVideoModelOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "ByteDanceVideoModelOptions"
  hidden: true
---

<a id="Vercel_AI_ByteDance_ByteDanceVideoModelOptions"></a>

Namespace: [Vercel.AI.ByteDance](/api/Vercel.AI.ByteDance/)


```csharp
public sealed class ByteDanceVideoModelOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


ByteDance video options. Assign it to `ProviderOptions` as it is. Maps to `ByteDanceVideoModelOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ByteDance/ByteDanceVideoModelOptions.cs#L52)

## Properties

<a id="Vercel_AI_ByteDance_ByteDanceVideoModelOptions_AdditionalProperties_"></a>
<a id="Vercel_AI_ByteDance_ByteDanceVideoModelOptions_AdditionalProperties"></a>

### AdditionalProperties


```csharp
public IReadOnlyDictionary<string, JsonElement>? AdditionalProperties { get; set; }
```


Options this class does not model, sent as they are. A typed property wins over the same key.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ByteDance/ByteDanceVideoModelOptions.cs#L131)

<a id="Vercel_AI_ByteDance_ByteDanceVideoModelOptions_CameraFixed_"></a>
<a id="Vercel_AI_ByteDance_ByteDanceVideoModelOptions_CameraFixed"></a>

### CameraFixed


```csharp
public bool? CameraFixed { get; set; }
```


Keeps the camera fixed.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ByteDance/ByteDanceVideoModelOptions.cs#L95)

<a id="Vercel_AI_ByteDance_ByteDanceVideoModelOptions_Draft_"></a>
<a id="Vercel_AI_ByteDance_ByteDanceVideoModelOptions_Draft"></a>

### Draft


```csharp
public bool? Draft { get; set; }
```


Generates a draft.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ByteDance/ByteDanceVideoModelOptions.cs#L104)

<a id="Vercel_AI_ByteDance_ByteDanceVideoModelOptions_Entries_"></a>
<a id="Vercel_AI_ByteDance_ByteDanceVideoModelOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ByteDance/ByteDanceVideoModelOptions.cs#L86)

<a id="Vercel_AI_ByteDance_ByteDanceVideoModelOptions_GenerateAudio_"></a>
<a id="Vercel_AI_ByteDance_ByteDanceVideoModelOptions_GenerateAudio"></a>

### GenerateAudio


```csharp
public bool? GenerateAudio { get; set; }
```


Generates audio. The top-level setting wins.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ByteDance/ByteDanceVideoModelOptions.cs#L92)

<a id="Vercel_AI_ByteDance_ByteDanceVideoModelOptions_LastFrameImage_"></a>
<a id="Vercel_AI_ByteDance_ByteDanceVideoModelOptions_LastFrameImage"></a>

### LastFrameImage


```csharp
public string? LastFrameImage { get; set; }
```


Image of the last frame.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ByteDance/ByteDanceVideoModelOptions.cs#L113)

<a id="Vercel_AI_ByteDance_ByteDanceVideoModelOptions_OmniReferenceTaskType_"></a>
<a id="Vercel_AI_ByteDance_ByteDanceVideoModelOptions_OmniReferenceTaskType"></a>

### OmniReferenceTaskType


```csharp
public ByteDanceOmniReferenceTaskType? OmniReferenceTaskType { get; set; }
```


Seedance 2.5 and later omni reference task type.

**Value:** `ByteDanceOmniReferenceTaskType?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ByteDance/ByteDanceVideoModelOptions.cs#L107)

<a id="Vercel_AI_ByteDance_ByteDanceVideoModelOptions_OutputFormat_"></a>
<a id="Vercel_AI_ByteDance_ByteDanceVideoModelOptions_OutputFormat"></a>

### OutputFormat


```csharp
public ByteDanceVideoOutputFormat? OutputFormat { get; set; }
```


Container of the generated video.

**Value:** `ByteDanceVideoOutputFormat?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ByteDance/ByteDanceVideoModelOptions.cs#L110)

<a id="Vercel_AI_ByteDance_ByteDanceVideoModelOptions_PollIntervalMs_"></a>
<a id="Vercel_AI_ByteDance_ByteDanceVideoModelOptions_PollIntervalMs"></a>

### PollIntervalMs


```csharp
public double? PollIntervalMs { get; set; }
```


Deprecated and ignored with a warning.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ByteDance/ByteDanceVideoModelOptions.cs#L125)

<a id="Vercel_AI_ByteDance_ByteDanceVideoModelOptions_PollTimeoutMs_"></a>
<a id="Vercel_AI_ByteDance_ByteDanceVideoModelOptions_PollTimeoutMs"></a>

### PollTimeoutMs


```csharp
public double? PollTimeoutMs { get; set; }
```


Deprecated and ignored with a warning.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ByteDance/ByteDanceVideoModelOptions.cs#L128)

<a id="Vercel_AI_ByteDance_ByteDanceVideoModelOptions_ReferenceAudio_"></a>
<a id="Vercel_AI_ByteDance_ByteDanceVideoModelOptions_ReferenceAudio"></a>

### ReferenceAudio


```csharp
public IReadOnlyList<string>? ReferenceAudio { get; set; }
```


Reference audio.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ByteDance/ByteDanceVideoModelOptions.cs#L122)

<a id="Vercel_AI_ByteDance_ByteDanceVideoModelOptions_ReferenceImages_"></a>
<a id="Vercel_AI_ByteDance_ByteDanceVideoModelOptions_ReferenceImages"></a>

### ReferenceImages


```csharp
public IReadOnlyList<string>? ReferenceImages { get; set; }
```


Reference images.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ByteDance/ByteDanceVideoModelOptions.cs#L116)

<a id="Vercel_AI_ByteDance_ByteDanceVideoModelOptions_ReferenceVideos_"></a>
<a id="Vercel_AI_ByteDance_ByteDanceVideoModelOptions_ReferenceVideos"></a>

### ReferenceVideos


```csharp
public IReadOnlyList<string>? ReferenceVideos { get; set; }
```


Reference videos.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ByteDance/ByteDanceVideoModelOptions.cs#L119)

<a id="Vercel_AI_ByteDance_ByteDanceVideoModelOptions_ReturnLastFrame_"></a>
<a id="Vercel_AI_ByteDance_ByteDanceVideoModelOptions_ReturnLastFrame"></a>

### ReturnLastFrame


```csharp
public bool? ReturnLastFrame { get; set; }
```


Returns the last frame.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ByteDance/ByteDanceVideoModelOptions.cs#L98)

<a id="Vercel_AI_ByteDance_ByteDanceVideoModelOptions_ServiceTier_"></a>
<a id="Vercel_AI_ByteDance_ByteDanceVideoModelOptions_ServiceTier"></a>

### ServiceTier


```csharp
public ByteDanceServiceTier? ServiceTier { get; set; }
```


Service tier.

**Value:** `ByteDanceServiceTier?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ByteDance/ByteDanceVideoModelOptions.cs#L101)

<a id="Vercel_AI_ByteDance_ByteDanceVideoModelOptions_Watermark_"></a>
<a id="Vercel_AI_ByteDance_ByteDanceVideoModelOptions_Watermark"></a>

### Watermark


```csharp
public bool? Watermark { get; set; }
```


Adds a watermark.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ByteDance/ByteDanceVideoModelOptions.cs#L89)

## Methods

<a id="Vercel_AI_ByteDance_ByteDanceVideoModelOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_ByteDance_ByteDanceVideoModelOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Returns the options under `bytedance`. Options that are not set are omitted.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ByteDance/ByteDanceVideoModelOptions.cs#L134)
