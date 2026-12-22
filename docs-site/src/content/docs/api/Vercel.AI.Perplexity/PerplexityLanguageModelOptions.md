---
title: "PerplexityLanguageModelOptions"
description: "Perplexity Agent API options. Assign it to ProviderOptions as it is. Maps to PerplexityLanguageModelOptions of perplexity-language-model-options.ts."
editUrl: false
prev: false
next: false
sidebar:
  label: "PerplexityLanguageModelOptions"
  hidden: true
---

<a id="Vercel_AI_Perplexity_PerplexityLanguageModelOptions"></a>

Namespace: [Vercel.AI.Perplexity](/api/Vercel.AI.Perplexity/)


```csharp
public sealed class PerplexityLanguageModelOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


Perplexity Agent API options. Assign it to `ProviderOptions` as it is. Maps to `PerplexityLanguageModelOptions`
of `perplexity-language-model-options.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Perplexity/PerplexityLanguageModelOptions.cs#L413)

## Properties

<a id="Vercel_AI_Perplexity_PerplexityLanguageModelOptions_AdditionalProperties_"></a>
<a id="Vercel_AI_Perplexity_PerplexityLanguageModelOptions_AdditionalProperties"></a>

### AdditionalProperties


```csharp
public IReadOnlyDictionary<string, JsonElement>? AdditionalProperties { get; set; }
```


Other keys, sent as they are. A typed property wins over a key of the same name.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Perplexity/PerplexityLanguageModelOptions.cs#L416)

<a id="Vercel_AI_Perplexity_PerplexityLanguageModelOptions_Entries_"></a>
<a id="Vercel_AI_Perplexity_PerplexityLanguageModelOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Perplexity/PerplexityLanguageModelOptions.cs#L419)

<a id="Vercel_AI_Perplexity_PerplexityLanguageModelOptions_Instructions_"></a>
<a id="Vercel_AI_Perplexity_PerplexityLanguageModelOptions_Instructions"></a>

### Instructions


```csharp
public string? Instructions { get; set; }
```


Top-level Agent API instructions.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Perplexity/PerplexityLanguageModelOptions.cs#L423)

<a id="Vercel_AI_Perplexity_PerplexityLanguageModelOptions_LanguagePreference_"></a>
<a id="Vercel_AI_Perplexity_PerplexityLanguageModelOptions_LanguagePreference"></a>

### LanguagePreference


```csharp
public string? LanguagePreference { get; set; }
```


Preferred response language as an ISO 639-1 code. Maps to `language_preference`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Perplexity/PerplexityLanguageModelOptions.cs#L444)

<a id="Vercel_AI_Perplexity_PerplexityLanguageModelOptions_MaxSteps_"></a>
<a id="Vercel_AI_Perplexity_PerplexityLanguageModelOptions_MaxSteps"></a>

### MaxSteps


```csharp
public int? MaxSteps { get; set; }
```


Maximum number of agentic steps. Maps to `max_steps`.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Perplexity/PerplexityLanguageModelOptions.cs#L432)

<a id="Vercel_AI_Perplexity_PerplexityLanguageModelOptions_MaxToolCalls_"></a>
<a id="Vercel_AI_Perplexity_PerplexityLanguageModelOptions_MaxToolCalls"></a>

### MaxToolCalls


```csharp
public int? MaxToolCalls { get; set; }
```


Maximum number of native tool calls. Maps to `max_tool_calls`.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Perplexity/PerplexityLanguageModelOptions.cs#L435)

<a id="Vercel_AI_Perplexity_PerplexityLanguageModelOptions_Models_"></a>
<a id="Vercel_AI_Perplexity_PerplexityLanguageModelOptions_Models"></a>

### Models


```csharp
public IReadOnlyList<string>? Models { get; set; }
```


Fallback model list for Agent API routing.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Perplexity/PerplexityLanguageModelOptions.cs#L429)

<a id="Vercel_AI_Perplexity_PerplexityLanguageModelOptions_PreviousResponseId_"></a>
<a id="Vercel_AI_Perplexity_PerplexityLanguageModelOptions_PreviousResponseId"></a>

### PreviousResponseId


```csharp
public string? PreviousResponseId { get; set; }
```


Response to continue. Maps to `previous_response_id`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Perplexity/PerplexityLanguageModelOptions.cs#L438)

<a id="Vercel_AI_Perplexity_PerplexityLanguageModelOptions_Reasoning_"></a>
<a id="Vercel_AI_Perplexity_PerplexityLanguageModelOptions_Reasoning"></a>

### Reasoning


```csharp
public PerplexityReasoningOptions? Reasoning { get; set; }
```


Reasoning configuration.

**Value:** [PerplexityReasoningOptions](/api/Vercel.AI.Perplexity/PerplexityReasoningOptions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Perplexity/PerplexityLanguageModelOptions.cs#L447)

<a id="Vercel_AI_Perplexity_PerplexityLanguageModelOptions_Skills_"></a>
<a id="Vercel_AI_Perplexity_PerplexityLanguageModelOptions_Skills"></a>

### Skills


```csharp
public IReadOnlyList<PerplexitySkill>? Skills { get; set; }
```


Skill configuration.

**Value:** [IReadOnlyList&lt;PerplexitySkill&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Perplexity/PerplexityLanguageModelOptions.cs#L450)

<a id="Vercel_AI_Perplexity_PerplexityLanguageModelOptions_Store_"></a>
<a id="Vercel_AI_Perplexity_PerplexityLanguageModelOptions_Store"></a>

### Store


```csharp
public bool? Store { get; set; }
```


Whether the response can be retrieved later.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Perplexity/PerplexityLanguageModelOptions.cs#L441)

<a id="Vercel_AI_Perplexity_PerplexityLanguageModelOptions_Tools_"></a>
<a id="Vercel_AI_Perplexity_PerplexityLanguageModelOptions_Tools"></a>

### Tools


```csharp
public IReadOnlyList<PerplexityNativeTool>? Tools { get; set; }
```


Native Agent API tools.

**Value:** [IReadOnlyList&lt;PerplexityNativeTool&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Perplexity/PerplexityLanguageModelOptions.cs#L426)
