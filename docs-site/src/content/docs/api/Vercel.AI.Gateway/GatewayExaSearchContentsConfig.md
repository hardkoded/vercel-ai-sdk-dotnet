---
title: "GatewayExaSearchContentsConfig"
description: "Content extraction controls of the Gateway Exa Search tool. Upstream types text, highlights and subpageTarget as a union: set either the plain value or its o..."
editUrl: false
prev: false
next: false
sidebar:
  label: "GatewayExaSearchContentsConfig"
  hidden: true
---

<a id="Vercel_AI_Gateway_GatewayExaSearchContentsConfig"></a>

Namespace: [Vercel.AI.Gateway](/api/Vercel.AI.Gateway/)


```csharp
public sealed class GatewayExaSearchContentsConfig
```


Content extraction controls of the Gateway Exa Search tool. Upstream types `text`, `highlights` and
`subpageTarget` as a union: set either the plain value or its options, not both. Maps to `ExaSearchContentsConfig`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayExaSearch.cs#L242)

## Properties

<a id="Vercel_AI_Gateway_GatewayExaSearchContentsConfig_Extras_"></a>
<a id="Vercel_AI_Gateway_GatewayExaSearchContentsConfig_Extras"></a>

### Extras


```csharp
public GatewayExaSearchExtrasConfig? Extras { get; set; }
```


Extra links to return. Maps to `extras`.

**Value:** [GatewayExaSearchExtrasConfig](/api/Vercel.AI.Gateway/GatewayExaSearchExtrasConfig/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayExaSearch.cs#L272)

<a id="Vercel_AI_Gateway_GatewayExaSearchContentsConfig_Highlights_"></a>
<a id="Vercel_AI_Gateway_GatewayExaSearchContentsConfig_Highlights"></a>

### Highlights


```csharp
public bool? Highlights { get; set; }
```


Return highlights. Use [HighlightsOptions](#Vercel_AI_Gateway_GatewayExaSearchContentsConfig_HighlightsOptions) to tune them. Maps to `highlights: boolean`.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayExaSearch.cs#L251)

<a id="Vercel_AI_Gateway_GatewayExaSearchContentsConfig_HighlightsOptions_"></a>
<a id="Vercel_AI_Gateway_GatewayExaSearchContentsConfig_HighlightsOptions"></a>

### HighlightsOptions


```csharp
public GatewayExaSearchHighlightsConfig? HighlightsOptions { get; set; }
```


Highlights options. Maps to `highlights: ExaSearchHighlightsConfig`.

**Value:** [GatewayExaSearchHighlightsConfig](/api/Vercel.AI.Gateway/GatewayExaSearchHighlightsConfig/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayExaSearch.cs#L254)

<a id="Vercel_AI_Gateway_GatewayExaSearchContentsConfig_LivecrawlTimeout_"></a>
<a id="Vercel_AI_Gateway_GatewayExaSearchContentsConfig_LivecrawlTimeout"></a>

### LivecrawlTimeout


```csharp
public double? LivecrawlTimeout { get; set; }
```


Timeout of a live crawl. Maps to `livecrawlTimeout`.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayExaSearch.cs#L260)

<a id="Vercel_AI_Gateway_GatewayExaSearchContentsConfig_MaxAgeHours_"></a>
<a id="Vercel_AI_Gateway_GatewayExaSearchContentsConfig_MaxAgeHours"></a>

### MaxAgeHours


```csharp
public double? MaxAgeHours { get; set; }
```


Maximum age of cached content in hours. Maps to `maxAgeHours`.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayExaSearch.cs#L257)

<a id="Vercel_AI_Gateway_GatewayExaSearchContentsConfig_SubpageTarget_"></a>
<a id="Vercel_AI_Gateway_GatewayExaSearchContentsConfig_SubpageTarget"></a>

### SubpageTarget


```csharp
public string? SubpageTarget { get; set; }
```


A subpage target. Use [SubpageTargets](#Vercel_AI_Gateway_GatewayExaSearchContentsConfig_SubpageTargets) for several. Maps to `subpageTarget: string`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayExaSearch.cs#L266)

<a id="Vercel_AI_Gateway_GatewayExaSearchContentsConfig_SubpageTargets_"></a>
<a id="Vercel_AI_Gateway_GatewayExaSearchContentsConfig_SubpageTargets"></a>

### SubpageTargets


```csharp
public IReadOnlyList<string>? SubpageTargets { get; set; }
```


Several subpage targets. Maps to `subpageTarget: string[]`.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayExaSearch.cs#L269)

<a id="Vercel_AI_Gateway_GatewayExaSearchContentsConfig_Subpages_"></a>
<a id="Vercel_AI_Gateway_GatewayExaSearchContentsConfig_Subpages"></a>

### Subpages


```csharp
public int? Subpages { get; set; }
```


Number of subpages to return per result. Maps to `subpages`.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayExaSearch.cs#L263)

<a id="Vercel_AI_Gateway_GatewayExaSearchContentsConfig_Text_"></a>
<a id="Vercel_AI_Gateway_GatewayExaSearchContentsConfig_Text"></a>

### Text


```csharp
public bool? Text { get; set; }
```


Return the page text. Use [TextOptions](#Vercel_AI_Gateway_GatewayExaSearchContentsConfig_TextOptions) to tune it. Maps to `text: boolean`.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayExaSearch.cs#L245)

<a id="Vercel_AI_Gateway_GatewayExaSearchContentsConfig_TextOptions_"></a>
<a id="Vercel_AI_Gateway_GatewayExaSearchContentsConfig_TextOptions"></a>

### TextOptions


```csharp
public GatewayExaSearchTextConfig? TextOptions { get; set; }
```


Text extraction options. Maps to `text: ExaSearchTextConfig`.

**Value:** [GatewayExaSearchTextConfig](/api/Vercel.AI.Gateway/GatewayExaSearchTextConfig/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayExaSearch.cs#L248)
