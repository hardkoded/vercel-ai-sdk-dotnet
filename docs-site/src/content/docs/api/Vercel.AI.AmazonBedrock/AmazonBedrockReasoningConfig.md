---
title: "AmazonBedrockReasoningConfig"
description: "Reasoning settings. Maps to reasoningConfig."
editUrl: false
prev: false
next: false
sidebar:
  label: "AmazonBedrockReasoningConfig"
  hidden: true
---

<a id="Vercel_AI_AmazonBedrock_AmazonBedrockReasoningConfig"></a>

Namespace: [Vercel.AI.AmazonBedrock](/api/Vercel.AI.AmazonBedrock/)


```csharp
public sealed class AmazonBedrockReasoningConfig
```


Reasoning settings. Maps to `reasoningConfig`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AmazonBedrock/AmazonBedrockLanguageModelChatOptions.cs#L83)

## Properties

<a id="Vercel_AI_AmazonBedrock_AmazonBedrockReasoningConfig_BudgetTokens_"></a>
<a id="Vercel_AI_AmazonBedrock_AmazonBedrockReasoningConfig_BudgetTokens"></a>

### BudgetTokens


```csharp
public int? BudgetTokens { get; set; }
```


Token budget of the reasoning.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AmazonBedrock/AmazonBedrockLanguageModelChatOptions.cs#L89)

<a id="Vercel_AI_AmazonBedrock_AmazonBedrockReasoningConfig_Display_"></a>
<a id="Vercel_AI_AmazonBedrock_AmazonBedrockReasoningConfig_Display"></a>

### Display


```csharp
public AmazonBedrockReasoningDisplay? Display { get; set; }
```


Whether reasoning is shown.

**Value:** `AmazonBedrockReasoningDisplay?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AmazonBedrock/AmazonBedrockLanguageModelChatOptions.cs#L95)

<a id="Vercel_AI_AmazonBedrock_AmazonBedrockReasoningConfig_MaxReasoningEffort_"></a>
<a id="Vercel_AI_AmazonBedrock_AmazonBedrockReasoningConfig_MaxReasoningEffort"></a>

### MaxReasoningEffort


```csharp
public AmazonBedrockReasoningEffort? MaxReasoningEffort { get; set; }
```


Highest reasoning effort.

**Value:** `AmazonBedrockReasoningEffort?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AmazonBedrock/AmazonBedrockLanguageModelChatOptions.cs#L92)

<a id="Vercel_AI_AmazonBedrock_AmazonBedrockReasoningConfig_Type_"></a>
<a id="Vercel_AI_AmazonBedrock_AmazonBedrockReasoningConfig_Type"></a>

### Type


```csharp
public AmazonBedrockReasoningType? Type { get; set; }
```


Reasoning mode.

**Value:** `AmazonBedrockReasoningType?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AmazonBedrock/AmazonBedrockLanguageModelChatOptions.cs#L86)
