---
title: "ResponsesTextProviderMetadata"
description: "The openai entry of the provider metadata of a text part. Maps to ResponsesTextProviderMetadata."
editUrl: false
prev: false
next: false
sidebar:
  label: "ResponsesTextProviderMetadata"
  hidden: true
---

<a id="Vercel_AI_OpenAI_ResponsesTextProviderMetadata"></a>

Namespace: [Vercel.AI.OpenAI](/api/Vercel.AI.OpenAI/)


```csharp
public sealed class ResponsesTextProviderMetadata
```


The `openai` entry of the provider metadata of a text part. Maps to `ResponsesTextProviderMetadata`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Responses/OpenAIResponsesProviderMetadata.cs#L384)

## Properties

<a id="Vercel_AI_OpenAI_ResponsesTextProviderMetadata_Annotations_"></a>
<a id="Vercel_AI_OpenAI_ResponsesTextProviderMetadata_Annotations"></a>

### Annotations


```csharp
public IReadOnlyList<ResponsesOutputTextAnnotationProviderMetadata>? Annotations { get; init; }
```


The annotations of the text.

**Value:** [IReadOnlyList&lt;ResponsesOutputTextAnnotationProviderMetadata&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Responses/OpenAIResponsesProviderMetadata.cs#L393)

<a id="Vercel_AI_OpenAI_ResponsesTextProviderMetadata_ItemId_"></a>
<a id="Vercel_AI_OpenAI_ResponsesTextProviderMetadata_ItemId"></a>

### ItemId


```csharp
public string ItemId { get; init; }
```


The id of the message item.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Responses/OpenAIResponsesProviderMetadata.cs#L387)

<a id="Vercel_AI_OpenAI_ResponsesTextProviderMetadata_Phase_"></a>
<a id="Vercel_AI_OpenAI_ResponsesTextProviderMetadata_Phase"></a>

### Phase


```csharp
public string? Phase { get; init; }
```


The phase of the message: `commentary` or `final_answer`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Responses/OpenAIResponsesProviderMetadata.cs#L390)
