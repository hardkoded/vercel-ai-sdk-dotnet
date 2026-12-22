---
title: "LumaImageConfig"
description: "Settings of one input image of a Luma request."
editUrl: false
prev: false
next: false
sidebar:
  label: "LumaImageConfig"
  hidden: true
---

<a id="Vercel_AI_Luma_LumaImageConfig"></a>

Namespace: [Vercel.AI.Luma](/api/Vercel.AI.Luma/)


```csharp
public sealed class LumaImageConfig
```


Settings of one input image of a Luma request.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Luma/LumaImageModelOptions.cs#L28)

## Properties

<a id="Vercel_AI_Luma_LumaImageConfig_Id_"></a>
<a id="Vercel_AI_Luma_LumaImageConfig_Id"></a>

### Id


```csharp
public string? Id { get; set; }
```


Identity name of a character reference. Defaults to `identity0`.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Luma/LumaImageModelOptions.cs#L34)

<a id="Vercel_AI_Luma_LumaImageConfig_Weight_"></a>
<a id="Vercel_AI_Luma_LumaImageConfig_Weight"></a>

### Weight


```csharp
public double? Weight { get; set; }
```


Weight of the image, 0 to 1.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Luma/LumaImageModelOptions.cs#L31)
