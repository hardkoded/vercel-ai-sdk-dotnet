---
title: "GatewayModelFallback"
description: "A models fallback: a model ID, or a model with a When condition on the primary model's answers. Maps to GatewayModelFallback."
editUrl: false
prev: false
next: false
sidebar:
  label: "GatewayModelFallback"
  hidden: true
---

<a id="Vercel_AI_Gateway_GatewayModelFallback"></a>

Namespace: [Vercel.AI.Gateway](/api/Vercel.AI.Gateway/)


```csharp
public sealed class GatewayModelFallback
```


A `models` fallback: a model ID, or a model with a [When](#Vercel_AI_Gateway_GatewayModelFallback_When) condition on the primary model's answers.
Maps to `GatewayModelFallback`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayProviderOptions.cs#L269)

## Properties

<a id="Vercel_AI_Gateway_GatewayModelFallback_Model_"></a>
<a id="Vercel_AI_Gateway_GatewayModelFallback_Model"></a>

### Model


```csharp
public string Model { get; set; }
```


The fallback model ID.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayProviderOptions.cs#L272)

<a id="Vercel_AI_Gateway_GatewayModelFallback_When_"></a>
<a id="Vercel_AI_Gateway_GatewayModelFallback_When"></a>

### When


```csharp
public DecisionFallbackCondition? When { get; set; }
```


When set, the decision reruns on [Model](#Vercel_AI_Gateway_GatewayModelFallback_Model) when the condition matches the primary answers.

**Value:** [DecisionFallbackCondition](/api/Vercel.AI.Gateway/DecisionFallbackCondition/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayProviderOptions.cs#L275)

## Operators

<a id="Vercel_AI_Gateway_GatewayModelFallback_op_Implicit_"></a>
<a id="Vercel_AI_Gateway_GatewayModelFallback_op_Implicit_System_String__Vercel_AI_Gateway_GatewayModelFallback"></a>

### implicit operator GatewayModelFallback(string)


```csharp
public static implicit operator GatewayModelFallback(string model)
```


A fallback that is only a model ID.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `model` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [GatewayModelFallback](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayProviderOptions.cs#L278)
