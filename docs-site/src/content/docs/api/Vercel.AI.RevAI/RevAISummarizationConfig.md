---
title: "RevAISummarizationConfig"
description: "Summary of the transcription."
editUrl: false
prev: false
next: false
sidebar:
  label: "RevAISummarizationConfig"
  hidden: true
---

<a id="Vercel_AI_RevAI_RevAISummarizationConfig"></a>

Namespace: [Vercel.AI.RevAI](/api/Vercel.AI.RevAI/)


```csharp
public sealed class RevAISummarizationConfig
```


Summary of the transcription.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/RevAI/RevAITranscriptionModelOptions.cs#L137)

## Properties

<a id="Vercel_AI_RevAI_RevAISummarizationConfig_Model_"></a>
<a id="Vercel_AI_RevAI_RevAISummarizationConfig_Model"></a>

### Model


```csharp
public RevAIModelTier? Model { get; set; }
```


Model. Defaults to `standard`.

**Value:** `RevAIModelTier?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/RevAI/RevAITranscriptionModelOptions.cs#L140)

<a id="Vercel_AI_RevAI_RevAISummarizationConfig_Prompt_"></a>
<a id="Vercel_AI_RevAI_RevAISummarizationConfig_Prompt"></a>

### Prompt


```csharp
public string? Prompt { get; set; }
```


Custom prompt.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/RevAI/RevAITranscriptionModelOptions.cs#L146)

<a id="Vercel_AI_RevAI_RevAISummarizationConfig_Type_"></a>
<a id="Vercel_AI_RevAI_RevAISummarizationConfig_Type"></a>

### Type


```csharp
public RevAISummaryType? Type { get; set; }
```


Format. Defaults to `paragraph`.

**Value:** `RevAISummaryType?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/RevAI/RevAITranscriptionModelOptions.cs#L143)
