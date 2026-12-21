---
title: "OpenAIServiceTier"
description: "Service tier of a request. Maps to the serviceTier enum."
editUrl: false
prev: false
next: false
sidebar:
  label: "OpenAIServiceTier"
  hidden: true
---

<a id="Vercel_AI_OpenAI_OpenAIServiceTier"></a>

Namespace: [Vercel.AI.OpenAI](/api/Vercel.AI.OpenAI/)


```csharp
public enum OpenAIServiceTier
```


Service tier of a request. Maps to the `serviceTier` enum.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAILanguageModelOptions.cs#L43)

## Fields

<a id="Vercel_AI_OpenAI_OpenAIServiceTier_Auto"></a>

### Auto


```csharp
Auto = 0
```


`auto`, the default.

**Value:** [OpenAIServiceTier](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAILanguageModelOptions.cs#L46)

<a id="Vercel_AI_OpenAI_OpenAIServiceTier_Default"></a>

### Default


```csharp
Default = 5
```


`default`: standard pricing and performance for the model.

**Value:** [OpenAIServiceTier](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAILanguageModelOptions.cs#L61)

<a id="Vercel_AI_OpenAI_OpenAIServiceTier_Fast"></a>

### Fast


```csharp
Fast = 3
```


`fast`: OpenAI's newer name for `priority`.

**Value:** [OpenAIServiceTier](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAILanguageModelOptions.cs#L55)

<a id="Vercel_AI_OpenAI_OpenAIServiceTier_Flex"></a>

### Flex


```csharp
Flex = 1
```


`flex`: 50% cheaper processing at the cost of increased latency.

**Value:** [OpenAIServiceTier](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAILanguageModelOptions.cs#L49)

<a id="Vercel_AI_OpenAI_OpenAIServiceTier_Priority"></a>

### Priority


```csharp
Priority = 2
```


`priority`: faster processing for Enterprise customers.

**Value:** [OpenAIServiceTier](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAILanguageModelOptions.cs#L52)

<a id="Vercel_AI_OpenAI_OpenAIServiceTier_Ultrafast"></a>

### Ultrafast


```csharp
Ultrafast = 4
```


`ultrafast`: access-controlled Ultrafast processing.

**Value:** [OpenAIServiceTier](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/OpenAI/OpenAILanguageModelOptions.cs#L58)
