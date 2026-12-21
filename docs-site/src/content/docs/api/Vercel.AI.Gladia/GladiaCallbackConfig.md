---
title: "GladiaCallbackConfig"
description: "Maps to the callbackConfig option."
editUrl: false
prev: false
next: false
sidebar:
  label: "GladiaCallbackConfig"
  hidden: true
---

<a id="Vercel_AI_Gladia_GladiaCallbackConfig"></a>

Namespace: [Vercel.AI.Gladia](/api/Vercel.AI.Gladia/)


```csharp
public sealed class GladiaCallbackConfig
```


Maps to the `callbackConfig` option.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaTranscriptionModelOptions.cs#L340)

## Properties

<a id="Vercel_AI_Gladia_GladiaCallbackConfig_Method_"></a>
<a id="Vercel_AI_Gladia_GladiaCallbackConfig_Method"></a>

### Method


```csharp
public GladiaCallbackMethod? Method { get; set; }
```


The HTTP method of the callback.

**Value:** `GladiaCallbackMethod?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaTranscriptionModelOptions.cs#L346)

<a id="Vercel_AI_Gladia_GladiaCallbackConfig_Url_"></a>
<a id="Vercel_AI_Gladia_GladiaCallbackConfig_Url"></a>

### Url


```csharp
public string Url { get; set; }
```


The URL Gladia calls when the transcription is complete.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaTranscriptionModelOptions.cs#L343)
