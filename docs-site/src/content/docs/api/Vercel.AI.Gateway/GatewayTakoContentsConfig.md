---
title: "GatewayTakoContentsConfig"
description: "Developer configuration for Tako Contents. Each value overrides the value the model sends in a tool call. Premium, MaxCostUsd and ExtraBody are developer-onl..."
editUrl: false
prev: false
next: false
sidebar:
  label: "GatewayTakoContentsConfig"
  hidden: true
---

<a id="Vercel_AI_Gateway_GatewayTakoContentsConfig"></a>

Namespace: [Vercel.AI.Gateway](/api/Vercel.AI.Gateway/)


```csharp
public sealed class GatewayTakoContentsConfig
```


Developer configuration for Tako Contents. Each value overrides the value the model sends in a tool call.
[Premium](#Vercel_AI_Gateway_GatewayTakoContentsConfig_Premium), [MaxCostUsd](#Vercel_AI_Gateway_GatewayTakoContentsConfig_MaxCostUsd) and [ExtraBody](#Vercel_AI_Gateway_GatewayTakoContentsConfig_ExtraBody) are developer-only: they are not in the
input schema, so the model can't see or set them. The SDK sets no defaults; the Gateway applies them. A card export is
billed at the card's `content.export_pricing`: a baseline plus a rate per 1,000 rows. Premium cells, and cards
whose `export_pricing.variable_cost_max_usd` is set, can cost more. Use `quote_only` to get an export's
price first. Maps to `TakoContentsConfig`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayTakoContents.cs#L184)

## Properties

<a id="Vercel_AI_Gateway_GatewayTakoContentsConfig_ContentFormat_"></a>
<a id="Vercel_AI_Gateway_GatewayTakoContentsConfig_ContentFormat"></a>

### ContentFormat


```csharp
public string? ContentFormat { get; set; }
```


Serialization for Tako card data: `csv`, `json_compact`, `json_records` or `card_json`. Web pages always return text. Maps to `contentFormat`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayTakoContents.cs#L194)

<a id="Vercel_AI_Gateway_GatewayTakoContentsConfig_ExtraBody_"></a>
<a id="Vercel_AI_Gateway_GatewayTakoContentsConfig_ExtraBody"></a>

### ExtraBody


```csharp
public IDictionary<string, JsonNode?>? ExtraBody { get; set; }
```


Extra Tako request fields in snake_case, deep-merged into the body last. Can't set fields this tool models;
Tako rejects unknown keys (`invalid_input`). Maps to `extraBody`.

**Value:** [IDictionary&lt;string, JsonNode&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.idictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayTakoContents.cs#L221)

<a id="Vercel_AI_Gateway_GatewayTakoContentsConfig_MaxChars_"></a>
<a id="Vercel_AI_Gateway_GatewayTakoContentsConfig_MaxChars"></a>

### MaxChars


```csharp
public int? MaxChars { get; set; }
```


Maximum characters of a web page's full extracted text. It doesn't apply to highlights. Tako cards ignore it. Maps to `maxChars`.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayTakoContents.cs#L203)

<a id="Vercel_AI_Gateway_GatewayTakoContentsConfig_MaxCostUsd_"></a>
<a id="Vercel_AI_Gateway_GatewayTakoContentsConfig_MaxCostUsd"></a>

### MaxCostUsd


```csharp
public double? MaxCostUsd { get; set; }
```


Limit on each export's quoted price, in USD (0-1,000,000). The Gateway defaults it to 1. When the quote is above this
limit, the call fails with `invalid_input` and nothing is charged. A `quote_only` call ignores it. Maps to `maxCostUsd`.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayTakoContents.cs#L215)

<a id="Vercel_AI_Gateway_GatewayTakoContentsConfig_MaxRows_"></a>
<a id="Vercel_AI_Gateway_GatewayTakoContentsConfig_MaxRows"></a>

### MaxRows


```csharp
public int? MaxRows { get; set; }
```


Maximum card rows to return and bill. A data surcharge applies per 1,000 exported rows. A model value is capped at
2,000 in inline mode; this value isn't. Web pages ignore it. Maps to `maxRows`.

**Value:** [int?](https://learn.microsoft.com/dotnet/api/system.int32)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayTakoContents.cs#L200)

<a id="Vercel_AI_Gateway_GatewayTakoContentsConfig_Mode_"></a>
<a id="Vercel_AI_Gateway_GatewayTakoContentsConfig_Mode"></a>

### Mode


```csharp
public string? Mode { get; set; }
```


Delivery mode: `inline`, the default in AI Gateway, returns the content in the tool result. `url` returns a
signed download link that expires after a few minutes. A `url` export without [MaxRows](#Vercel_AI_Gateway_GatewayTakoContentsConfig_MaxRows) exports and
bills the whole card, up to 100,000 rows. Maps to `mode`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayTakoContents.cs#L191)

<a id="Vercel_AI_Gateway_GatewayTakoContentsConfig_Premium_"></a>
<a id="Vercel_AI_Gateway_GatewayTakoContentsConfig_Premium"></a>

### Premium


```csharp
public bool? Premium { get; set; }
```


Reveal a card's premium cells and bill them. Off by default, and the model can't set it. `card_json` rejects it,
and web pages ignore it. Maps to `premium`.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayTakoContents.cs#L209)
