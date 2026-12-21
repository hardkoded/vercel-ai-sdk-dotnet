---
title: "InvalidMessageRoleError"
description: "A message has a role outside system, user, assistant, and tool. Maps to InvalidMessageRoleError."
editUrl: false
prev: false
next: false
sidebar:
  label: "InvalidMessageRoleError"
  hidden: true
---

<a id="Vercel_AI_Util_InvalidMessageRoleError"></a>

Namespace: [Vercel.AI.Util](/api/Vercel.AI.Util/)


```csharp
public sealed class InvalidMessageRoleError : AiSdkError, ISerializable, IErrorMarkers
```


A message has a role outside `system`, `user`, `assistant`, and `tool`. Maps to `InvalidMessageRoleError`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [Exception](https://learn.microsoft.com/dotnet/api/system.exception) → [AiSdkError](/api/Vercel.AI.Util/AiSdkError/)

**Implements:** [ISerializable](https://learn.microsoft.com/dotnet/api/system.runtime.serialization.iserializable), [IErrorMarkers](/api/Vercel.AI.Util/IErrorMarkers/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Util/InvalidMessageRoleError.cs#L8)

## Constructors

<a id="Vercel_AI_Util_InvalidMessageRoleError__ctor_"></a>
<a id="Vercel_AI_Util_InvalidMessageRoleError__ctor_System_String_System_String_"></a>

### InvalidMessageRoleError(string, string?)


```csharp
public InvalidMessageRoleError(string role, string? message = null)
```


Creates the error for an invalid `role`. The message defaults to the upstream text.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `role` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `message` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Util/InvalidMessageRoleError.cs#L14)

## Fields

<a id="Vercel_AI_Util_InvalidMessageRoleError_ErrorMarker"></a>

### ErrorMarker


```csharp
public const string ErrorMarker = "vercel.ai.error.AI_InvalidMessageRoleError"
```


Marker for [IsInstance(object)](#Vercel_AI_Util_InvalidMessageRoleError_IsInstance_System_Object_).

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Util/InvalidMessageRoleError.cs#L11)

## Properties

<a id="Vercel_AI_Util_InvalidMessageRoleError_Role_"></a>
<a id="Vercel_AI_Util_InvalidMessageRoleError_Role"></a>

### Role


```csharp
public string Role { get; }
```


The invalid role.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Util/InvalidMessageRoleError.cs#L28)

## Methods

<a id="Vercel_AI_Util_InvalidMessageRoleError_IsInstance_"></a>
<a id="Vercel_AI_Util_InvalidMessageRoleError_IsInstance_System_Object_"></a>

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

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Util/InvalidMessageRoleError.cs#L31)
