---
title: "GatewayBrowserbaseFetch"
description: "Declares the Gateway Browserbase Fetch tool: fetches a page through Browserbase and returns the raw body, Markdown, or JSON extracted with a schema. The AI G..."
editUrl: false
prev: false
next: false
sidebar:
  label: "GatewayBrowserbaseFetch"
  hidden: true
---

<a id="Vercel_AI_Gateway_GatewayBrowserbaseFetch"></a>

Namespace: [Vercel.AI.Gateway](/api/Vercel.AI.Gateway/)


```csharp
public static class GatewayBrowserbaseFetch
```


Declares the Gateway Browserbase Fetch tool: fetches a page through Browserbase and returns the raw body, Markdown, or JSON
extracted with a schema. The AI Gateway executes it for any model. Maps to `gatewayTools.browserbaseFetch`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayBrowserbaseFetch.cs#L14)

## Properties

<a id="Vercel_AI_Gateway_GatewayBrowserbaseFetch_InputSchema_"></a>
<a id="Vercel_AI_Gateway_GatewayBrowserbaseFetch_InputSchema"></a>

### InputSchema


```csharp
public static JsonElement InputSchema { get; }
```


Input schema the model fills: `url` and the optional fetch settings.

**Value:** [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayBrowserbaseFetch.cs#L58)

<a id="Vercel_AI_Gateway_GatewayBrowserbaseFetch_OutputSchema_"></a>
<a id="Vercel_AI_Gateway_GatewayBrowserbaseFetch_OutputSchema"></a>

### OutputSchema


```csharp
public static JsonElement OutputSchema { get; }
```


Output schema: a fetch response or an error.

**Value:** [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayBrowserbaseFetch.cs#L61)

## Methods

<a id="Vercel_AI_Gateway_GatewayBrowserbaseFetch_Create_"></a>
<a id="Vercel_AI_Gateway_GatewayBrowserbaseFetch_Create_Vercel_AI_Gateway_GatewayBrowserbaseFetchConfig_"></a>

### Create(GatewayBrowserbaseFetchConfig?)


```csharp
public static Tool Create(GatewayBrowserbaseFetchConfig? config = null)
```


Creates the Browserbase Fetch tool. The tool is executed by the AI Gateway, so it has no local execute function.
Maps to `gatewayTools.browserbaseFetch`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `config` | [GatewayBrowserbaseFetchConfig](/api/Vercel.AI.Gateway/GatewayBrowserbaseFetchConfig/) |  |

**Returns:** [Tool](/api/Vercel.AI/Tool/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayBrowserbaseFetch.cs#L67)
