---
title: "TakoContentItem"
description: "One content item: the Tako Search content shape (TakoResultContent) plus export fields. Card data also allows array columns, whose cells are arrays of object..."
editUrl: false
prev: false
next: false
sidebar:
  label: "TakoContentItem"
  hidden: true
---

<a id="Vercel_AI_Gateway_TakoContentItem"></a>

Namespace: [Vercel.AI.Gateway](/api/Vercel.AI.Gateway/)


```csharp
public sealed class TakoContentItem
```


One content item: the Tako Search content shape ([TakoResultContent](/api/Vercel.AI.Gateway/TakoResultContent/)) plus export fields. Card data also
allows `array` columns, whose cells are arrays of objects. Maps to `TakoContentItem`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayTakoContents.cs#L447)

## Properties

<a id="Vercel_AI_Gateway_TakoContentItem_AdditionalProperties_"></a>
<a id="Vercel_AI_Gateway_TakoContentItem_AdditionalProperties"></a>

### AdditionalProperties


```csharp
[JsonExtensionData]
public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }
```


Fields the schema does not declare.

**Value:** [IDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.idictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayTakoContents.cs#L534)

<a id="Vercel_AI_Gateway_TakoContentItem_CardData_"></a>
<a id="Vercel_AI_Gateway_TakoContentItem_CardData"></a>

### CardData


```csharp
[JsonPropertyName("card_data")]
public IDictionary<string, JsonElement>? CardData { get; set; }
```


Card data.

**Value:** [IDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.idictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayTakoContents.cs#L470)

<a id="Vercel_AI_Gateway_TakoContentItem_CardDataSchema_"></a>
<a id="Vercel_AI_Gateway_TakoContentItem_CardDataSchema"></a>

### CardDataSchema


```csharp
[JsonPropertyName("card_data_schema")]
public IDictionary<string, JsonElement>? CardDataSchema { get; set; }
```


Card data schema.

**Value:** [IDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.idictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayTakoContents.cs#L474)

<a id="Vercel_AI_Gateway_TakoContentItem_ContentFormat_"></a>
<a id="Vercel_AI_Gateway_TakoContentItem_ContentFormat"></a>

### ContentFormat


```csharp
[JsonPropertyName("content_format")]
public string? ContentFormat { get; set; }
```


`card_json`, `csv`, `json_compact` or `json_records`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayTakoContents.cs#L450)

<a id="Vercel_AI_Gateway_TakoContentItem_Cost_"></a>
<a id="Vercel_AI_Gateway_TakoContentItem_Cost"></a>

### Cost


```csharp
[JsonPropertyName("cost")]
public double? Cost { get; set; }
```


Cost. For a quote, a price rather than a charge.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayTakoContents.cs#L454)

<a id="Vercel_AI_Gateway_TakoContentItem_Data_"></a>
<a id="Vercel_AI_Gateway_TakoContentItem_Data"></a>

### Data


```csharp
[JsonPropertyName("data")]
public string? Data { get; set; }
```


Serialized data.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayTakoContents.cs#L458)

<a id="Vercel_AI_Gateway_TakoContentItem_Dataset_"></a>
<a id="Vercel_AI_Gateway_TakoContentItem_Dataset"></a>

### Dataset


```csharp
[JsonPropertyName("dataset")]
public TakoContentsDataset? Dataset { get; set; }
```


Inline dataset.

**Value:** [TakoContentsDataset](/api/Vercel.AI.Gateway/TakoContentsDataset/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayTakoContents.cs#L466)

<a id="Vercel_AI_Gateway_TakoContentItem_Delivery_"></a>
<a id="Vercel_AI_Gateway_TakoContentItem_Delivery"></a>

### Delivery


```csharp
[JsonPropertyName("delivery")]
public string? Delivery { get; set; }
```


How Tako answered: `inline`, `url` or `quote` (its cost is a price, not a charge). New values may be added.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayTakoContents.cs#L518)

<a id="Vercel_AI_Gateway_TakoContentItem_Description_"></a>
<a id="Vercel_AI_Gateway_TakoContentItem_Description"></a>

### Description


```csharp
[JsonPropertyName("description")]
public string? Description { get; set; }
```


Describes the whole card, not only the delivered rows. Null for a web page; may be null on a quote.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayTakoContents.cs#L522)

<a id="Vercel_AI_Gateway_TakoContentItem_ExpiresAt_"></a>
<a id="Vercel_AI_Gateway_TakoContentItem_ExpiresAt"></a>

### ExpiresAt


```csharp
[JsonPropertyName("expires_at")]
public string? ExpiresAt { get; set; }
```


Expiry of [Url](#Vercel_AI_Gateway_TakoContentItem_Url).

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayTakoContents.cs#L482)

<a id="Vercel_AI_Gateway_TakoContentItem_ExportPricing_"></a>
<a id="Vercel_AI_Gateway_TakoContentItem_ExportPricing"></a>

### ExportPricing


```csharp
[JsonPropertyName("export_pricing")]
public TakoExportPricing? ExportPricing { get; set; }
```


Export pricing.

**Value:** [TakoExportPricing](/api/Vercel.AI.Gateway/TakoExportPricing/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayTakoContents.cs#L506)

<a id="Vercel_AI_Gateway_TakoContentItem_Manifest_"></a>
<a id="Vercel_AI_Gateway_TakoContentItem_Manifest"></a>

### Manifest


```csharp
[JsonPropertyName("manifest")]
public IList<TakoContentsManifestColumn>? Manifest { get; set; }
```


Manifest. Premium columns carry `premium_class`.

**Value:** [IList&lt;TakoContentsManifestColumn&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ilist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayTakoContents.cs#L510)

<a id="Vercel_AI_Gateway_TakoContentItem_Offset_"></a>
<a id="Vercel_AI_Gateway_TakoContentItem_Offset"></a>

### Offset


```csharp
[JsonPropertyName("offset")]
public double? Offset { get; set; }
```


The request's offset, echoed on a card export.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayTakoContents.cs#L526)

<a id="Vercel_AI_Gateway_TakoContentItem_Premium_"></a>
<a id="Vercel_AI_Gateway_TakoContentItem_Premium"></a>

### Premium


```csharp
[JsonPropertyName("premium")]
public bool? Premium { get; set; }
```


True when premium cells are revealed.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayTakoContents.cs#L530)

<a id="Vercel_AI_Gateway_TakoContentItem_PremiumRows_"></a>
<a id="Vercel_AI_Gateway_TakoContentItem_PremiumRows"></a>

### PremiumRows


```csharp
[JsonPropertyName("premium_rows")]
public IDictionary<string, double>? PremiumRows { get; set; }
```


Distinct records per premium class among delivered rows.

**Value:** [IDictionary&lt;string, double&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.idictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayTakoContents.cs#L494)

<a id="Vercel_AI_Gateway_TakoContentItem_Records_"></a>
<a id="Vercel_AI_Gateway_TakoContentItem_Records"></a>

### Records


```csharp
[JsonPropertyName("records")]
public IList<IDictionary<string, TakoContentsCell>>? Records { get; set; }
```


Records. Cells of an `array` column are arrays of objects.

**Value:** [IList&lt;IDictionary&lt;string, TakoContentsCell&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ilist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayTakoContents.cs#L462)

<a id="Vercel_AI_Gateway_TakoContentItem_RedactedCells_"></a>
<a id="Vercel_AI_Gateway_TakoContentItem_RedactedCells"></a>

### RedactedCells


```csharp
[JsonPropertyName("redacted_cells")]
public IDictionary<string, IList<double>>? RedactedCells { get; set; }
```


Column header to the 0-based delivered-row positions whose premium value was withheld.

**Value:** [IDictionary&lt;string, IList&lt;double&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.idictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayTakoContents.cs#L498)

<a id="Vercel_AI_Gateway_TakoContentItem_SourceUrl_"></a>
<a id="Vercel_AI_Gateway_TakoContentItem_SourceUrl"></a>

### SourceUrl


```csharp
[JsonPropertyName("source_url")]
public string SourceUrl { get; set; }
```


The URL the call fetched.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayTakoContents.cs#L514)

<a id="Vercel_AI_Gateway_TakoContentItem_TotalMatching_"></a>
<a id="Vercel_AI_Gateway_TakoContentItem_TotalMatching"></a>

### TotalMatching


```csharp
[JsonPropertyName("total_matching")]
public double? TotalMatching { get; set; }
```


Full set size when the card lists only a capped slice of it.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayTakoContents.cs#L502)

<a id="Vercel_AI_Gateway_TakoContentItem_TotalRows_"></a>
<a id="Vercel_AI_Gateway_TakoContentItem_TotalRows"></a>

### TotalRows


```csharp
[JsonPropertyName("total_rows")]
public double? TotalRows { get; set; }
```


Total rows.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayTakoContents.cs#L486)

<a id="Vercel_AI_Gateway_TakoContentItem_Truncated_"></a>
<a id="Vercel_AI_Gateway_TakoContentItem_Truncated"></a>

### Truncated


```csharp
[JsonPropertyName("truncated")]
public bool? Truncated { get; set; }
```


Whether the rows were truncated.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayTakoContents.cs#L490)

<a id="Vercel_AI_Gateway_TakoContentItem_Url_"></a>
<a id="Vercel_AI_Gateway_TakoContentItem_Url"></a>

### Url


```csharp
[JsonPropertyName("url")]
public string? Url { get; set; }
```


Signed download link of a `url` delivery.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayTakoContents.cs#L478)
