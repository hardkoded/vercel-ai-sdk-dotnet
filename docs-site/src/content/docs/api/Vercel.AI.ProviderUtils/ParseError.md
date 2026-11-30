---
title: "ParseError"
description: "Error of the event source parser. Maps to ParseError of eventsource-parser."
editUrl: false
prev: false
next: false
sidebar:
  label: "ParseError"
  hidden: true
---

<a id="Vercel_AI_ProviderUtils_ParseError"></a>

Namespace: [Vercel.AI.ProviderUtils](/api/Vercel.AI.ProviderUtils/)


```csharp
public sealed class ParseError : Exception, ISerializable
```


Error of the event source parser. Maps to `ParseError` of `eventsource-parser`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [Exception](https://learn.microsoft.com/dotnet/api/system.exception)

**Implements:** [ISerializable](https://learn.microsoft.com/dotnet/api/system.runtime.serialization.iserializable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/EventSourceParser.cs#L34)

## Constructors

<a id="Vercel_AI_ProviderUtils_ParseError__ctor_"></a>
<a id="Vercel_AI_ProviderUtils_ParseError__ctor_System_String_System_String_"></a>

### ParseError(string, string)


```csharp
public ParseError(string message, string type)
```


Creates an error.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `message` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `type` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/EventSourceParser.cs#L40)

## Fields

<a id="Vercel_AI_ProviderUtils_ParseError_MaxBufferSizeExceeded"></a>

### MaxBufferSizeExceeded


```csharp
public const string MaxBufferSizeExceeded = "max-buffer-size-exceeded"
```


The [Type](#Vercel_AI_ProviderUtils_ParseError_Type) of an event that is larger than the maximum buffer size.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/EventSourceParser.cs#L37)

## Properties

<a id="Vercel_AI_ProviderUtils_ParseError_Type_"></a>
<a id="Vercel_AI_ProviderUtils_ParseError_Type"></a>

### Type


```csharp
public string Type { get; }
```


Error type, for example `max-buffer-size-exceeded`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/EventSourceParser.cs#L47)
