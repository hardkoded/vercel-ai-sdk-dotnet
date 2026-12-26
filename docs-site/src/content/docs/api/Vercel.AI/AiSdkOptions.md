---
title: "AiSdkOptions"
description: "Options for AddAiSdk(IServiceCollection, Action<AiSdkOptions>)."
editUrl: false
prev: false
next: false
sidebar:
  label: "AiSdkOptions"
  hidden: true
---

<a id="Vercel_AI_AiSdkOptions"></a>

Namespace: [Vercel.AI](/api/Vercel.AI/)


```csharp
public sealed class AiSdkOptions
```


Options for [AddAiSdk(IServiceCollection, Action&lt;AiSdkOptions&gt;)](/api/Vercel.AI/AiSdkServiceCollectionExtensions/#Vercel_AI_AiSdkServiceCollectionExtensions_AddAiSdk_Microsoft_Extensions_DependencyInjection_IServiceCollection_System_Action_Vercel_AI_AiSdkOptions__).

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AiClient.cs#L1278)

## Properties

<a id="Vercel_AI_AiSdkOptions_GatewayApiKey_"></a>
<a id="Vercel_AI_AiSdkOptions_GatewayApiKey"></a>

### GatewayApiKey


```csharp
public string? GatewayApiKey { get; set; }
```


Gateway API key. Falls back to `AI_GATEWAY_API_KEY`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AiClient.cs#L1281)

<a id="Vercel_AI_AiSdkOptions_GatewayBaseUrl_"></a>
<a id="Vercel_AI_AiSdkOptions_GatewayBaseUrl"></a>

### GatewayBaseUrl


```csharp
public string? GatewayBaseUrl { get; set; }
```


Gateway base URL.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/AiClient.cs#L1284)
