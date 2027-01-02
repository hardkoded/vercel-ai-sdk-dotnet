---
title: "TokenCounts"
description: "Token-count helpers. Maps to sumTokenCounts."
editUrl: false
prev: false
next: false
sidebar:
  label: "TokenCounts"
  hidden: true
---

<a id="Vercel_AI_GenerateText_TokenCounts"></a>

Namespace: [Vercel.AI.GenerateText](/api/Vercel.AI.GenerateText/)


```csharp
public static class TokenCounts
```


Token-count helpers. Maps to `sumTokenCounts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateText/SumTokenCounts.cs#L8)

## Methods

<a id="Vercel_AI_GenerateText_TokenCounts_SumTokenCounts_"></a>
<a id="Vercel_AI_GenerateText_TokenCounts_SumTokenCounts_System_Nullable_System_Double__System_Nullable_System_Double__"></a>

### SumTokenCounts(double?, double?)


```csharp
public static double? SumTokenCounts(double? tokenCount1, double? tokenCount2)
```


Adds token counts. An unknown count is treated as 0 when the other count is known.
Returns null when both counts are unknown.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `tokenCount1` | [double?](https://learn.microsoft.com/dotnet/api/system.double) |  |
| `tokenCount2` | [double?](https://learn.microsoft.com/dotnet/api/system.double) |  |

**Returns:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/GenerateText/SumTokenCounts.cs#L14)
