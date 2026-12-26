---
title: "GoogleSafetySetting"
description: "A safety setting. Maps to an entry of safetySettings of GoogleLanguageModelOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleSafetySetting"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleSafetySetting"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public sealed class GoogleSafetySetting
```


A safety setting. Maps to an entry of `safetySettings` of `GoogleLanguageModelOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelOptions.cs#L308)

## Properties

<a id="Vercel_AI_Google_GoogleSafetySetting_Category_"></a>
<a id="Vercel_AI_Google_GoogleSafetySetting_Category"></a>

### Category


```csharp
public GoogleHarmCategory Category { get; set; }
```


The harm category.

**Value:** [GoogleHarmCategory](/api/Vercel.AI.Google/GoogleHarmCategory/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelOptions.cs#L311)

<a id="Vercel_AI_Google_GoogleSafetySetting_Threshold_"></a>
<a id="Vercel_AI_Google_GoogleSafetySetting_Threshold"></a>

### Threshold


```csharp
public GoogleHarmBlockThreshold Threshold { get; set; }
```


The threshold from which content is blocked.

**Value:** [GoogleHarmBlockThreshold](/api/Vercel.AI.Google/GoogleHarmBlockThreshold/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelOptions.cs#L314)
