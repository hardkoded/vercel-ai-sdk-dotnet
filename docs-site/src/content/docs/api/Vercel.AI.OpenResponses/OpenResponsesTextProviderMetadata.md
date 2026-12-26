---
title: "OpenResponsesTextProviderMetadata"
description: "The provider's entry of the metadata of a text part. Maps to OpenResponsesTextProviderMetadata."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenResponsesTextProviderMetadata"
  hidden: true
---

<a id="Vercel_AI_OpenResponses_OpenResponsesTextProviderMetadata"></a>

Namespace: [Vercel.AI.OpenResponses](/api/Vercel.AI.OpenResponses/)


```csharp
public sealed class OpenResponsesTextProviderMetadata
```


The provider's entry of the metadata of a text part. Maps to `OpenResponsesTextProviderMetadata`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenResponses/OpenResponsesProviderMetadata.cs#L61)

## Properties

<a id="Vercel_AI_OpenResponses_OpenResponsesTextProviderMetadata_Annotations_"></a>
<a id="Vercel_AI_OpenResponses_OpenResponsesTextProviderMetadata_Annotations"></a>

### Annotations


```csharp
public IReadOnlyList<OpenResponsesUrlCitationAnnotation>? Annotations { get; init; }
```


The URL citations of the text.

**Value:** [IReadOnlyList&lt;OpenResponsesUrlCitationAnnotation&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenResponses/OpenResponsesProviderMetadata.cs#L70)

<a id="Vercel_AI_OpenResponses_OpenResponsesTextProviderMetadata_ItemId_"></a>
<a id="Vercel_AI_OpenResponses_OpenResponsesTextProviderMetadata_ItemId"></a>

### ItemId


```csharp
public string ItemId { get; init; }
```


The id of the message item.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenResponses/OpenResponsesProviderMetadata.cs#L64)

<a id="Vercel_AI_OpenResponses_OpenResponsesTextProviderMetadata_Phase_"></a>
<a id="Vercel_AI_OpenResponses_OpenResponsesTextProviderMetadata_Phase"></a>

### Phase


```csharp
public string? Phase { get; init; }
```


The phase of the message: `commentary` or `final_answer`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenResponses/OpenResponsesProviderMetadata.cs#L67)

## Methods

<a id="Vercel_AI_OpenResponses_OpenResponsesTextProviderMetadata_From_"></a>
<a id="Vercel_AI_OpenResponses_OpenResponsesTextProviderMetadata_From_System_Nullable_System_Text_Json_JsonElement__System_String_"></a>

### From(JsonElement?, string)


```csharp
public static OpenResponsesTextProviderMetadata? From(JsonElement? providerMetadata, string providerName = "open-responses")
```


Reads the entry of `providerName`. Returns null when there is none.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `providerMetadata` | [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |
| `providerName` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [OpenResponsesTextProviderMetadata](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenResponses/OpenResponsesProviderMetadata.cs#L73)
