---
title: "GoogleInteractionsProcessingMode"
description: "How Gemini processes a file. Maps to the processing enum and its static object."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleInteractionsProcessingMode"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleInteractionsProcessingMode"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public enum GoogleInteractionsProcessingMode
```


How Gemini processes a file. Maps to the `processing` enum and its `static` object.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractionsFileOptions.cs#L36)

## Fields

<a id="Vercel_AI_Google_GoogleInteractionsProcessingMode_Agentic"></a>

### Agentic


```csharp
Agentic = 1
```


`agentic`: the model explores the file on demand.

**Value:** [GoogleInteractionsProcessingMode](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractionsFileOptions.cs#L42)

<a id="Vercel_AI_Google_GoogleInteractionsProcessingMode_Auto"></a>

### Auto


```csharp
Auto = 0
```


`auto`.

**Value:** [GoogleInteractionsProcessingMode](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractionsFileOptions.cs#L39)

<a id="Vercel_AI_Google_GoogleInteractionsProcessingMode_Static"></a>

### Static


```csharp
Static = 2
```


`static`: the file is sampled at a fixed rate. Setting any detail implies it.

**Value:** [GoogleInteractionsProcessingMode](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractionsFileOptions.cs#L45)
