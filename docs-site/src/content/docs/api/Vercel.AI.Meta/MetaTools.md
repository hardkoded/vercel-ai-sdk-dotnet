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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaTools.cs#L94)

## Methods

<a id="Vercel_AI_Meta_MetaTools_WebSearch_"></a>
<a id="Vercel_AI_Meta_MetaTools_WebSearch_Vercel_AI_Meta_MetaWebSearchToolOptions_"></a>

### WebSearch(MetaWebSearchToolOptions?)


```csharp
public static Tool WebSearch(MetaWebSearchToolOptions? options = null)
```


Grounds responses in web search results with citations. Supported by the reasoning models on the Responses API.
The output of a call is a [MetaWebSearchOutput](/api/Vercel.AI.Meta/MetaWebSearchOutput/). Maps to `webSearch` (`metaWebSearch`).

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `options` | [MetaWebSearchToolOptions](/api/Vercel.AI.Meta/MetaWebSearchToolOptions/) |  |

**Returns:** [Tool](/api/Vercel.AI/Tool/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaTools.cs#L106)
