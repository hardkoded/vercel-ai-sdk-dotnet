---
title: "GoogleSearchOptions"
description: "Arguments of String). Maps to GoogleSearchToolArgs."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleSearchOptions"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleSearchOptions"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public sealed class GoogleSearchOptions
```


Arguments of `String)`. Maps to `GoogleSearchToolArgs`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleTools.cs#L11)

## Properties

<a id="Vercel_AI_Google_GoogleSearchOptions_SearchTypes_"></a>
<a id="Vercel_AI_Google_GoogleSearchOptions_SearchTypes"></a>

### SearchTypes


```csharp
public JsonObject? SearchTypes { get; init; }
```


Search types to enable, such as web and image search. A JSON object such as `{"webSearch":{}}`.

**Value:** [JsonObject](https://learn.microsoft.com/dotnet/api/system.text.json.nodes.jsonobject)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleTools.cs#L14)

<a id="Vercel_AI_Google_GoogleSearchOptions_TimeRangeFilter_"></a>
<a id="Vercel_AI_Google_GoogleSearchOptions_TimeRangeFilter"></a>

### TimeRangeFilter


```csharp
public JsonObject? TimeRangeFilter { get; init; }
```


Restricts results to a time range. A JSON object with `startTime` and `endTime`.

**Value:** [JsonObject](https://learn.microsoft.com/dotnet/api/system.text.json.nodes.jsonobject)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleTools.cs#L17)
