---
title: "ModelCapabilitiesResult"
description: "Public metadata of a catalog model, grouped by endpoint. Upstream ModelCapabilitiesResult."
editUrl: false
prev: false
next: false
sidebar:
  label: "ModelCapabilitiesResult"
  hidden: true
---

<a id="Vercel_AI_ProviderUtils_ModelCapabilitiesResult"></a>

Namespace: [Vercel.AI.ProviderUtils](/api/Vercel.AI.ProviderUtils/)


```csharp
public class ModelCapabilitiesResult
```


Public metadata of a catalog model, grouped by endpoint. Upstream `ModelCapabilitiesResult`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

**Derived:** [ElevenLabsModelCapabilitiesResult](/api/Vercel.AI.ElevenLabs/ElevenLabsModelCapabilitiesResult/), [MistralModelCapabilitiesResult](/api/Vercel.AI.Mistral/MistralModelCapabilitiesResult/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/GetModelCapabilities.cs#L60)

## Constructors

<a id="Vercel_AI_ProviderUtils_ModelCapabilitiesResult__ctor_"></a>
<a id="Vercel_AI_ProviderUtils_ModelCapabilitiesResult__ctor_System_String_System_String_System_Collections_Generic_IReadOnlyDictionary_System_String_Vercel_AI_ProviderUtils_ModelEndpointCapabilities__"></a>

### `ModelCapabilitiesResult(string, string, IReadOnlyDictionary<string, ModelEndpointCapabilities>)`


```csharp
public ModelCapabilitiesResult(string provider, string modelId, IReadOnlyDictionary<string, ModelEndpointCapabilities> endpoints)
```


Creates the result.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `provider` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `modelId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `endpoints` | [IReadOnlyDictionary&lt;string, ModelEndpointCapabilities&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/GetModelCapabilities.cs#L63)

## Properties

<a id="Vercel_AI_ProviderUtils_ModelCapabilitiesResult_Endpoints_"></a>
<a id="Vercel_AI_ProviderUtils_ModelCapabilitiesResult_Endpoints"></a>

### Endpoints


```csharp
public IReadOnlyDictionary<string, ModelEndpointCapabilities> Endpoints { get; }
```


Endpoint metadata keyed by endpoint name.

**Value:** [IReadOnlyDictionary&lt;string, ModelEndpointCapabilities&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/GetModelCapabilities.cs#L81)

<a id="Vercel_AI_ProviderUtils_ModelCapabilitiesResult_ModelId_"></a>
<a id="Vercel_AI_ProviderUtils_ModelCapabilitiesResult_ModelId"></a>

### ModelId


```csharp
public string ModelId { get; }
```


The model id that was looked up.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/GetModelCapabilities.cs#L78)

<a id="Vercel_AI_ProviderUtils_ModelCapabilitiesResult_Provider_"></a>
<a id="Vercel_AI_ProviderUtils_ModelCapabilitiesResult_Provider"></a>

### Provider


```csharp
public string Provider { get; }
```


Provider id, such as `groq`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/GetModelCapabilities.cs#L75)
