---
title: "OpenResponsesReasoningProviderMetadata"
description: "The provider's entry of the metadata of a reasoning part. Maps to OpenResponsesReasoningProviderMetadata."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenResponsesReasoningProviderMetadata"
  hidden: true
---

<a id="Vercel_AI_OpenResponses_OpenResponsesReasoningProviderMetadata"></a>

Namespace: [Vercel.AI.OpenResponses](/api/Vercel.AI.OpenResponses/)


```csharp
public sealed class OpenResponsesReasoningProviderMetadata
```


The provider's entry of the metadata of a reasoning part. Maps to `OpenResponsesReasoningProviderMetadata`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenResponses/OpenResponsesProviderMetadata.cs#L112)

## Properties

<a id="Vercel_AI_OpenResponses_OpenResponsesReasoningProviderMetadata_ItemId_"></a>
<a id="Vercel_AI_OpenResponses_OpenResponsesReasoningProviderMetadata_ItemId"></a>

### ItemId


```csharp
public string ItemId { get; init; }
```


The id of the reasoning item.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenResponses/OpenResponsesProviderMetadata.cs#L115)

<a id="Vercel_AI_OpenResponses_OpenResponsesReasoningProviderMetadata_ReasoningContent_"></a>
<a id="Vercel_AI_OpenResponses_OpenResponsesReasoningProviderMetadata_ReasoningContent"></a>

### ReasoningContent


```csharp
public IReadOnlyList<OpenResponsesReasoningText>? ReasoningContent { get; init; }
```


The reasoning content, or null when the item has none.

**Value:** [IReadOnlyList&lt;OpenResponsesReasoningText&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenResponses/OpenResponsesProviderMetadata.cs#L121)

<a id="Vercel_AI_OpenResponses_OpenResponsesReasoningProviderMetadata_ReasoningEncryptedContent_"></a>
<a id="Vercel_AI_OpenResponses_OpenResponsesReasoningProviderMetadata_ReasoningEncryptedContent"></a>

### ReasoningEncryptedContent


```csharp
public string? ReasoningEncryptedContent { get; init; }
```


The encrypted reasoning content.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenResponses/OpenResponsesProviderMetadata.cs#L124)

<a id="Vercel_AI_OpenResponses_OpenResponsesReasoningProviderMetadata_ReasoningSummary_"></a>
<a id="Vercel_AI_OpenResponses_OpenResponsesReasoningProviderMetadata_ReasoningSummary"></a>

### ReasoningSummary


```csharp
public IReadOnlyList<OpenResponsesReasoningText> ReasoningSummary { get; init; }
```


The reasoning summary.

**Value:** [IReadOnlyList&lt;OpenResponsesReasoningText&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenResponses/OpenResponsesProviderMetadata.cs#L118)

## Methods

<a id="Vercel_AI_OpenResponses_OpenResponsesReasoningProviderMetadata_From_"></a>
<a id="Vercel_AI_OpenResponses_OpenResponsesReasoningProviderMetadata_From_System_Nullable_System_Text_Json_JsonElement__System_String_"></a>

### From(JsonElement?, string)


```csharp
public static OpenResponsesReasoningProviderMetadata? From(JsonElement? providerMetadata, string providerName = "open-responses")
```


Reads the entry of `providerName`. Returns null when there is none.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `providerMetadata` | [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |
| `providerName` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [OpenResponsesReasoningProviderMetadata](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenResponses/OpenResponsesProviderMetadata.cs#L127)
