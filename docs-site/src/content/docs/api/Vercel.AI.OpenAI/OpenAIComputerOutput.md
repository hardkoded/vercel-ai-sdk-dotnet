---
title: "OpenAIComputerOutput"
description: "The output of the computer tool, what the application sends back."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAIComputerOutput"
  hidden: true
---

<a id="Vercel_AI_OpenAI_OpenAIComputerOutput"></a>

Namespace: [Vercel.AI.OpenAI](/api/Vercel.AI.OpenAI/)


```csharp
public sealed class OpenAIComputerOutput
```


The output of the computer tool, what the application sends back.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIClientTools.cs#L222)

## Properties

<a id="Vercel_AI_OpenAI_OpenAIComputerOutput_AcknowledgedSafetyChecks_"></a>
<a id="Vercel_AI_OpenAI_OpenAIComputerOutput_AcknowledgedSafetyChecks"></a>

### AcknowledgedSafetyChecks


```csharp
public IReadOnlyList<OpenAIComputerSafetyCheck>? AcknowledgedSafetyChecks { get; set; }
```


Safety checks that the application has reviewed and acknowledged.

**Value:** [IReadOnlyList&lt;OpenAIComputerSafetyCheck&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIClientTools.cs#L228)

<a id="Vercel_AI_OpenAI_OpenAIComputerOutput_Output_"></a>
<a id="Vercel_AI_OpenAI_OpenAIComputerOutput_Output"></a>

### Output


```csharp
public OpenAIComputerScreenshot Output { get; set; }
```


The screenshot captured after executing all actions.

**Value:** [OpenAIComputerScreenshot](/api/Vercel.AI.OpenAI/OpenAIComputerScreenshot/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIClientTools.cs#L225)
