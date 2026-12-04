---
title: "TakoContentsDataset"
description: "Inline dataset of a Tako Contents item. Columns of type array hold arrays of objects. Maps to TakoContentItem['dataset']."
editUrl: false
prev: false
next: false
sidebar:
  label: "TakoContentsDataset"
  hidden: true
---

<a id="Vercel_AI_Gateway_TakoContentsDataset"></a>

Namespace: [Vercel.AI.Gateway](/api/Vercel.AI.Gateway/)


```csharp
public sealed class TakoContentsDataset
```


Inline dataset of a Tako Contents item. Columns of type `array` hold arrays of objects. Maps to `TakoContentItem['dataset']`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayTakoContents.cs#L375)

## Properties

<a id="Vercel_AI_Gateway_TakoContentsDataset_AdditionalProperties_"></a>
<a id="Vercel_AI_Gateway_TakoContentsDataset_AdditionalProperties"></a>

### AdditionalProperties


```csharp
[JsonExtensionData]
public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }
```


Fields the schema does not declare.

**Value:** [IDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.idictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayTakoContents.cs#L406)

<a id="Vercel_AI_Gateway_TakoContentsDataset_Columns_"></a>
<a id="Vercel_AI_Gateway_TakoContentsDataset_Columns"></a>

### Columns


```csharp
[JsonPropertyName("columns")]
public IList<TakoContentsDatasetColumn> Columns { get; set; }
```


Columns.

**Value:** [IList&lt;TakoContentsDatasetColumn&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ilist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayTakoContents.cs#L378)

<a id="Vercel_AI_Gateway_TakoContentsDataset_Provenance_"></a>
<a id="Vercel_AI_Gateway_TakoContentsDataset_Provenance"></a>

### Provenance


```csharp
[JsonPropertyName("provenance")]
public string? Provenance { get; set; }
```


Provenance: `query` or `web_extraction`, and any other string.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayTakoContents.cs#L402)

<a id="Vercel_AI_Gateway_TakoContentsDataset_Ref_"></a>
<a id="Vercel_AI_Gateway_TakoContentsDataset_Ref"></a>

### Ref


```csharp
[JsonPropertyName("ref")]
public string Ref { get; set; }
```


Dataset reference.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayTakoContents.cs#L394)

<a id="Vercel_AI_Gateway_TakoContentsDataset_Rows_"></a>
<a id="Vercel_AI_Gateway_TakoContentsDataset_Rows"></a>

### Rows


```csharp
[JsonPropertyName("rows")]
public IList<IList<TakoContentsCell>> Rows { get; set; }
```


Rows.

**Value:** [IList&lt;IList&lt;TakoContentsCell&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ilist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayTakoContents.cs#L382)

<a id="Vercel_AI_Gateway_TakoContentsDataset_Sources_"></a>
<a id="Vercel_AI_Gateway_TakoContentsDataset_Sources"></a>

### Sources


```csharp
[JsonPropertyName("sources")]
public IList<TakoContentsDatasetSource> Sources { get; set; }
```


Sources.

**Value:** [IList&lt;TakoContentsDatasetSource&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ilist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayTakoContents.cs#L398)

<a id="Vercel_AI_Gateway_TakoContentsDataset_TotalRows_"></a>
<a id="Vercel_AI_Gateway_TakoContentsDataset_TotalRows"></a>

### TotalRows


```csharp
[JsonPropertyName("total_rows")]
public double TotalRows { get; set; }
```


Total rows.

**Value:** [double](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayTakoContents.cs#L386)

<a id="Vercel_AI_Gateway_TakoContentsDataset_Truncated_"></a>
<a id="Vercel_AI_Gateway_TakoContentsDataset_Truncated"></a>

### Truncated


```csharp
[JsonPropertyName("truncated")]
public bool Truncated { get; set; }
```


Whether the rows were truncated.

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayTakoContents.cs#L390)
