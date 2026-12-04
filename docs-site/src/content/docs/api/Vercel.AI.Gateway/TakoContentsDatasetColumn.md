---
title: "TakoContentsDatasetColumn"
description: "A column of a TakoContentsDataset. Type is a string because Tako may add types (array, boolean, date, datetime, number, string)."
editUrl: false
prev: false
next: false
sidebar:
  label: "TakoContentsDatasetColumn"
  hidden: true
---

<a id="Vercel_AI_Gateway_TakoContentsDatasetColumn"></a>

Namespace: [Vercel.AI.Gateway](/api/Vercel.AI.Gateway/)


```csharp
public sealed class TakoContentsDatasetColumn
```


A column of a [TakoContentsDataset](/api/Vercel.AI.Gateway/TakoContentsDataset/). `Type` is a string because Tako may add types (`array`, `boolean`, `date`, `datetime`, `number`, `string`).

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayTakoContents.cs#L347)

## Properties

<a id="Vercel_AI_Gateway_TakoContentsDatasetColumn_Name_"></a>
<a id="Vercel_AI_Gateway_TakoContentsDatasetColumn_Name"></a>

### Name


```csharp
[JsonPropertyName("name")]
public string Name { get; set; }
```


Column name.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayTakoContents.cs#L350)

<a id="Vercel_AI_Gateway_TakoContentsDatasetColumn_Type_"></a>
<a id="Vercel_AI_Gateway_TakoContentsDatasetColumn_Type"></a>

### Type


```csharp
[JsonPropertyName("type")]
public string Type { get; set; }
```


Column type.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayTakoContents.cs#L354)

<a id="Vercel_AI_Gateway_TakoContentsDatasetColumn_Unit_"></a>
<a id="Vercel_AI_Gateway_TakoContentsDatasetColumn_Unit"></a>

### Unit


```csharp
[JsonPropertyName("unit")]
public string? Unit { get; set; }
```


Unit of the values.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayTakoContents.cs#L358)
