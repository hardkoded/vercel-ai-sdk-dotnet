---
title: "MetaVideoReference"
description: "A reference to an image, a video or an audio clip. Exactly one of the members is set. Maps to MetaVideoImageReference, MetaVideoVideoReference and MetaVideoA..."
editUrl: false
prev: false
next: false
sidebar:
  label: "MetaVideoReference"
  hidden: true
---

<a id="Vercel_AI_Meta_MetaVideoReference"></a>

Namespace: [Vercel.AI.Meta](/api/Vercel.AI.Meta/)


```csharp
public sealed record MetaVideoReference : IEquatable<MetaVideoReference>
```


A reference to an image, a video or an audio clip. Exactly one of the members is set. Maps to
`MetaVideoImageReference`, `MetaVideoVideoReference` and `MetaVideoAudioReference`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Implements:** [IEquatable&lt;MetaVideoReference&gt;](https://learn.microsoft.com/dotnet/api/system.iequatable-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaVideoModelOptions.cs#L18)

## Constructors

<a id="Vercel_AI_Meta_MetaVideoReference__ctor_"></a>
<a id="Vercel_AI_Meta_MetaVideoReference__ctor_System_String_System_String_"></a>

### MetaVideoReference(string, string)


```csharp
public MetaVideoReference(string Key, string Value)
```


A reference to an image, a video or an audio clip. Exactly one of the members is set. Maps to
`MetaVideoImageReference`, `MetaVideoVideoReference` and `MetaVideoAudioReference`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `Key` | [string](https://learn.microsoft.com/dotnet/api/system.string) | Wire field name: `file_id`, `image_url`, `video_url`, `video_id` or `audio_url`. |
| `Value` | [string](https://learn.microsoft.com/dotnet/api/system.string) | The id or URL. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaVideoModelOptions.cs#L18)

## Properties

<a id="Vercel_AI_Meta_MetaVideoReference_Key_"></a>
<a id="Vercel_AI_Meta_MetaVideoReference_Key"></a>

### Key


```csharp
public string Key { get; init; }
```


Wire field name: `file_id`, `image_url`, `video_url`, `video_id` or `audio_url`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaVideoModelOptions.cs#L18)

<a id="Vercel_AI_Meta_MetaVideoReference_Value_"></a>
<a id="Vercel_AI_Meta_MetaVideoReference_Value"></a>

### Value


```csharp
public string Value { get; init; }
```


The id or URL.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaVideoModelOptions.cs#L18)

## Methods

<a id="Vercel_AI_Meta_MetaVideoReference_FromAudioUrl_"></a>
<a id="Vercel_AI_Meta_MetaVideoReference_FromAudioUrl_System_String_"></a>

### FromAudioUrl(string)


```csharp
public static MetaVideoReference FromAudioUrl(string url)
```


An audio clip at a URL. Option key `audioUrl`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `url` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [MetaVideoReference](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaVideoModelOptions.cs#L33)

<a id="Vercel_AI_Meta_MetaVideoReference_FromFileId_"></a>
<a id="Vercel_AI_Meta_MetaVideoReference_FromFileId_System_String_"></a>

### FromFileId(string)


```csharp
public static MetaVideoReference FromFileId(string fileId)
```


A file uploaded to Meta. Option key `fileId`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `fileId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [MetaVideoReference](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaVideoModelOptions.cs#L21)

<a id="Vercel_AI_Meta_MetaVideoReference_FromImageUrl_"></a>
<a id="Vercel_AI_Meta_MetaVideoReference_FromImageUrl_System_String_"></a>

### FromImageUrl(string)


```csharp
public static MetaVideoReference FromImageUrl(string url)
```


An image at a URL. Option key `imageUrl`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `url` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [MetaVideoReference](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaVideoModelOptions.cs#L24)

<a id="Vercel_AI_Meta_MetaVideoReference_FromVideoId_"></a>
<a id="Vercel_AI_Meta_MetaVideoReference_FromVideoId_System_String_"></a>

### FromVideoId(string)


```csharp
public static MetaVideoReference FromVideoId(string videoId)
```


A video that an earlier job generated. Option key `videoId`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `videoId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [MetaVideoReference](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaVideoModelOptions.cs#L30)

<a id="Vercel_AI_Meta_MetaVideoReference_FromVideoUrl_"></a>
<a id="Vercel_AI_Meta_MetaVideoReference_FromVideoUrl_System_String_"></a>

### FromVideoUrl(string)


```csharp
public static MetaVideoReference FromVideoUrl(string url)
```


A video at a URL. Option key `videoUrl`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `url` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [MetaVideoReference](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaVideoModelOptions.cs#L27)
