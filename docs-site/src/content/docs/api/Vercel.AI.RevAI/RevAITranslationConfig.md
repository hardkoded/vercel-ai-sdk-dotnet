---
title: "RevAITranslationConfig"
description: "Translation of the transcription."
editUrl: false
prev: false
next: false
sidebar:
  label: "RevAITranslationConfig"
  hidden: true
---

<a id="Vercel_AI_RevAI_RevAITranslationConfig"></a>

Namespace: [Vercel.AI.RevAI](/api/Vercel.AI.RevAI/)


```csharp
public sealed class RevAITranslationConfig
```


Translation of the transcription.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/RevAI/RevAITranscriptionModelOptions.cs#L189)

## Properties

<a id="Vercel_AI_RevAI_RevAITranslationConfig_Model_"></a>
<a id="Vercel_AI_RevAI_RevAITranslationConfig_Model"></a>

### Model


```csharp
public RevAIModelTier? Model { get; set; }
```


Model. Defaults to `standard`.

**Value:** `RevAIModelTier?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/RevAI/RevAITranscriptionModelOptions.cs#L195)

<a id="Vercel_AI_RevAI_RevAITranslationConfig_TargetLanguages_"></a>
<a id="Vercel_AI_RevAI_RevAITranslationConfig_TargetLanguages"></a>

### TargetLanguages


```csharp
public IReadOnlyList<RevAITargetLanguage>? TargetLanguages { get; set; }
```


Target languages. Required.

**Value:** [IReadOnlyList&lt;RevAITargetLanguage&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/RevAI/RevAITranscriptionModelOptions.cs#L192)
