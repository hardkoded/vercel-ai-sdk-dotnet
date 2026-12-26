---
title: "OpenAIResponsesReasoningProviderMetadata"
description: "Maps to OpenaiResponsesReasoningProviderMetadata."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAIResponsesReasoningProviderMetadata"
  hidden: true
---

<a id="Vercel_AI_OpenAI_OpenAIResponsesReasoningProviderMetadata"></a>

Namespace: [Vercel.AI.OpenAI](/api/Vercel.AI.OpenAI/)


```csharp
public sealed class OpenAIResponsesReasoningProviderMetadata
```


Maps to `OpenaiResponsesReasoningProviderMetadata`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Responses/OpenAIResponsesProviderMetadata.cs#L455)

## Properties

<a id="Vercel_AI_OpenAI_OpenAIResponsesReasoningProviderMetadata_OpenAI_"></a>
<a id="Vercel_AI_OpenAI_OpenAIResponsesReasoningProviderMetadata_OpenAI"></a>

### OpenAI


```csharp
public ResponsesReasoningProviderMetadata OpenAI { get; init; }
```


The `openai` entry.

**Value:** [ResponsesReasoningProviderMetadata](/api/Vercel.AI.OpenAI/ResponsesReasoningProviderMetadata/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Responses/OpenAIResponsesProviderMetadata.cs#L458)

## Methods

<a id="Vercel_AI_OpenAI_OpenAIResponsesReasoningProviderMetadata_From_"></a>
<a id="Vercel_AI_OpenAI_OpenAIResponsesReasoningProviderMetadata_From_System_Nullable_System_Text_Json_JsonElement__"></a>

### From(JsonElement?)


```csharp
public static OpenAIResponsesReasoningProviderMetadata? From(JsonElement? providerMetadata)
```


Reads the entry of a part's provider metadata. Returns null when there is none.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `providerMetadata` | [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |

**Returns:** [OpenAIResponsesReasoningProviderMetadata](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Responses/OpenAIResponsesProviderMetadata.cs#L461)
