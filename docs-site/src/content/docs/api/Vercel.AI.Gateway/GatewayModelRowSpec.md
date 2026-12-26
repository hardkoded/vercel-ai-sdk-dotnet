---
title: "GatewayModelRowSpec"
description: "Compact per-model catalog spec without the model type. Maps to GatewayModelRowSpec."
editUrl: false
prev: false
next: false
sidebar:
  label: "GatewayModelRowSpec"
  hidden: true
---

<a id="Vercel_AI_Gateway_GatewayModelRowSpec"></a>

Namespace: [Vercel.AI.Gateway](/api/Vercel.AI.Gateway/)


```csharp
public class GatewayModelRowSpec
```


Compact per-model catalog spec without the model type. Maps to `GatewayModelRowSpec`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Derived:** [GatewayModelSpec](/api/Vercel.AI.Gateway/GatewayModelSpec/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayModelCatalogTypes.cs#L146)

## Properties

<a id="Vercel_AI_Gateway_GatewayModelRowSpec_AutoCache_"></a>
<a id="Vercel_AI_Gateway_GatewayModelRowSpec_AutoCache"></a>

### AutoCache


```csharp
public AutoCacheKind? AutoCache { get; init; }
```


Auto-caching strategy when `gateway.caching: 'auto'` applies.

**Value:** `AutoCacheKind?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayModelCatalogTypes.cs#L170)

<a id="Vercel_AI_Gateway_GatewayModelRowSpec_AzureDeepSeek_"></a>
<a id="Vercel_AI_Gateway_GatewayModelRowSpec_AzureDeepSeek"></a>

### AzureDeepSeek


```csharp
public bool AzureDeepSeek { get; init; }
```


True when Azure serves this model via `azure.deepseek`.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayModelCatalogTypes.cs#L191)

<a id="Vercel_AI_Gateway_GatewayModelRowSpec_AzureMai_"></a>
<a id="Vercel_AI_Gateway_GatewayModelRowSpec_AzureMai"></a>

### AzureMai


```csharp
public bool AzureMai { get; init; }
```


True when Azure serves this model via Azure MAI APIs (image/speech/transcription).

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayModelCatalogTypes.cs#L194)

<a id="Vercel_AI_Gateway_GatewayModelRowSpec_AzureTypesafe_"></a>
<a id="Vercel_AI_Gateway_GatewayModelRowSpec_AzureTypesafe"></a>

### AzureTypesafe


```csharp
public bool AzureTypesafe { get; init; }
```


True when an Azure decision model reads the `typesafe` namespace.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayModelCatalogTypes.cs#L197)

<a id="Vercel_AI_Gateway_GatewayModelRowSpec_BedrockAnthropic_"></a>
<a id="Vercel_AI_Gateway_GatewayModelRowSpec_BedrockAnthropic"></a>

### BedrockAnthropic


```csharp
public bool BedrockAnthropic { get; init; }
```


True when Bedrock serves this model via Bedrock Anthropic (Claude).

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayModelCatalogTypes.cs#L179)

<a id="Vercel_AI_Gateway_GatewayModelRowSpec_BedrockMantle_"></a>
<a id="Vercel_AI_Gateway_GatewayModelRowSpec_BedrockMantle"></a>

### BedrockMantle


```csharp
public bool BedrockMantle { get; init; }
```


True when Bedrock serves this model via Mantle (OpenAI Responses) rather than Converse.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayModelCatalogTypes.cs#L176)

<a id="Vercel_AI_Gateway_GatewayModelRowSpec_Fast_"></a>
<a id="Vercel_AI_Gateway_GatewayModelRowSpec_Fast"></a>

### Fast


```csharp
public bool? Fast { get; init; }
```


Whether the model supports fast-mode routing.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayModelCatalogTypes.cs#L164)

<a id="Vercel_AI_Gateway_GatewayModelRowSpec_GeminiInteractions_"></a>
<a id="Vercel_AI_Gateway_GatewayModelRowSpec_GeminiInteractions"></a>

### GeminiInteractions


```csharp
public bool GeminiInteractions { get; init; }
```


True when the model is served through the Google Interactions API on v3/v4.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayModelCatalogTypes.cs#L173)

<a id="Vercel_AI_Gateway_GatewayModelRowSpec_OpenaiLive_"></a>
<a id="Vercel_AI_Gateway_GatewayModelRowSpec_OpenaiLive"></a>

### OpenaiLive


```csharp
public bool OpenaiLive { get; init; }
```


True when OpenAI serves this model via OpenAI Live WebSocket (`gpt-live-*`).

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayModelCatalogTypes.cs#L200)

<a id="Vercel_AI_Gateway_GatewayModelRowSpec_Overrides_"></a>
<a id="Vercel_AI_Gateway_GatewayModelRowSpec_Overrides"></a>

### Overrides


```csharp
public IReadOnlyDictionary<string, IReadOnlyDictionary<string, ModelCapability>>? Overrides { get; init; }
```


Model-specific per-namespace overrides from upstream provider catalogs and Gateway rules.

**Value:** [IReadOnlyDictionary&lt;string, IReadOnlyDictionary&lt;string, ModelCapability&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayModelCatalogTypes.cs#L203)

<a id="Vercel_AI_Gateway_GatewayModelRowSpec_Providers_"></a>
<a id="Vercel_AI_Gateway_GatewayModelRowSpec_Providers"></a>

### Providers


```csharp
public IReadOnlyList<string> Providers { get; init; }
```


Public upstream provider slugs serving this model in AI Gateway.

**Value:** [IReadOnlyList&lt;string&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayModelCatalogTypes.cs#L149)

<a id="Vercel_AI_Gateway_GatewayModelRowSpec_Reasoning_"></a>
<a id="Vercel_AI_Gateway_GatewayModelRowSpec_Reasoning"></a>

### Reasoning


```csharp
public bool? Reasoning { get; init; }
```


Whether the model supports reasoning in AI Gateway.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayModelCatalogTypes.cs#L161)

<a id="Vercel_AI_Gateway_GatewayModelRowSpec_Router_"></a>
<a id="Vercel_AI_Gateway_GatewayModelRowSpec_Router"></a>

### Router


```csharp
public bool Router { get; init; }
```


True for a router model, which picks a member model per request. The catalog advertises no provider options
for it.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayModelCatalogTypes.cs#L158)

<a id="Vercel_AI_Gateway_GatewayModelRowSpec_Tiers_"></a>
<a id="Vercel_AI_Gateway_GatewayModelRowSpec_Tiers"></a>

### Tiers


```csharp
public IReadOnlyDictionary<string, ServiceTierSupport>? Tiers { get; init; }
```


Configured priced service tiers by provider slug.

**Value:** [IReadOnlyDictionary&lt;string, ServiceTierSupport&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayModelCatalogTypes.cs#L167)

<a id="Vercel_AI_Gateway_GatewayModelRowSpec_Variant_"></a>
<a id="Vercel_AI_Gateway_GatewayModelRowSpec_Variant"></a>

### Variant


```csharp
public GatewayModelVariant? Variant { get; init; }
```


Synthesized variant suffix when applicable.

**Value:** `GatewayModelVariant?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayModelCatalogTypes.cs#L152)

<a id="Vercel_AI_Gateway_GatewayModelRowSpec_VertexAnthropic_"></a>
<a id="Vercel_AI_Gateway_GatewayModelRowSpec_VertexAnthropic"></a>

### VertexAnthropic


```csharp
public bool VertexAnthropic { get; init; }
```


True when Vertex serves this model via Vertex Anthropic (Claude).

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayModelCatalogTypes.cs#L182)

<a id="Vercel_AI_Gateway_GatewayModelRowSpec_VertexMaas_"></a>
<a id="Vercel_AI_Gateway_GatewayModelRowSpec_VertexMaas"></a>

### VertexMaas


```csharp
public bool VertexMaas { get; init; }
```


True when Vertex serves this model via Vertex MaaS (OpenAI-compatible).

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayModelCatalogTypes.cs#L185)

<a id="Vercel_AI_Gateway_GatewayModelRowSpec_VertexXai_"></a>
<a id="Vercel_AI_Gateway_GatewayModelRowSpec_VertexXai"></a>

### VertexXai


```csharp
public bool VertexXai { get; init; }
```


True when Vertex serves this model via Vertex xAI.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayModelCatalogTypes.cs#L188)
