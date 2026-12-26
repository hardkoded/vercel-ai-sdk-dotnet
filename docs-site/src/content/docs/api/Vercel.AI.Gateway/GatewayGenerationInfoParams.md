---
title: "GatewayGenerationInfoParams"
description: "Parameters for GetGenerationInfoAsync(GatewayGenerationInfoParams, CancellationToken)."
editUrl: false
prev: false
next: false
sidebar:
  label: "GatewayGenerationInfoParams"
  hidden: true
---

<a id="Vercel_AI_Gateway_GatewayGenerationInfoParams"></a>

Namespace: [Vercel.AI.Gateway](/api/Vercel.AI.Gateway/)


```csharp
public sealed class GatewayGenerationInfoParams
```


Parameters for [GetGenerationInfoAsync(GatewayGenerationInfoParams, CancellationToken)](/api/Vercel.AI.Gateway/GatewayGenerationInfoFetcher/#Vercel_AI_Gateway_GatewayGenerationInfoFetcher_GetGenerationInfoAsync_Vercel_AI_Gateway_GatewayGenerationInfoParams_System_Threading_CancellationToken_).

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayGenerationInfo.cs#L36)

## Properties

<a id="Vercel_AI_Gateway_GatewayGenerationInfoParams_Id_"></a>
<a id="Vercel_AI_Gateway_GatewayGenerationInfoParams_Id"></a>

### Id


```csharp
public string Id { get; set; }
```


Gets or sets the generation ID to look up (format: `gen_<ulid>`).

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayGenerationInfo.cs#L39)
