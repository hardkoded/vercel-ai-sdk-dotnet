---
title: "OpenAIImageModelEditOptions"
description: "Options of an OpenAI image edit. Maps to OpenAIImageModelEditOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAIImageModelEditOptions"
  hidden: true
---

<a id="Vercel_AI_OpenAI_OpenAIImageModelEditOptions"></a>

Namespace: [Vercel.AI.OpenAI](/api/Vercel.AI.OpenAI/)


```csharp
public sealed class OpenAIImageModelEditOptions : OpenAIImageModelOptions
```


Options of an OpenAI image edit. Maps to `OpenAIImageModelEditOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [OpenAIImageModelOptions](/api/Vercel.AI.OpenAI/OpenAIImageModelOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Image/OpenAIImageModelOptions.cs#L215)

## Properties

<a id="Vercel_AI_OpenAI_OpenAIImageModelEditOptions_InputFidelity_"></a>
<a id="Vercel_AI_OpenAI_OpenAIImageModelEditOptions_InputFidelity"></a>

### InputFidelity


```csharp
public string? InputFidelity { get; set; }
```


Fidelity of the output image(s) to the input image(s): `high` or `low`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Image/OpenAIImageModelOptions.cs#L218)

<a id="Vercel_AI_OpenAI_OpenAIImageModelEditOptions_Markup_"></a>
<a id="Vercel_AI_OpenAI_OpenAIImageModelEditOptions_Markup"></a>

### Markup


```csharp
public string? Markup { get; set; }
```


A transparent PNG overlaid on the first input image to mark up the regions to change, as an HTTPS URL or a base64 data
URL. It must match the dimensions of the first image. Cannot be combined with a mask.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Image/OpenAIImageModelOptions.cs#L224)

<a id="Vercel_AI_OpenAI_OpenAIImageModelEditOptions_Moderation_"></a>
<a id="Vercel_AI_OpenAI_OpenAIImageModelEditOptions_Moderation"></a>

### Moderation


```csharp
public string? Moderation { get; set; }
```


Content moderation level: `auto` or `low`, which applies less restrictive filtering.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/Image/OpenAIImageModelOptions.cs#L227)
