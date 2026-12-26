---
title: "OpenAIResponsesSourceDocumentProviderMetadata"
description: "Maps to OpenaiResponsesSourceDocumentProviderMetadata."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAIResponsesSourceDocumentProviderMetadata"
  hidden: true
---

<a id="Vercel_AI_OpenAI_OpenAIResponsesSourceDocumentProviderMetadata"></a>

Namespace: [Vercel.AI.OpenAI](/api/Vercel.AI.OpenAI/)


```csharp
public sealed class OpenAIResponsesSourceDocumentProviderMetadata
```


Maps to `OpenaiResponsesSourceDocumentProviderMetadata`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Responses/OpenAIResponsesProviderMetadata.cs#L481)

## Properties

<a id="Vercel_AI_OpenAI_OpenAIResponsesSourceDocumentProviderMetadata_OpenAI_"></a>
<a id="Vercel_AI_OpenAI_OpenAIResponsesSourceDocumentProviderMetadata_OpenAI"></a>

### OpenAI


```csharp
public ResponsesSourceDocumentProviderMetadata OpenAI { get; init; }
```


The `openai` entry.

**Value:** [ResponsesSourceDocumentProviderMetadata](/api/Vercel.AI.OpenAI/ResponsesSourceDocumentProviderMetadata/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Responses/OpenAIResponsesProviderMetadata.cs#L484)

## Methods

<a id="Vercel_AI_OpenAI_OpenAIResponsesSourceDocumentProviderMetadata_From_"></a>
<a id="Vercel_AI_OpenAI_OpenAIResponsesSourceDocumentProviderMetadata_From_System_Nullable_System_Text_Json_JsonElement__"></a>

### From(JsonElement?)


```csharp
public static OpenAIResponsesSourceDocumentProviderMetadata? From(JsonElement? providerMetadata)
```


Reads the entry of a source's provider metadata. Returns null when there is none.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `providerMetadata` | [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |

**Returns:** [OpenAIResponsesSourceDocumentProviderMetadata](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Responses/OpenAIResponsesProviderMetadata.cs#L487)
