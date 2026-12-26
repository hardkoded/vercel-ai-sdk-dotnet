---
title: "XaiFilesOptions"
description: "xAI file upload options. Assign it to ProviderOptions of an upload as it is. Maps to XaiFilesOptions of xai-files-options.ts."
editUrl: false
prev: false
next: false
sidebar:
  label: "XaiFilesOptions"
  hidden: true
---

<a id="Vercel_AI_Xai_XaiFilesOptions"></a>

Namespace: [Vercel.AI.Xai](/api/Vercel.AI.Xai/)


```csharp
public sealed class XaiFilesOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


xAI file upload options. Assign it to `ProviderOptions` of an upload as it is. Maps to
`XaiFilesOptions` of `xai-files-options.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiFilesOptions.cs#L15)

## Properties

<a id="Vercel_AI_Xai_XaiFilesOptions_Entries_"></a>
<a id="Vercel_AI_Xai_XaiFilesOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiFilesOptions.cs#L18)

<a id="Vercel_AI_Xai_XaiFilesOptions_ExpiresAfter_"></a>
<a id="Vercel_AI_Xai_XaiFilesOptions_ExpiresAfter"></a>

### ExpiresAfter


```csharp
public int? ExpiresAfter { get; set; }
```


Seconds after upload before the file expires, from 3600 (1 hour) to 2592000 (30 days).
Leave it unset to keep the file until it is deleted.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiFilesOptions.cs#L44)

<a id="Vercel_AI_Xai_XaiFilesOptions_FilePath_"></a>
<a id="Vercel_AI_Xai_XaiFilesOptions_FilePath"></a>

### FilePath


```csharp
public string? FilePath { get; set; }
```


Accepted and checked, but not sent, as upstream does.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiFilesOptions.cs#L38)

<a id="Vercel_AI_Xai_XaiFilesOptions_TeamId_"></a>
<a id="Vercel_AI_Xai_XaiFilesOptions_TeamId"></a>

### TeamId


```csharp
public string? TeamId { get; set; }
```


Team that owns the file. Sent as `team_id`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiFilesOptions.cs#L35)
