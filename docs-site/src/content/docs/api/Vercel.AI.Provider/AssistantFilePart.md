---
title: "AssistantFilePart"
description: "A file in an assistant message. Maps to the assistant file part."
editUrl: false
prev: false
next: false
sidebar:
  label: "AssistantFilePart"
  hidden: true
---

<a id="Vercel_AI_Provider_AssistantFilePart"></a>

Namespace: [Vercel.AI.Provider](/api/Vercel.AI.Provider/)


```csharp
public class AssistantFilePart : AssistantContentPart
```


A file in an assistant message. Maps to the assistant `file` part.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [AssistantContentPart](/api/Vercel.AI.Provider/AssistantContentPart/)

**Derived:** [AssistantReasoningFilePart](/api/Vercel.AI.Provider/AssistantReasoningFilePart/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L1244)

## Constructors

<a id="Vercel_AI_Provider_AssistantFilePart__ctor_"></a>
<a id="Vercel_AI_Provider_AssistantFilePart__ctor_System_String_System_String_System_Byte___System_String_System_Collections_Generic_IReadOnlyDictionary_System_String_System_Text_Json_JsonElement__"></a>

### `AssistantFilePart(string, string?, byte[]?, string?, IReadOnlyDictionary<string, JsonElement>?)`


```csharp
public AssistantFilePart(string mediaType, string? url, byte[]? data, string? fileName = null, IReadOnlyDictionary<string, JsonElement>? providerOptions = null)
```


Creates a file part.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `mediaType` | [string](https://learn.microsoft.com/dotnet/api/system.string) | IANA media type. |
| `url` | [string](https://learn.microsoft.com/dotnet/api/system.string) | Remote URL, when the file is not inlined. |
| `data` | [byte\[\]](https://learn.microsoft.com/dotnet/api/system.byte) | Inline bytes. |
| `fileName` | [string](https://learn.microsoft.com/dotnet/api/system.string) | Optional file name. |
| `providerOptions` | [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2) | Provider-specific options for this part. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L1252)

## Properties

<a id="Vercel_AI_Provider_AssistantFilePart_Base64_"></a>
<a id="Vercel_AI_Provider_AssistantFilePart_Base64"></a>

### Base64


```csharp
public string? Base64 { get; }
```


Inline base64 text, set when the file data is a string. Used when [Data](#Vercel_AI_Provider_AssistantFilePart_Data) is null.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L1331)

<a id="Vercel_AI_Provider_AssistantFilePart_Data_"></a>
<a id="Vercel_AI_Provider_AssistantFilePart_Data"></a>

### Data


```csharp
public byte[]? Data { get; }
```


Inline bytes.

**Value:** [byte\[\]](https://learn.microsoft.com/dotnet/api/system.byte)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L1325)

<a id="Vercel_AI_Provider_AssistantFilePart_FileName_"></a>
<a id="Vercel_AI_Provider_AssistantFilePart_FileName"></a>

### FileName


```csharp
public string? FileName { get; }
```


Optional file name.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L1328)

<a id="Vercel_AI_Provider_AssistantFilePart_MediaType_"></a>
<a id="Vercel_AI_Provider_AssistantFilePart_MediaType"></a>

### MediaType


```csharp
public string MediaType { get; }
```


IANA media type.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L1319)

<a id="Vercel_AI_Provider_AssistantFilePart_ProviderReference_"></a>
<a id="Vercel_AI_Provider_AssistantFilePart_ProviderReference"></a>

### ProviderReference


```csharp
public IReadOnlyDictionary<string, string>? ProviderReference { get; }
```


Map from provider name to an uploaded file id, used when there is no URL or inline data.

**Value:** [IReadOnlyDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L1334)

<a id="Vercel_AI_Provider_AssistantFilePart_Url_"></a>
<a id="Vercel_AI_Provider_AssistantFilePart_Url"></a>

### Url


```csharp
public string? Url { get; }
```


Remote URL, when the file is not inlined.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L1322)

## Methods

<a id="Vercel_AI_Provider_AssistantFilePart_FromBase64_"></a>
<a id="Vercel_AI_Provider_AssistantFilePart_FromBase64_System_String_System_String_System_String_System_Collections_Generic_IReadOnlyDictionary_System_String_System_Text_Json_JsonElement__"></a>

### `FromBase64(string, string, string?, IReadOnlyDictionary<string, JsonElement>?)`


```csharp
public static AssistantFilePart FromBase64(string mediaType, string base64, string? fileName = null, IReadOnlyDictionary<string, JsonElement>? providerOptions = null)
```


Creates a file part whose inline data is a base64 string that is passed through as it is. Maps to `data: { type: "data", data: string }`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `mediaType` | [string](https://learn.microsoft.com/dotnet/api/system.string) | IANA media type. |
| `base64` | [string](https://learn.microsoft.com/dotnet/api/system.string) | The base64 text. |
| `fileName` | [string](https://learn.microsoft.com/dotnet/api/system.string) | Optional file name. |
| `providerOptions` | [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2) | Provider-specific options for this part. |

**Returns:** [AssistantFilePart](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L1289)

<a id="Vercel_AI_Provider_AssistantFilePart_FromProviderReference_"></a>
<a id="Vercel_AI_Provider_AssistantFilePart_FromProviderReference_System_String_System_Collections_Generic_IReadOnlyDictionary_System_String_System_String__System_String_System_Collections_Generic_IReadOnlyDictionary_System_String_System_Text_Json_JsonElement__"></a>

### `FromProviderReference(string, IReadOnlyDictionary<string, string>, string?, IReadOnlyDictionary<string, JsonElement>?)`


```csharp
public static AssistantFilePart FromProviderReference(string mediaType, IReadOnlyDictionary<string, string> providerReference, string? fileName = null, IReadOnlyDictionary<string, JsonElement>? providerOptions = null)
```


Creates a file part that refers to an uploaded file. Maps to `data: { type: "reference", reference }`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `mediaType` | [string](https://learn.microsoft.com/dotnet/api/system.string) | IANA media type. |
| `providerReference` | [IReadOnlyDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2) | Map from provider name to the provider's file id. |
| `fileName` | [string](https://learn.microsoft.com/dotnet/api/system.string) | Optional file name. |
| `providerOptions` | [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2) | Provider-specific options for this part. |

**Returns:** [AssistantFilePart](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/LanguageModel.cs#L1268)
