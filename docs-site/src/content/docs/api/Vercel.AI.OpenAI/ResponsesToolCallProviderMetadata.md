---
title: "ResponsesToolCallProviderMetadata"
description: "The openai entry of the provider metadata of a tool call. Maps to ResponsesToolCallProviderMetadata."
editUrl: false
prev: false
next: false
sidebar:
  label: "ResponsesToolCallProviderMetadata"
  hidden: true
---

<a id="Vercel_AI_OpenAI_ResponsesToolCallProviderMetadata"></a>

Namespace: [Vercel.AI.OpenAI](/api/Vercel.AI.OpenAI/)


```csharp
public sealed class ResponsesToolCallProviderMetadata
```


The `openai` entry of the provider metadata of a tool call. Maps to `ResponsesToolCallProviderMetadata`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Responses/OpenAIResponsesProviderMetadata.cs#L235)

## Properties

<a id="Vercel_AI_OpenAI_ResponsesToolCallProviderMetadata_Async_"></a>
<a id="Vercel_AI_OpenAI_ResponsesToolCallProviderMetadata_Async"></a>

### Async


```csharp
public bool? Async { get; init; }
```


Whether the call runs asynchronously (`async`).

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Responses/OpenAIResponsesProviderMetadata.cs#L241)

<a id="Vercel_AI_OpenAI_ResponsesToolCallProviderMetadata_Caller_"></a>
<a id="Vercel_AI_OpenAI_ResponsesToolCallProviderMetadata_Caller"></a>

### Caller


```csharp
public ResponsesToolCallCaller? Caller { get; init; }
```


Who made the call.

**Value:** [ResponsesToolCallCaller](/api/Vercel.AI.OpenAI/ResponsesToolCallCaller/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Responses/OpenAIResponsesProviderMetadata.cs#L247)

<a id="Vercel_AI_OpenAI_ResponsesToolCallProviderMetadata_ItemId_"></a>
<a id="Vercel_AI_OpenAI_ResponsesToolCallProviderMetadata_ItemId"></a>

### ItemId


```csharp
public string ItemId { get; init; }
```


The id of the tool call item.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Responses/OpenAIResponsesProviderMetadata.cs#L238)

<a id="Vercel_AI_OpenAI_ResponsesToolCallProviderMetadata_Namespace_"></a>
<a id="Vercel_AI_OpenAI_ResponsesToolCallProviderMetadata_Namespace"></a>

### Namespace


```csharp
public string? Namespace { get; init; }
```


The namespace of the tool.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Responses/OpenAIResponsesProviderMetadata.cs#L244)
