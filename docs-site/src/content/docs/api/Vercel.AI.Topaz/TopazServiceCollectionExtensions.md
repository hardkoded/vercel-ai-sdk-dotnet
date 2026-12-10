---
title: "TopazServiceCollectionExtensions"
description: "Registers Topaz."
editUrl: false
prev: false
next: false
sidebar:
  label: "TopazServiceCollectionExtensions"
  hidden: true
---

<a id="Vercel_AI_Topaz_TopazServiceCollectionExtensions"></a>

Namespace: [Vercel.AI.Topaz](/api/Vercel.AI.Topaz/)


```csharp
public static class TopazServiceCollectionExtensions
```


Registers Topaz.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazProvider.cs#L193)

## Methods

<a id="Vercel_AI_Topaz_TopazServiceCollectionExtensions_AddTopaz_"></a>
<a id="Vercel_AI_Topaz_TopazServiceCollectionExtensions_AddTopaz_Microsoft_Extensions_DependencyInjection_IServiceCollection_System_Action_Vercel_AI_OpenAICompatible_OpenAICompatibleOptions__"></a>

### `AddTopaz(IServiceCollection, Action<OpenAICompatibleOptions>?)`


```csharp
public static IServiceCollection AddTopaz(this IServiceCollection services, Action<OpenAICompatibleOptions>? configure = null)
```


Adds the provider.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `services` | [IServiceCollection](https://learn.microsoft.com/dotnet/api/microsoft.extensions.dependencyinjection.iservicecollection) |  |
| `configure` | [Action&lt;OpenAICompatibleOptions&gt;](https://learn.microsoft.com/dotnet/api/system.action-1) |  |

**Returns:** [IServiceCollection](https://learn.microsoft.com/dotnet/api/microsoft.extensions.dependencyinjection.iservicecollection)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Topaz/TopazProvider.cs#L196)
