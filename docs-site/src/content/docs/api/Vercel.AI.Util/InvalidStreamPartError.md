---
title: "InvalidStreamPartError"
description: "A stream part could not be used. Maps to InvalidStreamPartError."
editUrl: false
prev: false
next: false
sidebar:
  label: "InvalidStreamPartError"
  hidden: true
---

<a id="Vercel_AI_Util_InvalidStreamPartError"></a>

Namespace: [Vercel.AI.Util](/api/Vercel.AI.Util/)


```csharp
public sealed class InvalidStreamPartError : AiSdkError, ISerializable, IErrorMarkers
```


A stream part could not be used. Maps to `InvalidStreamPartError`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [Exception](https://learn.microsoft.com/dotnet/api/system.exception) → [AiSdkError](/api/Vercel.AI.Util/AiSdkError/)

**Implements:** [ISerializable](https://learn.microsoft.com/dotnet/api/system.runtime.serialization.iserializable), [IErrorMarkers](/api/Vercel.AI.Util/IErrorMarkers/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Util/InvalidStreamPartError.cs#L10)

## Constructors

<a id="Vercel_AI_Util_InvalidStreamPartError__ctor_"></a>
<a id="Vercel_AI_Util_InvalidStreamPartError__ctor_Vercel_AI_Provider_LanguageModelStreamPart_System_String_"></a>

### InvalidStreamPartError(LanguageModelStreamPart, string)


```csharp
public InvalidStreamPartError(LanguageModelStreamPart chunk, string message)
```


Creates the error for the offending stream part.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `chunk` | [LanguageModelStreamPart](/api/Vercel.AI.Provider/LanguageModelStreamPart/) |  |
| `message` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Util/InvalidStreamPartError.cs#L16)

## Fields

<a id="Vercel_AI_Util_InvalidStreamPartError_ErrorMarker"></a>

### ErrorMarker


```csharp
public const string ErrorMarker = "vercel.ai.error.AI_InvalidStreamPartError"
```


Marker for [IsInstance(object)](#Vercel_AI_Util_InvalidStreamPartError_IsInstance_System_Object_).

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Util/InvalidStreamPartError.cs#L13)

## Properties

<a id="Vercel_AI_Util_InvalidStreamPartError_Chunk_"></a>
<a id="Vercel_AI_Util_InvalidStreamPartError_Chunk"></a>

### Chunk


```csharp
public LanguageModelStreamPart Chunk { get; }
```


The stream part that could not be used.

**Value:** [LanguageModelStreamPart](/api/Vercel.AI.Provider/LanguageModelStreamPart/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Util/InvalidStreamPartError.cs#L24)

## Methods

<a id="Vercel_AI_Util_InvalidStreamPartError_IsInstance_"></a>
<a id="Vercel_AI_Util_InvalidStreamPartError_IsInstance_System_Object_"></a>

### IsInstance(object?)


```csharp
public static bool IsInstance(object? error)
```


Returns whether `error` carries this error's marker.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `error` | [object](https://learn.microsoft.com/dotnet/api/system.object) |  |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Util/InvalidStreamPartError.cs#L27)
