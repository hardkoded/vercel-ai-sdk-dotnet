---
title: "GoogleInteractionsSpreadsheetOptions"
description: "Sheet selection of a spreadsheet. Maps to spreadsheetOptions of the static processing object."
editUrl: false
prev: false
next: false
sidebar:
  label: "GoogleInteractionsSpreadsheetOptions"
  hidden: true
---

<a id="Vercel_AI_Google_GoogleInteractionsSpreadsheetOptions"></a>

Namespace: [Vercel.AI.Google](/api/Vercel.AI.Google/)


```csharp
public sealed class GoogleInteractionsSpreadsheetOptions
```


Sheet selection of a spreadsheet. Maps to `spreadsheetOptions` of the static processing object.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractionsFileOptions.cs#L98)

## Properties

<a id="Vercel_AI_Google_GoogleInteractionsSpreadsheetOptions_ContentLayers_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsSpreadsheetOptions_ContentLayers"></a>

### ContentLayers


```csharp
public IReadOnlyList<GoogleInteractionsSpreadsheetLayer>? ContentLayers { get; set; }
```


The content layers.

**Value:** [IReadOnlyList&lt;GoogleInteractionsSpreadsheetLayer&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractionsFileOptions.cs#L107)

<a id="Vercel_AI_Google_GoogleInteractionsSpreadsheetOptions_SheetIndex_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsSpreadsheetOptions_SheetIndex"></a>

### SheetIndex


```csharp
public int? SheetIndex { get; set; }
```


The 1-based sheet number, in workbook order.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractionsFileOptions.cs#L101)

<a id="Vercel_AI_Google_GoogleInteractionsSpreadsheetOptions_VisibleCells_"></a>
<a id="Vercel_AI_Google_GoogleInteractionsSpreadsheetOptions_VisibleCells"></a>

### VisibleCells


```csharp
public string? VisibleCells { get; set; }
```


An A1 cell or range, such as `B5` or `A1:C5`, including visual cropping.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Google/GoogleInteractionsFileOptions.cs#L104)
