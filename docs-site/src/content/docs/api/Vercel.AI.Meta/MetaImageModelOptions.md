---
title: "MetaImageModelOptions"
description: "The meta provider options of an image call. Assign it to ProviderOptions as it is. Maps to MetaImageModelOptions of meta-image-model-options.ts."
editUrl: false
prev: false
next: false
sidebar:
  label: "MetaImageModelOptions"
  hidden: true
---

<a id="Vercel_AI_Meta_MetaImageModelOptions"></a>

Namespace: [Vercel.AI.Meta](/api/Vercel.AI.Meta/)


```csharp
public sealed class MetaImageModelOptions : SharedProviderOptions, IReadOnlyDictionary<string, JsonElement>, IReadOnlyCollection<KeyValuePair<string, JsonElement>>, IEnumerable<KeyValuePair<string, JsonElement>>, IEnumerable
```


The `meta` provider options of an image call. Assign it to `ProviderOptions` as it is.
Maps to `MetaImageModelOptions` of `meta-image-model-options.ts`.

**Inheritance:** [object](https://learn.microsoft.com/dotnet/api/system.object) → [SharedProviderOptions](/api/Vercel.AI.Provider/SharedProviderOptions/)

**Implements:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2), [IReadOnlyCollection&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1), [IEnumerable&lt;KeyValuePair&lt;string, JsonElement&gt;&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaImageModelOptions.cs#L63)

## Properties

<a id="Vercel_AI_Meta_MetaImageModelOptions_Entries_"></a>
<a id="Vercel_AI_Meta_MetaImageModelOptions_Entries"></a>

### Entries


```csharp
protected override IReadOnlyDictionary<string, JsonElement> Entries { get; }
```


The entries. A typed options class overrides it to build them from its properties.

**Value:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaImageModelOptions.cs#L91)

<a id="Vercel_AI_Meta_MetaImageModelOptions_Moderation_"></a>
<a id="Vercel_AI_Meta_MetaImageModelOptions_Moderation"></a>

### Moderation


```csharp
public MetaImageModeration? Moderation { get; set; }
```


Moderation level. Only supported by models that enable it.

**Value:** `MetaImageModeration?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaImageModelOptions.cs#L100)

<a id="Vercel_AI_Meta_MetaImageModelOptions_OutputFormat_"></a>
<a id="Vercel_AI_Meta_MetaImageModelOptions_OutputFormat"></a>

### OutputFormat


```csharp
public MetaImageOutputFormat? OutputFormat { get; set; }
```


File type of the generated images. Defaults to `webp`.

**Value:** `MetaImageOutputFormat?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaImageModelOptions.cs#L94)

<a id="Vercel_AI_Meta_MetaImageModelOptions_ReasoningStrength_"></a>
<a id="Vercel_AI_Meta_MetaImageModelOptions_ReasoningStrength"></a>

### ReasoningStrength


```csharp
public MetaImageReasoningStrength? ReasoningStrength { get; set; }
```


How much the image generator refines its output. `low` returns after a single pass, `high` (the default) refines over several passes.

**Value:** `MetaImageReasoningStrength?`

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaImageModelOptions.cs#L97)

<a id="Vercel_AI_Meta_MetaImageModelOptions_Temperature_"></a>
<a id="Vercel_AI_Meta_MetaImageModelOptions_Temperature"></a>

### Temperature


```csharp
public double? Temperature { get; set; }
```


Sampling temperature for the planning step (prompt writing and refinement), between 0 and 2.

**Value:** [double?](https://learn.microsoft.com/dotnet/api/system.double)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaImageModelOptions.cs#L103)

<a id="Vercel_AI_Meta_MetaImageModelOptions_ToolEnablement_"></a>
<a id="Vercel_AI_Meta_MetaImageModelOptions_ToolEnablement"></a>

### ToolEnablement


```csharp
public MetaImageToolEnablement? ToolEnablement { get; set; }
```


The tools the image generator may use before it renders. All are available by default.

**Value:** [MetaImageToolEnablement](/api/Vercel.AI.Meta/MetaImageToolEnablement/)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaImageModelOptions.cs#L109)

<a id="Vercel_AI_Meta_MetaImageModelOptions_User_"></a>
<a id="Vercel_AI_Meta_MetaImageModelOptions_User"></a>

### User


```csharp
public string? User { get; set; }
```


A stable end-user identifier that helps detect and mitigate abuse.

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaImageModelOptions.cs#L106)

## Methods

<a id="Vercel_AI_Meta_MetaImageModelOptions_ToProviderOptions_"></a>
<a id="Vercel_AI_Meta_MetaImageModelOptions_ToProviderOptions"></a>

### ToProviderOptions()


```csharp
public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
```


Validates the options and builds the `meta` provider options entry. Options that are not set are omitted.

**Returns:** [IReadOnlyDictionary&lt;string, JsonElement&gt;](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)

**Exceptions**

| Type | Condition |
| --- | --- |
| [InvalidArgumentException](/api/Vercel.AI.Operations/InvalidArgumentException/) | An option has a value that Meta does not accept. |

[View source](https://github.com/hardkoded/vercel-ai-sdk-dotnet/blob/main/src/Vercel.AI/Meta/MetaImageModelOptions.cs#L123)
