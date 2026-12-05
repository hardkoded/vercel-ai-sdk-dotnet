---
title: "GatewayExaSearch"
description: "Declares the Gateway Exa Search tool: a web search through Exa. The AI Gateway executes it for any model. Maps to gatewayTools.exaSearch."
editUrl: false
prev: false
next: false
sidebar:
  label: "GatewayExaSearch"
  hidden: true
---

<a id="Vercel_AI_Gateway_GatewayExaSearch"></a>

Namespace: [Vercel.AI.Gateway](/api/Vercel.AI.Gateway/)


```csharp
public static class GatewayExaSearch
```


Declares the Gateway Exa Search tool: a web search through Exa. The AI Gateway executes it for any model. Maps to
`gatewayTools.exaSearch`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayExaSearch.cs#L14)

## Properties

<a id="Vercel_AI_Gateway_GatewayExaSearch_InputSchema_"></a>
<a id="Vercel_AI_Gateway_GatewayExaSearch_InputSchema"></a>

### InputSchema


```csharp
public static JsonElement InputSchema { get; }
```


Input schema the model fills: `query` and the optional search filters and content controls.

**Value:** [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayExaSearch.cs#L127)

<a id="Vercel_AI_Gateway_GatewayExaSearch_OutputSchema_"></a>
<a id="Vercel_AI_Gateway_GatewayExaSearch_OutputSchema"></a>

### OutputSchema


```csharp
public static JsonElement OutputSchema { get; }
```


Output schema: a search response or an error.

**Value:** [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayExaSearch.cs#L130)

## Methods

<a id="Vercel_AI_Gateway_GatewayExaSearch_Create_"></a>
<a id="Vercel_AI_Gateway_GatewayExaSearch_Create_Vercel_AI_Gateway_GatewayExaSearchConfig_"></a>

### Create(GatewayExaSearchConfig?)


```csharp
public static Tool Create(GatewayExaSearchConfig? config = null)
```


Creates the Exa Search tool. The tool is executed by the AI Gateway, so it has no local execute function.
Maps to `gatewayTools.exaSearch`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `config` | [GatewayExaSearchConfig](/api/Vercel.AI.Gateway/GatewayExaSearchConfig/) |  |

**Returns:** [Tool](/api/Vercel.AI/Tool/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayExaSearch.cs#L136)
