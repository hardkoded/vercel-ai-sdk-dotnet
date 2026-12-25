---
title: "AlibabaVideoCapabilities"
description: "Video capabilities of an Alibaba model. Upstream capabilities.video."
editUrl: false
prev: false
next: false
sidebar:
  label: "AlibabaVideoCapabilities"
  hidden: true
---

<a id="Vercel_AI_Alibaba_AlibabaVideoCapabilities"></a>

Namespace: [Vercel.AI.Alibaba](/api/Vercel.AI.Alibaba/)


```csharp
public sealed class AlibabaVideoCapabilities : VideoCapabilities
```


Video capabilities of an Alibaba model. Upstream `capabilities.video`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [VideoCapabilities](/api/Vercel.AI/VideoCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaModelCatalog.cs#L156)

## Properties

<a id="Vercel_AI_Alibaba_AlibabaVideoCapabilities_AudioMode_"></a>
<a id="Vercel_AI_Alibaba_AlibabaVideoCapabilities_AudioMode"></a>

### AudioMode


```csharp
public string? AudioMode { get; init; }
```


Upstream `audioMode`: documented audio generation. Null: not declared.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaModelCatalog.cs#L159)

<a id="Vercel_AI_Alibaba_AlibabaVideoCapabilities_DurationRange_"></a>
<a id="Vercel_AI_Alibaba_AlibabaVideoCapabilities_DurationRange"></a>

### DurationRange


```csharp
public string? DurationRange { get; init; }
```


Upstream `durationRange`: documented duration range. Null: not declared.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaModelCatalog.cs#L165)

<a id="Vercel_AI_Alibaba_AlibabaVideoCapabilities_ResolutionTiers_"></a>
<a id="Vercel_AI_Alibaba_AlibabaVideoCapabilities_ResolutionTiers"></a>

### ResolutionTiers


```csharp
public IReadOnlyList<string>? ResolutionTiers { get; init; }
```


Upstream `resolutionTiers`: documented resolution tiers. Null: not declared.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Alibaba/AlibabaModelCatalog.cs#L162)
