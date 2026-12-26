---
title: "OpenAIResponsesTextProviderMetadata"
description: "Maps to OpenaiResponsesTextProviderMetadata."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAIResponsesTextProviderMetadata"
  hidden: true
---

<a id="Vercel_AI_OpenAI_OpenAIResponsesTextProviderMetadata"></a>

Namespace: [Vercel.AI.OpenAI](/api/Vercel.AI.OpenAI/)


```csharp
public sealed class OpenAIResponsesTextProviderMetadata
```


Maps to `OpenaiResponsesTextProviderMetadata`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Responses/OpenAIResponsesProviderMetadata.cs#L468)

## Properties

<a id="Vercel_AI_OpenAI_OpenAIResponsesTextProviderMetadata_OpenAI_"></a>
<a id="Vercel_AI_OpenAI_OpenAIResponsesTextProviderMetadata_OpenAI"></a>

### OpenAI


```csharp
public ResponsesTextProviderMetadata OpenAI { get; init; }
```


The `openai` entry.

**Value:** [ResponsesTextProviderMetadata](/api/Vercel.AI.OpenAI/ResponsesTextProviderMetadata/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Responses/OpenAIResponsesProviderMetadata.cs#L471)

## Methods

<a id="Vercel_AI_OpenAI_OpenAIResponsesTextProviderMetadata_From_"></a>
<a id="Vercel_AI_OpenAI_OpenAIResponsesTextProviderMetadata_From_System_Nullable_System_Text_Json_JsonElement__"></a>

### From(JsonElement?)


```csharp
public static OpenAIResponsesTextProviderMetadata? From(JsonElement? providerMetadata)
```


Reads the entry of a part's provider metadata. Returns null when there is none.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `providerMetadata` | [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |

**Returns:** [OpenAIResponsesTextProviderMetadata](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Responses/OpenAIResponsesProviderMetadata.cs#L474)
