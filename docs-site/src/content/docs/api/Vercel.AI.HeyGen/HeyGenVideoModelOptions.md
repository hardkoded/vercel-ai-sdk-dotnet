---
title: "HeyGenVideoModelOptions"
description: "The heygen provider options of a video call. Assign it to ProviderOptions as it is. Maps to HeyGenVideoModelOptions of heygen-video-model-options.ts."
editUrl: false
prev: false
next: false
sidebar:
  label: "HeyGenVideoModelOptions"
  hidden: true
---

<a id="Vercel_AI_HeyGen_HeyGenVideoModelOptions"></a>

Namespace: [Vercel.AI.HeyGen](/api/Vercel.AI.HeyGen/)


```csharp
public sealed class HeyGenVideoModelOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


The `heygen` provider options of a video call. Assign it to `ProviderOptions` as it is.
Maps to `HeyGenVideoModelOptions` of `heygen-video-model-options.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/HeyGen/HeyGenVideoModelOptions.cs#L112)

## Properties

<a id="Vercel_AI_HeyGen_HeyGenVideoModelOptions_Entries_"></a>
<a id="Vercel_AI_HeyGen_HeyGenVideoModelOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/HeyGen/HeyGenVideoModelOptions.cs#L130)

<a id="Vercel_AI_HeyGen_HeyGenVideoModelOptions_Image_"></a>
<a id="Vercel_AI_HeyGen_HeyGenVideoModelOptions_Image"></a>

### Image


```csharp
public HeyGenVideoAsset? Image { get; set; }
```


First frame, including an existing HeyGen asset. It cannot be combined with a standard image.

**Value:** [HeyGenVideoAsset](/api/Vercel.AI.HeyGen/HeyGenVideoAsset/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/HeyGen/HeyGenVideoModelOptions.cs#L142)

<a id="Vercel_AI_HeyGen_HeyGenVideoModelOptions_Mode_"></a>
<a id="Vercel_AI_HeyGen_HeyGenVideoModelOptions_Mode"></a>

### Mode


```csharp
public HeyGenVideoMode? Mode { get; set; }
```


How the video is generated. Inferred from the supplied image and references when not set.

**Value:** `HeyGenVideoMode?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/HeyGen/HeyGenVideoModelOptions.cs#L133)

<a id="Vercel_AI_HeyGen_HeyGenVideoModelOptions_PromptEnhancement_"></a>
<a id="Vercel_AI_HeyGen_HeyGenVideoModelOptions_PromptEnhancement"></a>

### PromptEnhancement


```csharp
public HeyGenPromptEnhancement? PromptEnhancement { get; set; }
```


How the prompt is enhanced. Defaults to quality. Use disabled to preserve the original prompt.

**Value:** `HeyGenPromptEnhancement?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/HeyGen/HeyGenVideoModelOptions.cs#L139)

<a id="Vercel_AI_HeyGen_HeyGenVideoModelOptions_ReferenceAudio_"></a>
<a id="Vercel_AI_HeyGen_HeyGenVideoModelOptions_ReferenceAudio"></a>

### ReferenceAudio


```csharp
public IReadOnlyList<HeyGenVideoAsset>? ReferenceAudio { get; set; }
```


Additional reference audio, up to 3.

**Value:** [IReadOnlyList&lt;HeyGenVideoAsset&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/HeyGen/HeyGenVideoModelOptions.cs#L151)

<a id="Vercel_AI_HeyGen_HeyGenVideoModelOptions_ReferenceImages_"></a>
<a id="Vercel_AI_HeyGen_HeyGenVideoModelOptions_ReferenceImages"></a>

### ReferenceImages


```csharp
public IReadOnlyList<HeyGenVideoAsset>? ReferenceImages { get; set; }
```


Additional reference images, up to 9, appended after the standard input references of the same kind.

**Value:** [IReadOnlyList&lt;HeyGenVideoAsset&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/HeyGen/HeyGenVideoModelOptions.cs#L145)

<a id="Vercel_AI_HeyGen_HeyGenVideoModelOptions_ReferenceVideos_"></a>
<a id="Vercel_AI_HeyGen_HeyGenVideoModelOptions_ReferenceVideos"></a>

### ReferenceVideos


```csharp
public IReadOnlyList<HeyGenVideoAsset>? ReferenceVideos { get; set; }
```


Additional reference videos, up to 3.

**Value:** [IReadOnlyList&lt;HeyGenVideoAsset&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/HeyGen/HeyGenVideoModelOptions.cs#L148)

<a id="Vercel_AI_HeyGen_HeyGenVideoModelOptions_Resolution_"></a>
<a id="Vercel_AI_HeyGen_HeyGenVideoModelOptions_Resolution"></a>

### Resolution


```csharp
public HeyGenVideoResolution? Resolution { get; set; }
```


Output size class. Takes precedence over the standard resolution option.

**Value:** `HeyGenVideoResolution?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/HeyGen/HeyGenVideoModelOptions.cs#L136)

## Methods

<a id="Vercel_AI_HeyGen_HeyGenVideoModelOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_HeyGen_HeyGenVideoModelOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Validates the options and builds the `heygen` provider options entry. Options that are not set are omitted.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

**Exceptions**

| Type | Condition |
| --- | --- |
| [InvalidArgumentException](/api/Vercel.AI.Operations/InvalidArgumentException/) | An option has a value that HeyGen does not accept. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/HeyGen/HeyGenVideoModelOptions.cs#L157)
