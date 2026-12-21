---
title: "MetaVideoErrorMetadata"
description: "The error of a failed Meta video job. Maps to MetaVideoErrorMetadata."
editUrl: false
prev: false
next: false
sidebar:
  label: "MetaVideoErrorMetadata"
  hidden: true
---

<a id="Vercel_AI_Meta_MetaVideoErrorMetadata"></a>

Namespace: [Vercel.AI.Meta](/api/Vercel.AI.Meta/)


```csharp
public sealed class MetaVideoErrorMetadata
```


The error of a failed Meta video job. Maps to `MetaVideoErrorMetadata`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaVideoProviderMetadata.cs#L22)

## Properties

<a id="Vercel_AI_Meta_MetaVideoErrorMetadata_BlockReasons_"></a>
<a id="Vercel_AI_Meta_MetaVideoErrorMetadata_BlockReasons"></a>

### BlockReasons


```csharp
public IReadOnlyList<MetaVideoBlockReason>? BlockReasons { get; init; }
```


Why the video was blocked, when it was.

**Value:** [IReadOnlyList&lt;MetaVideoBlockReason&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaVideoProviderMetadata.cs#L34)

<a id="Vercel_AI_Meta_MetaVideoErrorMetadata_Code_"></a>
<a id="Vercel_AI_Meta_MetaVideoErrorMetadata_Code"></a>

### Code


```csharp
public string? Code { get; init; }
```


Meta's error code.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaVideoProviderMetadata.cs#L25)

<a id="Vercel_AI_Meta_MetaVideoErrorMetadata_Message_"></a>
<a id="Vercel_AI_Meta_MetaVideoErrorMetadata_Message"></a>

### Message


```csharp
public string? Message { get; init; }
```


Meta's error message.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaVideoProviderMetadata.cs#L28)

<a id="Vercel_AI_Meta_MetaVideoErrorMetadata_Retryable_"></a>
<a id="Vercel_AI_Meta_MetaVideoErrorMetadata_Retryable"></a>

### Retryable


```csharp
public bool? Retryable { get; init; }
```


Whether Meta says the job can be retried.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaVideoProviderMetadata.cs#L31)
