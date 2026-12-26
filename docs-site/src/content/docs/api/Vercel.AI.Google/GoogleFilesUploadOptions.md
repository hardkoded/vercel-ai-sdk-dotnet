---
title: "GoogleFilesUploadOptions"
description: "Google file upload options. Assign it to ProviderOptions as it is. Maps to googleFilesUploadOptionsSchema."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleFilesUploadOptions"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleFilesUploadOptions"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public sealed class GoogleFilesUploadOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Google file upload options. Assign it to `ProviderOptions` as it is. Maps to `googleFilesUploadOptionsSchema`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleFilesUploadOptions.cs#L15)

## Properties

<a id="Vercel_AI_Google_GoogleFilesUploadOptions_AdditionalProperties_"></a>
<a id="Vercel_AI_Google_GoogleFilesUploadOptions_AdditionalProperties"></a>

### AdditionalProperties


```csharp
public Dictionary<string, JsonElement> AdditionalProperties { get; }
```


Other properties. The schema is loose and accepts them.

**Value:** [Dictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.dictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleFilesUploadOptions.cs#L30)

<a id="Vercel_AI_Google_GoogleFilesUploadOptions_DisplayName_"></a>
<a id="Vercel_AI_Google_GoogleFilesUploadOptions_DisplayName"></a>

### DisplayName


```csharp
public string? DisplayName { get; set; }
```


The display name of the file.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleFilesUploadOptions.cs#L21)

<a id="Vercel_AI_Google_GoogleFilesUploadOptions_Entries_"></a>
<a id="Vercel_AI_Google_GoogleFilesUploadOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleFilesUploadOptions.cs#L18)

<a id="Vercel_AI_Google_GoogleFilesUploadOptions_PollIntervalMs_"></a>
<a id="Vercel_AI_Google_GoogleFilesUploadOptions_PollIntervalMs"></a>

### PollIntervalMs


```csharp
public double? PollIntervalMs { get; set; }
```


Interval of the processing status checks in milliseconds. Positive.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleFilesUploadOptions.cs#L24)

<a id="Vercel_AI_Google_GoogleFilesUploadOptions_PollTimeoutMs_"></a>
<a id="Vercel_AI_Google_GoogleFilesUploadOptions_PollTimeoutMs"></a>

### PollTimeoutMs


```csharp
public double? PollTimeoutMs { get; set; }
```


Time to wait for processing in milliseconds. Positive.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleFilesUploadOptions.cs#L27)

## Methods

<a id="Vercel_AI_Google_GoogleFilesUploadOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_Google_GoogleFilesUploadOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Builds the provider options entry. Options that are not set are omitted.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleFilesUploadOptions.cs#L34)
