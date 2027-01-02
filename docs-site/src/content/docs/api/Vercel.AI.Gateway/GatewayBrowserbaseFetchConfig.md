---
title: "GatewayBrowserbaseFetchConfig"
description: "Configuration of the Gateway Browserbase Fetch tool. Maps to BrowserbaseFetchConfig."
editUrl: false
prev: false
next: false
sidebar:
  label: "GatewayBrowserbaseFetchConfig"
  hidden: true
---

<a id="Vercel_AI_Gateway_GatewayBrowserbaseFetchConfig"></a>

Namespace: [Vercel.AI.Gateway](/api/Vercel.AI.Gateway/)


```csharp
public sealed class GatewayBrowserbaseFetchConfig
```


Configuration of the Gateway Browserbase Fetch tool. Maps to `BrowserbaseFetchConfig`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayBrowserbaseFetch.cs#L88)

## Properties

<a id="Vercel_AI_Gateway_GatewayBrowserbaseFetchConfig_AllowInsecureSsl_"></a>
<a id="Vercel_AI_Gateway_GatewayBrowserbaseFetchConfig_AllowInsecureSsl"></a>

### AllowInsecureSsl


```csharp
public bool? AllowInsecureSsl { get; set; }
```


Whether to bypass TLS certificate verification. The Gateway default is false. Maps to `allowInsecureSsl`.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayBrowserbaseFetch.cs#L94)

<a id="Vercel_AI_Gateway_GatewayBrowserbaseFetchConfig_AllowRedirects_"></a>
<a id="Vercel_AI_Gateway_GatewayBrowserbaseFetchConfig_AllowRedirects"></a>

### AllowRedirects


```csharp
public bool? AllowRedirects { get; set; }
```


Whether to follow HTTP redirects. The Gateway default is false. Maps to `allowRedirects`.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayBrowserbaseFetch.cs#L91)

<a id="Vercel_AI_Gateway_GatewayBrowserbaseFetchConfig_Format_"></a>
<a id="Vercel_AI_Gateway_GatewayBrowserbaseFetchConfig_Format"></a>

### Format


```csharp
public string? Format { get; set; }
```


Output format: `raw`, `markdown` or `json`. The Gateway default is `raw`. Maps to `format`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayBrowserbaseFetch.cs#L100)

<a id="Vercel_AI_Gateway_GatewayBrowserbaseFetchConfig_Proxies_"></a>
<a id="Vercel_AI_Gateway_GatewayBrowserbaseFetchConfig_Proxies"></a>

### Proxies


```csharp
public bool? Proxies { get; set; }
```


Whether to route the request through Browserbase proxies. The Gateway default is false. Maps to `proxies`.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayBrowserbaseFetch.cs#L97)

<a id="Vercel_AI_Gateway_GatewayBrowserbaseFetchConfig_Schema_"></a>
<a id="Vercel_AI_Gateway_GatewayBrowserbaseFetchConfig_Schema"></a>

### Schema


```csharp
public JsonElement? Schema { get; set; }
```


JSON Schema for the extracted content. Only used when [Format](#Vercel_AI_Gateway_GatewayBrowserbaseFetchConfig_Format) is `json`. Maps to `schema`.

**Value:** [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayBrowserbaseFetch.cs#L103)
