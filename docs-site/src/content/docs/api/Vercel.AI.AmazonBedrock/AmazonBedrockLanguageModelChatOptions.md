---
title: "AmazonBedrockLanguageModelChatOptions"
description: "Amazon Bedrock language model options. Assign it to ProviderOptions as it is. Maps to AmazonBedrockLanguageModelChatOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "AmazonBedrockLanguageModelChatOptions"
  hidden: true
---

<a id="Vercel_AI_AmazonBedrock_AmazonBedrockLanguageModelChatOptions"></a>

Namespace: [Vercel.AI.AmazonBedrock](/api/Vercel.AI.AmazonBedrock/)


```csharp
public sealed class AmazonBedrockLanguageModelChatOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Amazon Bedrock language model options. Assign it to `ProviderOptions` as it is. Maps to
`AmazonBedrockLanguageModelChatOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AmazonBedrock/AmazonBedrockLanguageModelChatOptions.cs#L102)

## Properties

<a id="Vercel_AI_AmazonBedrock_AmazonBedrockLanguageModelChatOptions_AdditionalModelRequestFields_"></a>
<a id="Vercel_AI_AmazonBedrock_AmazonBedrockLanguageModelChatOptions_AdditionalModelRequestFields"></a>

### AdditionalModelRequestFields


```csharp
public IReadOnlyDictionary<string, JsonNode?>? AdditionalModelRequestFields { get; set; }
```


Inference parameters of the model beyond those Converse supports in `inferenceConfig`.

**Value:** [IReadOnlyDictionary&lt;string, JsonNode&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AmazonBedrock/AmazonBedrockLanguageModelChatOptions.cs#L169)

<a id="Vercel_AI_AmazonBedrock_AmazonBedrockLanguageModelChatOptions_AnthropicBeta_"></a>
<a id="Vercel_AI_AmazonBedrock_AmazonBedrockLanguageModelChatOptions_AnthropicBeta"></a>

### AnthropicBeta


```csharp
public IReadOnlyList<string>? AnthropicBeta { get; set; }
```


Anthropic beta features to enable.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AmazonBedrock/AmazonBedrockLanguageModelChatOptions.cs#L175)

<a id="Vercel_AI_AmazonBedrock_AmazonBedrockLanguageModelChatOptions_Entries_"></a>
<a id="Vercel_AI_AmazonBedrock_AmazonBedrockLanguageModelChatOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AmazonBedrock/AmazonBedrockLanguageModelChatOptions.cs#L105)

<a id="Vercel_AI_AmazonBedrock_AmazonBedrockLanguageModelChatOptions_ReasoningConfig_"></a>
<a id="Vercel_AI_AmazonBedrock_AmazonBedrockLanguageModelChatOptions_ReasoningConfig"></a>

### ReasoningConfig


```csharp
public AmazonBedrockReasoningConfig? ReasoningConfig { get; set; }
```


Reasoning settings.

**Value:** [AmazonBedrockReasoningConfig](/api/Vercel.AI.AmazonBedrock/AmazonBedrockReasoningConfig/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AmazonBedrock/AmazonBedrockLanguageModelChatOptions.cs#L172)

<a id="Vercel_AI_AmazonBedrock_AmazonBedrockLanguageModelChatOptions_RequestMetadata_"></a>
<a id="Vercel_AI_AmazonBedrock_AmazonBedrockLanguageModelChatOptions_RequestMetadata"></a>

### RequestMetadata


```csharp
public IReadOnlyDictionary<string, string>? RequestMetadata { get; set; }
```


Key-value pairs for invocation log filtering and cost attribution.

**Value:** [IReadOnlyDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AmazonBedrock/AmazonBedrockLanguageModelChatOptions.cs#L181)

<a id="Vercel_AI_AmazonBedrock_AmazonBedrockLanguageModelChatOptions_ServiceTier_"></a>
<a id="Vercel_AI_AmazonBedrock_AmazonBedrockLanguageModelChatOptions_ServiceTier"></a>

### ServiceTier


```csharp
public AmazonBedrockServiceTier? ServiceTier { get; set; }
```


Service tier of the request.

**Value:** `AmazonBedrockServiceTier?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AmazonBedrock/AmazonBedrockLanguageModelChatOptions.cs#L178)

<a id="Vercel_AI_AmazonBedrock_AmazonBedrockLanguageModelChatOptions_StructuredOutputMode_"></a>
<a id="Vercel_AI_AmazonBedrock_AmazonBedrockLanguageModelChatOptions_StructuredOutputMode"></a>

### StructuredOutputMode


```csharp
public AmazonBedrockStructuredOutputMode? StructuredOutputMode { get; set; }
```


How structured outputs are generated for Anthropic models.

**Value:** `AmazonBedrockStructuredOutputMode?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AmazonBedrock/AmazonBedrockLanguageModelChatOptions.cs#L166)
