---
title: "CohereLanguageModelChatProviderMetadata"
description: "Typed view of providerMetadata.cohere of a chat result. Maps to CohereLanguageModelChatProviderMetadata in cohere-chat-provider-metadata.ts."
editUrl: false
prev: false
next: false
sidebar:
  label: "CohereLanguageModelChatProviderMetadata"
  hidden: true
---

<a id="Vercel_AI_Cohere_CohereLanguageModelChatProviderMetadata"></a>

Namespace: [Vercel.AI.Cohere](/api/Vercel.AI.Cohere/)


```csharp
public sealed class CohereLanguageModelChatProviderMetadata
```


Typed view of `providerMetadata.cohere` of a chat result. Maps to `CohereLanguageModelChatProviderMetadata`
in `cohere-chat-provider-metadata.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereChatProviderMetadata.cs#L14)

## Properties

<a id="Vercel_AI_Cohere_CohereLanguageModelChatProviderMetadata_BilledUnits_"></a>
<a id="Vercel_AI_Cohere_CohereLanguageModelChatProviderMetadata_BilledUnits"></a>

### BilledUnits


```csharp
public CohereBilledUnits? BilledUnits { get; init; }
```


The units Cohere bills for the call, as reported in `usage.billed_units`. They can be lower than the token usage,
since Cohere does not bill the tokens it adds to the prompt itself. Keys that Cohere omits are null.

**Value:** [CohereBilledUnits](/api/Vercel.AI.Cohere/CohereBilledUnits/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereChatProviderMetadata.cs#L20)

<a id="Vercel_AI_Cohere_CohereLanguageModelChatProviderMetadata_Logprobs_"></a>
<a id="Vercel_AI_Cohere_CohereLanguageModelChatProviderMetadata_Logprobs"></a>

### Logprobs


```csharp
public IReadOnlyList<JsonElement>? Logprobs { get; init; }
```


The log probabilities of the generated tokens, in Cohere's shape. Returned when the `logprobs` provider option is set.

**Value:** [IReadOnlyList&lt;JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereChatProviderMetadata.cs#L25)

## Methods

<a id="Vercel_AI_Cohere_CohereLanguageModelChatProviderMetadata_From_"></a>
<a id="Vercel_AI_Cohere_CohereLanguageModelChatProviderMetadata_From_System_Nullable_System_Text_Json_JsonElement__"></a>

### From(JsonElement?)


```csharp
public static CohereLanguageModelChatProviderMetadata? From(JsonElement? providerMetadata)
```


Reads the Cohere entry of a chat `providerMetadata`. Returns null when there is none.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `providerMetadata` | [JsonElement?](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) |  |

**Returns:** [CohereLanguageModelChatProviderMetadata](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Cohere/CohereChatProviderMetadata.cs#L28)
