---
title: "NoContentGeneratedError"
description: "The provider generated no content. Maps to NoContentGeneratedError."
editUrl: false
prev: false
next: false
sidebar:
  label: "NoContentGeneratedError"
  hidden: true
---

<a id="Vercel_AI_Util_NoContentGeneratedError"></a>

Namespace: [Vercel.AI.Util](/api/Vercel.AI.Util/)


```csharp
public sealed class NoContentGeneratedError : AiSdkError, ISerializable, IErrorMarkers
```


The provider generated no content. Maps to `NoContentGeneratedError`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [Exception](https://learn.microsoft.com/dotnet/api/system.exception) → [AiSdkError](/api/Vercel.AI.Util/AiSdkError/)

**Implements:** [ISerializable](https://learn.microsoft.com/dotnet/api/system.runtime.serialization.iserializable), [IErrorMarkers](/api/Vercel.AI.Util/IErrorMarkers/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Util/NoContentGeneratedError.cs#L8)

## Constructors

<a id="Vercel_AI_Util_NoContentGeneratedError__ctor_"></a>
<a id="Vercel_AI_Util_NoContentGeneratedError__ctor_System_String_"></a>

### NoContentGeneratedError(string?)


```csharp
public NoContentGeneratedError(string? message = null)
```


Creates the error. The message defaults to `No content generated.`.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `message` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Util/NoContentGeneratedError.cs#L14)

## Fields

<a id="Vercel_AI_Util_NoContentGeneratedError_ErrorMarker"></a>

### ErrorMarker


```csharp
public const string ErrorMarker = "vercel.ai.error.AI_NoContentGeneratedError"
```


Marker for [IsInstance(object)](#Vercel_AI_Util_NoContentGeneratedError_IsInstance_System_Object_).

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Util/NoContentGeneratedError.cs#L11)

## Methods

<a id="Vercel_AI_Util_NoContentGeneratedError_IsInstance_"></a>
<a id="Vercel_AI_Util_NoContentGeneratedError_IsInstance_System_Object_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Util/NoContentGeneratedError.cs#L21)
