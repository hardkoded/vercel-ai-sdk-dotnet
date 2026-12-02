---
title: "GoogleMcpServerOptions"
description: "Arguments of String)."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleMcpServerOptions"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleMcpServerOptions"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public sealed class GoogleMcpServerOptions
```


Arguments of `String)`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleTools.cs#L57)

## Properties

<a id="Vercel_AI_Google_GoogleMcpServerOptions_AllowedTools_"></a>
<a id="Vercel_AI_Google_GoogleMcpServerOptions_AllowedTools"></a>

### AllowedTools


```csharp
public IReadOnlyList<string>? AllowedTools { get; init; }
```


Tools the model may call.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleTools.cs#L69)

<a id="Vercel_AI_Google_GoogleMcpServerOptions_Headers_"></a>
<a id="Vercel_AI_Google_GoogleMcpServerOptions_Headers"></a>

### Headers


```csharp
public IReadOnlyDictionary<string, string>? Headers { get; init; }
```


Headers sent to the server. They carry credentials.

**Value:** [IReadOnlyDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleTools.cs#L66)

<a id="Vercel_AI_Google_GoogleMcpServerOptions_Name_"></a>
<a id="Vercel_AI_Google_GoogleMcpServerOptions_Name"></a>

### Name


```csharp
public string? Name { get; init; }
```


Name of the MCP server.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleTools.cs#L60)

<a id="Vercel_AI_Google_GoogleMcpServerOptions_Url_"></a>
<a id="Vercel_AI_Google_GoogleMcpServerOptions_Url"></a>

### Url


```csharp
public string? Url { get; init; }
```


URL of the MCP server.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleTools.cs#L63)
