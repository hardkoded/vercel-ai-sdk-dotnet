---
title: "ModelEndpointCapabilities"
description: "Metadata of one endpoint of a model. Upstream ModelCapabilitiesResult['endpoints'][endpoint]."
editUrl: false
prev: false
next: false
sidebar:
  label: "ModelEndpointCapabilities"
  hidden: true
---

<a id="Vercel_AI_ProviderUtils_ModelEndpointCapabilities"></a>

Namespace: [Vercel.AI.ProviderUtils](/api/Vercel.AI.ProviderUtils/)


```csharp
public sealed class ModelEndpointCapabilities
```


Metadata of one endpoint of a model. Upstream `ModelCapabilitiesResult['endpoints'][endpoint]`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/GetModelCapabilities.cs#L30)

## Constructors

<a id="Vercel_AI_ProviderUtils_ModelEndpointCapabilities__ctor_"></a>
<a id="Vercel_AI_ProviderUtils_ModelEndpointCapabilities__ctor_System_String_Vercel_AI_ModelCapabilities_System_Collections_Generic_IReadOnlyDictionary_System_String_Vercel_AI_ProviderUtils_ModelProviderOptionSupport__"></a>

### `ModelEndpointCapabilities(string, ModelCapabilities, IReadOnlyDictionary<string, ModelProviderOptionSupport>?)`


```csharp
public ModelEndpointCapabilities(string operation, ModelCapabilities capabilities, IReadOnlyDictionary<string, ModelProviderOptionSupport>? providerOptions = null)
```


Creates the endpoint metadata.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `operation` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `capabilities` | [ModelCapabilities](/api/Vercel.AI/ModelCapabilities/) |  |
| `providerOptions` | [IReadOnlyDictionary&lt;string, ModelProviderOptionSupport&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/GetModelCapabilities.cs#L33)

## Properties

<a id="Vercel_AI_ProviderUtils_ModelEndpointCapabilities_Capabilities_"></a>
<a id="Vercel_AI_ProviderUtils_ModelEndpointCapabilities_Capabilities"></a>

### Capabilities


```csharp
public ModelCapabilities Capabilities { get; }
```


Capabilities of the model for the operation. Only the section named by [Operation](#Vercel_AI_ProviderUtils_ModelEndpointCapabilities_Operation) is set.

**Value:** [ModelCapabilities](/api/Vercel.AI/ModelCapabilities/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/GetModelCapabilities.cs#L50)

<a id="Vercel_AI_ProviderUtils_ModelEndpointCapabilities_Operation_"></a>
<a id="Vercel_AI_ProviderUtils_ModelEndpointCapabilities_Operation"></a>

### Operation


```csharp
public string Operation { get; }
```


The operation the endpoint serves: `language`, `image`, `video`, and so on.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/GetModelCapabilities.cs#L45)

<a id="Vercel_AI_ProviderUtils_ModelEndpointCapabilities_ProviderOptions_"></a>
<a id="Vercel_AI_ProviderUtils_ModelEndpointCapabilities_ProviderOptions"></a>

### ProviderOptions


```csharp
public IReadOnlyDictionary<string, ModelProviderOptionSupport>? ProviderOptions { get; }
```


Provider options with their description and support. Null when the provider declares no options for the
operation.

**Value:** [IReadOnlyDictionary&lt;string, ModelProviderOptionSupport&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/GetModelCapabilities.cs#L56)
