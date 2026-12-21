---
title: "MetaImageToolEnablement"
description: "The tools the Meta image generator may use before it renders. Maps to toolEnablement."
editUrl: false
prev: false
next: false
sidebar:
  label: "MetaImageToolEnablement"
  hidden: true
---

<a id="Vercel_AI_Meta_MetaImageToolEnablement"></a>

Namespace: [Vercel.AI.Meta](/api/Vercel.AI.Meta/)


```csharp
public sealed class MetaImageToolEnablement
```


The tools the Meta image generator may use before it renders. Maps to `toolEnablement`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaImageModelOptions.cs#L47)

## Properties

<a id="Vercel_AI_Meta_MetaImageToolEnablement_EnableImageSearch_"></a>
<a id="Vercel_AI_Meta_MetaImageToolEnablement_EnableImageSearch"></a>

### EnableImageSearch


```csharp
public bool? EnableImageSearch { get; set; }
```


Search the web for visual references. Set to `false` to turn it off.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaImageModelOptions.cs#L50)

<a id="Vercel_AI_Meta_MetaImageToolEnablement_EnableShell_"></a>
<a id="Vercel_AI_Meta_MetaImageToolEnablement_EnableShell"></a>

### EnableShell


```csharp
public bool? EnableShell { get; set; }
```


Run code to build layouts and charts. Set to `false` to turn it off.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaImageModelOptions.cs#L56)

<a id="Vercel_AI_Meta_MetaImageToolEnablement_EnableWebSearch_"></a>
<a id="Vercel_AI_Meta_MetaImageToolEnablement_EnableWebSearch"></a>

### EnableWebSearch


```csharp
public bool? EnableWebSearch { get; set; }
```


Search the web for facts. Set to `false` to turn it off.

**Value:** [bool?](https://learn.microsoft.com/dotnet/api/system.boolean)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaImageModelOptions.cs#L53)
