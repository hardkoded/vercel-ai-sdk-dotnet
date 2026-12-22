---
title: "DeepSeekFilesOptions"
description: "DeepSeek file upload options. Assign it to ProviderOptions of an upload as it is. Maps to DeepSeekFilesOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "DeepSeekFilesOptions"
  hidden: true
---

<a id="Vercel_AI_DeepSeek_DeepSeekFilesOptions"></a>

Namespace: [Vercel.AI.DeepSeek](/api/Vercel.AI.DeepSeek/)


```csharp
public sealed class DeepSeekFilesOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


DeepSeek file upload options. Assign it to `ProviderOptions` of an upload as it is. Maps to
`DeepSeekFilesOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/DeepSeek/DeepSeekFilesOptions.cs#L15)

## Properties

<a id="Vercel_AI_DeepSeek_DeepSeekFilesOptions_Entries_"></a>
<a id="Vercel_AI_DeepSeek_DeepSeekFilesOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/DeepSeek/DeepSeekFilesOptions.cs#L18)

<a id="Vercel_AI_DeepSeek_DeepSeekFilesOptions_ExpiresAfter_"></a>
<a id="Vercel_AI_DeepSeek_DeepSeekFilesOptions_ExpiresAfter"></a>

### ExpiresAfter


```csharp
public int? ExpiresAfter { get; set; }
```


Seconds after creation before the file expires, from 1 hour to 30 days.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/DeepSeek/DeepSeekFilesOptions.cs#L33)
