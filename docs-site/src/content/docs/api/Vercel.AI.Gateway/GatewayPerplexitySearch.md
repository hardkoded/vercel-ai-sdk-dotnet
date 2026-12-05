---
title: "GatewayPerplexitySearch"
description: "Declares the Gateway Perplexity Search tool: a web search through Perplexity. The AI Gateway executes it for any model. Maps to gatewayTools.perplexitySearch."
editUrl: false
prev: false
next: false
sidebar:
  label: "GatewayPerplexitySearch"
  hidden: true
---

<a id="Vercel_AI_Gateway_GatewayPerplexitySearch"></a>

Namespace: [Vercel.AI.Gateway](/api/Vercel.AI.Gateway/)


```csharp
public static class GatewayPerplexitySearch
```


Declares the Gateway Perplexity Search tool: a web search through Perplexity. The AI Gateway executes it for any
model. Maps to `gatewayTools.perplexitySearch`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayPerplexitySearch.cs#L14)

## Properties

<a id="Vercel_AI_Gateway_GatewayPerplexitySearch_InputSchema_"></a>
<a id="Vercel_AI_Gateway_GatewayPerplexitySearch_InputSchema"></a>

### InputSchema


```csharp
public static JsonElement InputSchema { get; }
```


Input schema the model fills: `query` and the optional search filters.

**Value:** [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayPerplexitySearch.cs#L76)

<a id="Vercel_AI_Gateway_GatewayPerplexitySearch_OutputSchema_"></a>
<a id="Vercel_AI_Gateway_GatewayPerplexitySearch_OutputSchema"></a>

### OutputSchema


```csharp
public static JsonElement OutputSchema { get; }
```


Output schema: a search response or an error.

**Value:** [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayPerplexitySearch.cs#L79)

## Methods

<a id="Vercel_AI_Gateway_GatewayPerplexitySearch_Create_"></a>
<a id="Vercel_AI_Gateway_GatewayPerplexitySearch_Create_Vercel_AI_Gateway_GatewayPerplexitySearchConfig_"></a>

### Create(GatewayPerplexitySearchConfig?)


```csharp
public static Tool Create(GatewayPerplexitySearchConfig? config = null)
```


Creates the Perplexity Search tool. The tool is executed by the AI Gateway, so it has no local execute function.
Maps to `gatewayTools.perplexitySearch`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `config` | [GatewayPerplexitySearchConfig](/api/Vercel.AI.Gateway/GatewayPerplexitySearchConfig/) |  |

**Returns:** [Tool](/api/Vercel.AI/Tool/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayPerplexitySearch.cs#L85)
