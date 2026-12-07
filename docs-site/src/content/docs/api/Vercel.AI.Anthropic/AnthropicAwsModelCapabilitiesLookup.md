---
title: "AnthropicAwsModelCapabilitiesLookup"
description: "Public model capability lookup of Claude Platform on AWS. Upstream anthropicAwsModelCapabilities."
editUrl: false
prev: false
next: false
sidebar:
  label: "AnthropicAwsModelCapabilitiesLookup"
  hidden: true
---

<a id="Vercel_AI_Anthropic_AnthropicAwsModelCapabilitiesLookup"></a>

Namespace: [Vercel.AI.Anthropic](/api/Vercel.AI.Anthropic/)


```csharp
public static class AnthropicAwsModelCapabilitiesLookup
```


Public model capability lookup of Claude Platform on AWS. Upstream `anthropicAwsModelCapabilities`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicAwsModelCapabilitiesLookup.cs#L10)

## Methods

<a id="Vercel_AI_Anthropic_AnthropicAwsModelCapabilitiesLookup_Get_"></a>
<a id="Vercel_AI_Anthropic_AnthropicAwsModelCapabilitiesLookup_Get_System_String_"></a>

### Get(string)


```csharp
public static ModelCapabilitiesResult? Get(string modelId)
```


Looks up the Anthropic catalog used by Claude Platform on AWS. The result is that of
[Get(string)](/api/Vercel.AI.Anthropic/AnthropicModelCapabilitiesLookup/#Vercel_AI_Anthropic_AnthropicModelCapabilitiesLookup_Get_System_String_) with the provider `anthropic-aws`. Returns null for an
unlisted id.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [ModelCapabilitiesResult](/api/Vercel.AI.ProviderUtils/ModelCapabilitiesResult/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Anthropic/AnthropicAwsModelCapabilitiesLookup.cs#L17)
