---
title: "PerplexityNativeTool"
description: "A native Agent API tool. Maps to nativeToolSchema."
editUrl: false
prev: false
next: false
sidebar:
  label: "PerplexityNativeTool"
  hidden: true
---

<a id="Vercel_AI_Perplexity_PerplexityNativeTool"></a>

Namespace: [Vercel.AI.Perplexity](/api/Vercel.AI.Perplexity/)


```csharp
public abstract class PerplexityNativeTool
```


A native Agent API tool. Maps to `nativeToolSchema`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Derived:** [PerplexityConnectorTool](/api/Vercel.AI.Perplexity/PerplexityConnectorTool/), [PerplexityFetchUrlTool](/api/Vercel.AI.Perplexity/PerplexityFetchUrlTool/), [PerplexityFinanceSearchTool](/api/Vercel.AI.Perplexity/PerplexityFinanceSearchTool/), [PerplexityMcpTool](/api/Vercel.AI.Perplexity/PerplexityMcpTool/), [PerplexityPeopleSearchTool](/api/Vercel.AI.Perplexity/PerplexityPeopleSearchTool/), [PerplexitySandboxTool](/api/Vercel.AI.Perplexity/PerplexitySandboxTool/), [PerplexityWebSearchTool](/api/Vercel.AI.Perplexity/PerplexityWebSearchTool/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Perplexity/PerplexityLanguageModelOptions.cs#L12)

## Properties

<a id="Vercel_AI_Perplexity_PerplexityNativeTool_AdditionalProperties_"></a>
<a id="Vercel_AI_Perplexity_PerplexityNativeTool_AdditionalProperties"></a>

### AdditionalProperties


```csharp
public IReadOnlyDictionary<string, JsonElement>? AdditionalProperties { get; set; }
```


Other keys, sent as they are. A typed property wins over a key of the same name.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Perplexity/PerplexityLanguageModelOptions.cs#L15)
