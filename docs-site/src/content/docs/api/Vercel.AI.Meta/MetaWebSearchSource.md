---
title: "MetaWebSearchSource"
description: "A source of a web search call: a url or an api."
editUrl: false
prev: false
next: false
sidebar:
  label: "MetaWebSearchSource"
  hidden: true
---

<a id="Vercel_AI_Meta_MetaWebSearchSource"></a>

Namespace: [Vercel.AI.Meta](/api/Vercel.AI.Meta/)


```csharp
public sealed class MetaWebSearchSource
```


A source of a web search call: a `url` or an `api`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaTools.cs#L66)

## Properties

<a id="Vercel_AI_Meta_MetaWebSearchSource_Name_"></a>
<a id="Vercel_AI_Meta_MetaWebSearchSource_Name"></a>

### Name


```csharp
[JsonPropertyName("name")]
public string? Name { get; set; }
```


The name of an `api` source.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaTools.cs#L77)

<a id="Vercel_AI_Meta_MetaWebSearchSource_Type_"></a>
<a id="Vercel_AI_Meta_MetaWebSearchSource_Type"></a>

### Type


```csharp
[JsonPropertyName("type")]
public string Type { get; set; }
```


`url` or `api`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaTools.cs#L69)

<a id="Vercel_AI_Meta_MetaWebSearchSource_Url_"></a>
<a id="Vercel_AI_Meta_MetaWebSearchSource_Url"></a>

### Url


```csharp
[JsonPropertyName("url")]
public string? Url { get; set; }
```


The URL of a `url` source.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaTools.cs#L73)
