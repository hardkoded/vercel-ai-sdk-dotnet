---
title: "InworldServiceCollectionExtensions"
description: "Registers Inworld."
editUrl: false
prev: false
next: false
sidebar:
  label: "InworldServiceCollectionExtensions"
  hidden: true
---

<a id="Vercel_AI_Inworld_InworldServiceCollectionExtensions"></a>

Namespace: [Vercel.AI.Inworld](/api/Vercel.AI.Inworld/)


```csharp
public static class InworldServiceCollectionExtensions
```


Registers Inworld.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Inworld/InworldProvider.cs#L182)

## Methods

<a id="Vercel_AI_Inworld_InworldServiceCollectionExtensions_AddInworld_"></a>
<a id="Vercel_AI_Inworld_InworldServiceCollectionExtensions_AddInworld_Microsoft_Extensions_DependencyInjection_IServiceCollection_System_Action_Vercel_AI_OpenAICompatible_OpenAICompatibleOptions__"></a>

### `AddInworld(IServiceCollection, Action<OpenAICompatibleOptions>?)`


```csharp
public static IServiceCollection AddInworld(this IServiceCollection services, Action<OpenAICompatibleOptions>? configure = null)
```


Adds the provider.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `services` | [IServiceCollection](https://learn.microsoft.com/dotnet/api/microsoft.extensions.dependencyinjection.iservicecollection) |  |
| `configure` | [Action&lt;OpenAICompatibleOptions&gt;](https://learn.microsoft.com/dotnet/api/system.action-1) |  |

**Returns:** [IServiceCollection](https://learn.microsoft.com/dotnet/api/microsoft.extensions.dependencyinjection.iservicecollection)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Inworld/InworldProvider.cs#L185)
