---
title: "PerplexityMcpTool"
description: "The mcp native tool."
editUrl: false
prev: false
next: false
sidebar:
  label: "PerplexityMcpTool"
  hidden: true
---

<a id="Vercel_AI_Perplexity_PerplexityMcpTool"></a>

Namespace: [Vercel.AI.Perplexity](/api/Vercel.AI.Perplexity/)


```csharp
public sealed class PerplexityMcpTool : PerplexityNativeTool
```


The `mcp` native tool.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [PerplexityNativeTool](/api/Vercel.AI.Perplexity/PerplexityNativeTool/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Perplexity/PerplexityLanguageModelOptions.cs#L232)

## Properties

<a id="Vercel_AI_Perplexity_PerplexityMcpTool_AllowedTools_"></a>
<a id="Vercel_AI_Perplexity_PerplexityMcpTool_AllowedTools"></a>

### AllowedTools


```csharp
public IReadOnlyList<string>? AllowedTools { get; set; }
```


Maps to `allowed_tools`.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Perplexity/PerplexityLanguageModelOptions.cs#L241)

<a id="Vercel_AI_Perplexity_PerplexityMcpTool_Authorization_"></a>
<a id="Vercel_AI_Perplexity_PerplexityMcpTool_Authorization"></a>

### Authorization


```csharp
public string? Authorization { get; set; }
```


Authorization of the server.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Perplexity/PerplexityLanguageModelOptions.cs#L244)

<a id="Vercel_AI_Perplexity_PerplexityMcpTool_DeferLoading_"></a>
<a id="Vercel_AI_Perplexity_PerplexityMcpTool_DeferLoading"></a>

### DeferLoading


```csharp
public bool? DeferLoading { get; set; }
```


Maps to `defer_loading`.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Perplexity/PerplexityLanguageModelOptions.cs#L247)

<a id="Vercel_AI_Perplexity_PerplexityMcpTool_Headers_"></a>
<a id="Vercel_AI_Perplexity_PerplexityMcpTool_Headers"></a>

### Headers


```csharp
public IReadOnlyDictionary<string, string>? Headers { get; set; }
```


Headers sent to the server.

**Value:** [IReadOnlyDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Perplexity/PerplexityLanguageModelOptions.cs#L250)

<a id="Vercel_AI_Perplexity_PerplexityMcpTool_ServerLabel_"></a>
<a id="Vercel_AI_Perplexity_PerplexityMcpTool_ServerLabel"></a>

### ServerLabel


```csharp
public string ServerLabel { get; set; }
```


Maps to `server_label`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Perplexity/PerplexityLanguageModelOptions.cs#L235)

<a id="Vercel_AI_Perplexity_PerplexityMcpTool_ServerUrl_"></a>
<a id="Vercel_AI_Perplexity_PerplexityMcpTool_ServerUrl"></a>

### ServerUrl


```csharp
public string ServerUrl { get; set; }
```


Maps to `server_url`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Perplexity/PerplexityLanguageModelOptions.cs#L238)
