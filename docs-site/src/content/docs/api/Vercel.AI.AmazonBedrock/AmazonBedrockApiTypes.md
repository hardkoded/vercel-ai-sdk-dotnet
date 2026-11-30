---
title: "AmazonBedrockApiTypes"
description: "Port of amazon-bedrock-api-types.ts."
editUrl: false
prev: false
next: false
sidebar:
  label: "AmazonBedrockApiTypes"
  hidden: true
---

<a id="Vercel_AI_AmazonBedrock_AmazonBedrockApiTypes"></a>

Namespace: [Vercel.AI.AmazonBedrock](/api/Vercel.AI.AmazonBedrock/)


```csharp
public static class AmazonBedrockApiTypes
```


Port of `amazon-bedrock-api-types.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AmazonBedrock/AmazonBedrockApiTypes.cs#L10)

## Methods

<a id="Vercel_AI_AmazonBedrock_AmazonBedrockApiTypes_CreateAmazonBedrockCachePoint_"></a>
<a id="Vercel_AI_AmazonBedrock_AmazonBedrockApiTypes_CreateAmazonBedrockCachePoint_System_String_"></a>

### CreateAmazonBedrockCachePoint(string?)


```csharp
public static JsonObject CreateAmazonBedrockCachePoint(string? ttl = null)
```


Creates a cache point block with an optional TTL.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `ttl` | [string](https://learn.microsoft.com/dotnet/api/system.string) | Cache TTL, `5m` or `1h`. When null, Bedrock uses its default 5-minute TTL. |

**Returns:** [JsonObject](https://learn.microsoft.com/dotnet/api/system.text.json.nodes.jsonobject)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AmazonBedrock/AmazonBedrockApiTypes.cs#L16)
