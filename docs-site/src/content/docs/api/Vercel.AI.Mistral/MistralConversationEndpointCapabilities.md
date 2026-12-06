---
title: "MistralConversationEndpointCapabilities"
description: "Conversations API capabilities. Maps to capabilities.language.endpoints.conversation."
editUrl: false
prev: false
next: false
sidebar:
  label: "MistralConversationEndpointCapabilities"
  hidden: true
---

<a id="Vercel_AI_Mistral_MistralConversationEndpointCapabilities"></a>

Namespace: [Vercel.AI.Mistral](/api/Vercel.AI.Mistral/)


```csharp
public sealed class MistralConversationEndpointCapabilities
```


Conversations API capabilities. Maps to `capabilities.language.endpoints.conversation`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mistral/MistralModelCatalog.cs#L80)

## Properties

<a id="Vercel_AI_Mistral_MistralConversationEndpointCapabilities_Reasoning_"></a>
<a id="Vercel_AI_Mistral_MistralConversationEndpointCapabilities_Reasoning"></a>

### Reasoning


```csharp
public MistralReasoningCapabilities Reasoning { get; init; }
```


Reasoning support of the Conversations API.

**Value:** [MistralReasoningCapabilities](/api/Vercel.AI.Mistral/MistralReasoningCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mistral/MistralModelCatalog.cs#L83)

<a id="Vercel_AI_Mistral_MistralConversationEndpointCapabilities_Tools_"></a>
<a id="Vercel_AI_Mistral_MistralConversationEndpointCapabilities_Tools"></a>

### Tools


```csharp
public LanguageToolCapabilities Tools { get; init; }
```


Tool support of the Conversations API. Maps to `capabilities.language.endpoints.conversation.tools`.

**Value:** [LanguageToolCapabilities](/api/Vercel.AI/LanguageToolCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Mistral/MistralModelCatalog.cs#L86)
