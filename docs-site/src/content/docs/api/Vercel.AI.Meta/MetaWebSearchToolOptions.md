---
title: "MetaWebSearchToolOptions"
description: "Options of WebSearch(MetaWebSearchToolOptions). Maps to MetaWebSearchArgs."
editUrl: false
prev: false
next: false
sidebar:
  label: "MetaWebSearchToolOptions"
  hidden: true
---

<a id="Vercel_AI_Meta_MetaWebSearchToolOptions"></a>

Namespace: [Vercel.AI.Meta](/api/Vercel.AI.Meta/)


```csharp
public sealed class MetaWebSearchToolOptions
```


Options of [WebSearch(MetaWebSearchToolOptions)](/api/Vercel.AI.Meta/MetaTools/#Vercel_AI_Meta_MetaTools_WebSearch_Vercel_AI_Meta_MetaWebSearchToolOptions_). Maps to `MetaWebSearchArgs`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaTools.cs#L13)

## Properties

<a id="Vercel_AI_Meta_MetaWebSearchToolOptions_SearchContextSize_"></a>
<a id="Vercel_AI_Meta_MetaWebSearchToolOptions_SearchContextSize"></a>

### SearchContextSize


```csharp
public string? SearchContextSize { get; set; }
```


Controls how much retrieved content reaches the model: `low`, `medium` (the default of the API) or
`high`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaTools.cs#L19)

<a id="Vercel_AI_Meta_MetaWebSearchToolOptions_UserLocation_"></a>
<a id="Vercel_AI_Meta_MetaWebSearchToolOptions_UserLocation"></a>

### UserLocation


```csharp
public MetaWebSearchUserLocation? UserLocation { get; set; }
```


Approximate end-user location to localize search results.

**Value:** [MetaWebSearchUserLocation](/api/Vercel.AI.Meta/MetaWebSearchUserLocation/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaTools.cs#L22)
