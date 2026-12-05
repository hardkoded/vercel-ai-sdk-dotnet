---
title: "GatewayParallelSearch"
description: "Declares the Gateway Parallel Search tool: a web search through Parallel. The AI Gateway executes it for any model. Maps to gatewayTools.parallelSearch."
editUrl: false
prev: false
next: false
sidebar:
  label: "GatewayParallelSearch"
  hidden: true
---

<a id="Vercel_AI_Gateway_GatewayParallelSearch"></a>

Namespace: [Vercel.AI.Gateway](/api/Vercel.AI.Gateway/)


```csharp
public static class GatewayParallelSearch
```


Declares the Gateway Parallel Search tool: a web search through Parallel. The AI Gateway executes it for any model.
Maps to `gatewayTools.parallelSearch`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayParallelSearch.cs#L14)

## Properties

<a id="Vercel_AI_Gateway_GatewayParallelSearch_InputSchema_"></a>
<a id="Vercel_AI_Gateway_GatewayParallelSearch_InputSchema"></a>

### InputSchema


```csharp
public static JsonElement InputSchema { get; }
```


Input schema the model fills: `objective` and the optional search settings.

**Value:** [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayParallelSearch.cs#L115)

<a id="Vercel_AI_Gateway_GatewayParallelSearch_OutputSchema_"></a>
<a id="Vercel_AI_Gateway_GatewayParallelSearch_OutputSchema"></a>

### OutputSchema


```csharp
public static JsonElement OutputSchema { get; }
```


Output schema: a search response or a [GatewayToolError](/api/Vercel.AI.Gateway/GatewayToolError/).

**Value:** [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayParallelSearch.cs#L118)

## Methods

<a id="Vercel_AI_Gateway_GatewayParallelSearch_Create_"></a>
<a id="Vercel_AI_Gateway_GatewayParallelSearch_Create_Vercel_AI_Gateway_GatewayParallelSearchConfig_"></a>

### Create(GatewayParallelSearchConfig?)


```csharp
public static Tool Create(GatewayParallelSearchConfig? config = null)
```


Creates the Parallel Search tool. The tool is executed by the AI Gateway, so it has no local execute function.
Maps to `gatewayTools.parallelSearch`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `config` | [GatewayParallelSearchConfig](/api/Vercel.AI.Gateway/GatewayParallelSearchConfig/) |  |

**Returns:** [Tool](/api/Vercel.AI/Tool/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayParallelSearch.cs#L124)
