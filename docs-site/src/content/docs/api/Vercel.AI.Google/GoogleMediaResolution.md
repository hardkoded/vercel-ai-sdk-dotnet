---
title: "GoogleMediaResolution"
description: "Rendering resolution for one file. Maps to mediaResolution."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleMediaResolution"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleMediaResolution"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public sealed class GoogleMediaResolution
```


Rendering resolution for one file. Maps to `mediaResolution`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleFilePartOptions.cs#L73)

## Properties

<a id="Vercel_AI_Google_GoogleMediaResolution_Level_"></a>
<a id="Vercel_AI_Google_GoogleMediaResolution_Level"></a>

### Level


```csharp
[JsonPropertyName("level")]
[JsonConverter(typeof(GoogleMediaResolutionConverter))]
public GoogleMediaResolutionLevel Level { get; set; }
```


[Low](/api/Vercel.AI.Google/GoogleMediaResolutionLevel/#Vercel_AI_Google_GoogleMediaResolutionLevel_Low), [Medium](/api/Vercel.AI.Google/GoogleMediaResolutionLevel/#Vercel_AI_Google_GoogleMediaResolutionLevel_Medium) or
[High](/api/Vercel.AI.Google/GoogleMediaResolutionLevel/#Vercel_AI_Google_GoogleMediaResolutionLevel_High). A file part does not take `Unspecified`.

**Value:** [GoogleMediaResolutionLevel](/api/Vercel.AI.Google/GoogleMediaResolutionLevel/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleFilePartOptions.cs#L79)
