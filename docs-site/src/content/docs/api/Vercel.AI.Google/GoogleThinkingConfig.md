---
title: "GoogleThinkingConfig"
description: "Thinking configuration. Maps to the thinkingConfig object of GoogleLanguageModelOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleThinkingConfig"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleThinkingConfig"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public sealed class GoogleThinkingConfig
```


Thinking configuration. Maps to the `thinkingConfig` object of `GoogleLanguageModelOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelOptions.cs#L294)

## Properties

<a id="Vercel_AI_Google_GoogleThinkingConfig_IncludeThoughts_"></a>
<a id="Vercel_AI_Google_GoogleThinkingConfig_IncludeThoughts"></a>

### IncludeThoughts


```csharp
public bool? IncludeThoughts { get; set; }
```


Whether the response includes the thoughts.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelOptions.cs#L300)

<a id="Vercel_AI_Google_GoogleThinkingConfig_ThinkingBudget_"></a>
<a id="Vercel_AI_Google_GoogleThinkingConfig_ThinkingBudget"></a>

### ThinkingBudget


```csharp
public double? ThinkingBudget { get; set; }
```


The thinking token budget.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelOptions.cs#L297)

<a id="Vercel_AI_Google_GoogleThinkingConfig_ThinkingLevel_"></a>
<a id="Vercel_AI_Google_GoogleThinkingConfig_ThinkingLevel"></a>

### ThinkingLevel


```csharp
public GoogleThinkingLevel? ThinkingLevel { get; set; }
```


The thinking depth of Gemini 3 models.

**Value:** `GoogleThinkingLevel?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelOptions.cs#L303)
