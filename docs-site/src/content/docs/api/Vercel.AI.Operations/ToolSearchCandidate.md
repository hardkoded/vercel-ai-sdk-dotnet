---
title: "ToolSearchCandidate"
description: "A deferred tool that a search can return. Maps to { name: string; description?: string }."
editUrl: false
prev: false
next: false
sidebar:
  label: "ToolSearchCandidate"
  hidden: true
---

<a id="Vercel_AI_Operations_ToolSearchCandidate"></a>

Namespace: [Vercel.AI.Operations](/api/Vercel.AI.Operations/)


```csharp
public sealed class ToolSearchCandidate
```


A deferred tool that a search can return. Maps to `{ name: string; description?: string }`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/ToolSearch.cs#L10)

## Constructors

<a id="Vercel_AI_Operations_ToolSearchCandidate__ctor_"></a>
<a id="Vercel_AI_Operations_ToolSearchCandidate__ctor_System_String_System_String_"></a>

### ToolSearchCandidate(string, string?)


```csharp
public ToolSearchCandidate(string name, string? description = null)
```


Creates a candidate.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `description` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/ToolSearch.cs#L13)

## Properties

<a id="Vercel_AI_Operations_ToolSearchCandidate_Description_"></a>
<a id="Vercel_AI_Operations_ToolSearchCandidate_Description"></a>

### Description


```csharp
public string? Description { get; set; }
```


Resolved tool description.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/ToolSearch.cs#L23)

<a id="Vercel_AI_Operations_ToolSearchCandidate_Name_"></a>
<a id="Vercel_AI_Operations_ToolSearchCandidate_Name"></a>

### Name


```csharp
public string Name { get; set; }
```


Tool name.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Operations/ToolSearch.cs#L20)
