---
title: "Vercel.AI.Baseten"
description: "Public types in the `Vercel.AI.Baseten` namespace."
editUrl: false
sidebar:
  label: "Vercel.AI.Baseten"
---

[API reference](/api/)

Public types in the `Vercel.AI.Baseten` namespace.

## Classes

| Type | Summary |
| --- | --- |
| [BasetenDecisionCapabilities](/api/Vercel.AI.Baseten/BasetenDecisionCapabilities/) | Decision capabilities of a Baseten model: the shared ones and the adapter limits. Upstream basetenDecisionModelLimits spread into capabilities.decision. |
| [BasetenLanguageCapabilities](/api/Vercel.AI.Baseten/BasetenLanguageCapabilities/) | Language capabilities of a Baseten model. Adds the catalog's structuredOutput cell. |
| [BasetenModelCapabilitiesLookup](/api/Vercel.AI.Baseten/BasetenModelCapabilitiesLookup/) | Public model capability lookup. Upstream basetenModelCapabilities. |
| [BasetenOptions](/api/Vercel.AI.Baseten/BasetenOptions/) | Baseten settings, including an optional dedicated deployment URL. |
| [BasetenProvider](/api/Vercel.AI.Baseten/BasetenProvider/) | Baseten provider. OpenAI Chat Completions compatible at https://inference.baseten.co/v1. |
| [BasetenServiceCollectionExtensions](/api/Vercel.AI.Baseten/BasetenServiceCollectionExtensions/) | Registers BasetenProvider. |
| [BasetenStructuredOutputCapabilities](/api/Vercel.AI.Baseten/BasetenStructuredOutputCapabilities/) | Structured output support of a Baseten language model. Upstream LanguageCapabilities.structuredOutput. |
