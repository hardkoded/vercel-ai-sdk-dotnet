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
public sealed class GoogleDecisionModelOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Call-level options for Gemini decision models. Maps to `GoogleDecisionModelOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleDecisionModelOptions.cs#L29)

## Properties

<a id="Vercel_AI_Google_GoogleDecisionModelOptions_Entries_"></a>
<a id="Vercel_AI_Google_GoogleDecisionModelOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleDecisionModelOptions.cs#L32)

<a id="Vercel_AI_Google_GoogleDecisionModelOptions_MediaResolution_"></a>
<a id="Vercel_AI_Google_GoogleDecisionModelOptions_MediaResolution"></a>

### MediaResolution


```csharp
public GoogleDecisionResolution? MediaResolution { get; init; }
```


Default visual resolution for image, PDF, and video state. A file's own
[Resolution](/api/Vercel.AI.Google/GoogleDecisionFileOptions/#Vercel_AI_Google_GoogleDecisionFileOptions_Resolution) takes precedence. Audio is not affected.

**Value:** `GoogleDecisionResolution?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleDecisionModelOptions.cs#L38)

## Methods

<a id="Vercel_AI_Google_GoogleDecisionModelOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_Google_GoogleDecisionModelOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Builds the `google` provider options entry. Options that are not set are omitted.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleDecisionModelOptions.cs#L41)
