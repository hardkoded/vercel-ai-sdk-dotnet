---
title: "ResetStepPart"
description: "Discards the parts received since the most recent StartStepPart. It comes before the replacement output of an interrupted step attempt. Maps to TextStreamRes..."
editUrl: false
prev: false
next: false
sidebar:
  label: "ResetStepPart"
  hidden: true
---

<a id="Vercel_AI_ResetStepPart"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public sealed class ResetStepPart : TextStreamPart
```


Discards the parts received since the most recent [StartStepPart](/api/Vercel.AI/StartStepPart/). It comes before the replacement output of
an interrupted step attempt. Maps to `TextStreamResetStepPart`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [TextStreamPart](/api/Vercel.AI/TextStreamPart/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L3081)

## Constructors

<a id="Vercel_AI_ResetStepPart__ctor_"></a>
<a id="Vercel_AI_ResetStepPart__ctor"></a>

### ResetStepPart()


```csharp
public ResetStepPart()
```


Creates a reset-step part.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/PublicTypes.cs#L3084)
