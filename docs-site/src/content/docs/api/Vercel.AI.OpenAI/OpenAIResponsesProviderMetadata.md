---
title: "OpenAIResponsesProviderMetadata"
description: "Maps to OpenaiResponsesProviderMetadata: { openai: ResponsesProviderMetadata }."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAIResponsesProviderMetadata"
  hidden: true
---

<a id="Vercel_AI_OpenAI_OpenAIResponsesProviderMetadata"></a>

Namespace: [Vercel.AI.OpenAI](/api/Vercel.AI.OpenAI/)


```csharp
public sealed class OpenAIResponsesProviderMetadata
```


Maps to `OpenaiResponsesProviderMetadata`: `{ openai: ResponsesProviderMetadata }`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Responses/OpenAIResponsesProviderMetadata.cs#L441)

## Properties

<a id="Vercel_AI_OpenAI_OpenAIResponsesProviderMetadata_OpenAI_"></a>
<a id="Vercel_AI_OpenAI_OpenAIResponsesProviderMetadata_OpenAI"></a>

### OpenAI


```csharp
public ResponsesProviderMetadata OpenAI { get; init; }
```


The `openai` entry.

**Value:** [ResponsesProviderMetadata](/api/Vercel.AI.OpenAI/ResponsesProviderMetadata/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Responses/OpenAIResponsesProviderMetadata.cs#L444)

## Methods

<a id="Vercel_AI_OpenAI_OpenAIResponsesProviderMetadata_From_"></a>
<a id="Vercel_AI_OpenAI_OpenAIResponsesProviderMetadata_From_System_Nullable_System_Text_Json_JsonElement__"></a>

### From(JsonElement?)


```csharp
public static OpenAIResponsesProviderMetadata? From(JsonElement? providerMetadata)
```


Reads the entry of a result's provider metadata. Returns null when there is none.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `providerMetadata` | [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |

**Returns:** [OpenAIResponsesProviderMetadata](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Responses/OpenAIResponsesProviderMetadata.cs#L447)
