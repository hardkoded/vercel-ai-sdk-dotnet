---
title: "OpenResponsesToolCallProviderMetadata"
description: "The provider's entry of the metadata of a tool call. Maps to OpenResponsesToolCallProviderMetadata."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenResponsesToolCallProviderMetadata"
  hidden: true
---

<a id="Vercel_AI_OpenResponses_OpenResponsesToolCallProviderMetadata"></a>

Namespace: [Vercel.AI.OpenResponses](/api/Vercel.AI.OpenResponses/)


```csharp
public sealed class OpenResponsesToolCallProviderMetadata
```


The provider's entry of the metadata of a tool call. Maps to `OpenResponsesToolCallProviderMetadata`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenResponses/OpenResponsesProviderMetadata.cs#L161)

## Properties

<a id="Vercel_AI_OpenResponses_OpenResponsesToolCallProviderMetadata_ItemId_"></a>
<a id="Vercel_AI_OpenResponses_OpenResponsesToolCallProviderMetadata_ItemId"></a>

### ItemId


```csharp
public string ItemId { get; init; }
```


The id of the tool call item.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenResponses/OpenResponsesProviderMetadata.cs#L164)

## Methods

<a id="Vercel_AI_OpenResponses_OpenResponsesToolCallProviderMetadata_From_"></a>
<a id="Vercel_AI_OpenResponses_OpenResponsesToolCallProviderMetadata_From_System_Nullable_System_Text_Json_JsonElement__System_String_"></a>

### From(JsonElement?, string)


```csharp
public static OpenResponsesToolCallProviderMetadata? From(JsonElement? providerMetadata, string providerName = "open-responses")
```


Reads the entry of `providerName`. Returns null when there is none.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `providerMetadata` | [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |
| `providerName` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [OpenResponsesToolCallProviderMetadata](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenResponses/OpenResponsesProviderMetadata.cs#L167)
