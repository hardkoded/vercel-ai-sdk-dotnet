---
title: "GladiaPiiRedactionConfig"
description: "Maps to the piiRedactionConfig option."
editUrl: false
prev: false
next: false
sidebar:
  label: "GladiaPiiRedactionConfig"
  hidden: true
---

<a id="Vercel_AI_Gladia_GladiaPiiRedactionConfig"></a>

Namespace: [Vercel.AI.Gladia](/api/Vercel.AI.Gladia/)


```csharp
public sealed class GladiaPiiRedactionConfig
```


Maps to the `piiRedactionConfig` option.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaTranscriptionModelOptions.cs#L445)

## Properties

<a id="Vercel_AI_Gladia_GladiaPiiRedactionConfig_EntityTypes_"></a>
<a id="Vercel_AI_Gladia_GladiaPiiRedactionConfig_EntityTypes"></a>

### EntityTypes


```csharp
public IReadOnlyList<string>? EntityTypes { get; set; }
```


Entity types to redact.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaTranscriptionModelOptions.cs#L448)

<a id="Vercel_AI_Gladia_GladiaPiiRedactionConfig_ProcessedTextType_"></a>
<a id="Vercel_AI_Gladia_GladiaPiiRedactionConfig_ProcessedTextType"></a>

### ProcessedTextType


```csharp
public GladiaPiiProcessedTextType? ProcessedTextType { get; set; }
```


How redacted text should be represented.

**Value:** `GladiaPiiProcessedTextType?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gladia/GladiaTranscriptionModelOptions.cs#L451)
