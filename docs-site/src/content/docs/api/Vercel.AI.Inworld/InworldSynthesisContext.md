---
title: "InworldSynthesisContext"
description: "Context from earlier requests in the session. Maps to synthesisContext."
editUrl: false
prev: false
next: false
sidebar:
  label: "InworldSynthesisContext"
  hidden: true
---

<a id="Vercel_AI_Inworld_InworldSynthesisContext"></a>

Namespace: [Vercel.AI.Inworld](/api/Vercel.AI.Inworld/)


```csharp
public sealed class InworldSynthesisContext
```


Context from earlier requests in the session. Maps to `synthesisContext`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Inworld/InworldSpeechModelOptions.cs#L67)

## Properties

<a id="Vercel_AI_Inworld_InworldSynthesisContext_PreviousRequests_"></a>
<a id="Vercel_AI_Inworld_InworldSynthesisContext_PreviousRequests"></a>

### PreviousRequests


```csharp
public IReadOnlyList<InworldPreviousRequest>? PreviousRequests { get; set; }
```


Previous requests from the same session in synthesis order, up to 5 with at most 2000 characters in all.

**Value:** [IReadOnlyList&lt;InworldPreviousRequest&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Inworld/InworldSpeechModelOptions.cs#L70)

<a id="Vercel_AI_Inworld_InworldSynthesisContext_Reasoning_"></a>
<a id="Vercel_AI_Inworld_InworldSynthesisContext_Reasoning"></a>

### Reasoning


```csharp
public InworldReasoning? Reasoning { get; set; }
```


Enables steering reasoning before synthesis. Supported by `inworld-tts-2`.

**Value:** `InworldReasoning?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Inworld/InworldSpeechModelOptions.cs#L73)

<a id="Vercel_AI_Inworld_InworldSynthesisContext_ReasoningContext_"></a>
<a id="Vercel_AI_Inworld_InworldSynthesisContext_ReasoningContext"></a>

### ReasoningContext


```csharp
public string? ReasoningContext { get; set; }
```


Additional scene or character notes for reasoning, up to 600 characters. Read only when reasoning runs.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Inworld/InworldSpeechModelOptions.cs#L76)
