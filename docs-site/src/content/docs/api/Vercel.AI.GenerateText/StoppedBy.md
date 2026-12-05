---
title: "StoppedBy"
description: "Why a generation stopped its tool loop. Maps to StoppedBy."
editUrl: false
prev: false
next: false
sidebar:
  label: "StoppedBy"
  hidden: true
---

<a id="Vercel_AI_GenerateText_StoppedBy"></a>

Namespace: [Vercel.AI.GenerateText](/api/Vercel.AI.GenerateText/)


```csharp
public enum StoppedBy
```


Why a generation stopped its tool loop. Maps to `StoppedBy`.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateText/StoppedBy.cs#L12)

## Fields

<a id="Vercel_AI_GenerateText_StoppedBy_Approval"></a>

### Approval


```csharp
Approval = 3
```


A tool call needs an approval (`approval`).

**Value:** [StoppedBy](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateText/StoppedBy.cs#L27)

<a id="Vercel_AI_GenerateText_StoppedBy_Model"></a>

### Model


```csharp
Model = 0
```


The model finished without tool calls that continue the loop, e.g. it gave a final answer, hit the output limit,
or its call was interrupted. [FinishReason](/api/Vercel.AI/GenerateTextResult/#Vercel_AI_GenerateTextResult_FinishReason) tells how the last model call finished (`model`).

**Value:** [StoppedBy](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateText/StoppedBy.cs#L18)

<a id="Vercel_AI_GenerateText_StoppedBy_StopCondition"></a>

### StopCondition


```csharp
StopCondition = 1
```


A `stopWhen` condition was met (`stop-condition`).

**Value:** [StoppedBy](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateText/StoppedBy.cs#L21)

<a id="Vercel_AI_GenerateText_StoppedBy_ToolWithoutExecute"></a>

### ToolWithoutExecute


```csharp
ToolWithoutExecute = 2
```


A tool call needs a result from a tool without an `execute` function (`tool-without-execute`).

**Value:** [StoppedBy](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateText/StoppedBy.cs#L24)
