---
title: "OpenResponsesProviderMetadata"
description: "The provider's entry of the metadata of a result. Maps to OpenResponsesProviderMetadata."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenResponsesProviderMetadata"
  hidden: true
---

<a id="Vercel_AI_OpenResponses_OpenResponsesProviderMetadata"></a>

Namespace: [Vercel.AI.OpenResponses](/api/Vercel.AI.OpenResponses/)


```csharp
public sealed class OpenResponsesProviderMetadata
```


The provider's entry of the metadata of a result. Maps to `OpenResponsesProviderMetadata`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenResponses/OpenResponsesProviderMetadata.cs#L28)

## Properties

<a id="Vercel_AI_OpenResponses_OpenResponsesProviderMetadata_Logprobs_"></a>
<a id="Vercel_AI_OpenResponses_OpenResponsesProviderMetadata_Logprobs"></a>

### Logprobs


```csharp
public IReadOnlyList<IReadOnlyList<OpenAIResponsesTokenLogprob>?>? Logprobs { get; init; }
```


The log probabilities, one list per output text. Set only when they were requested.

**Value:** [IReadOnlyList&lt;IReadOnlyList&lt;OpenAIResponsesTokenLogprob&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenResponses/OpenResponsesProviderMetadata.cs#L37)

<a id="Vercel_AI_OpenResponses_OpenResponsesProviderMetadata_ResponseId_"></a>
<a id="Vercel_AI_OpenResponses_OpenResponsesProviderMetadata_ResponseId"></a>

### ResponseId


```csharp
public string? ResponseId { get; init; }
```


The id of the response.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenResponses/OpenResponsesProviderMetadata.cs#L31)

<a id="Vercel_AI_OpenResponses_OpenResponsesProviderMetadata_ServiceTier_"></a>
<a id="Vercel_AI_OpenResponses_OpenResponsesProviderMetadata_ServiceTier"></a>

### ServiceTier


```csharp
public string? ServiceTier { get; init; }
```


The service tier that handled the request.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenResponses/OpenResponsesProviderMetadata.cs#L34)

## Methods

<a id="Vercel_AI_OpenResponses_OpenResponsesProviderMetadata_From_"></a>
<a id="Vercel_AI_OpenResponses_OpenResponsesProviderMetadata_From_System_Nullable_System_Text_Json_JsonElement__System_String_"></a>

### From(JsonElement?, string)


```csharp
public static OpenResponsesProviderMetadata? From(JsonElement? providerMetadata, string providerName = "open-responses")
```


Reads the entry of `providerName`. Returns null when there is none.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `providerMetadata` | [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |
| `providerName` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [OpenResponsesProviderMetadata](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenResponses/OpenResponsesProviderMetadata.cs#L40)
