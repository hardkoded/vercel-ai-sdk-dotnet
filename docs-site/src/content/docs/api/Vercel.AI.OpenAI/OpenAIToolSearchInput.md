---
title: "OpenAIToolSearchInput"
description: "The input the model sends to the tool search tool."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAIToolSearchInput"
  hidden: true
---

<a id="Vercel_AI_OpenAI_OpenAIToolSearchInput"></a>

Namespace: [Vercel.AI.OpenAI](/api/Vercel.AI.OpenAI/)


```csharp
public sealed class OpenAIToolSearchInput
```


The input the model sends to the tool search tool.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIClientTools.cs#L233)

## Properties

<a id="Vercel_AI_OpenAI_OpenAIToolSearchInput_Arguments_"></a>
<a id="Vercel_AI_OpenAI_OpenAIToolSearchInput_Arguments"></a>

### Arguments


```csharp
public JsonElement? Arguments { get; set; }
```


The arguments of the `tool_search_call`, in the shape of [Parameters](/api/Vercel.AI.OpenAI/OpenAIToolSearchToolOptions/#Vercel_AI_OpenAI_OpenAIToolSearchToolOptions_Parameters).

**Value:** [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIClientTools.cs#L236)

<a id="Vercel_AI_OpenAI_OpenAIToolSearchInput_CallId_"></a>
<a id="Vercel_AI_OpenAI_OpenAIToolSearchInput_CallId"></a>

### CallId


```csharp
[JsonPropertyName("call_id")]
public string? CallId { get; set; }
```


The call id of the `tool_search_call`. Present for client-executed search, null for hosted.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIClientTools.cs#L239)
