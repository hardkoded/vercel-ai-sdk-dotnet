---
title: "OpenResponsesUrlCitationAnnotation"
description: "A url_citation annotation of an output text. Maps to Annotation."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenResponsesUrlCitationAnnotation"
  hidden: true
---

<a id="Vercel_AI_OpenResponses_OpenResponsesUrlCitationAnnotation"></a>

Namespace: [Vercel.AI.OpenResponses](/api/Vercel.AI.OpenResponses/)


```csharp
public sealed class OpenResponsesUrlCitationAnnotation
```


A `url_citation` annotation of an output text. Maps to `Annotation`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenResponses/OpenResponsesProviderMetadata.cs#L12)

## Properties

<a id="Vercel_AI_OpenResponses_OpenResponsesUrlCitationAnnotation_EndIndex_"></a>
<a id="Vercel_AI_OpenResponses_OpenResponsesUrlCitationAnnotation_EndIndex"></a>

### EndIndex


```csharp
public double EndIndex { get; init; }
```


End offset in the text (`end_index`).

**Value:** [double](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenResponses/OpenResponsesProviderMetadata.cs#L18)

<a id="Vercel_AI_OpenResponses_OpenResponsesUrlCitationAnnotation_StartIndex_"></a>
<a id="Vercel_AI_OpenResponses_OpenResponsesUrlCitationAnnotation_StartIndex"></a>

### StartIndex


```csharp
public double StartIndex { get; init; }
```


Start offset in the text (`start_index`).

**Value:** [double](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenResponses/OpenResponsesProviderMetadata.cs#L15)

<a id="Vercel_AI_OpenResponses_OpenResponsesUrlCitationAnnotation_Title_"></a>
<a id="Vercel_AI_OpenResponses_OpenResponsesUrlCitationAnnotation_Title"></a>

### Title


```csharp
public string? Title { get; init; }
```


The title of the cited page.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenResponses/OpenResponsesProviderMetadata.cs#L24)

<a id="Vercel_AI_OpenResponses_OpenResponsesUrlCitationAnnotation_Url_"></a>
<a id="Vercel_AI_OpenResponses_OpenResponsesUrlCitationAnnotation_Url"></a>

### Url


```csharp
public string Url { get; init; }
```


The cited URL.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenResponses/OpenResponsesProviderMetadata.cs#L21)
