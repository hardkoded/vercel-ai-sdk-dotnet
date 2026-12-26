---
title: "TypeSafeAiFilePartProviderOptions"
description: "Provider options of a TypeSafe image file part, sent under providerOptions.typesafe. Assign it to the ProviderOptions of the file part as it is. Maps to Type..."
editUrl: false
prev: false
next: false
sidebar:
  label: "TypeSafeAiFilePartProviderOptions"
  hidden: true
---

<a id="Vercel_AI_TypeSafeAi_TypeSafeAiFilePartProviderOptions"></a>

Namespace: [Vercel.AI.TypeSafeAi](/api/Vercel.AI.TypeSafeAi/)


```csharp
public sealed class TypeSafeAiFilePartProviderOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Provider options of a TypeSafe image file part, sent under `providerOptions.typesafe`. Assign it to the
`ProviderOptions` of the file part as it is. Maps to `TypeSafeAiFilePartProviderOptions` of
`typesafe-ai-file-part-options.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/TypeSafeAi/TypeSafeAiDecisionModelOptions.cs#L49)

## Properties

<a id="Vercel_AI_TypeSafeAi_TypeSafeAiFilePartProviderOptions_Entries_"></a>
<a id="Vercel_AI_TypeSafeAi_TypeSafeAiFilePartProviderOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/TypeSafeAi/TypeSafeAiDecisionModelOptions.cs#L52)

<a id="Vercel_AI_TypeSafeAi_TypeSafeAiFilePartProviderOptions_InsertReference_"></a>
<a id="Vercel_AI_TypeSafeAi_TypeSafeAiFilePartProviderOptions_InsertReference"></a>

### InsertReference


```csharp
public bool? InsertReference { get; set; }
```


Whether to insert the reference into state at the file's position. Set to false to send the image only where you
reference it in instructions or criteria. Set to true to insert it even when the state already contains it. False
requires an explicit [Reference](#Vercel_AI_TypeSafeAi_TypeSafeAiFilePartProviderOptions_Reference). Defaults to inserting the reference unless the state already
contains it.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/TypeSafeAi/TypeSafeAiDecisionModelOptions.cs#L68)

<a id="Vercel_AI_TypeSafeAi_TypeSafeAiFilePartProviderOptions_Reference_"></a>
<a id="Vercel_AI_TypeSafeAi_TypeSafeAiFilePartProviderOptions_Reference"></a>

### Reference


```csharp
public string? Reference { get; set; }
```


Asset reference for this image. Inserted into state at the file's position unless the state already contains it.
Every occurrence in state, instructions, or criteria sends another copy of the image. Defaults to a generated
ID. References must be nonempty and unique within the request, and should not occur accidentally in other
request text.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/TypeSafeAi/TypeSafeAiDecisionModelOptions.cs#L60)

## Methods

<a id="Vercel_AI_TypeSafeAi_TypeSafeAiFilePartProviderOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_TypeSafeAi_TypeSafeAiFilePartProviderOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Returns the options under `typesafe`. Options that are not set are omitted.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/TypeSafeAi/TypeSafeAiDecisionModelOptions.cs#L71)
