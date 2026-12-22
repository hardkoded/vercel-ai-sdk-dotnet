---
title: "GoogleCacheControl"
description: "Request-level context caching control of Gemini GenerateContent. Maps to the cacheControl object of GoogleLanguageModelOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleCacheControl"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleCacheControl"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public sealed class GoogleCacheControl
```


Request-level context caching control of Gemini GenerateContent. Maps to the `cacheControl` object of `GoogleLanguageModelOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelOptions.cs#L287)

## Properties

<a id="Vercel_AI_Google_GoogleCacheControl_Mode_"></a>
<a id="Vercel_AI_Google_GoogleCacheControl_Mode"></a>

### Mode


```csharp
public GoogleCacheControlMode Mode { get; set; }
```


The only mode is [Off](/api/Vercel.AI.Google/GoogleCacheControlMode/#Vercel_AI_Google_GoogleCacheControlMode_Off), which opts out of implicit cache writes for the request.

**Value:** [GoogleCacheControlMode](/api/Vercel.AI.Google/GoogleCacheControlMode/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelOptions.cs#L290)
