---
title: "TakoContentsResponse"
description: "Output of the Tako Contents tool. Deserialize the tool output into TakoContentsOutput. Maps to TakoContentsResponse."
editUrl: false
prev: false
next: false
sidebar:
  label: "TakoContentsResponse"
  hidden: true
---

<a id="Vercel_AI_Gateway_TakoContentsResponse"></a>

Namespace: [Vercel.AI.Gateway](/api/Vercel.AI.Gateway/)


```csharp
public sealed class TakoContentsResponse
```


Output of the Tako Contents tool. Deserialize the tool output into [TakoContentsOutput](/api/Vercel.AI.Gateway/TakoContentsOutput/). Maps to `TakoContentsResponse`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayTakoContents.cs#L538)

## Properties

<a id="Vercel_AI_Gateway_TakoContentsResponse_AdditionalProperties_"></a>
<a id="Vercel_AI_Gateway_TakoContentsResponse_AdditionalProperties"></a>

### AdditionalProperties


```csharp
[JsonExtensionData]
public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }
```


Fields the schema does not declare.

**Value:** [IDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.idictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayTakoContents.cs#L553)

<a id="Vercel_AI_Gateway_TakoContentsResponse_Contents_"></a>
<a id="Vercel_AI_Gateway_TakoContentsResponse_Contents"></a>

### Contents


```csharp
[JsonPropertyName("contents")]
public IList<TakoContentItem>? Contents { get; set; }
```


One item per call today.

**Value:** [IList&lt;TakoContentItem&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ilist-1)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayTakoContents.cs#L545)

<a id="Vercel_AI_Gateway_TakoContentsResponse_RequestId_"></a>
<a id="Vercel_AI_Gateway_TakoContentsResponse_RequestId"></a>

### RequestId


```csharp
[JsonPropertyName("request_id")]
public string RequestId { get; set; }
```


Request id.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayTakoContents.cs#L541)

<a id="Vercel_AI_Gateway_TakoContentsResponse_Usage_"></a>
<a id="Vercel_AI_Gateway_TakoContentsResponse_Usage"></a>

### Usage


```csharp
[JsonPropertyName("usage")]
public TakoUsage? Usage { get; set; }
```


Usage. `TotalCostUsd` is the call's charge.

**Value:** [TakoUsage](/api/Vercel.AI.Gateway/TakoUsage/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayTakoContents.cs#L549)
