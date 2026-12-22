---
title: "AmazonBedrockServiceTier"
description: "Service tier of a request. Maps to the serviceTier enum."
editUrl: false
prev: false
next: false
sidebar:
  label: "AmazonBedrockServiceTier"
  hidden: true
---

<a id="Vercel_AI_AmazonBedrock_AmazonBedrockServiceTier"></a>

Namespace: [Vercel.AI.AmazonBedrock](/api/Vercel.AI.AmazonBedrock/)


```csharp
public enum AmazonBedrockServiceTier
```


Service tier of a request. Maps to the `serviceTier` enum.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AmazonBedrock/AmazonBedrockLanguageModelChatOptions.cs#L67)

## Fields

<a id="Vercel_AI_AmazonBedrock_AmazonBedrockServiceTier_Default"></a>

### Default


```csharp
Default = 2
```


`default`: standard on-demand tier.

**Value:** [AmazonBedrockServiceTier](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AmazonBedrock/AmazonBedrockLanguageModelChatOptions.cs#L76)

<a id="Vercel_AI_AmazonBedrock_AmazonBedrockServiceTier_Flex"></a>

### Flex


```csharp
Flex = 3
```


`flex`: lower cost for flexible latency workloads.

**Value:** [AmazonBedrockServiceTier](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AmazonBedrock/AmazonBedrockLanguageModelChatOptions.cs#L79)

<a id="Vercel_AI_AmazonBedrock_AmazonBedrockServiceTier_Priority"></a>

### Priority


```csharp
Priority = 1
```


`priority`: low latency when capacity is available.

**Value:** [AmazonBedrockServiceTier](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AmazonBedrock/AmazonBedrockLanguageModelChatOptions.cs#L73)

<a id="Vercel_AI_AmazonBedrock_AmazonBedrockServiceTier_Reserved"></a>

### Reserved


```csharp
Reserved = 0
```


`reserved`: provisioned throughput capacity.

**Value:** [AmazonBedrockServiceTier](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AmazonBedrock/AmazonBedrockLanguageModelChatOptions.cs#L70)
