---
title: "GoogleDecisionModelOptions"
description: "Call-level options for Gemini decision models. Maps to GoogleDecisionModelOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleDecisionModelOptions"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleDecisionModelOptions"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public sealed class GoogleDecisionModelOptions
```


Call-level options for Gemini decision models. Maps to `GoogleDecisionModelOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleDecisionModelOptions.cs#L11)

## Properties

<a id="Vercel_AI_Google_GoogleDecisionModelOptions_MediaResolution_"></a>
<a id="Vercel_AI_Google_GoogleDecisionModelOptions_MediaResolution"></a>

### MediaResolution


```csharp
public string? MediaResolution { get; init; }
```


Default visual resolution for image, PDF, and video state: `low`, `medium`, `high`, or `ultra_high`.
A file's own [Resolution](/api/Vercel.AI.Google/GoogleDecisionFileOptions/#Vercel_AI_Google_GoogleDecisionFileOptions_Resolution) takes precedence. Audio is not affected.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleDecisionModelOptions.cs#L17)

## Methods

<a id="Vercel_AI_Google_GoogleDecisionModelOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_Google_GoogleDecisionModelOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Builds the `google` provider options entry. Options that are not set are omitted.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleDecisionModelOptions.cs#L20)
