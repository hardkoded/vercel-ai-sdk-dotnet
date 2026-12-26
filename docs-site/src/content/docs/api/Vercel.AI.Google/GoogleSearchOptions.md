---
title: "GoogleSearchOptions"
description: "Arguments of GoogleSearch(GoogleSearchOptions, string). Maps to GoogleSearchToolArgs."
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


Arguments of [GoogleSearch(GoogleSearchOptions, string)](/api/Vercel.AI.Google/GoogleTools/#Vercel_AI_Google_GoogleTools_GoogleSearch_Vercel_AI_Google_GoogleSearchOptions_System_String_). Maps to `GoogleSearchToolArgs`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleTools.cs#L12)

## Properties

<a id="Vercel_AI_Google_GoogleSearchOptions_SearchTypes_"></a>
<a id="Vercel_AI_Google_GoogleSearchOptions_SearchTypes"></a>

### SearchTypes


```csharp
public JsonObject? SearchTypes { get; init; }
```


Search types to enable, such as web and image search. A JSON object such as `{"webSearch":{}}`.

**Value:** [JsonObject](https://learn.microsoft.com/dotnet/api/system.text.json.nodes.jsonobject)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleTools.cs#L15)

<a id="Vercel_AI_Google_GoogleSearchOptions_TimeRangeFilter_"></a>
<a id="Vercel_AI_Google_GoogleSearchOptions_TimeRangeFilter"></a>

### TimeRangeFilter


```csharp
public JsonObject? TimeRangeFilter { get; init; }
```


Restricts results to a time range. A JSON object with `startTime` and `endTime`.

**Value:** [JsonObject](https://learn.microsoft.com/dotnet/api/system.text.json.nodes.jsonobject)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleTools.cs#L18)
