---
title: "SubquadraticServiceCollectionExtensions"
description: "Registers SubQ."
editUrl: false
prev: false
next: false
sidebar:
  label: "SubquadraticServiceCollectionExtensions"
  hidden: true
---

<a id="Vercel_AI_Subquadratic_SubquadraticServiceCollectionExtensions"></a>

Namespace: [Vercel.AI.Subquadratic](/api/Vercel.AI.Subquadratic/)


```csharp
public static class SubquadraticServiceCollectionExtensions
```


Registers SubQ.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Subquadratic/SubquadraticProvider.cs#L96)

## Methods

<a id="Vercel_AI_Subquadratic_SubquadraticServiceCollectionExtensions_AddSubquadratic_"></a>
<a id="Vercel_AI_Subquadratic_SubquadraticServiceCollectionExtensions_AddSubquadratic_Microsoft_Extensions_DependencyInjection_IServiceCollection_System_Action_Vercel_AI_OpenAICompatible_OpenAICompatibleOptions__"></a>

### `AddSubquadratic(IServiceCollection, Action<OpenAICompatibleOptions>?)`


```csharp
public static IServiceCollection AddSubquadratic(this IServiceCollection services, Action<OpenAICompatibleOptions>? configure = null)
```


Adds the provider.

**Parameters**

| Name | Type | Description |
| --- | --- | --- |
| `services` | [IServiceCollection](https://learn.microsoft.com/dotnet/api/microsoft.extensions.dependencyinjection.iservicecollection) |  |
| `configure` | [Action&lt;OpenAICompatibleOptions&gt;](https://learn.microsoft.com/dotnet/api/system.action-1) |  |

**Returns:** [IServiceCollection](https://learn.microsoft.com/dotnet/api/microsoft.extensions.dependencyinjection.iservicecollection)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Subquadratic/SubquadraticProvider.cs#L99)
