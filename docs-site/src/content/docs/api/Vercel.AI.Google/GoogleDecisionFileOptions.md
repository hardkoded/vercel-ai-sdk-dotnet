---
title: "GoogleDecisionFileOptions"
description: "Per-file options for Gemini decision model state. Maps to GoogleDecisionFileOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleDecisionFileOptions"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleDecisionFileOptions"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public sealed class GoogleDecisionFileOptions
```


Per-file options for Gemini decision model state. Maps to `GoogleDecisionFileOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleDecisionModelOptions.cs#L36)

## Properties

<a id="Vercel_AI_Google_GoogleDecisionFileOptions_Resolution_"></a>
<a id="Vercel_AI_Google_GoogleDecisionFileOptions_Resolution"></a>

### Resolution


```csharp
public string? Resolution { get; init; }
```


Visual resolution for this image, PDF, or video: `low`, `medium`, `high`, or `ultra_high`.
`ultra_high` is supported for images only.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleDecisionModelOptions.cs#L42)

## Methods

<a id="Vercel_AI_Google_GoogleDecisionFileOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_Google_GoogleDecisionFileOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Builds the `google` provider options entry. Options that are not set are omitted.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleDecisionModelOptions.cs#L45)
