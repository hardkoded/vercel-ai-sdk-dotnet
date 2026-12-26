---
title: "HeyGenVideoAsset"
description: "An image, video or audio input of a HeyGen video. Maps to HeyGenVideoAsset."
editUrl: false
prev: false
next: false
sidebar:
  label: "HeyGenVideoAsset"
  hidden: true
---

<a id="Vercel_AI_HeyGen_HeyGenVideoAsset"></a>

Namespace: [Vercel.AI.HeyGen](/api/Vercel.AI.HeyGen/)


```csharp
public sealed class HeyGenVideoAsset
```


An image, video or audio input of a HeyGen video. Maps to `HeyGenVideoAsset`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/HeyGen/HeyGenVideoModelOptions.cs#L59)

## Properties

<a id="Vercel_AI_HeyGen_HeyGenVideoAsset_AssetId_"></a>
<a id="Vercel_AI_HeyGen_HeyGenVideoAsset_AssetId"></a>

### AssetId


```csharp
public string? AssetId { get; }
```


The id of an existing HeyGen asset.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/HeyGen/HeyGenVideoModelOptions.cs#L70)

<a id="Vercel_AI_HeyGen_HeyGenVideoAsset_Data_"></a>
<a id="Vercel_AI_HeyGen_HeyGenVideoAsset_Data"></a>

### Data


```csharp
public string? Data { get; }
```


The base64 data of a base64 asset.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/HeyGen/HeyGenVideoModelOptions.cs#L76)

<a id="Vercel_AI_HeyGen_HeyGenVideoAsset_MediaType_"></a>
<a id="Vercel_AI_HeyGen_HeyGenVideoAsset_MediaType"></a>

### MediaType


```csharp
public string? MediaType { get; }
```


The media type of a base64 asset.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/HeyGen/HeyGenVideoModelOptions.cs#L73)

<a id="Vercel_AI_HeyGen_HeyGenVideoAsset_Url_"></a>
<a id="Vercel_AI_HeyGen_HeyGenVideoAsset_Url"></a>

### Url


```csharp
public string? Url { get; }
```


The HTTPS URL of a URL asset.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/HeyGen/HeyGenVideoModelOptions.cs#L67)

## Methods

<a id="Vercel_AI_HeyGen_HeyGenVideoAsset_FromAssetId_"></a>
<a id="Vercel_AI_HeyGen_HeyGenVideoAsset_FromAssetId_System_String_"></a>

### FromAssetId(string)


```csharp
public static HeyGenVideoAsset FromAssetId(string assetId)
```


An existing HeyGen asset.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `assetId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [HeyGenVideoAsset](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/HeyGen/HeyGenVideoModelOptions.cs#L82)

<a id="Vercel_AI_HeyGen_HeyGenVideoAsset_FromBase64_"></a>
<a id="Vercel_AI_HeyGen_HeyGenVideoAsset_FromBase64_System_String_System_String_"></a>

### FromBase64(string, string)


```csharp
public static HeyGenVideoAsset FromBase64(string mediaType, string data)
```


An asset given as base64 data.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `mediaType` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `data` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [HeyGenVideoAsset](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/HeyGen/HeyGenVideoModelOptions.cs#L86)

<a id="Vercel_AI_HeyGen_HeyGenVideoAsset_FromUrl_"></a>
<a id="Vercel_AI_HeyGen_HeyGenVideoAsset_FromUrl_System_String_"></a>

### FromUrl(string)


```csharp
public static HeyGenVideoAsset FromUrl(string url)
```


An asset at an HTTPS URL.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `url` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [HeyGenVideoAsset](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/HeyGen/HeyGenVideoModelOptions.cs#L79)
