---
title: "MetaTools"
description: "Tools that Meta runs for the model on the Responses API. Maps to metaTools."
editUrl: false
prev: false
next: false
sidebar:
  label: "MetaTools"
  hidden: true
---

<a id="Vercel_AI_Meta_MetaTools"></a>

Namespace: [Vercel.AI.Meta](/api/Vercel.AI.Meta/)


```csharp
public static class MetaTools
```


Tools that Meta runs for the model on the Responses API. Maps to `metaTools`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaTools.cs#L11)

## Methods

<a id="Vercel_AI_Meta_MetaTools_WebSearch_"></a>
<a id="Vercel_AI_Meta_MetaTools_WebSearch_Vercel_AI_OpenAI_OpenAIWebSearchToolOptions_"></a>

### WebSearch(OpenAIWebSearchToolOptions?)


```csharp
public static LanguageModelTool WebSearch(OpenAIWebSearchToolOptions? options = null)
```


Grounds responses in web search results with citations. Supported by the reasoning models on the Responses API.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [OpenAIWebSearchToolOptions](/api/Vercel.AI.OpenAI/OpenAIWebSearchToolOptions/) |  |

**Returns:** [LanguageModelTool](/api/Vercel.AI.Provider/LanguageModelTool/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaTools.cs#L16)
