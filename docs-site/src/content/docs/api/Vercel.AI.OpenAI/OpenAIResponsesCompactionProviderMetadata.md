---
title: "OpenAIResponsesCompactionProviderMetadata"
description: "Maps to OpenaiResponsesCompactionProviderMetadata."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAIResponsesCompactionProviderMetadata"
  hidden: true
---

<a id="Vercel_AI_OpenAI_OpenAIResponsesCompactionProviderMetadata"></a>

Namespace: [Vercel.AI.OpenAI](/api/Vercel.AI.OpenAI/)


```csharp
public sealed class OpenAIResponsesCompactionProviderMetadata
```


Maps to `OpenaiResponsesCompactionProviderMetadata`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Responses/OpenAIResponsesProviderMetadata.cs#L508)

## Properties

<a id="Vercel_AI_OpenAI_OpenAIResponsesCompactionProviderMetadata_OpenAI_"></a>
<a id="Vercel_AI_OpenAI_OpenAIResponsesCompactionProviderMetadata_OpenAI"></a>

### OpenAI


```csharp
public ResponsesCompactionProviderMetadata OpenAI { get; init; }
```


The `openai` entry.

**Value:** [ResponsesCompactionProviderMetadata](/api/Vercel.AI.OpenAI/ResponsesCompactionProviderMetadata/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Responses/OpenAIResponsesProviderMetadata.cs#L511)

## Methods

<a id="Vercel_AI_OpenAI_OpenAIResponsesCompactionProviderMetadata_From_"></a>
<a id="Vercel_AI_OpenAI_OpenAIResponsesCompactionProviderMetadata_From_System_Nullable_System_Text_Json_JsonElement__"></a>

### From(JsonElement?)


```csharp
public static OpenAIResponsesCompactionProviderMetadata? From(JsonElement? providerMetadata)
```


Reads the entry of a part's provider metadata. Returns null when there is none.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `providerMetadata` | [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |

**Returns:** [OpenAIResponsesCompactionProviderMetadata](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Responses/OpenAIResponsesProviderMetadata.cs#L514)
