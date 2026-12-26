---
title: "FalVideoModelOptions"
description: "Provider options for Fal video generation, read from providerOptions.fal. Upstream FalVideoModelOptions. Assign it to ProviderOptions as it is."
editUrl: false
prev: false
next: false
sidebar:
  label: "FalVideoModelOptions"
  hidden: true
---

<a id="Vercel_AI_Fal_FalVideoModelOptions"></a>

Namespace: [Vercel.AI.Fal](/api/Vercel.AI.Fal/)


```csharp
public sealed class FalVideoModelOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Provider options for Fal video generation, read from `providerOptions.fal`. Upstream `FalVideoModelOptions`.
    Assign it to `ProviderOptions` as it is.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Fal/FalVideoModelOptions.cs#L15)

## Properties

<a id="Vercel_AI_Fal_FalVideoModelOptions_AdditionalProperties_"></a>
<a id="Vercel_AI_Fal_FalVideoModelOptions_AdditionalProperties"></a>

### AdditionalProperties


```csharp
public IReadOnlyDictionary<string, JsonElement> AdditionalProperties { get; set; }
```


Every other key, sent to the API as is. Upstream's index signature.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Fal/FalVideoModelOptions.cs#L68)

<a id="Vercel_AI_Fal_FalVideoModelOptions_Entries_"></a>
<a id="Vercel_AI_Fal_FalVideoModelOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Fal/FalVideoModelOptions.cs#L18)

<a id="Vercel_AI_Fal_FalVideoModelOptions_Loop_"></a>
<a id="Vercel_AI_Fal_FalVideoModelOptions_Loop"></a>

### Loop


```csharp
public bool? Loop { get; set; }
```


Video loop. Only for Luma models. Sent as `loop`.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Fal/FalVideoModelOptions.cs#L53)

<a id="Vercel_AI_Fal_FalVideoModelOptions_MotionStrength_"></a>
<a id="Vercel_AI_Fal_FalVideoModelOptions_MotionStrength"></a>

### MotionStrength


```csharp
public double? MotionStrength { get; set; }
```


Motion strength between 0 and 1. Sent as `motion_strength`.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Fal/FalVideoModelOptions.cs#L56)

<a id="Vercel_AI_Fal_FalVideoModelOptions_NegativePrompt_"></a>
<a id="Vercel_AI_Fal_FalVideoModelOptions_NegativePrompt"></a>

### NegativePrompt


```csharp
public string? NegativePrompt { get; set; }
```


Sent as `negative_prompt`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Fal/FalVideoModelOptions.cs#L62)

<a id="Vercel_AI_Fal_FalVideoModelOptions_PromptOptimizer_"></a>
<a id="Vercel_AI_Fal_FalVideoModelOptions_PromptOptimizer"></a>

### PromptOptimizer


```csharp
public bool? PromptOptimizer { get; set; }
```


Sent as `prompt_optimizer`.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Fal/FalVideoModelOptions.cs#L65)

<a id="Vercel_AI_Fal_FalVideoModelOptions_Resolution_"></a>
<a id="Vercel_AI_Fal_FalVideoModelOptions_Resolution"></a>

### Resolution


```csharp
public string? Resolution { get; set; }
```


Resolution, such as `480p`, `720p` or `1080p`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Fal/FalVideoModelOptions.cs#L59)

## Methods

<a id="Vercel_AI_Fal_FalVideoModelOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_Fal_FalVideoModelOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Returns the options under `fal`. Options that are not set are omitted.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Fal/FalVideoModelOptions.cs#L21)
