---
title: "Vercel.AI.Subquadratic"
description: "Public types in the `Vercel.AI.Subquadratic` namespace."
editUrl: false
sidebar:
  label: "Vercel.AI.Subquadratic"
---

[API reference](/api/)

Public types in the `Vercel.AI.Subquadratic` namespace.

## Classes

| Type | Summary |
| --- | --- |
| [DecisionSubquadraticModel](/api/Vercel.AI.Subquadratic/DecisionSubquadraticModel/) | Answers questions through the SubQ Decisions API (POST {base}/systemone). Boolean questions are sent as native noul questions. Image file parts are sent as plain base64 in a top-level images array. Maps to DecisionSubquadraticModel. |
| [SubquadraticChatLanguageModel](/api/Vercel.AI.Subquadratic/SubquadraticChatLanguageModel/) | SubQ chat completions over the OpenAI-compatible protocol. The model keeps its serializable settings and rebuilds the OpenAI-compatible model from them, so the URL and request adapters survive workflow serialization. Maps to SubquadraticChatLanguageModel. |
| [SubquadraticChatModelId](/api/Vercel.AI.Subquadratic/SubquadraticChatModelId/) | Known SubQ chat model ids. Maps to SubquadraticChatModelId; any other string is accepted too. |
| [SubquadraticDecisionCapabilities](/api/Vercel.AI.Subquadratic/SubquadraticDecisionCapabilities/) | Decision capabilities of a SubQ model: the shared ones and the adapter limits. Upstream subquadraticDecisionModelLimits spread into capabilities.decision. |
| [SubquadraticDecisionModelId](/api/Vercel.AI.Subquadratic/SubquadraticDecisionModelId/) | Known SubQ decision model ids. Maps to SubquadraticDecisionModelId; any other string is accepted too. |
| [SubquadraticDecisionModelOptions](/api/Vercel.AI.Subquadratic/SubquadraticDecisionModelOptions/) | SubQ decision models do not support provider-specific options. Maps to SubquadraticDecisionModelOptions. |
| [SubquadraticLanguageCapabilities](/api/Vercel.AI.Subquadratic/SubquadraticLanguageCapabilities/) | Language capabilities of a SubQ model. Maps to the catalog's capabilities.language. |
| [SubquadraticLanguageModelChatOptions](/api/Vercel.AI.Subquadratic/SubquadraticLanguageModelChatOptions/) | The subquadratic provider options of a chat call: the OpenAI-compatible chat options. Other keys under providerOptions.subquadratic are forwarded to the request body unchanged. Maps to SubquadraticLanguageModelChatOptions (an alias of OpenAICompatibleLanguageModelChatOptions). |
| [SubquadraticModelCapabilitiesLookup](/api/Vercel.AI.Subquadratic/SubquadraticModelCapabilitiesLookup/) | Public model capability lookup. Upstream subquadraticModelCapabilities. |
| [SubquadraticModelCatalog](/api/Vercel.AI.Subquadratic/SubquadraticModelCatalog/) | Known SubQ model ids, the adapter limits, the request defaults and the capability catalog. Upstream subquadratic-model-catalog.ts. |
| [SubquadraticProvider](/api/Vercel.AI.Subquadratic/SubquadraticProvider/) | SubQ provider. It supports chat language models and experimental decision models. Maps to createSubquadratic. |
| [SubquadraticServiceCollectionExtensions](/api/Vercel.AI.Subquadratic/SubquadraticServiceCollectionExtensions/) | Registers SubQ. |
| [SubquadraticStructuredOutputCapabilities](/api/Vercel.AI.Subquadratic/SubquadraticStructuredOutputCapabilities/) | Structured output support of a SubQ language model. Upstream LanguageCapabilities.structuredOutput. |
