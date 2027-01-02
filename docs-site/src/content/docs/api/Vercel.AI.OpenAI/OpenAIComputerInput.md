---
title: "OpenAIComputerInput"
description: "The input the model sends to the computer tool."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAIComputerInput"
  hidden: true
---

<a id="Vercel_AI_OpenAI_OpenAIComputerInput"></a>

Namespace: [Vercel.AI.OpenAI](/api/Vercel.AI.OpenAI/)


```csharp
public sealed class OpenAIComputerInput
```


The input the model sends to the computer tool.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIClientTools.cs#L194)

## Properties

<a id="Vercel_AI_OpenAI_OpenAIComputerInput_Actions_"></a>
<a id="Vercel_AI_OpenAI_OpenAIComputerInput_Actions"></a>

### Actions


```csharp
public IReadOnlyList<OpenAIComputerAction> Actions { get; set; }
```


Ordered UI actions to execute.

**Value:** [IReadOnlyList&lt;OpenAIComputerAction&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIClientTools.cs#L197)

<a id="Vercel_AI_OpenAI_OpenAIComputerInput_PendingSafetyChecks_"></a>
<a id="Vercel_AI_OpenAI_OpenAIComputerInput_PendingSafetyChecks"></a>

### PendingSafetyChecks


```csharp
public IReadOnlyList<OpenAIComputerSafetyCheck> PendingSafetyChecks { get; set; }
```


Safety checks that must be acknowledged before continuing.

**Value:** [IReadOnlyList&lt;OpenAIComputerSafetyCheck&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIClientTools.cs#L200)

<a id="Vercel_AI_OpenAI_OpenAIComputerInput_Status_"></a>
<a id="Vercel_AI_OpenAI_OpenAIComputerInput_Status"></a>

### Status


```csharp
public string Status { get; set; }
```


Status of the computer call: `in_progress`, `completed`, or `incomplete`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIClientTools.cs#L203)
