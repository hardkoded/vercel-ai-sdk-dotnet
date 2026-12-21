---
title: "ResponsesCompactionProviderMetadata"
description: "The openai entry of the provider metadata of a compaction part. Maps to ResponsesCompactionProviderMetadata."
editUrl: false
prev: false
next: false
sidebar:
  label: "ResponsesCompactionProviderMetadata"
  hidden: true
---

<a id="Vercel_AI_OpenAI_ResponsesCompactionProviderMetadata"></a>

Namespace: [Vercel.AI.OpenAI](/api/Vercel.AI.OpenAI/)


```csharp
public sealed class ResponsesCompactionProviderMetadata
```


The `openai` entry of the provider metadata of a compaction part. Maps to `ResponsesCompactionProviderMetadata`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Responses/OpenAIResponsesProviderMetadata.cs#L265)

## Properties

<a id="Vercel_AI_OpenAI_ResponsesCompactionProviderMetadata_EncryptedContent_"></a>
<a id="Vercel_AI_OpenAI_ResponsesCompactionProviderMetadata_EncryptedContent"></a>

### EncryptedContent


```csharp
public string? EncryptedContent { get; init; }
```


The encrypted content (`encryptedContent`).

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Responses/OpenAIResponsesProviderMetadata.cs#L274)

<a id="Vercel_AI_OpenAI_ResponsesCompactionProviderMetadata_ItemId_"></a>
<a id="Vercel_AI_OpenAI_ResponsesCompactionProviderMetadata_ItemId"></a>

### ItemId


```csharp
public string ItemId { get; init; }
```


The id of the compaction item.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Responses/OpenAIResponsesProviderMetadata.cs#L271)

<a id="Vercel_AI_OpenAI_ResponsesCompactionProviderMetadata_Type_"></a>
<a id="Vercel_AI_OpenAI_ResponsesCompactionProviderMetadata_Type"></a>

### Type


```csharp
public string Type { get; init; }
```


The type, always `compaction`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Responses/OpenAIResponsesProviderMetadata.cs#L268)
