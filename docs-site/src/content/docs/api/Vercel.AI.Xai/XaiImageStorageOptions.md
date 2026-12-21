---
title: "XaiImageStorageOptions"
description: "The storageOptions of xaiImageModelOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "XaiImageStorageOptions"
  hidden: true
---

<a id="Vercel_AI_Xai_XaiImageStorageOptions"></a>

Namespace: [Vercel.AI.Xai](/api/Vercel.AI.Xai/)


```csharp
public sealed class XaiImageStorageOptions
```


The `storageOptions` of `xaiImageModelOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiImageModelOptions.cs#L316)

## Properties

<a id="Vercel_AI_Xai_XaiImageStorageOptions_ExpiresAfter_"></a>
<a id="Vercel_AI_Xai_XaiImageStorageOptions_ExpiresAfter"></a>

### ExpiresAfter


```csharp
public int? ExpiresAfter { get; set; }
```


Seconds until the file expires, from 3600 to 2592000.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiImageModelOptions.cs#L322)

<a id="Vercel_AI_Xai_XaiImageStorageOptions_Filename_"></a>
<a id="Vercel_AI_Xai_XaiImageStorageOptions_Filename"></a>

### Filename


```csharp
public string Filename { get; set; }
```


The name of the stored file.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiImageModelOptions.cs#L319)

<a id="Vercel_AI_Xai_XaiImageStorageOptions_PublicUrl_"></a>
<a id="Vercel_AI_Xai_XaiImageStorageOptions_PublicUrl"></a>

### PublicUrl


```csharp
public bool? PublicUrl { get; set; }
```


Whether the file gets a public URL.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiImageModelOptions.cs#L325)

<a id="Vercel_AI_Xai_XaiImageStorageOptions_PublicUrlExpiresAfter_"></a>
<a id="Vercel_AI_Xai_XaiImageStorageOptions_PublicUrlExpiresAfter"></a>

### PublicUrlExpiresAfter


```csharp
public int? PublicUrlExpiresAfter { get; set; }
```


Seconds until the public URL expires, from 3600 to 2592000. Setting it turns the public URL on.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiImageModelOptions.cs#L328)
