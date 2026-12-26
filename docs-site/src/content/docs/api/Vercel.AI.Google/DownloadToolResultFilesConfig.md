---
title: "DownloadToolResultFilesConfig"
description: "The downloadToolResultFiles config of GoogleLanguageModelConfig."
editUrl: false
prev: false
next: false
sidebar:
  label: "DownloadToolResultFilesConfig"
  hidden: true
---

<a id="Vercel_AI_Google_DownloadToolResultFilesConfig"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public sealed class DownloadToolResultFilesConfig
```


The `downloadToolResultFiles` config of [GoogleLanguageModelConfig](/api/Vercel.AI.Google/GoogleLanguageModelConfig/).

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModel.cs#L1668)

## Constructors

<a id="Vercel_AI_Google_DownloadToolResultFilesConfig__ctor_"></a>
<a id="Vercel_AI_Google_DownloadToolResultFilesConfig__ctor_System_Int64_System_Boolean_"></a>

### DownloadToolResultFilesConfig(long, bool)


```csharp
public DownloadToolResultFilesConfig(long maxBytes, bool supportsGoogleCloudStorageUrls = false)
```


Creates the settings.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `maxBytes` | [long](https://learn.microsoft.com/dotnet/api/system.int64) |  |
| `supportsGoogleCloudStorageUrls` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModel.cs#L1671)

## Properties

<a id="Vercel_AI_Google_DownloadToolResultFilesConfig_Fetch_"></a>
<a id="Vercel_AI_Google_DownloadToolResultFilesConfig_Fetch"></a>

### Fetch


```csharp
public DownloadFetch? Fetch { get; set; }
```


Transport for untrusted file URLs, without provider authentication. Not serialized.

**Value:** [DownloadFetch](/api/Vercel.AI.Util/DownloadFetch/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModel.cs#L1684)

<a id="Vercel_AI_Google_DownloadToolResultFilesConfig_MaxBytes_"></a>
<a id="Vercel_AI_Google_DownloadToolResultFilesConfig_MaxBytes"></a>

### MaxBytes


```csharp
public long MaxBytes { get; }
```


Maximum size of each downloaded file in bytes.

**Value:** [long](https://learn.microsoft.com/dotnet/api/system.int64)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModel.cs#L1678)

<a id="Vercel_AI_Google_DownloadToolResultFilesConfig_SupportsGoogleCloudStorageUrls_"></a>
<a id="Vercel_AI_Google_DownloadToolResultFilesConfig_SupportsGoogleCloudStorageUrls"></a>

### SupportsGoogleCloudStorageUrls


```csharp
public bool SupportsGoogleCloudStorageUrls { get; }
```


Whether `gs://` URLs reach the model without a download.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModel.cs#L1681)
