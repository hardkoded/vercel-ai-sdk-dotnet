---
title: "SubquadraticModelCatalog"
description: "Known SubQ model ids, the adapter limits, the request defaults and the capability catalog. Upstream subquadratic-model-catalog.ts."
editUrl: false
prev: false
next: false
sidebar:
  label: "SubquadraticModelCatalog"
  hidden: true
---

<a id="Vercel_AI_Subquadratic_SubquadraticModelCatalog"></a>

Namespace: [Vercel.AI.Subquadratic](/api/Vercel.AI.Subquadratic/)


```csharp
public static class SubquadraticModelCatalog
```


Known SubQ model ids, the adapter limits, the request defaults and the capability catalog. Upstream `subquadratic-model-catalog.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Subquadratic/SubquadraticModelCatalog.cs#L49)

## Fields

<a id="Vercel_AI_Subquadratic_SubquadraticModelCatalog_DecisionMaxChoiceOptions"></a>

### DecisionMaxChoiceOptions


```csharp
public const int DecisionMaxChoiceOptions = 255
```


Most options of a choice question. Upstream `subquadraticDecisionModelLimits.maxChoiceOptions`.

**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Subquadratic/SubquadraticModelCatalog.cs#L100)

<a id="Vercel_AI_Subquadratic_SubquadraticModelCatalog_DecisionMaxQuestions"></a>

### DecisionMaxQuestions


```csharp
public const int DecisionMaxQuestions = 128
```


Most questions per request. Upstream `subquadraticDecisionModelLimits.maxQuestions`.

**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Subquadratic/SubquadraticModelCatalog.cs#L94)

<a id="Vercel_AI_Subquadratic_SubquadraticModelCatalog_DecisionMaxScoreLevels"></a>

### DecisionMaxScoreLevels


```csharp
public const int DecisionMaxScoreLevels = 10
```


Most levels of a score question. Upstream `subquadraticDecisionModelLimits.maxScoreLevels`.

**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Subquadratic/SubquadraticModelCatalog.cs#L106)

<a id="Vercel_AI_Subquadratic_SubquadraticModelCatalog_DecisionMinChoiceOptions"></a>

### DecisionMinChoiceOptions


```csharp
public const int DecisionMinChoiceOptions = 2
```


Fewest options of a choice question. Upstream `subquadraticDecisionModelLimits.minChoiceOptions`.

**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Subquadratic/SubquadraticModelCatalog.cs#L97)

<a id="Vercel_AI_Subquadratic_SubquadraticModelCatalog_DecisionMinScoreLevels"></a>

### DecisionMinScoreLevels


```csharp
public const int DecisionMinScoreLevels = 2
```


Fewest levels of a score question. Upstream `subquadraticDecisionModelLimits.minScoreLevels`.

**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Subquadratic/SubquadraticModelCatalog.cs#L103)

<a id="Vercel_AI_Subquadratic_SubquadraticModelCatalog_DecisionModelIds"></a>

### DecisionModelIds


```csharp
public static readonly IReadOnlyList<string> DecisionModelIds
```


Known decision model ids. Other ids are passed through unchanged. Upstream `decisionModelIds`.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Subquadratic/SubquadraticModelCatalog.cs#L59)

<a id="Vercel_AI_Subquadratic_SubquadraticModelCatalog_DecisionSupportedQuestionTypes"></a>

### DecisionSupportedQuestionTypes


```csharp
public static readonly IReadOnlyList<string> DecisionSupportedQuestionTypes
```


Question types SubQ Decisions supports. Upstream `subquadraticDecisionModelLimits.supportedQuestionTypes`.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Subquadratic/SubquadraticModelCatalog.cs#L86)

<a id="Vercel_AI_Subquadratic_SubquadraticModelCatalog_Entries"></a>

### Entries


```csharp
public static readonly IReadOnlyDictionary<string, ModelEntry<object>> Entries
```


Entries of every known model id. Upstream `subquadraticModelCatalog`; renamed because C# does not allow a member named like its class.

**Value:** [IReadOnlyDictionary&lt;string, ModelEntry&lt;object&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Subquadratic/SubquadraticModelCatalog.cs#L131)

<a id="Vercel_AI_Subquadratic_SubquadraticModelCatalog_LanguageModelIds"></a>

### LanguageModelIds


```csharp
public static readonly IReadOnlyList<string> LanguageModelIds
```


Known language model ids. Other ids are passed through unchanged. Upstream `languageModelIds`.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Subquadratic/SubquadraticModelCatalog.cs#L52)

<a id="Vercel_AI_Subquadratic_SubquadraticModelCatalog_ProviderOptions"></a>

### ProviderOptions


```csharp
public static readonly ProviderOptionDefinitions ProviderOptions
```


Known options accepted under providerOptions. Upstream `subquadraticProviderOptions`.

**Value:** [ProviderOptionDefinitions](/api/Vercel.AI/ProviderOptionDefinitions/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Subquadratic/SubquadraticModelCatalog.cs#L109)

<a id="Vercel_AI_Subquadratic_SubquadraticModelCatalog_ReasoningEffortMap"></a>

### ReasoningEffortMap


```csharp
public static readonly IReadOnlyDictionary<string, string> ReasoningEffortMap
```


SubQ runs `minimal`, `medium` and `xhigh` as `low`, `high` and `max`, and rejects `none`
because reasoning cannot be disabled. Upstream `subquadraticRequestDefaults.language.reasoningEffortMap`.

**Value:** [IReadOnlyDictionary&lt;string, string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Subquadratic/SubquadraticModelCatalog.cs#L72)

<a id="Vercel_AI_Subquadratic_SubquadraticModelCatalog_SupportsStructuredOutputs"></a>

### SupportsStructuredOutputs


```csharp
public const bool SupportsStructuredOutputs = true
```


Whether SubQ chat completions accept structured outputs. Upstream `subquadraticRequestDefaults.language.supportsStructuredOutputs`.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Subquadratic/SubquadraticModelCatalog.cs#L66)

## Methods

<a id="Vercel_AI_Subquadratic_SubquadraticModelCatalog_GetSubquadraticDecisionModelEntry_"></a>
<a id="Vercel_AI_Subquadratic_SubquadraticModelCatalog_GetSubquadraticDecisionModelEntry_System_String_"></a>

### GetSubquadraticDecisionModelEntry(string)


```csharp
public static ModelEntry<object> GetSubquadraticDecisionModelEntry(string modelId)
```


Returns the catalog entry of a decision model. Upstream `getSubquadraticDecisionModelEntry`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** `ModelEntry&lt;object&gt;`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Subquadratic/SubquadraticModelCatalog.cs#L181)

<a id="Vercel_AI_Subquadratic_SubquadraticModelCatalog_GetSubquadraticLanguageModelEntry_"></a>
<a id="Vercel_AI_Subquadratic_SubquadraticModelCatalog_GetSubquadraticLanguageModelEntry_System_String_"></a>

### GetSubquadraticLanguageModelEntry(string)


```csharp
public static ModelEntry<object> GetSubquadraticLanguageModelEntry(string modelId)
```


Returns the catalog entry of a language model. Upstream `getSubquadraticLanguageModelEntry`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** `ModelEntry&lt;object&gt;`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Subquadratic/SubquadraticModelCatalog.cs#L134)
