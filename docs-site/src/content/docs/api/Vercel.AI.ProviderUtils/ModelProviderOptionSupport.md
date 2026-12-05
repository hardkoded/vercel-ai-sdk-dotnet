---
title: "ModelProviderOptionSupport"
description: "A provider option with its description and the support of one model. Upstream ProviderOptionDefinition & { support: ModelCapability }."
editUrl: false
prev: false
next: false
sidebar:
  label: "ModelProviderOptionSupport"
  hidden: true
---

<a id="Vercel_AI_ProviderUtils_ModelProviderOptionSupport"></a>

Namespace: [Vercel.AI.ProviderUtils](/api/Vercel.AI.ProviderUtils/)


```csharp
public sealed class ModelProviderOptionSupport
```


A provider option with its description and the support of one model. Upstream
`ProviderOptionDefinition & { support: ModelCapability }`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/GetModelCapabilities.cs#L11)

## Constructors

<a id="Vercel_AI_ProviderUtils_ModelProviderOptionSupport__ctor_"></a>
<a id="Vercel_AI_ProviderUtils_ModelProviderOptionSupport__ctor_System_String_Vercel_AI_ModelCapability_"></a>

### ModelProviderOptionSupport(string, ModelCapability)


```csharp
public ModelProviderOptionSupport(string description, ModelCapability support)
```


Creates the option.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `description` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `support` | [ModelCapability](/api/Vercel.AI/ModelCapability/) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/GetModelCapabilities.cs#L14)

## Properties

<a id="Vercel_AI_ProviderUtils_ModelProviderOptionSupport_Description_"></a>
<a id="Vercel_AI_ProviderUtils_ModelProviderOptionSupport_Description"></a>

### Description


```csharp
public string Description { get; }
```


What the option does.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/GetModelCapabilities.cs#L21)

<a id="Vercel_AI_ProviderUtils_ModelProviderOptionSupport_Support_"></a>
<a id="Vercel_AI_ProviderUtils_ModelProviderOptionSupport_Support"></a>

### Support


```csharp
public ModelCapability Support { get; }
```


Whether the model supports the option.

**Value:** [ModelCapability](/api/Vercel.AI/ModelCapability/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/GetModelCapabilities.cs#L24)
