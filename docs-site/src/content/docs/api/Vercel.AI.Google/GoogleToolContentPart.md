---
title: "GoogleToolContentPart"
description: "One multimodal tool-result part."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleToolContentPart"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleToolContentPart"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public sealed class GoogleToolContentPart
```


One multimodal tool-result part.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleMessages.cs#L342)

## Constructors

<a id="Vercel_AI_Google_GoogleToolContentPart__ctor_"></a>
<a id="Vercel_AI_Google_GoogleToolContentPart__ctor_System_String_"></a>

### GoogleToolContentPart(string)


```csharp
public GoogleToolContentPart(string type)
```


Creates a content part.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `type` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleMessages.cs#L345)

## Properties

<a id="Vercel_AI_Google_GoogleToolContentPart_Base64_"></a>
<a id="Vercel_AI_Google_GoogleToolContentPart_Base64"></a>

### Base64


```csharp
public string? Base64 { get; set; }
```


Inline data as base64 text. Used instead of [Data](#Vercel_AI_Google_GoogleToolContentPart_Data) when set.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleMessages.cs#L372)

<a id="Vercel_AI_Google_GoogleToolContentPart_Data_"></a>
<a id="Vercel_AI_Google_GoogleToolContentPart_Data"></a>

### Data


```csharp
public byte[]? Data { get; set; }
```


Inline bytes.

**Value:** [byte\[\]](https://learn.microsoft.com/dotnet/api/system.byte)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleMessages.cs#L363)

<a id="Vercel_AI_Google_GoogleToolContentPart_DataKind_"></a>
<a id="Vercel_AI_Google_GoogleToolContentPart_DataKind"></a>

### DataKind


```csharp
public string? DataKind { get; set; }
```


`data` or `url`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleMessages.cs#L360)

<a id="Vercel_AI_Google_GoogleToolContentPart_MediaType_"></a>
<a id="Vercel_AI_Google_GoogleToolContentPart_MediaType"></a>

### MediaType


```csharp
public string? MediaType { get; set; }
```


Media type of a file.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleMessages.cs#L357)

<a id="Vercel_AI_Google_GoogleToolContentPart_OriginalUrl_"></a>
<a id="Vercel_AI_Google_GoogleToolContentPart_OriginalUrl"></a>

### OriginalUrl


```csharp
public string? OriginalUrl { get; set; }
```


The URL before it was rewritten to `gs:`. Maps to `data.originalUrl`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleMessages.cs#L369)

<a id="Vercel_AI_Google_GoogleToolContentPart_ProviderOptions_"></a>
<a id="Vercel_AI_Google_GoogleToolContentPart_ProviderOptions"></a>

### ProviderOptions


```csharp
public IReadOnlyDictionary<string, JsonElement>? ProviderOptions { get; set; }
```


Provider options keyed by namespace, including the per-file options of [GoogleFilePartOptions](/api/Vercel.AI.Google/GoogleFilePartOptions/).

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleMessages.cs#L378)

<a id="Vercel_AI_Google_GoogleToolContentPart_Reference_"></a>
<a id="Vercel_AI_Google_GoogleToolContentPart_Reference"></a>

### Reference


```csharp
public IReadOnlyDictionary<string, string>? Reference { get; set; }
```


Map from provider name to an uploaded file id, when [DataKind](#Vercel_AI_Google_GoogleToolContentPart_DataKind) is `reference`.

**Value:** [IReadOnlyDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleMessages.cs#L375)

<a id="Vercel_AI_Google_GoogleToolContentPart_Text_"></a>
<a id="Vercel_AI_Google_GoogleToolContentPart_Text"></a>

### Text


```csharp
public string? Text { get; set; }
```


Text, when [Type](#Vercel_AI_Google_GoogleToolContentPart_Type) is `text`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleMessages.cs#L354)

<a id="Vercel_AI_Google_GoogleToolContentPart_Type_"></a>
<a id="Vercel_AI_Google_GoogleToolContentPart_Type"></a>

### Type


```csharp
public string Type { get; }
```


`text` or `file`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleMessages.cs#L351)

<a id="Vercel_AI_Google_GoogleToolContentPart_Url_"></a>
<a id="Vercel_AI_Google_GoogleToolContentPart_Url"></a>

### Url


```csharp
public string? Url { get; set; }
```


URL or data URL.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleMessages.cs#L366)
