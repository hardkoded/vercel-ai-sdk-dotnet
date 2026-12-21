---
title: "GladiaLanguageConfig"
description: "Maps to the languageConfig option."
editUrl: false
prev: false
next: false
sidebar:
  label: "GladiaLanguageConfig"
  hidden: true
---

<a id="Vercel_AI_Gladia_GladiaLanguageConfig"></a>

Namespace: [Vercel.AI.Gladia](/api/Vercel.AI.Gladia/)


```csharp
public sealed class GladiaLanguageConfig
```


Maps to the `languageConfig` option.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaTranscriptionModelOptions.cs#L330)

## Properties

<a id="Vercel_AI_Gladia_GladiaLanguageConfig_CodeSwitching_"></a>
<a id="Vercel_AI_Gladia_GladiaLanguageConfig_CodeSwitching"></a>

### CodeSwitching


```csharp
public bool? CodeSwitching { get; set; }
```


If true, language is auto-detected on each utterance.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaTranscriptionModelOptions.cs#L336)

<a id="Vercel_AI_Gladia_GladiaLanguageConfig_Languages_"></a>
<a id="Vercel_AI_Gladia_GladiaLanguageConfig_Languages"></a>

### Languages


```csharp
public IReadOnlyList<string>? Languages { get; set; }
```


Languages to use for transcription. If empty, language is auto-detected.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaTranscriptionModelOptions.cs#L333)
