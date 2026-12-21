---
title: "OpenAIResponsesToolCallProviderMetadata"
description: "Maps to OpenaiResponsesToolCallProviderMetadata."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAIResponsesToolCallProviderMetadata"
  hidden: true
---

<a id="Vercel_AI_OpenAI_OpenAIResponsesToolCallProviderMetadata"></a>

Namespace: [Vercel.AI.OpenAI](/api/Vercel.AI.OpenAI/)


```csharp
public sealed class OpenAIResponsesToolCallProviderMetadata
```


Maps to `OpenaiResponsesToolCallProviderMetadata`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Responses/OpenAIResponsesProviderMetadata.cs#L495)

## Properties

<a id="Vercel_AI_OpenAI_OpenAIResponsesToolCallProviderMetadata_OpenAI_"></a>
<a id="Vercel_AI_OpenAI_OpenAIResponsesToolCallProviderMetadata_OpenAI"></a>

### OpenAI


```csharp
public ResponsesToolCallProviderMetadata OpenAI { get; init; }
```


The `openai` entry.

**Value:** [ResponsesToolCallProviderMetadata](/api/Vercel.AI.OpenAI/ResponsesToolCallProviderMetadata/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Responses/OpenAIResponsesProviderMetadata.cs#L498)

## Methods

<a id="Vercel_AI_OpenAI_OpenAIResponsesToolCallProviderMetadata_From_"></a>
<a id="Vercel_AI_OpenAI_OpenAIResponsesToolCallProviderMetadata_From_System_Nullable_System_Text_Json_JsonElement__"></a>

### From(JsonElement?)


```csharp
public static OpenAIResponsesToolCallProviderMetadata? From(JsonElement? providerMetadata)
```


Reads the entry of a part's provider metadata. Returns null when there is none.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `providerMetadata` | [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |

**Returns:** [OpenAIResponsesToolCallProviderMetadata](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Responses/OpenAIResponsesProviderMetadata.cs#L501)
