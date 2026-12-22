---
title: "AnthropicModelCapabilities"
description: "What a Claude model id accepts on the Messages API."
editUrl: false
prev: false
next: false
sidebar:
  label: "AnthropicModelCapabilities"
  hidden: true
---

<a id="Vercel_AI_Anthropic_AnthropicModelCapabilities"></a>

Namespace: [Vercel.AI.Anthropic](/api/Vercel.AI.Anthropic/)


```csharp
public sealed class AnthropicModelCapabilities
```


What a Claude model id accepts on the Messages API.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicModelCapabilities.cs#L8)

## Constructors

<a id="Vercel_AI_Anthropic_AnthropicModelCapabilities__ctor_"></a>
<a id="Vercel_AI_Anthropic_AnthropicModelCapabilities__ctor_System_Int32_System_Boolean_System_Boolean_System_Boolean_System_Boolean_System_Boolean_System_Boolean_System_Boolean_System_Boolean_System_Boolean_System_Boolean_"></a>

### AnthropicModelCapabilities(int, bool, bool, bool, bool, bool, bool, bool, bool, bool, bool)


```csharp
public AnthropicModelCapabilities(int maxOutputTokens, bool supportsStructuredOutput, bool supportsAdaptiveThinking, bool rejectsSamplingParameters, bool supportsXhighEffort, bool rejectsThinkingDisabledAboveHighEffort, bool rejectsThinkingDisabled, bool rejectsBudgetThinking, bool rejectsForcedToolUse, bool isKnownModel, bool supportsBetweenToolsThinking = false)
```


Creates a capability set.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `maxOutputTokens` | [int](https://learn.microsoft.com/dotnet/api/system.int32) |  |
| `supportsStructuredOutput` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean) |  |
| `supportsAdaptiveThinking` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean) |  |
| `rejectsSamplingParameters` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean) |  |
| `supportsXhighEffort` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean) |  |
| `rejectsThinkingDisabledAboveHighEffort` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean) |  |
| `rejectsThinkingDisabled` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean) |  |
| `rejectsBudgetThinking` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean) |  |
| `rejectsForcedToolUse` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean) |  |
| `isKnownModel` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean) |  |
| `supportsBetweenToolsThinking` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicModelCapabilities.cs#L11)

<a id="Vercel_AI_Anthropic_AnthropicModelCapabilities__ctor_System_Int32_System_Boolean_System_Boolean_System_Boolean_System_Boolean_System_Boolean_System_Boolean_System_Boolean_System_Boolean_System_Boolean_System_Boolean_System_Nullable_Vercel_AI_Anthropic_AnthropicPrefixMismatchBehavior__System_Boolean_"></a>

### AnthropicModelCapabilities(int, bool, bool, bool, bool, bool, bool, bool, bool, bool, bool, AnthropicPrefixMismatchBehavior?, bool)


```csharp
public AnthropicModelCapabilities(int maxOutputTokens, bool supportsStructuredOutput, bool supportsAdaptiveThinking, bool rejectsSamplingParameters, bool supportsXhighEffort, bool rejectsThinkingDisabledAboveHighEffort, bool rejectsThinkingDisabled, bool rejectsBudgetThinking, bool rejectsForcedToolUse, bool isKnownModel, bool supportsBetweenToolsThinking, AnthropicPrefixMismatchBehavior? defaultPrefixMismatchBehavior, bool strictSchemaEnforcement)
```


Creates a capability set with the thinking recovery and schema enforcement facts.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `maxOutputTokens` | [int](https://learn.microsoft.com/dotnet/api/system.int32) |  |
| `supportsStructuredOutput` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean) |  |
| `supportsAdaptiveThinking` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean) |  |
| `rejectsSamplingParameters` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean) |  |
| `supportsXhighEffort` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean) |  |
| `rejectsThinkingDisabledAboveHighEffort` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean) |  |
| `rejectsThinkingDisabled` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean) |  |
| `rejectsBudgetThinking` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean) |  |
| `rejectsForcedToolUse` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean) |  |
| `isKnownModel` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean) |  |
| `supportsBetweenToolsThinking` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean) |  |
| `defaultPrefixMismatchBehavior` | `AnthropicPrefixMismatchBehavior?` |  |
| `strictSchemaEnforcement` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicModelCapabilities.cs#L39)

## Properties

<a id="Vercel_AI_Anthropic_AnthropicModelCapabilities_DefaultPrefixMismatchBehavior_"></a>
<a id="Vercel_AI_Anthropic_AnthropicModelCapabilities_DefaultPrefixMismatchBehavior"></a>

### DefaultPrefixMismatchBehavior


```csharp
public AnthropicPrefixMismatchBehavior? DefaultPrefixMismatchBehavior { get; }
```


The thinking prefix recovery the provider sends when the caller sets none. Null on models that
get no default.

