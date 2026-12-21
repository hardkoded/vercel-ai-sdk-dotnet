---
title: "GladiaTranslationConfig"
description: "Maps to the translationConfig option."
editUrl: false
prev: false
next: false
sidebar:
  label: "GladiaTranslationConfig"
  hidden: true
---

<a id="Vercel_AI_Gladia_GladiaTranslationConfig"></a>

Namespace: [Vercel.AI.Gladia](/api/Vercel.AI.Gladia/)


```csharp
public sealed class GladiaTranslationConfig
```


Maps to the `translationConfig` option.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaTranscriptionModelOptions.cs#L388)

## Properties

<a id="Vercel_AI_Gladia_GladiaTranslationConfig_Context_"></a>
<a id="Vercel_AI_Gladia_GladiaTranslationConfig_Context"></a>

### Context


```csharp
public string? Context { get; set; }
```


Context of the translation.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaTranscriptionModelOptions.cs#L406)

<a id="Vercel_AI_Gladia_GladiaTranslationConfig_ContextAdaptation_"></a>
<a id="Vercel_AI_Gladia_GladiaTranslationConfig_ContextAdaptation"></a>

### ContextAdaptation


```csharp
public bool? ContextAdaptation { get; set; }
```


Whether to adapt the translation to the context.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaTranscriptionModelOptions.cs#L403)

<a id="Vercel_AI_Gladia_GladiaTranslationConfig_Informal_"></a>
<a id="Vercel_AI_Gladia_GladiaTranslationConfig_Informal"></a>

### Informal


```csharp
public bool? Informal { get; set; }
```


Whether to use the informal register.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaTranscriptionModelOptions.cs#L409)

<a id="Vercel_AI_Gladia_GladiaTranslationConfig_Lipsync_"></a>
<a id="Vercel_AI_Gladia_GladiaTranslationConfig_Lipsync"></a>

### Lipsync


```csharp
public bool? Lipsync { get; set; }
```


Whether to adapt the translation for lip sync.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaTranscriptionModelOptions.cs#L400)

<a id="Vercel_AI_Gladia_GladiaTranslationConfig_MatchOriginalUtterances_"></a>
<a id="Vercel_AI_Gladia_GladiaTranslationConfig_MatchOriginalUtterances"></a>

### MatchOriginalUtterances


```csharp
public bool? MatchOriginalUtterances { get; set; }
```


Whether to match the original utterances.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaTranscriptionModelOptions.cs#L397)

<a id="Vercel_AI_Gladia_GladiaTranslationConfig_Model_"></a>
<a id="Vercel_AI_Gladia_GladiaTranslationConfig_Model"></a>

### Model


```csharp
public GladiaTranslationModel? Model { get; set; }
```


The translation model.

**Value:** `GladiaTranslationModel?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaTranscriptionModelOptions.cs#L394)

<a id="Vercel_AI_Gladia_GladiaTranslationConfig_TargetLanguages_"></a>
<a id="Vercel_AI_Gladia_GladiaTranslationConfig_TargetLanguages"></a>

### TargetLanguages


```csharp
public IReadOnlyList<string> TargetLanguages { get; set; }
```


Target languages of the translation.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaTranscriptionModelOptions.cs#L391)
