---
title: "HumeSpeechCapabilities"
description: "Speech capabilities of Hume. Maps to the speech section of getHumeSpeechModelEntry."
editUrl: false
prev: false
next: false
sidebar:
  label: "HumeSpeechCapabilities"
  hidden: true
---

<a id="Vercel_AI_Hume_HumeSpeechCapabilities"></a>

Namespace: [Vercel.AI.Hume](/api/Vercel.AI.Hume/)


```csharp
public sealed class HumeSpeechCapabilities : SpeechCapabilities
```


Speech capabilities of Hume. Maps to the `speech` section of `getHumeSpeechModelEntry`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SpeechCapabilities](/api/Vercel.AI/SpeechCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Hume/HumeModelCatalog.cs#L10)

## Properties

<a id="Vercel_AI_Hume_HumeSpeechCapabilities_OutputFormats_"></a>
<a id="Vercel_AI_Hume_HumeSpeechCapabilities_OutputFormats"></a>

### OutputFormats


```csharp
public IReadOnlyList<string> OutputFormats { get; init; }
```


Upstream `outputFormats`.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Hume/HumeModelCatalog.cs#L16)

<a id="Vercel_AI_Hume_HumeSpeechCapabilities_Speed_"></a>
<a id="Vercel_AI_Hume_HumeSpeechCapabilities_Speed"></a>

### Speed


```csharp
public ModelCapability Speed { get; init; }
```


Upstream `speed`.

**Value:** [ModelCapability](/api/Vercel.AI/ModelCapability/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Hume/HumeModelCatalog.cs#L13)
