---
title: "PostToApiBody"
description: "The body of FetchFunction). Maps to the body option of postToApi."
editUrl: false
prev: false
next: false
sidebar:
  label: "PostToApiBody"
  hidden: true
---

<a id="Vercel_AI_ProviderUtils_PostToApiBody"></a>

Namespace: [Vercel.AI.ProviderUtils](/api/Vercel.AI.ProviderUtils/)


```csharp
public sealed class PostToApiBody
```


The body of `FetchFunction)`. Maps to the `body` option of `postToApi`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/PostToApi.cs#L13)

## Constructors

<a id="Vercel_AI_ProviderUtils_PostToApiBody__ctor_"></a>
<a id="Vercel_AI_ProviderUtils_PostToApiBody__ctor_System_Net_Http_HttpContent_System_Object_"></a>

### PostToApiBody(HttpContent, object?)


```csharp
public PostToApiBody(HttpContent content, object? values)
```


Creates a body.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `content` | [HttpContent](https://learn.microsoft.com/dotnet/api/system.net.http.httpcontent) |  |
| `values` | [object](https://learn.microsoft.com/dotnet/api/system.object) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/PostToApi.cs#L16)

## Properties

<a id="Vercel_AI_ProviderUtils_PostToApiBody_Content_"></a>
<a id="Vercel_AI_ProviderUtils_PostToApiBody_Content"></a>

### Content


```csharp
public HttpContent Content { get; }
```


The content that is sent.

**Value:** [HttpContent](https://learn.microsoft.com/dotnet/api/system.net.http.httpcontent)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/PostToApi.cs#L23)

<a id="Vercel_AI_ProviderUtils_PostToApiBody_Values_"></a>
<a id="Vercel_AI_ProviderUtils_PostToApiBody_Values"></a>

### Values


```csharp
public object? Values { get; }
```


The values that an error reports as its request body values.

**Value:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/PostToApi.cs#L26)
