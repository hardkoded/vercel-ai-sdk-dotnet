---
title: "GoogleSpreadsheetMetadata"
description: "Sheet selection for spreadsheet file parts. Maps to spreadsheetMetadata."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleSpreadsheetMetadata"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleSpreadsheetMetadata"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public sealed class GoogleSpreadsheetMetadata
```


Sheet selection for spreadsheet file parts. Maps to `spreadsheetMetadata`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleFilePartOptions.cs#L105)

## Properties

<a id="Vercel_AI_Google_GoogleSpreadsheetMetadata_ContentLayers_"></a>
<a id="Vercel_AI_Google_GoogleSpreadsheetMetadata_ContentLayers"></a>

### ContentLayers


```csharp
[JsonPropertyName("contentLayers")]
[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
[JsonConverter(typeof(GoogleUpperSnakeListConverter<GoogleSpreadsheetContentLayer>))]
public IReadOnlyList<GoogleSpreadsheetContentLayer>? ContentLayers { get; set; }
```


The layers to include.

**Value:** [IReadOnlyList&lt;GoogleSpreadsheetContentLayer&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleFilePartOptions.cs#L118)

<a id="Vercel_AI_Google_GoogleSpreadsheetMetadata_SheetIndex_"></a>
<a id="Vercel_AI_Google_GoogleSpreadsheetMetadata_SheetIndex"></a>

### SheetIndex


```csharp
[JsonPropertyName("sheetIndex")]
[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
public int? SheetIndex { get; set; }
```


1-based sheet number, in workbook order.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleFilePartOptions.cs#L108)

<a id="Vercel_AI_Google_GoogleSpreadsheetMetadata_VisibleCells_"></a>
<a id="Vercel_AI_Google_GoogleSpreadsheetMetadata_VisibleCells"></a>

### VisibleCells


```csharp
[JsonPropertyName("visibleCells")]
[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
public string? VisibleCells { get; set; }
```


An A1 cell or range, such as `B5` or `A1:C5`, including `VISUAL` cropping.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleFilePartOptions.cs#L113)
