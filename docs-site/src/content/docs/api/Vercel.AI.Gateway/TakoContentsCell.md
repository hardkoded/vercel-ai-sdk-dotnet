---
title: "TakoContentsCell"
description: "A card data cell: a boolean, number, string, null, or an array of objects. Maps to TakoContentsCell."
editUrl: false
prev: false
next: false
sidebar:
  label: "TakoContentsCell"
  hidden: true
---

<a id="Vercel_AI_Gateway_TakoContentsCell"></a>

Namespace: [Vercel.AI.Gateway](/api/Vercel.AI.Gateway/)


```csharp
[JsonConverter(typeof(TakoContentsCellConverter))]
public readonly struct TakoContentsCell
```


A card data cell: a boolean, number, string, null, or an array of objects. Maps to `TakoContentsCell`.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayTakoContents.cs#L252)

## Properties

<a id="Vercel_AI_Gateway_TakoContentsCell_Array_"></a>
<a id="Vercel_AI_Gateway_TakoContentsCell_Array"></a>

### Array


```csharp
public IList<IDictionary<string, JsonElement>>? Array { get; }
```


The value when the cell is an array of objects (a column of type `array`).

**Value:** [IList&lt;IDictionary&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ilist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayTakoContents.cs#L278)

<a id="Vercel_AI_Gateway_TakoContentsCell_Boolean_"></a>
<a id="Vercel_AI_Gateway_TakoContentsCell_Boolean"></a>

### Boolean


```csharp
public bool? Boolean { get; }
```


The value when the cell is a boolean.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayTakoContents.cs#L269)

<a id="Vercel_AI_Gateway_TakoContentsCell_IsNull_"></a>
<a id="Vercel_AI_Gateway_TakoContentsCell_IsNull"></a>

### IsNull


```csharp
public bool IsNull { get; }
```


True when the cell is null.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayTakoContents.cs#L281)

<a id="Vercel_AI_Gateway_TakoContentsCell_Number_"></a>
<a id="Vercel_AI_Gateway_TakoContentsCell_Number"></a>

### Number


```csharp
public double? Number { get; }
```


The value when the cell is a number.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayTakoContents.cs#L272)

<a id="Vercel_AI_Gateway_TakoContentsCell_String_"></a>
<a id="Vercel_AI_Gateway_TakoContentsCell_String"></a>

### String


```csharp
public string? String { get; }
```


The value when the cell is a string.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayTakoContents.cs#L275)
