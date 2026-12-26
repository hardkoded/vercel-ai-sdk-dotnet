---
title: "ResponsesProgramToolCallCaller"
description: "A tool call a program made ({ type: 'program', callerId })."
editUrl: false
prev: false
next: false
sidebar:
  label: "ResponsesProgramToolCallCaller"
  hidden: true
---

<a id="Vercel_AI_OpenAI_ResponsesProgramToolCallCaller"></a>

Namespace: [Vercel.AI.OpenAI](/api/Vercel.AI.OpenAI/)


```csharp
public sealed class ResponsesProgramToolCallCaller : ResponsesToolCallCaller
```


A tool call a program made (`{ type: 'program', callerId }`).

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [ResponsesToolCallCaller](/api/Vercel.AI.OpenAI/ResponsesToolCallCaller/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Responses/OpenAIResponsesProviderMetadata.cs#L228)

## Properties

<a id="Vercel_AI_OpenAI_ResponsesProgramToolCallCaller_CallerId_"></a>
<a id="Vercel_AI_OpenAI_ResponsesProgramToolCallCaller_CallerId"></a>

### CallerId


```csharp
public string CallerId { get; init; }
```


The id of the calling program.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Responses/OpenAIResponsesProviderMetadata.cs#L231)
