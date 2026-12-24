---
title: "VerifyGatewayWebhookOptions"
description: "Options of GatewayWebhook.VerifyGatewayWebhookAsync. Maps to VerifyGatewayWebhookOptions."
editUrl: false
prev: false
next: false
sidebar:
  label: "VerifyGatewayWebhookOptions"
  hidden: true
---

<a id="Vercel_AI_Gateway_VerifyGatewayWebhookOptions"></a>

Namespace: [Vercel.AI.Gateway](/api/Vercel.AI.Gateway/)


```csharp
public sealed class VerifyGatewayWebhookOptions
```


Options of `GatewayWebhook.VerifyGatewayWebhookAsync`. Maps to `VerifyGatewayWebhookOptions`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayWebhook.cs#L103)

## Properties

<a id="Vercel_AI_Gateway_VerifyGatewayWebhookOptions_HttpRequest_"></a>
<a id="Vercel_AI_Gateway_VerifyGatewayWebhookOptions_HttpRequest"></a>

### HttpRequest


```csharp
public HttpRequest? HttpRequest { get; set; }
```


Incoming ASP.NET Core request, on `net10.0` only. Its raw body is read once, with a size limit. Do not
bind the body to a parameter before you verify it. Set this or [Request](#Vercel_AI_Gateway_VerifyGatewayWebhookOptions_Request).

**Value:** [HttpRequest](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.http.httprequest)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayWebhook.cs#L116)

<a id="Vercel_AI_Gateway_VerifyGatewayWebhookOptions_MaxAgeSeconds_"></a>
<a id="Vercel_AI_Gateway_VerifyGatewayWebhookOptions_MaxAgeSeconds"></a>

### MaxAgeSeconds


```csharp
public double MaxAgeSeconds { get; set; }
```


Allowed difference in seconds between the signature timestamp and now, in either direction.
[PositiveInfinity](https://learn.microsoft.com/dotnet/api/system.double.positiveinfinity) disables the check. The default is 300.

**Value:** [double](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayWebhook.cs#L129)

<a id="Vercel_AI_Gateway_VerifyGatewayWebhookOptions_MaxBodyBytes_"></a>
<a id="Vercel_AI_Gateway_VerifyGatewayWebhookOptions_MaxBodyBytes"></a>

### MaxBodyBytes


```csharp
public long MaxBodyBytes { get; set; }
```


Maximum raw body size in bytes. The default is 64 KiB.

**Value:** [long](https://learn.microsoft.com/dotnet/api/system.int64)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayWebhook.cs#L132)

<a id="Vercel_AI_Gateway_VerifyGatewayWebhookOptions_Request_"></a>
<a id="Vercel_AI_Gateway_VerifyGatewayWebhookOptions_Request"></a>

### Request


```csharp
public HttpRequestMessage? Request { get; set; }
```


Incoming webhook request. Its raw body is read once, with a size limit. Set this or, in ASP.NET Core,
`HttpRequest`.

**Value:** [HttpRequestMessage](https://learn.microsoft.com/dotnet/api/system.net.http.httprequestmessage)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayWebhook.cs#L109)

<a id="Vercel_AI_Gateway_VerifyGatewayWebhookOptions_Secret_"></a>
<a id="Vercel_AI_Gateway_VerifyGatewayWebhookOptions_Secret"></a>

### Secret


```csharp
public string Secret { get; set; }
```


Signing secret returned when the asynchronous job started
([WebhookSigningSecret](/api/Vercel.AI.Gateway/GatewayAsyncJobMetadata/#Vercel_AI_Gateway_GatewayAsyncJobMetadata_WebhookSigningSecret)).

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Gateway/GatewayWebhook.cs#L123)
