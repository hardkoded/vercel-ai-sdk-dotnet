---
title: "StepStartUIPart"
description: "Marks the start of a step. Maps to StepStartUIPart."
editUrl: false
prev: false
next: false
sidebar:
  label: "StepStartUIPart"
  hidden: true
---

<a id="Vercel_AI_Ui_StepStartUIPart"></a>

Namespace: [Vercel.AI.Ui](/api/Vercel.AI.Ui/)


```csharp
public sealed class StepStartUIPart : UIMessagePart
```


Marks the start of a step. Maps to `StepStartUIPart`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [UIMessagePart](/api/Vercel.AI.Ui/UIMessagePart/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/UIMessages.cs#L225)

## Constructors

<a id="Vercel_AI_Ui_StepStartUIPart__ctor_"></a>
<a id="Vercel_AI_Ui_StepStartUIPart__ctor"></a>

### StepStartUIPart()


```csharp
public StepStartUIPart()
```


Creates a step-start part.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/UIMessages.cs#L228)

## Properties

<a id="Vercel_AI_Ui_StepStartUIPart_LateToolCallIds_"></a>
<a id="Vercel_AI_Ui_StepStartUIPart_LateToolCallIds"></a>

### LateToolCallIds


```csharp
public IReadOnlyList<string>? LateToolCallIds { get; init; }
```


The ids of tool calls from earlier steps whose results arrived in this step. Maps to `lateToolCallIds`.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/UIMessages.cs#L238)

<a id="Vercel_AI_Ui_StepStartUIPart_RunningToolResults_"></a>
<a id="Vercel_AI_Ui_StepStartUIPart_RunningToolResults"></a>

### RunningToolResults


```csharp
public IReadOnlyList<ToolModelMessage>? RunningToolResults { get; init; }
```


Acknowledgements sent to the model for tools of this step that were still running. They keep the model's tool
history while the UI shows the latest output. Each one has a text output. Maps to `runningToolResults`.

**Value:** [IReadOnlyList&lt;ToolModelMessage&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Ui/UIMessages.cs#L235)