**Value:** `AnthropicPrefixMismatchBehavior?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicModelCapabilities.cs#L106)

<a id="Vercel_AI_Anthropic_AnthropicModelCapabilities_IsKnownModel_"></a>
<a id="Vercel_AI_Anthropic_AnthropicModelCapabilities_IsKnownModel"></a>

### IsKnownModel


```csharp
public bool IsKnownModel { get; }
```


The id is a recognized Claude model rather than a forward-compatible guess.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicModelCapabilities.cs#L112)

<a id="Vercel_AI_Anthropic_AnthropicModelCapabilities_MaxOutputTokens_"></a>
<a id="Vercel_AI_Anthropic_AnthropicModelCapabilities_MaxOutputTokens"></a>

### MaxOutputTokens


```csharp
public int MaxOutputTokens { get; }
```


Model output token ceiling.

**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicModelCapabilities.cs#L73)

<a id="Vercel_AI_Anthropic_AnthropicModelCapabilities_RejectsBudgetThinking_"></a>
<a id="Vercel_AI_Anthropic_AnthropicModelCapabilities_RejectsBudgetThinking"></a>

### RejectsBudgetThinking


```csharp
public bool RejectsBudgetThinking { get; }
```


Budget-based thinking is rejected and sent as adaptive thinking.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicModelCapabilities.cs#L94)

<a id="Vercel_AI_Anthropic_AnthropicModelCapabilities_RejectsForcedToolUse_"></a>
<a id="Vercel_AI_Anthropic_AnthropicModelCapabilities_RejectsForcedToolUse"></a>

### RejectsForcedToolUse


```csharp
public bool RejectsForcedToolUse { get; }
```


Forced tool choice is rejected.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicModelCapabilities.cs#L97)

<a id="Vercel_AI_Anthropic_AnthropicModelCapabilities_RejectsSamplingParameters_"></a>
<a id="Vercel_AI_Anthropic_AnthropicModelCapabilities_RejectsSamplingParameters"></a>

### RejectsSamplingParameters


```csharp
public bool RejectsSamplingParameters { get; }
```


Temperature, top-p, and top-k are rejected.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicModelCapabilities.cs#L82)

<a id="Vercel_AI_Anthropic_AnthropicModelCapabilities_RejectsThinkingDisabled_"></a>
<a id="Vercel_AI_Anthropic_AnthropicModelCapabilities_RejectsThinkingDisabled"></a>

### RejectsThinkingDisabled


```csharp
public bool RejectsThinkingDisabled { get; }
```


The model always thinks and rejects `disabled` thinking.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicModelCapabilities.cs#L91)

<a id="Vercel_AI_Anthropic_AnthropicModelCapabilities_RejectsThinkingDisabledAboveHighEffort_"></a>
<a id="Vercel_AI_Anthropic_AnthropicModelCapabilities_RejectsThinkingDisabledAboveHighEffort"></a>

### RejectsThinkingDisabledAboveHighEffort


```csharp
public bool RejectsThinkingDisabledAboveHighEffort { get; }
```


Thinking cannot be disabled at effort above `high`.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicModelCapabilities.cs#L88)

<a id="Vercel_AI_Anthropic_AnthropicModelCapabilities_StrictSchemaEnforcement_"></a>
<a id="Vercel_AI_Anthropic_AnthropicModelCapabilities_StrictSchemaEnforcement"></a>

### StrictSchemaEnforcement


```csharp
public bool StrictSchemaEnforcement { get; }
```


Strict tools share the native schema restrictions and can fail when the message ends.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicModelCapabilities.cs#L109)

<a id="Vercel_AI_Anthropic_AnthropicModelCapabilities_SupportsAdaptiveThinking_"></a>
<a id="Vercel_AI_Anthropic_AnthropicModelCapabilities_SupportsAdaptiveThinking"></a>

### SupportsAdaptiveThinking


```csharp
public bool SupportsAdaptiveThinking { get; }
```


Thinking is adaptive rather than budget-based.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicModelCapabilities.cs#L79)

<a id="Vercel_AI_Anthropic_AnthropicModelCapabilities_SupportsBetweenToolsThinking_"></a>
<a id="Vercel_AI_Anthropic_AnthropicModelCapabilities_SupportsBetweenToolsThinking"></a>

### SupportsBetweenToolsThinking


```csharp
public bool SupportsBetweenToolsThinking { get; }
```


Thinking type `between_tools` is accepted. It is the lowest thinking setting on models that reject disabled thinking.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicModelCapabilities.cs#L100)

<a id="Vercel_AI_Anthropic_AnthropicModelCapabilities_SupportsStructuredOutput_"></a>
<a id="Vercel_AI_Anthropic_AnthropicModelCapabilities_SupportsStructuredOutput"></a>

### SupportsStructuredOutput


```csharp
public bool SupportsStructuredOutput { get; }
```


Native `output_config.format` is available.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicModelCapabilities.cs#L76)

<a id="Vercel_AI_Anthropic_AnthropicModelCapabilities_SupportsXhighEffort_"></a>
<a id="Vercel_AI_Anthropic_AnthropicModelCapabilities_SupportsXhighEffort"></a>

### SupportsXhighEffort


```csharp
public bool SupportsXhighEffort { get; }
```


Effort `xhigh` is accepted.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicModelCapabilities.cs#L85)

## Methods

<a id="Vercel_AI_Anthropic_AnthropicModelCapabilities_Get_"></a>
<a id="Vercel_AI_Anthropic_AnthropicModelCapabilities_Get_System_String_"></a>

### Get(string)


```csharp
public static AnthropicModelCapabilities Get(string modelId)
```


Resolves capabilities from a model id, including Bedrock-style prefixes. Maps to `getAnthropicModelCapabilities`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [AnthropicModelCapabilities](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicModelCapabilities.cs#L115)
