---
title: "LoadAPIKeyError"
description: "An API key could not be loaded. Maps to LoadAPIKeyError."
editUrl: false
prev: false
next: false
sidebar:
  label: "LoadAPIKeyError"
  hidden: true
---

<a id="Vercel_AI_Util_LoadAPIKeyError"></a>

Namespace: [Vercel.AI.Util](/api/Vercel.AI.Util/)


```csharp
public sealed class LoadAPIKeyError : AiSdkError, ISerializable, IErrorMarkers
```


An API key could not be loaded. Maps to `LoadAPIKeyError`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [Exception](https://learn.microsoft.com/dotnet/api/system.exception) → [AiSdkError](/api/Vercel.AI.Util/AiSdkError/)

**Implements:** [ISerializable](https://learn.microsoft.com/dotnet/api/system.runtime.serialization.iserializable), [IErrorMarkers](/api/Vercel.AI.Util/IErrorMarkers/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Util/LoadAPIKeyError.cs#L8)

## Constructors

<a id="Vercel_AI_Util_LoadAPIKeyError__ctor_"></a>
<a id="Vercel_AI_Util_LoadAPIKeyError__ctor_System_String_"></a>

### LoadAPIKeyError(string)


```csharp
public LoadAPIKeyError(string message)
```


Creates the error with the given message.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `message` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Util/LoadAPIKeyError.cs#L14)

## Fields

<a id="Vercel_AI_Util_LoadAPIKeyError_ErrorMarker"></a>

### ErrorMarker


```csharp
public const string ErrorMarker = "vercel.ai.error.AI_LoadAPIKeyError"
```


Marker for [IsInstance(object)](#Vercel_AI_Util_LoadAPIKeyError_IsInstance_System_Object_).

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Util/LoadAPIKeyError.cs#L11)

## Methods

<a id="Vercel_AI_Util_LoadAPIKeyError_IsInstance_"></a>
<a id="Vercel_AI_Util_LoadAPIKeyError_IsInstance_System_Object_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Util/LoadAPIKeyError.cs#L21)
