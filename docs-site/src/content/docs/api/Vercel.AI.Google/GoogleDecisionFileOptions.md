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
public sealed class GoogleDecisionFileOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Per-file options for Gemini decision model state. Maps to `GoogleDecisionFileOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleDecisionModelOptions.cs#L56)

## Properties

<a id="Vercel_AI_Google_GoogleDecisionFileOptions_Entries_"></a>
<a id="Vercel_AI_Google_GoogleDecisionFileOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleDecisionModelOptions.cs#L59)

<a id="Vercel_AI_Google_GoogleDecisionFileOptions_Resolution_"></a>
<a id="Vercel_AI_Google_GoogleDecisionFileOptions_Resolution"></a>

### Resolution


```csharp
public GoogleDecisionResolution? Resolution { get; init; }
```


Visual resolution for this image, PDF, or video. [UltraHigh](/api/Vercel.AI.Google/GoogleDecisionResolution/#Vercel_AI_Google_GoogleDecisionResolution_UltraHigh) is supported
for images only.

**Value:** `GoogleDecisionResolution?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleDecisionModelOptions.cs#L65)

## Methods

<a id="Vercel_AI_Google_GoogleDecisionFileOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_Google_GoogleDecisionFileOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Builds the `google` provider options entry. Options that are not set are omitted.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleDecisionModelOptions.cs#L68)
