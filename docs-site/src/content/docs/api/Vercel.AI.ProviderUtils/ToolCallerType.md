---
title: "ToolCallerType"
description: "Where a tool caller runs. Maps to the type of ToolCallerDefinition."
editUrl: false
prev: false
next: false
sidebar:
  label: "ToolCallerType"
  hidden: true
---

<a id="Vercel_AI_ProviderUtils_ToolCallerType"></a>

Namespace: [Vercel.AI.ProviderUtils](/api/Vercel.AI.ProviderUtils/)


```csharp
public enum ToolCallerType
```


Where a tool caller runs. Maps to the `type` of `ToolCallerDefinition`.

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/ToolCaller.cs#L10)

## Fields

<a id="Vercel_AI_ProviderUtils_ToolCallerType_Local"></a>

### Local


```csharp
Local = 0
```


The caller runs in this process and binds the tools routed through it.

**Value:** [ToolCallerType](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/ToolCaller.cs#L13)

<a id="Vercel_AI_ProviderUtils_ToolCallerType_Provider"></a>

### Provider


```csharp
Provider = 1
```


The provider runs the caller and receives the routed tools through provider options.

**Value:** [ToolCallerType](./)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/ProviderUtils/ToolCaller.cs#L16)
