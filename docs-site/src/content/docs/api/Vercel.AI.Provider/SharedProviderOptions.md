---
title: "SharedProviderOptions"
description: "Provider options keyed by provider name. Maps to SharedV4ProviderOptions. Build one with a collection initializer, new SharedProviderOptions { { \"cohere\", ne..."
editUrl: false
prev: false
next: false
sidebar:
  label: "SharedProviderOptions"
  hidden: true
---

<a id="Vercel_AI_Provider_SharedProviderOptions"></a>

Namespace: [Vercel.AI.Provider](/api/Vercel.AI.Provider/)


```csharp
public class SharedProviderOptions : IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Provider options keyed by provider name. Maps to `SharedV4ProviderOptions`. Build one with a collection
initializer, `new SharedProviderOptions { { "cohere", new { language = "en" } } }`: the value of each entry is
any object, such as an anonymous object, a typed options class or a dictionary, and no JSON handling is needed. It
is a read-only dictionary of JSON objects, so it fits every `ProviderOptions` property. A typed options class,
such as `GoogleDecisionModelOptions`, derives from it, so it is assigned to `ProviderOptions` as it is,
without a conversion. It validates its values each time the entries are read.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

**Derived:** [AlibabaCacheControlOptions](/api/Vercel.AI.Alibaba/AlibabaCacheControlOptions/), [AlibabaEmbeddingModelOptions](/api/Vercel.AI.Alibaba/AlibabaEmbeddingModelOptions/), [AlibabaLanguageModelChatOptions](/api/Vercel.AI.Alibaba/AlibabaLanguageModelChatOptions/), [AlibabaVideoModelOptions](/api/Vercel.AI.Alibaba/AlibabaVideoModelOptions/), [AnthropicLanguageModelOptions](/api/Vercel.AI.Anthropic/AnthropicLanguageModelOptions/), [AnthropicToolResultProviderOptions](/api/Vercel.AI.Anthropic/AnthropicToolResultProviderOptions/), [AssemblyAISpeechModelOptions](/api/Vercel.AI.AssemblyAI/AssemblyAISpeechModelOptions/), [AssemblyAITranscriptionModelOptions](/api/Vercel.AI.AssemblyAI/AssemblyAITranscriptionModelOptions/), [AzureImageModelMaiOptions](/api/Vercel.AI.Azure/AzureImageModelMaiOptions/), [AzureTranscriptionModelOptions](/api/Vercel.AI.Azure/AzureTranscriptionModelOptions/), [BlackForestLabsImageModelOptions](/api/Vercel.AI.BlackForestLabs/BlackForestLabsImageModelOptions/), [BlackForestLabsVideoModelOptions](/api/Vercel.AI.BlackForestLabs/BlackForestLabsVideoModelOptions/), [CartesiaSpeechModelOptions](/api/Vercel.AI.Cartesia/CartesiaSpeechModelOptions/), [CartesiaTranscriptionModelOptions](/api/Vercel.AI.Cartesia/CartesiaTranscriptionModelOptions/), [CerebrasLanguageModelChatOptions](/api/Vercel.AI.Cerebras/CerebrasLanguageModelChatOptions/), [CohereEmbeddingModelOptions](/api/Vercel.AI.Cohere/CohereEmbeddingModelOptions/), [CohereLanguageModelChatOptions](/api/Vercel.AI.Cohere/CohereLanguageModelChatOptions/), [CohereRerankingModelOptions](/api/Vercel.AI.Cohere/CohereRerankingModelOptions/), [CohereTranscriptionModelOptions](/api/Vercel.AI.Cohere/CohereTranscriptionModelOptions/), [DeepSeekFilePartProviderOptions](/api/Vercel.AI.DeepSeek/DeepSeekFilePartProviderOptions/), [DeepSeekLanguageModelChatOptions](/api/Vercel.AI.DeepSeek/DeepSeekLanguageModelChatOptions/), [DeepSeekLanguageModelResponsesOptions](/api/Vercel.AI.DeepSeek/DeepSeekLanguageModelResponsesOptions/), [DeepSeekMessageProviderOptions](/api/Vercel.AI.DeepSeek/DeepSeekMessageProviderOptions/), [DeepgramSpeechModelOptions](/api/Vercel.AI.Deepgram/DeepgramSpeechModelOptions/), [DeepgramTranscriptionModelOptions](/api/Vercel.AI.Deepgram/DeepgramTranscriptionModelOptions/), [ElevenLabsSpeechModelOptions](/api/Vercel.AI.ElevenLabs/ElevenLabsSpeechModelOptions/), [ElevenLabsTranscriptionModelOptions](/api/Vercel.AI.ElevenLabs/ElevenLabsTranscriptionModelOptions/), [GatewayProviderOptions](/api/Vercel.AI.Gateway/GatewayProviderOptions/), [GladiaTranscriptionModelOptions](/api/Vercel.AI.Gladia/GladiaTranscriptionModelOptions/), [GoogleDecisionFileOptions](/api/Vercel.AI.Google/GoogleDecisionFileOptions/), [GoogleDecisionModelOptions](/api/Vercel.AI.Google/GoogleDecisionModelOptions/), [GoogleEmbeddingModelOptions](/api/Vercel.AI.Google/GoogleEmbeddingModelOptions/), [GoogleFilePartOptions](/api/Vercel.AI.Google/GoogleFilePartOptions/), [GoogleInteractionsFileOptions](/api/Vercel.AI.Google/GoogleInteractionsFileOptions/), [GoogleInteractionsSystemMessageOptions](/api/Vercel.AI.Google/GoogleInteractionsSystemMessageOptions/), [GoogleInteractionsToolOptions](/api/Vercel.AI.Google/GoogleInteractionsToolOptions/), [GoogleLanguageModelInteractionsOptions](/api/Vercel.AI.Google/GoogleLanguageModelInteractionsOptions/), [GoogleLanguageModelOptions](/api/Vercel.AI.Google/GoogleLanguageModelOptions/), [GoogleVertexEmbeddingModelOptions](/api/Vercel.AI.Google/GoogleVertexEmbeddingModelOptions/), [HeyGenDecisionModelOptions](/api/Vercel.AI.HeyGen/HeyGenDecisionModelOptions/), [HeyGenVideoModelOptions](/api/Vercel.AI.HeyGen/HeyGenVideoModelOptions/), [InworldSpeechModelOptions](/api/Vercel.AI.Inworld/InworldSpeechModelOptions/), [InworldTranscriptionModelOptions](/api/Vercel.AI.Inworld/InworldTranscriptionModelOptions/), [KlingAIImageModelOptions](/api/Vercel.AI.KlingAI/KlingAIImageModelOptions/), [KlingAIVideoModelOptions](/api/Vercel.AI.KlingAI/KlingAIVideoModelOptions/), [MetaImageModelOptions](/api/Vercel.AI.Meta/MetaImageModelOptions/), [MetaLanguageModelResponsesOptions](/api/Vercel.AI.Meta/MetaLanguageModelResponsesOptions/), [MetaVideoModelOptions](/api/Vercel.AI.Meta/MetaVideoModelOptions/), [MiniMaxCacheControlOptions](/api/Vercel.AI.MiniMax/MiniMaxCacheControlOptions/), [MiniMaxImagePartOptions](/api/Vercel.AI.MiniMax/MiniMaxImagePartOptions/), [MiniMaxLanguageModelOptions](/api/Vercel.AI.MiniMax/MiniMaxLanguageModelOptions/), [MiniMaxVideoPartOptions](/api/Vercel.AI.MiniMax/MiniMaxVideoPartOptions/), [OpenAIChatMessageOptions](/api/Vercel.AI.OpenAI/OpenAIChatMessageOptions/), [OpenAIFilesOptions](/api/Vercel.AI.OpenAI/OpenAIFilesOptions/), [OpenAIImageModelOptions](/api/Vercel.AI.OpenAI/OpenAIImageModelOptions/), [OpenAILanguageModelChatOptions](/api/Vercel.AI.OpenAI/OpenAILanguageModelChatOptions/), [OpenAILanguageModelResponsesOptions](/api/Vercel.AI.OpenAI/OpenAILanguageModelResponsesOptions/), [OpenAIPromptCacheBreakpointOptions](/api/Vercel.AI.OpenAI/OpenAIPromptCacheBreakpointOptions/), [OpenAIResponsesFilePartOptions](/api/Vercel.AI.OpenAI/OpenAIResponsesFilePartOptions/), [OpenAIResponsesSystemMessageOptions](/api/Vercel.AI.OpenAI/OpenAIResponsesSystemMessageOptions/), [OpenAISpeechModelOptions](/api/Vercel.AI.OpenAI/OpenAISpeechModelOptions/), [OpenAIToolOptions](/api/Vercel.AI.OpenAI/OpenAIToolOptions/), [OpenAITranscriptionModelOptions](/api/Vercel.AI.OpenAI/OpenAITranscriptionModelOptions/), [PerplexityDecisionModelOptions](/api/Vercel.AI.Perplexity/PerplexityDecisionModelOptions/), [QuiverAIImageModelOptions](/api/Vercel.AI.QuiverAI/QuiverAIImageModelOptions/), [QuiverAILanguageModelOptions](/api/Vercel.AI.QuiverAI/QuiverAILanguageModelOptions/), [ScaleDownExtractionModelOptions](/api/Vercel.AI.ScaleDown/ScaleDownExtractionModelOptions/), [SubquadraticLanguageModelChatOptions](/api/Vercel.AI.Subquadratic/SubquadraticLanguageModelChatOptions/), [TencentVideoModelOptions](/api/Vercel.AI.Tencent/TencentVideoModelOptions/), [TypeSafeAiDecisionModelOptions](/api/Vercel.AI.TypeSafeAi/TypeSafeAiDecisionModelOptions/), [TypeSafeAiFilePartProviderOptions](/api/Vercel.AI.TypeSafeAi/TypeSafeAiFilePartProviderOptions/), [XaiImageModelOptions](/api/Vercel.AI.Xai/XaiImageModelOptions/), [XaiVideoModelOptions](/api/Vercel.AI.Xai/XaiVideoModelOptions/), [ZaiLanguageModelChatOptions](/api/Vercel.AI.Zai/ZaiLanguageModelChatOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/SharedProviderOptions.cs#L18)

## Constructors

<a id="Vercel_AI_Provider_SharedProviderOptions__ctor_"></a>
<a id="Vercel_AI_Provider_SharedProviderOptions__ctor"></a>

### SharedProviderOptions()


```csharp
public SharedProviderOptions()
```


Creates empty options.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/SharedProviderOptions.cs#L23)

## Properties

<a id="Vercel_AI_Provider_SharedProviderOptions_Count_"></a>
<a id="Vercel_AI_Provider_SharedProviderOptions_Count"></a>

### Count


```csharp
public int Count { get; }
```


Gets the number of elements in the collection.

**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32) — The number of elements in the collection.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/SharedProviderOptions.cs#L38)

<a id="Vercel_AI_Provider_SharedProviderOptions_Entries_"></a>
<a id="Vercel_AI_Provider_SharedProviderOptions_Entries"></a>

### Entries


```csharp
protected virtual IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/SharedProviderOptions.cs#L26)

