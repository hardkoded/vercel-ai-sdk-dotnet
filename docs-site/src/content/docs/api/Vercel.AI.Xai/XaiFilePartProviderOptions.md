---
title: "XaiFilePartProviderOptions"
description: "xAI options of an image file part. Assign it to ProviderOptions as it is. Maps to XaiFilePartProviderOptions of xai-file-part-options.ts."
editUrl: false
prev: false
next: false
sidebar:
  label: "XaiFilePartProviderOptions"
  hidden: true
---

<a id="Vercel_AI_Xai_XaiFilePartProviderOptions"></a>

Namespace: [Vercel.AI.Xai](/api/Vercel.AI.Xai/)


```csharp
public sealed class XaiFilePartProviderOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


xAI options of an image file part. Assign it to `ProviderOptions` as it is. Maps to `XaiFilePartProviderOptions`
of `xai-file-part-options.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiFilePartProviderOptions.cs#L28)

## Properties

<a id="Vercel_AI_Xai_XaiFilePartProviderOptions_Entries_"></a>
<a id="Vercel_AI_Xai_XaiFilePartProviderOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiFilePartProviderOptions.cs#L31)

<a id="Vercel_AI_Xai_XaiFilePartProviderOptions_ImageDetail_"></a>
<a id="Vercel_AI_Xai_XaiFilePartProviderOptions_ImageDetail"></a>

### ImageDetail


```csharp
public XaiImageDetail? ImageDetail { get; set; }
```


Resolution of the image.

**Value:** `XaiImageDetail?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiFilePartProviderOptions.cs#L35)
