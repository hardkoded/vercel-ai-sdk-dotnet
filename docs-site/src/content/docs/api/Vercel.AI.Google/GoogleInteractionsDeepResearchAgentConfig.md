---
title: "GoogleInteractionsDeepResearchAgentConfig"
description: "The deep research agent configuration. Maps to the { type: 'deep-research' } member of agentConfig."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleInteractionsDeepResearchAgentConfig"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleInteractionsDeepResearchAgentConfig"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public sealed class GoogleInteractionsDeepResearchAgentConfig : GoogleInteractionsAgentConfig
```


The deep research agent configuration. Maps to the `{ type: 'deep-research' }` member of `agentConfig`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [GoogleInteractionsAgentConfig](/api/Vercel.AI.Google/GoogleInteractionsAgentConfig/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelInteractionsOptions.cs#L272)

## Properties

<a id="Vercel_AI_Google_GoogleInteractionsDeepResearchAgentConfig_CollaborativePlanning_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsDeepResearchAgentConfig_CollaborativePlanning"></a>

### CollaborativePlanning


```csharp
public bool? CollaborativePlanning { get; set; }
```


Whether the agent plans collaboratively with the user.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelInteractionsOptions.cs#L281)

<a id="Vercel_AI_Google_GoogleInteractionsDeepResearchAgentConfig_ThinkingSummaries_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsDeepResearchAgentConfig_ThinkingSummaries"></a>

### ThinkingSummaries


```csharp
public GoogleInteractionsThinkingSummaries? ThinkingSummaries { get; set; }
```


Whether the agent returns thinking summaries.

**Value:** `GoogleInteractionsThinkingSummaries?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelInteractionsOptions.cs#L275)

<a id="Vercel_AI_Google_GoogleInteractionsDeepResearchAgentConfig_Visualization_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsDeepResearchAgentConfig_Visualization"></a>

### Visualization


```csharp
public GoogleInteractionsVisualization? Visualization { get; set; }
```


Whether the agent visualizes its findings.

**Value:** `GoogleInteractionsVisualization?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleLanguageModelInteractionsOptions.cs#L278)
