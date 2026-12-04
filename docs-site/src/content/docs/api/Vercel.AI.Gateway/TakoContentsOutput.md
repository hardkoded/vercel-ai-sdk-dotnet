---
title: "TakoContentsOutput"
description: "Output of the Tako Contents tool: a TakoContentsResponse or a GatewayToolError. Maps to TakoContentsOutput (TakoContentsError | TakoContentsResponse, where T..."
editUrl: false
prev: false
next: false
sidebar:
  label: "TakoContentsOutput"
  hidden: true
---

<a id="Vercel_AI_Gateway_TakoContentsOutput"></a>

Namespace: [Vercel.AI.Gateway](/api/Vercel.AI.Gateway/)


```csharp
[JsonConverter(typeof(TakoContentsOutputConverter))]
public sealed class TakoContentsOutput
```


Output of the Tako Contents tool: a [TakoContentsResponse](/api/Vercel.AI.Gateway/TakoContentsResponse/) or a [GatewayToolError](/api/Vercel.AI.Gateway/GatewayToolError/). Maps to
`TakoContentsOutput` (`TakoContentsError | TakoContentsResponse`, where `TakoContentsError` is `GatewayToolError`).

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayTakoContents.cs#L561)

## Properties

<a id="Vercel_AI_Gateway_TakoContentsOutput_Error_"></a>
<a id="Vercel_AI_Gateway_TakoContentsOutput_Error"></a>

### Error


```csharp
public GatewayToolError? Error { get; set; }
```


The error (`TakoContentsError`). Null when the tool returned a response.

**Value:** [GatewayToolError](/api/Vercel.AI.Gateway/GatewayToolError/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayTakoContents.cs#L568)

<a id="Vercel_AI_Gateway_TakoContentsOutput_Response_"></a>
<a id="Vercel_AI_Gateway_TakoContentsOutput_Response"></a>

### Response


```csharp
public TakoContentsResponse? Response { get; set; }
```


The response. Null when the tool returned an error.

**Value:** [TakoContentsResponse](/api/Vercel.AI.Gateway/TakoContentsResponse/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayTakoContents.cs#L565)
