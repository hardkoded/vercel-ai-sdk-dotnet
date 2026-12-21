---
title: "GoogleInteractionsFileOptions"
description: "Per-file options of the Gemini Interactions API. Assign it to the ProviderOptions of a file part as it is. Maps to GoogleInteractionsFileOptions of google-in..."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleInteractionsFileOptions"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleInteractionsFileOptions"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public sealed class GoogleInteractionsFileOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Per-file options of the Gemini Interactions API. Assign it to the `ProviderOptions` of a file part as it is.
Maps to `GoogleInteractionsFileOptions` of `google-interactions-file-options.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractionsFileOptions.cs#L256)

## Properties

<a id="Vercel_AI_Google_GoogleInteractionsFileOptions_Entries_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsFileOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractionsFileOptions.cs#L259)

<a id="Vercel_AI_Google_GoogleInteractionsFileOptions_Processing_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsFileOptions_Processing"></a>

### Processing


```csharp
public GoogleInteractionsProcessing? Processing { get; set; }
```


How Gemini processes the file.

**Value:** [GoogleInteractionsProcessing](/api/Vercel.AI.Google/GoogleInteractionsProcessing/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractionsFileOptions.cs#L271)

<a id="Vercel_AI_Google_GoogleInteractionsFileOptions_ReferenceType_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsFileOptions_ReferenceType"></a>

### ReferenceType


```csharp
public GoogleInteractionsReferenceType? ReferenceType { get; set; }
```


The role of an input image in a mask-constrained edit: the editable `BaseImage`, or the binary PNG
`Mask` whose white pixels may change.

**Value:** `GoogleInteractionsReferenceType?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractionsFileOptions.cs#L268)

<a id="Vercel_AI_Google_GoogleInteractionsFileOptions_Resolution_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsFileOptions_Resolution"></a>

### Resolution


```csharp
public GoogleInteractionsFileResolution? Resolution { get; set; }
```


The visual resolution of this file.

**Value:** `GoogleInteractionsFileResolution?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractionsFileOptions.cs#L262)

## Methods

<a id="Vercel_AI_Google_GoogleInteractionsFileOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsFileOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Validates the options and builds the `google` provider options entry. Options that are not set are omitted.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

**Exceptions**

| Type | Condition |
| --- | --- |
| [InvalidArgumentException](/api/Vercel.AI.Operations/InvalidArgumentException/) | An option has a value the Interactions API does not accept. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractionsFileOptions.cs#L275)
