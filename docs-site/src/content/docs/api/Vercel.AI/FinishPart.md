---
title: "FinishPart"
description: "The full stream finished."
editUrl: false
prev: false
next: false
sidebar:
  label: "FinishPart"
  hidden: true
---

<a id="Vercel_AI_FinishPart"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public sealed class FinishPart : TextStreamPart
```


The full stream finished.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [TextStreamPart](/api/Vercel.AI/TextStreamPart/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L3567)

## Constructors

<a id="Vercel_AI_FinishPart__ctor_"></a>
<a id="Vercel_AI_FinishPart__ctor_Vercel_AI_Provider_FinishReason_Vercel_AI_Provider_LanguageModelUsage_System_Nullable_Vercel_AI_GenerateText_StoppedBy__"></a>

### FinishPart(FinishReason, LanguageModelUsage, StoppedBy?)


```csharp
public FinishPart(FinishReason finishReason, LanguageModelUsage usage, StoppedBy? stoppedBy = null)
```


Creates a finish part.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `finishReason` | [FinishReason](/api/Vercel.AI.Provider/FinishReason/) |  |
| `usage` | [LanguageModelUsage](/api/Vercel.AI.Provider/LanguageModelUsage/) |  |
| `stoppedBy` | `StoppedBy?` |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L3570)

## Properties

<a id="Vercel_AI_FinishPart_FinishReason_"></a>
<a id="Vercel_AI_FinishPart_FinishReason"></a>

### FinishReason


```csharp
public FinishReason FinishReason { get; }
```


Finish reason.

**Value:** [FinishReason](/api/Vercel.AI.Provider/FinishReason/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L3583)

<a id="Vercel_AI_FinishPart_StoppedBy_"></a>
<a id="Vercel_AI_FinishPart_StoppedBy"></a>

### StoppedBy


```csharp
public StoppedBy? StoppedBy { get; }
```


Why the stream stopped its tool loop. Maps to `stoppedBy`.

**Value:** `StoppedBy?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L3589)

<a id="Vercel_AI_FinishPart_Usage_"></a>
<a id="Vercel_AI_FinishPart_Usage"></a>

### Usage


```csharp
public LanguageModelUsage Usage { get; }
```


Total usage.

**Value:** [LanguageModelUsage](/api/Vercel.AI.Provider/LanguageModelUsage/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L3586)
