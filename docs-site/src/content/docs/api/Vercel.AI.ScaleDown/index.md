---
title: "Vercel.AI.ScaleDown"
description: "Public types in the `Vercel.AI.ScaleDown` namespace."
editUrl: false
sidebar:
  label: "Vercel.AI.ScaleDown"
---

[API reference](/api/)

Public types in the `Vercel.AI.ScaleDown` namespace.

## Classes

| Type | Summary |
| --- | --- |
| [DecisionScaleDownModel](/api/Vercel.AI.ScaleDown/DecisionScaleDownModel/) | Answers questions through the ScaleDown /v1/scaledown route. |
| [ScaleDownDecisionModelConfig](/api/Vercel.AI.ScaleDown/ScaleDownDecisionModelConfig/) | Settings for a DecisionScaleDownModel. |
| [ScaleDownDecisionProviderMetadata](/api/Vercel.AI.ScaleDown/ScaleDownDecisionProviderMetadata/) | Provider metadata of a ScaleDown decision, under providerMetadata.scaledown. |
| [ScaleDownExtractionModel](/api/Vercel.AI.ScaleDown/ScaleDownExtractionModel/) | Extracts text fields and lists through the ScaleDown /v1/chat/completions route. Maps to ScaleDownExtractionModel. |
| [ScaleDownExtractionModelConfig](/api/Vercel.AI.ScaleDown/ScaleDownExtractionModelConfig/) | Settings for a ScaleDownExtractionModel. Maps to ScaleDownExtractionModelConfig. |
| [ScaleDownExtractionModelId](/api/Vercel.AI.ScaleDown/ScaleDownExtractionModelId/) | Known extraction model ids. Maps to ScaleDownExtractionModelId. Any other string is accepted. |
| [ScaleDownExtractionModelOptions](/api/Vercel.AI.ScaleDown/ScaleDownExtractionModelOptions/) | Provider options of a ScaleDown extraction model, sent under providerOptions.scaledown. Assign it to ProviderOptions as it is. Maps to ScaleDownExtractionModelOptions of scaledown-extraction-model-options.ts. |
| [ScaleDownModelCapabilitiesLookup](/api/Vercel.AI.ScaleDown/ScaleDownModelCapabilitiesLookup/) | Public model capability lookup. Upstream scaleDownModelCapabilities. |
| [ScaleDownProvider](/api/Vercel.AI.ScaleDown/ScaleDownProvider/) | ScaleDown's experimental decision and extraction capabilities. It has no language, embedding, or image models. |
| [ScaleDownProviderSettings](/api/Vercel.AI.ScaleDown/ScaleDownProviderSettings/) | ScaleDown provider settings. Maps to ScaleDownProviderSettings. |
| [ScaleDownServiceCollectionExtensions](/api/Vercel.AI.ScaleDown/ScaleDownServiceCollectionExtensions/) | Registers ScaleDown. |
