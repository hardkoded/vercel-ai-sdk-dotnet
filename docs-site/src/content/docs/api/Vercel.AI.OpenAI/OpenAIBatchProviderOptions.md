---
title: "OpenAIBatchProviderOptions"
description: "OpenAI batch options. Assign it to ProviderOptions as it is. Maps to openaiBatchProviderOptionsSchema."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAIBatchProviderOptions"
  hidden: true
---

<a id="Vercel_AI_OpenAI_OpenAIBatchProviderOptions"></a>

Namespace: [Vercel.AI.OpenAI](/api/Vercel.AI.OpenAI/)


```csharp
public sealed class OpenAIBatchProviderOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


OpenAI batch options. Assign it to `ProviderOptions` as it is. Maps to `openaiBatchProviderOptionsSchema`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIBatchProviderOptions.cs#L15)

## Properties

<a id="Vercel_AI_OpenAI_OpenAIBatchProviderOptions_Entries_"></a>
<a id="Vercel_AI_OpenAI_OpenAIBatchProviderOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIBatchProviderOptions.cs#L18)

<a id="Vercel_AI_OpenAI_OpenAIBatchProviderOptions_InputFileExpiresAfter_"></a>
<a id="Vercel_AI_OpenAI_OpenAIBatchProviderOptions_InputFileExpiresAfter"></a>

### InputFileExpiresAfter


```csharp
public int? InputFileExpiresAfter { get; set; }
```


Seconds the uploaded batch input file is kept, from 3600 to 2592000. The default is 48 hours.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIBatchProviderOptions.cs#L21)

<a id="Vercel_AI_OpenAI_OpenAIBatchProviderOptions_OutputFileExpiresAfter_"></a>
<a id="Vercel_AI_OpenAI_OpenAIBatchProviderOptions_OutputFileExpiresAfter"></a>

### OutputFileExpiresAfter


```csharp
public int? OutputFileExpiresAfter { get; set; }
```


Seconds the output and error files are kept, from 3600 to 2592000.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIBatchProviderOptions.cs#L24)

## Methods

<a id="Vercel_AI_OpenAI_OpenAIBatchProviderOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_OpenAI_OpenAIBatchProviderOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Builds the provider options entry. Options that are not set are omitted.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

**Exceptions**

| Type | Condition |
| --- | --- |
| [InvalidArgumentException](/api/Vercel.AI.Operations/InvalidArgumentException/) | A value is out of range. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAIBatchProviderOptions.cs#L28)
