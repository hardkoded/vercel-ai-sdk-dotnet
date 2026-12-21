---
title: "OpenAIImageModelGenerationOptions"
description: "Options of an OpenAI image generation. Maps to OpenAIImageModelGenerationOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAIImageModelGenerationOptions"
  hidden: true
---

<a id="Vercel_AI_OpenAI_OpenAIImageModelGenerationOptions"></a>

Namespace: [Vercel.AI.OpenAI](/api/Vercel.AI.OpenAI/)


```csharp
public sealed class OpenAIImageModelGenerationOptions : OpenAIImageModelOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Options of an OpenAI image generation. Maps to `OpenAIImageModelGenerationOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/) → [OpenAIImageModelOptions](/api/Vercel.AI.OpenAI/OpenAIImageModelOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Image/OpenAIImageModelOptions.cs#L235)

## Properties

<a id="Vercel_AI_OpenAI_OpenAIImageModelGenerationOptions_FrameCount_"></a>
<a id="Vercel_AI_OpenAI_OpenAIImageModelGenerationOptions_FrameCount"></a>

### FrameCount


```csharp
public int? FrameCount { get; set; }
```


Number of frames, 2 to 64, of an animated GIF. Only applies to the `gif` output format. The API defaults to 9.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Image/OpenAIImageModelOptions.cs#L241)

<a id="Vercel_AI_OpenAI_OpenAIImageModelGenerationOptions_FrameDurationMs_"></a>
<a id="Vercel_AI_OpenAI_OpenAIImageModelGenerationOptions_FrameDurationMs"></a>

### FrameDurationMs


```csharp
public int? FrameDurationMs { get; set; }
```


Duration of each frame, 20 to 2000 milliseconds, of an animated GIF. Only applies to the `gif` output format. The API defaults to 200.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Image/OpenAIImageModelOptions.cs#L244)

<a id="Vercel_AI_OpenAI_OpenAIImageModelGenerationOptions_Moderation_"></a>
<a id="Vercel_AI_OpenAI_OpenAIImageModelGenerationOptions_Moderation"></a>

### Moderation


```csharp
public string? Moderation { get; set; }
```


Content moderation level: `auto` or `low`, which applies less restrictive filtering.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Image/OpenAIImageModelOptions.cs#L247)

<a id="Vercel_AI_OpenAI_OpenAIImageModelGenerationOptions_Style_"></a>
<a id="Vercel_AI_OpenAI_OpenAIImageModelGenerationOptions_Style"></a>

### Style


```csharp
public string? Style { get; set; }
```


`vivid` (hyper-real and dramatic) or `natural` (more subdued).

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Image/OpenAIImageModelOptions.cs#L238)
