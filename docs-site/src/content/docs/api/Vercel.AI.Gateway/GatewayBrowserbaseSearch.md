---
title: "GatewayBrowserbaseSearch"
description: "Declares the Gateway Browserbase Search tool: a web search through Browserbase. The AI Gateway executes it for any model. Maps to gatewayTools.browserbaseSea..."
editUrl: false
prev: false
next: false
sidebar:
  label: "GatewayBrowserbaseSearch"
  hidden: true
---

<a id="Vercel_AI_Gateway_GatewayBrowserbaseSearch"></a>

Namespace: [Vercel.AI.Gateway](/api/Vercel.AI.Gateway/)


```csharp
public static class GatewayBrowserbaseSearch
```


Declares the Gateway Browserbase Search tool: a web search through Browserbase. The AI Gateway executes it for any
model. Maps to `gatewayTools.browserbaseSearch`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayBrowserbaseSearch.cs#L14)

## Properties

<a id="Vercel_AI_Gateway_GatewayBrowserbaseSearch_InputSchema_"></a>
<a id="Vercel_AI_Gateway_GatewayBrowserbaseSearch_InputSchema"></a>

### InputSchema


```csharp
public static JsonElement InputSchema { get; }
```


Input schema the model fills: `query` and `num_results`.

**Value:** [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayBrowserbaseSearch.cs#L66)

<a id="Vercel_AI_Gateway_GatewayBrowserbaseSearch_OutputSchema_"></a>
<a id="Vercel_AI_Gateway_GatewayBrowserbaseSearch_OutputSchema"></a>

### OutputSchema


```csharp
public static JsonElement OutputSchema { get; }
```


Output schema: a search response or an error.

**Value:** [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayBrowserbaseSearch.cs#L69)

## Methods

<a id="Vercel_AI_Gateway_GatewayBrowserbaseSearch_Create_"></a>
<a id="Vercel_AI_Gateway_GatewayBrowserbaseSearch_Create_Vercel_AI_Gateway_GatewayBrowserbaseSearchConfig_"></a>

### Create(GatewayBrowserbaseSearchConfig?)


```csharp
public static Tool Create(GatewayBrowserbaseSearchConfig? config = null)
```


Creates the Browserbase Search tool. The tool is executed by the AI Gateway, so it has no local execute function.
Maps to `gatewayTools.browserbaseSearch`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `config` | [GatewayBrowserbaseSearchConfig](/api/Vercel.AI.Gateway/GatewayBrowserbaseSearchConfig/) |  |

**Returns:** [Tool](/api/Vercel.AI/Tool/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayBrowserbaseSearch.cs#L75)
