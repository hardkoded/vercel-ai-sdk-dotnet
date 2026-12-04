---
title: "TakoContentsManifestColumn"
description: "A column of the manifest of a Tako Contents item. Maps to TakoContentItem['manifest']."
editUrl: false
prev: false
next: false
sidebar:
  label: "TakoContentsManifestColumn"
  hidden: true
---

<a id="Vercel_AI_Gateway_TakoContentsManifestColumn"></a>

Namespace: [Vercel.AI.Gateway](/api/Vercel.AI.Gateway/)


```csharp
public sealed class TakoContentsManifestColumn
```


A column of the manifest of a Tako Contents item. Maps to `TakoContentItem['manifest']`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayTakoContents.cs#L411)

## Properties

<a id="Vercel_AI_Gateway_TakoContentsManifestColumn_AdditionalProperties_"></a>
<a id="Vercel_AI_Gateway_TakoContentsManifestColumn_AdditionalProperties"></a>

### AdditionalProperties


```csharp
[JsonExtensionData]
public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }
```


Fields the schema does not declare.

**Value:** [IDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.idictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayTakoContents.cs#L438)

<a id="Vercel_AI_Gateway_TakoContentsManifestColumn_Dtype_"></a>
<a id="Vercel_AI_Gateway_TakoContentsManifestColumn_Dtype"></a>

### Dtype


```csharp
[JsonPropertyName("dtype")]
public string? Dtype { get; set; }
```


Data type. Tako may add types, so any string is accepted.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayTakoContents.cs#L414)

<a id="Vercel_AI_Gateway_TakoContentsManifestColumn_Entity_"></a>
<a id="Vercel_AI_Gateway_TakoContentsManifestColumn_Entity"></a>

### Entity


```csharp
[JsonPropertyName("entity")]
public string? Entity { get; set; }
```


Entity.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayTakoContents.cs#L418)

<a id="Vercel_AI_Gateway_TakoContentsManifestColumn_Metric_"></a>
<a id="Vercel_AI_Gateway_TakoContentsManifestColumn_Metric"></a>

### Metric


```csharp
[JsonPropertyName("metric")]
public string? Metric { get; set; }
```


Metric.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayTakoContents.cs#L422)

<a id="Vercel_AI_Gateway_TakoContentsManifestColumn_Name_"></a>
<a id="Vercel_AI_Gateway_TakoContentsManifestColumn_Name"></a>

### Name


```csharp
[JsonPropertyName("name")]
public string? Name { get; set; }
```


Name.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayTakoContents.cs#L426)

<a id="Vercel_AI_Gateway_TakoContentsManifestColumn_PremiumClass_"></a>
<a id="Vercel_AI_Gateway_TakoContentsManifestColumn_PremiumClass"></a>

### PremiumClass


```csharp
[JsonPropertyName("premium_class")]
public string? PremiumClass { get; set; }
```


Set on a premium column, such as `company_record` or `person_contact`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayTakoContents.cs#L434)

<a id="Vercel_AI_Gateway_TakoContentsManifestColumn_Unit_"></a>
<a id="Vercel_AI_Gateway_TakoContentsManifestColumn_Unit"></a>

### Unit


```csharp
[JsonPropertyName("unit")]
public string? Unit { get; set; }
```


Unit.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayTakoContents.cs#L430)
