---
title: "CartesiaRealtimeCapabilities"
description: "Realtime capabilities of a Cartesia model. Maps to the realtime section of getCartesiaRealtimeModelEntry."
editUrl: false
prev: false
next: false
sidebar:
  label: "CartesiaRealtimeCapabilities"
  hidden: true
---

<a id="Vercel_AI_Cartesia_CartesiaRealtimeCapabilities"></a>

Namespace: [Vercel.AI.Cartesia](/api/Vercel.AI.Cartesia/)


```csharp
public sealed class CartesiaRealtimeCapabilities : RealtimeCapabilities
```


Realtime capabilities of a Cartesia model. Maps to the `realtime` section of `getCartesiaRealtimeModelEntry`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [RealtimeCapabilities](/api/Vercel.AI/RealtimeCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cartesia/CartesiaModelCatalog.cs#L10)

## Properties

<a id="Vercel_AI_Cartesia_CartesiaRealtimeCapabilities_Keyterms_"></a>
<a id="Vercel_AI_Cartesia_CartesiaRealtimeCapabilities_Keyterms"></a>

### Keyterms


```csharp
public bool Keyterms { get; init; }
```


Upstream `keyterms`.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cartesia/CartesiaModelCatalog.cs#L19)

<a id="Vercel_AI_Cartesia_CartesiaRealtimeCapabilities_Transcription_"></a>
<a id="Vercel_AI_Cartesia_CartesiaRealtimeCapabilities_Transcription"></a>

### Transcription


```csharp
public bool Transcription { get; init; }
```


Upstream `transcription`.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cartesia/CartesiaModelCatalog.cs#L13)

<a id="Vercel_AI_Cartesia_CartesiaRealtimeCapabilities_TurnDetection_"></a>
<a id="Vercel_AI_Cartesia_CartesiaRealtimeCapabilities_TurnDetection"></a>

### TurnDetection


```csharp
public bool TurnDetection { get; init; }
```


Upstream `turnDetection`.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cartesia/CartesiaModelCatalog.cs#L16)