<a id="Vercel_AI_Provider_SharedProviderOptions_Item_"></a>
<a id="Vercel_AI_Provider_SharedProviderOptions_Item_System_String_"></a>

### this[string]


```csharp
public JsonElement this[string key] { get; }
```


Gets the element that has the specified key in the read-only dictionary.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `key` | [string](https://learn.microsoft.com/dotnet/api/system.string) | The key to locate. |

**Value:** [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) — The element that has the specified key in the read-only dictionary.

**Exceptions**

| Type | Condition |
| --- | --- |
| [ArgumentNullException](https://learn.microsoft.com/dotnet/api/system.argumentnullexception) | `key` is &lt;a href="https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null"&gt;null&lt;/a&gt;. |
| [KeyNotFoundException](https://learn.microsoft.com/dotnet/api/system.collections.generic.keynotfoundexception) | The property is retrieved and `key` is not found. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/SharedProviderOptions.cs#L29)

<a id="Vercel_AI_Provider_SharedProviderOptions_Keys_"></a>
<a id="Vercel_AI_Provider_SharedProviderOptions_Keys"></a>

### Keys


```csharp
public IEnumerable<string> Keys { get; }
```


Gets an enumerable collection that contains the keys in the read-only dictionary.

**Value:** [IEnumerable&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1) — An enumerable collection that contains the keys in the read-only dictionary.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/SharedProviderOptions.cs#L32)

<a id="Vercel_AI_Provider_SharedProviderOptions_Values_"></a>
<a id="Vercel_AI_Provider_SharedProviderOptions_Values"></a>

### Values


```csharp
public IEnumerable<JsonElement> Values { get; }
```


Gets an enumerable collection that contains the values in the read-only dictionary.

**Value:** [IEnumerable&lt;JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1) — An enumerable collection that contains the values in the read-only dictionary.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/SharedProviderOptions.cs#L35)

## Methods

<a id="Vercel_AI_Provider_SharedProviderOptions_Add_"></a>
<a id="Vercel_AI_Provider_SharedProviderOptions_Add_System_String_System_Object_"></a>

### Add(string, object)


```csharp
public void Add(string provider, object options)
```


Sets the options of one provider. `options` is serialized to a JSON object with camel-case
property names kept as written. A later call with the same provider replaces the earlier one.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `provider` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `options` | [object](https://learn.microsoft.com/dotnet/api/system.object) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/SharedProviderOptions.cs#L44)

<a id="Vercel_AI_Provider_SharedProviderOptions_ContainsKey_"></a>
<a id="Vercel_AI_Provider_SharedProviderOptions_ContainsKey_System_String_"></a>

### ContainsKey(string)


```csharp
public bool ContainsKey(string key)
```


Determines whether the read-only dictionary contains an element that has the specified key.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `key` | [string](https://learn.microsoft.com/dotnet/api/system.string) | The key to locate. |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean) — &lt;a href="https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool"&gt;true&lt;/a&gt; if the read-only dictionary contains an element that has the specified key; otherwise, &lt;a href="https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool"&gt;false&lt;/a&gt;.

**Exceptions**

| Type | Condition |
| --- | --- |
| [ArgumentNullException](https://learn.microsoft.com/dotnet/api/system.argumentnullexception) | `key` is &lt;a href="https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null"&gt;null&lt;/a&gt;. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/SharedProviderOptions.cs#L74)

<a id="Vercel_AI_Provider_SharedProviderOptions_GetEnumerator_"></a>
<a id="Vercel_AI_Provider_SharedProviderOptions_GetEnumerator"></a>

### GetEnumerator()


```csharp
public IEnumerator<KeyValuePair<string, JsonElement>> GetEnumerator()
```


Returns an enumerator that iterates through the collection.

**Returns:** [IEnumerator&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerator-1) — An enumerator that can be used to iterate through the collection.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/SharedProviderOptions.cs#L81)

<a id="Vercel_AI_Provider_SharedProviderOptions_TryGetValue_"></a>
<a id="Vercel_AI_Provider_SharedProviderOptions_TryGetValue_System_String_System_Text_Json_JsonElement__"></a>

### TryGetValue(string, out JsonElement)


```csharp
public bool TryGetValue(string key, out JsonElement value)
```


Gets the value that is associated with the specified key.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `key` | [string](https://learn.microsoft.com/dotnet/api/system.string) | The key to locate. |
| `value` | [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement) | When this method returns, the value associated with the specified key, if the key is found; otherwise, the default value for the type of the `value` parameter. This parameter is passed uninitialized. |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean) — &lt;a href="https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool"&gt;true&lt;/a&gt; if the object that implements the `IReadOnlyDictionary%602` interface contains an element that has the specified key; otherwise, &lt;a href="https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool"&gt;false&lt;/a&gt;.

**Exceptions**

| Type | Condition |
| --- | --- |
| [ArgumentNullException](https://learn.microsoft.com/dotnet/api/system.argumentnullexception) | `key` is &lt;a href="https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/null"&gt;null&lt;/a&gt;. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Provider/SharedProviderOptions.cs#L77)
