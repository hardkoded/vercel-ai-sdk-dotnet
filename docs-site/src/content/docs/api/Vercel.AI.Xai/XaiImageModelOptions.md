---
title: "XaiImageModelOptions"
description: "The xai provider options of an image call. Assign it to ProviderOptions as it is. Maps to XaiImageModelOptions of xai-image-model-options.ts."
editUrl: false
prev: false
next: false
sidebar:
  label: "XaiImageModelOptions"
  hidden: true
---

<a id="Vercel_AI_Xai_XaiImageModelOptions"></a>

Namespace: [Vercel.AI.Xai](/api/Vercel.AI.Xai/)


```csharp
public sealed class XaiImageModelOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


The `xai` provider options of an image call. Assign it to `ProviderOptions` as it is.
Maps to `XaiImageModelOptions` of `xai-image-model-options.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiImageModelOptions.cs#L57)

## Properties

<a id="Vercel_AI_Xai_XaiImageModelOptions_AspectRatio_"></a>
<a id="Vercel_AI_Xai_XaiImageModelOptions_AspectRatio"></a>

### AspectRatio


```csharp
public string? AspectRatio { get; set; }
```


The aspect ratio. Maps to `aspect_ratio`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiImageModelOptions.cs#L67)

<a id="Vercel_AI_Xai_XaiImageModelOptions_Entries_"></a>
<a id="Vercel_AI_Xai_XaiImageModelOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiImageModelOptions.cs#L60)

<a id="Vercel_AI_Xai_XaiImageModelOptions_OutputFormat_"></a>
<a id="Vercel_AI_Xai_XaiImageModelOptions_OutputFormat"></a>

### OutputFormat


```csharp
public string? OutputFormat { get; set; }
```


The output format of the image. Maps to `output_format`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiImageModelOptions.cs#L70)

<a id="Vercel_AI_Xai_XaiImageModelOptions_Quality_"></a>
<a id="Vercel_AI_Xai_XaiImageModelOptions_Quality"></a>

### Quality


```csharp
public XaiImageQuality? Quality { get; set; }
```


The quality of the image.

**Value:** `XaiImageQuality?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiImageModelOptions.cs#L79)

<a id="Vercel_AI_Xai_XaiImageModelOptions_Resolution_"></a>
<a id="Vercel_AI_Xai_XaiImageModelOptions_Resolution"></a>

### Resolution


```csharp
public XaiImageResolution? Resolution { get; set; }
```


The output resolution.

**Value:** `XaiImageResolution?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiImageModelOptions.cs#L76)

<a id="Vercel_AI_Xai_XaiImageModelOptions_ResponseFormat_"></a>
<a id="Vercel_AI_Xai_XaiImageModelOptions_ResponseFormat"></a>

### ResponseFormat


```csharp
public XaiImageResponseFormat? ResponseFormat { get; set; }
```


Whether the image is returned as a URL or as base64 data.

**Value:** `XaiImageResponseFormat?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiImageModelOptions.cs#L85)

<a id="Vercel_AI_Xai_XaiImageModelOptions_StorageOptions_"></a>
<a id="Vercel_AI_Xai_XaiImageModelOptions_StorageOptions"></a>

### StorageOptions


```csharp
public XaiImageStorageOptions? StorageOptions { get; set; }
```


Stores the generated image in the xAI Files API.

**Value:** [XaiImageStorageOptions](/api/Vercel.AI.Xai/XaiImageStorageOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiImageModelOptions.cs#L88)

<a id="Vercel_AI_Xai_XaiImageModelOptions_SyncMode_"></a>
<a id="Vercel_AI_Xai_XaiImageModelOptions_SyncMode"></a>

### SyncMode


```csharp
public bool? SyncMode { get; set; }
```


Whether the request waits for the image. Maps to `sync_mode`.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiImageModelOptions.cs#L73)

<a id="Vercel_AI_Xai_XaiImageModelOptions_User_"></a>
<a id="Vercel_AI_Xai_XaiImageModelOptions_User"></a>

### User


```csharp
public string? User { get; set; }
```


A unique identifier representing the end user, for abuse monitoring.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiImageModelOptions.cs#L82)

## Methods

<a id="Vercel_AI_Xai_XaiImageModelOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_Xai_XaiImageModelOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Validates the options and builds the `xai` provider options entry. Options that are not set are omitted.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

**Exceptions**

| Type | Condition |
| --- | --- |
| [InvalidArgumentException](/api/Vercel.AI.Operations/InvalidArgumentException/) | An option has a value that xAI does not accept. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Xai/XaiImageModelOptions.cs#L100)
