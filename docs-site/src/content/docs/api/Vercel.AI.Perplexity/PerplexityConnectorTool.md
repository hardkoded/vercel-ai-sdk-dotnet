---
title: "PerplexityConnectorTool"
description: "The connector native tool."
editUrl: false
prev: false
next: false
sidebar:
  label: "PerplexityConnectorTool"
  hidden: true
---

<a id="Vercel_AI_Perplexity_PerplexityConnectorTool"></a>

Namespace: [Vercel.AI.Perplexity](/api/Vercel.AI.Perplexity/)


```csharp
public sealed class PerplexityConnectorTool : PerplexityNativeTool
```


The `connector` native tool.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [PerplexityNativeTool](/api/Vercel.AI.Perplexity/PerplexityNativeTool/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Perplexity/PerplexityLanguageModelOptions.cs#L275)

## Properties

<a id="Vercel_AI_Perplexity_PerplexityConnectorTool_AllowedTools_"></a>
<a id="Vercel_AI_Perplexity_PerplexityConnectorTool_AllowedTools"></a>

### AllowedTools


```csharp
public IReadOnlyList<string>? AllowedTools { get; set; }
```


Maps to `allowed_tools`.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Perplexity/PerplexityLanguageModelOptions.cs#L287)

<a id="Vercel_AI_Perplexity_PerplexityConnectorTool_Id_"></a>
<a id="Vercel_AI_Perplexity_PerplexityConnectorTool_Id"></a>

### Id


```csharp
public string Id { get; set; }
```


Connector id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Perplexity/PerplexityLanguageModelOptions.cs#L278)

<a id="Vercel_AI_Perplexity_PerplexityConnectorTool_ServerDescription_"></a>
<a id="Vercel_AI_Perplexity_PerplexityConnectorTool_ServerDescription"></a>

### ServerDescription


```csharp
public string? ServerDescription { get; set; }
```


Maps to `server_description`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Perplexity/PerplexityLanguageModelOptions.cs#L284)

<a id="Vercel_AI_Perplexity_PerplexityConnectorTool_ServerLabel_"></a>
<a id="Vercel_AI_Perplexity_PerplexityConnectorTool_ServerLabel"></a>

### ServerLabel


```csharp
public string ServerLabel { get; set; }
```


Maps to `server_label`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Perplexity/PerplexityLanguageModelOptions.cs#L281)
