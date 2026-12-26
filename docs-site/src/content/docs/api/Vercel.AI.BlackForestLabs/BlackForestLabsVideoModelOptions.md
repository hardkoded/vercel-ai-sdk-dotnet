---
title: "BlackForestLabsVideoModelOptions"
description: "The blackForestLabs provider options of a video call. Assign it to ProviderOptions as it is. Maps to BlackForestLabsVideoModelOptions of black-forest-labs-vi..."
editUrl: false
prev: false
next: false
sidebar:
  label: "BlackForestLabsVideoModelOptions"
  hidden: true
---

<a id="Vercel_AI_BlackForestLabs_BlackForestLabsVideoModelOptions"></a>

Namespace: [Vercel.AI.BlackForestLabs](/api/Vercel.AI.BlackForestLabs/)


```csharp
public sealed class BlackForestLabsVideoModelOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


The `blackForestLabs` provider options of a video call. Assign it to `ProviderOptions` as it is.
Maps to `BlackForestLabsVideoModelOptions` of `black-forest-labs-video-model-options.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/BlackForestLabs/BlackForestLabsVideoModelOptions.cs#L100)

## Properties

<a id="Vercel_AI_BlackForestLabs_BlackForestLabsVideoModelOptions_AspectRatio_"></a>
<a id="Vercel_AI_BlackForestLabs_BlackForestLabsVideoModelOptions_AspectRatio"></a>

### AspectRatio


```csharp
public BlackForestLabsVideoAspectRatio? AspectRatio { get; set; }
```


Aspect ratio of the generated video. Takes precedence over the top-level aspect ratio, and unlike it can be
`auto`. `9:21` needs FLUX 3.1 video.

**Value:** `BlackForestLabsVideoAspectRatio?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/BlackForestLabs/BlackForestLabsVideoModelOptions.cs#L134)

<a id="Vercel_AI_BlackForestLabs_BlackForestLabsVideoModelOptions_Draft_"></a>
<a id="Vercel_AI_BlackForestLabs_BlackForestLabsVideoModelOptions_Draft"></a>

### Draft


```csharp
public bool? Draft { get; set; }
```


Renders a fast, lower-quality preview instead of the finished video. Defaults to false. `flux-3-video` only.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/BlackForestLabs/BlackForestLabsVideoModelOptions.cs#L151)

<a id="Vercel_AI_BlackForestLabs_BlackForestLabsVideoModelOptions_DraftCache_"></a>
<a id="Vercel_AI_BlackForestLabs_BlackForestLabsVideoModelOptions_DraftCache"></a>

### DraftCache


```csharp
public string? DraftCache { get; set; }
```


Encrypted draft-cache bundle from a prior draft generation, which switches the request to draft-enhance mode: either
the base64-encoded `.bin` from the draft's `draftCache` URL, or that URL itself while it is valid.
`flux-3-video` only.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/BlackForestLabs/BlackForestLabsVideoModelOptions.cs#L158)

<a id="Vercel_AI_BlackForestLabs_BlackForestLabsVideoModelOptions_Entries_"></a>
<a id="Vercel_AI_BlackForestLabs_BlackForestLabsVideoModelOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/BlackForestLabs/BlackForestLabsVideoModelOptions.cs#L122)

<a id="Vercel_AI_BlackForestLabs_BlackForestLabsVideoModelOptions_Keyframes_"></a>
<a id="Vercel_AI_BlackForestLabs_BlackForestLabsVideoModelOptions_Keyframes"></a>

### Keyframes


```csharp
public IReadOnlyList<BlackForestLabsVideoKeyframe>? Keyframes { get; set; }
```


Keyframes for image-to-video generation, for the shapes the top-level image and frame images cannot express: more
than two images, or images pinned to a specific second. One to ten. They take precedence over both. One image opens
the clip, two open and close it, and with more the extras are spaced evenly in between. Three or more plain images
need an explicit duration. `flux-3-video` only.

**Value:** [IReadOnlyList&lt;BlackForestLabsVideoKeyframe&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/BlackForestLabs/BlackForestLabsVideoModelOptions.cs#L142)

<a id="Vercel_AI_BlackForestLabs_BlackForestLabsVideoModelOptions_Mode_"></a>
<a id="Vercel_AI_BlackForestLabs_BlackForestLabsVideoModelOptions_Mode"></a>

### Mode


```csharp
public BlackForestLabsVideoMode? Mode { get; set; }
```


Speed and quality trade-off of FLUX 3.1 video. Not supported by `flux-3-video`.

**Value:** `BlackForestLabsVideoMode?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/BlackForestLabs/BlackForestLabsVideoModelOptions.cs#L164)

<a id="Vercel_AI_BlackForestLabs_BlackForestLabsVideoModelOptions_Resolution_"></a>
<a id="Vercel_AI_BlackForestLabs_BlackForestLabsVideoModelOptions_Resolution"></a>

### Resolution


```csharp
public BlackForestLabsVideoResolution? Resolution { get; set; }
```


Output resolution tier: `hd` or `fhd`, plus `qhd` and `uhd` on FLUX 3.1 video. Takes precedence
over the top-level resolution.

**Value:** `BlackForestLabsVideoResolution?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/BlackForestLabs/BlackForestLabsVideoModelOptions.cs#L128)

<a id="Vercel_AI_BlackForestLabs_BlackForestLabsVideoModelOptions_SafetyTolerance_"></a>
<a id="Vercel_AI_BlackForestLabs_BlackForestLabsVideoModelOptions_SafetyTolerance"></a>

### SafetyTolerance


```csharp
public int? SafetyTolerance { get; set; }
```


Moderation strictness from 0 (strictest). Defaults to 2. FLUX 3 video accepts up to 4. FLUX 3.1 video accepts up
to 6 with an approved organization moderation policy, and up to 4 otherwise.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/BlackForestLabs/BlackForestLabsVideoModelOptions.cs#L148)

<a id="Vercel_AI_BlackForestLabs_BlackForestLabsVideoModelOptions_Version_"></a>
<a id="Vercel_AI_BlackForestLabs_BlackForestLabsVideoModelOptions_Version"></a>

### Version


```csharp
public BlackForestLabsVideoVersion? Version { get; set; }
```


The model version to pin. Only [Latest](/api/Vercel.AI.BlackForestLabs/BlackForestLabsVideoVersion/#Vercel_AI_BlackForestLabs_BlackForestLabsVideoVersion_Latest) is available today.

**Value:** `BlackForestLabsVideoVersion?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/BlackForestLabs/BlackForestLabsVideoModelOptions.cs#L161)

## Methods

<a id="Vercel_AI_BlackForestLabs_BlackForestLabsVideoModelOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_BlackForestLabs_BlackForestLabsVideoModelOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Validates the options and builds the `blackForestLabs` provider options entry. Options that are not set are
omitted. A value that only the older `flux-3-video` model rejects is checked when the model reads it.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

**Exceptions**

| Type | Condition |
| --- | --- |
| [InvalidArgumentException](/api/Vercel.AI.Operations/InvalidArgumentException/) | An option has a value that Black Forest Labs does not accept. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/BlackForestLabs/BlackForestLabsVideoModelOptions.cs#L171)
