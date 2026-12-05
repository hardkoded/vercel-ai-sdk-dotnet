---
title: "GatewayExaSearchTextConfig"
description: "Text extraction options of the Gateway Exa Search tool. Maps to ExaSearchTextConfig."
editUrl: false
prev: false
next: false
sidebar:
  label: "GatewayExaSearchTextConfig"
  hidden: true
---

<a id="Vercel_AI_Gateway_GatewayExaSearchTextConfig"></a>

Namespace: [Vercel.AI.Gateway](/api/Vercel.AI.Gateway/)


```csharp
public sealed class GatewayExaSearchTextConfig
```


Text extraction options of the Gateway Exa Search tool. Maps to `ExaSearchTextConfig`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayExaSearch.cs#L370)

## Properties

<a id="Vercel_AI_Gateway_GatewayExaSearchTextConfig_ExcludeSections_"></a>
<a id="Vercel_AI_Gateway_GatewayExaSearchTextConfig_ExcludeSections"></a>

### ExcludeSections


```csharp
public IReadOnlyList<string>? ExcludeSections { get; set; }
```


Page sections to exclude. Maps to `excludeSections`.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayExaSearch.cs#L385)

<a id="Vercel_AI_Gateway_GatewayExaSearchTextConfig_IncludeHtmlTags_"></a>
<a id="Vercel_AI_Gateway_GatewayExaSearchTextConfig_IncludeHtmlTags"></a>

### IncludeHtmlTags


```csharp
public bool? IncludeHtmlTags { get; set; }
```


Whether to keep HTML tags. Maps to `includeHtmlTags`.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayExaSearch.cs#L376)

<a id="Vercel_AI_Gateway_GatewayExaSearchTextConfig_IncludeSections_"></a>
<a id="Vercel_AI_Gateway_GatewayExaSearchTextConfig_IncludeSections"></a>

### IncludeSections


```csharp
public IReadOnlyList<string>? IncludeSections { get; set; }
```


Page sections to include: `header`, `navigation`, `banner`, `body`, `sidebar`, `footer` or `metadata`. Maps to `includeSections`.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayExaSearch.cs#L382)

<a id="Vercel_AI_Gateway_GatewayExaSearchTextConfig_MaxCharacters_"></a>
<a id="Vercel_AI_Gateway_GatewayExaSearchTextConfig_MaxCharacters"></a>

### MaxCharacters


```csharp
public int? MaxCharacters { get; set; }
```


Maximum characters of text per result. Maps to `maxCharacters`.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayExaSearch.cs#L373)

<a id="Vercel_AI_Gateway_GatewayExaSearchTextConfig_Verbosity_"></a>
<a id="Vercel_AI_Gateway_GatewayExaSearchTextConfig_Verbosity"></a>

### Verbosity


```csharp
public string? Verbosity { get; set; }
```


Verbosity: `compact`, `standard` or `full`. Maps to `verbosity`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayExaSearch.cs#L379)
